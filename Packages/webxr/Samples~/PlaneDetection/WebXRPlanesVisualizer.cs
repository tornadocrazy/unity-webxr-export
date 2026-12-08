using System.Collections.Generic;
using UnityEngine;

namespace WebXR.Samples
{
  /// <summary>
  /// Draws the planes that the browser detects (WebXR plane-detection),
  /// an outline and a see-through fill, horizontal and vertical planes in different colors.
  /// Add it to the parent of the WebXR cameras (or set that parent as the origin),
  /// as the poses of the planes are relative to it.
  /// Needs "plane_detection" in the AR Optional Features of the WebXR Settings.
  /// </summary>
  public class WebXRPlanesVisualizer : MonoBehaviour
  {
    [Tooltip("The parent of the WebXR cameras. Uses this transform when empty.")]
    public Transform origin;
    public Color horizontalColor = new Color(0.1f, 0.9f, 0.3f, 0.3f);
    public Color verticalColor = new Color(1f, 0.55f, 0.1f, 0.3f);
    public Color unknownColor = new Color(0.7f, 0.7f, 0.7f, 0.3f);
    [Tooltip("Width of the outline in meters.")]
    public float outlineWidth = 0.01f;
    [Tooltip("Write a log line when a plane is added or removed.")]
    public bool logChanges = true;

    private class PlaneVisual
    {
      public GameObject gameObject;
      public Mesh mesh;
      public MeshRenderer meshRenderer;
      public LineRenderer line;
    }

    private readonly Dictionary<int, PlaneVisual> visuals = new Dictionary<int, PlaneVisual>();
    private readonly List<WebXRPlaneData> planes = new List<WebXRPlaneData>();
    private readonly List<Vector3> vertices = new List<Vector3>();
    private readonly List<int> triangles = new List<int>();
    private Material fillMaterial;
    private Material lineMaterial;
    private MaterialPropertyBlock propertyBlock;

    private void OnEnable()
    {
      WebXRManager.OnPlaneAdded += OnPlaneChanged;
      WebXRManager.OnPlaneUpdated += OnPlaneChanged;
      WebXRManager.OnPlaneRemoved += OnPlaneRemoved;
      // Planes that were detected before this component was enabled
      if (WebXRManager.Instance != null)
      {
        WebXRManager.Instance.GetPlanes(planes);
        for (int i = 0; i < planes.Count; i++)
        {
          OnPlaneChanged(planes[i]);
        }
        planes.Clear();
      }
    }

    private void OnDisable()
    {
      WebXRManager.OnPlaneAdded -= OnPlaneChanged;
      WebXRManager.OnPlaneUpdated -= OnPlaneChanged;
      WebXRManager.OnPlaneRemoved -= OnPlaneRemoved;
      foreach (var visual in visuals.Values)
      {
        DestroyVisual(visual);
      }
      visuals.Clear();
    }

    private void OnDestroy()
    {
      if (fillMaterial != null)
      {
        Destroy(fillMaterial);
      }
      if (lineMaterial != null)
      {
        Destroy(lineMaterial);
      }
    }

    private void OnPlaneChanged(WebXRPlaneData plane)
    {
      if (!visuals.TryGetValue(plane.id, out PlaneVisual visual))
      {
        visual = CreateVisual(plane);
        visuals.Add(plane.id, visual);
        if (logChanges)
        {
          Debug.Log($"WebXR plane added: {plane.id} {plane.orientation} size {plane.size.x:0.00} x {plane.size.y:0.00} m, planes: {visuals.Count}");
        }
      }
      UpdateVisual(visual, plane);
    }

    private void OnPlaneRemoved(WebXRPlaneData plane)
    {
      if (visuals.TryGetValue(plane.id, out PlaneVisual visual))
      {
        DestroyVisual(visual);
        visuals.Remove(plane.id);
        if (logChanges)
        {
          Debug.Log($"WebXR plane removed: {plane.id}, planes: {visuals.Count}");
        }
      }
    }

    private Color GetColor(WebXRPlaneOrientation orientation)
    {
      switch (orientation)
      {
        case WebXRPlaneOrientation.HORIZONTAL:
          return horizontalColor;
        case WebXRPlaneOrientation.VERTICAL:
          return verticalColor;
      }
      return unknownColor;
    }

    private Material CreateMaterial()
    {
      // A shader that is in every build, see-through, two sided, works in Built-in and in URP
      Shader shader = Shader.Find("Sprites/Default");
      if (shader == null)
      {
        shader = Shader.Find("Universal Render Pipeline/Unlit");
      }
      if (shader == null)
      {
        shader = Shader.Find("Unlit/Color");
      }
      return new Material(shader);
    }

    private PlaneVisual CreateVisual(WebXRPlaneData plane)
    {
      if (fillMaterial == null)
      {
        fillMaterial = CreateMaterial();
        lineMaterial = CreateMaterial();
        propertyBlock = new MaterialPropertyBlock();
      }
      var visual = new PlaneVisual();
      visual.gameObject = new GameObject("WebXRPlane " + plane.id);
      visual.gameObject.transform.SetParent(origin != null ? origin : transform, false);
      visual.mesh = new Mesh();
      visual.mesh.MarkDynamic();
      visual.gameObject.AddComponent<MeshFilter>().sharedMesh = visual.mesh;
      visual.meshRenderer = visual.gameObject.AddComponent<MeshRenderer>();
      visual.meshRenderer.sharedMaterial = fillMaterial;
      visual.line = visual.gameObject.AddComponent<LineRenderer>();
      visual.line.sharedMaterial = lineMaterial;
      visual.line.useWorldSpace = false;
      visual.line.loop = true;
      return visual;
    }

    private void UpdateVisual(PlaneVisual visual, WebXRPlaneData plane)
    {
      Transform visualTransform = visual.gameObject.transform;
      visualTransform.localPosition = plane.position;
      visualTransform.localRotation = plane.rotation;

      Color color = GetColor(plane.orientation);
      propertyBlock.SetColor("_Color", color);
      visual.meshRenderer.SetPropertyBlock(propertyBlock);
      Color lineColor = new Color(color.r, color.g, color.b, 1f);
      visual.line.startColor = lineColor;
      visual.line.endColor = lineColor;
      visual.line.startWidth = outlineWidth;
      visual.line.endWidth = outlineWidth;

      // A fan around the center of the outline. The outlines from the browsers are convex.
      int pointsCount = plane.pointsCount;
      vertices.Clear();
      triangles.Clear();
      Vector3 middle = Vector3.zero;
      for (int i = 0; i < pointsCount; i++)
      {
        middle += plane.polygon[i];
      }
      if (pointsCount > 0)
      {
        middle /= pointsCount;
      }
      vertices.Add(middle);
      for (int i = 0; i < pointsCount; i++)
      {
        vertices.Add(plane.polygon[i]);
        triangles.Add(0);
        triangles.Add(i + 1);
        triangles.Add((i + 1) % pointsCount + 1);
      }
      visual.mesh.Clear();
      if (pointsCount >= 3)
      {
        visual.mesh.SetVertices(vertices);
        visual.mesh.SetTriangles(triangles, 0);
        visual.mesh.RecalculateBounds();
      }

      visual.line.positionCount = pointsCount;
      for (int i = 0; i < pointsCount; i++)
      {
        visual.line.SetPosition(i, plane.polygon[i]);
      }
    }

    private void DestroyVisual(PlaneVisual visual)
    {
      if (visual.mesh != null)
      {
        Destroy(visual.mesh);
      }
      if (visual.gameObject != null)
      {
        Destroy(visual.gameObject);
      }
    }
  }
}
