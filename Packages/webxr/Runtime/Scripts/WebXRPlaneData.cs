using UnityEngine;

namespace WebXR
{
  public enum WebXRPlaneOrientation
  {
    UNKNOWN = 0,
    HORIZONTAL = 1,
    VERTICAL = 2
  }

  /// <summary>
  /// A plane detected by the browser (WebXR Plane Detection Module).
  /// The pose is in the same space as the WebXR cameras and controllers poses,
  /// relative to the parent of the cameras.
  /// The plane lies on the local XZ of its pose, the local Y is the plane normal.
  /// </summary>
  public class WebXRPlaneData
  {
    /// <summary>Stays the same for as long as the browser keeps the plane, in the current XR session.</summary>
    public int id;
    public WebXRPlaneOrientation orientation;
    public Vector3 position;
    public Quaternion rotation = Quaternion.identity;
    /// <summary>Center of the outline bounds, on the plane local X and Z.</summary>
    public Vector2 center;
    /// <summary>Size of the outline bounds, on the plane local X and Z.</summary>
    public Vector2 size;
    /// <summary>Browser time in milliseconds of the last change in the plane outline.</summary>
    public float lastChangedTime;
    /// <summary>Number of valid points in <see cref="polygon"/>.</summary>
    public int pointsCount;
    /// <summary>
    /// Outline points in the plane local space, y is always 0.
    /// Use only the first <see cref="pointsCount"/> points.
    /// </summary>
    public Vector3[] polygon = new Vector3[0];
    /// <summary>The frame number of the last data from the browser for this plane.</summary>
    public int frame;

    public Vector3 normal => rotation * Vector3.up;

    /// <summary>Outline point in the space of the plane pose (the parent of the cameras).</summary>
    public Vector3 GetPoint(int index)
    {
      return position + rotation * polygon[index];
    }
  }
}
