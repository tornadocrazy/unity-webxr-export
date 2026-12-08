# Plane Detection

WebXR Export can ask the browser for the planes it detects in the real world (floor, tables, walls), using the [WebXR Plane Detection Module](https://immersive-web.github.io/real-world-geometry/plane-detection.html), and pass them to Unity. It does not use AR Foundation.

## Turn it on

In `Project Settings > XR Plug-in Management > WebXR`, add `plane_detection` to `AR Optional Features`.

- `Everything` (the default for AR) already includes it, so a project that kept the default asks for it after updating the package.
- A project that picked the features by hand (for example only `hit_test`) does not ask for it until `plane_detection` is ticked.
- It is asked as an optional feature (`plane-detection`). If the browser does not support it, or does not grant it, the session starts as before and no planes are sent.

## Read the planes

```csharp
using UnityEngine;
using WebXR;

public class PlanesLogger : MonoBehaviour
{
  void OnEnable()
  {
    WebXRManager.OnPlaneAdded += OnPlaneAdded;
    WebXRManager.OnPlaneUpdated += OnPlaneUpdated;
    WebXRManager.OnPlaneRemoved += OnPlaneRemoved;
  }

  void OnDisable()
  {
    WebXRManager.OnPlaneAdded -= OnPlaneAdded;
    WebXRManager.OnPlaneUpdated -= OnPlaneUpdated;
    WebXRManager.OnPlaneRemoved -= OnPlaneRemoved;
  }

  void OnPlaneAdded(WebXRPlaneData plane)
  {
    Debug.Log($"Plane {plane.id} {plane.orientation} at {plane.position}, size {plane.size}");
  }

  void OnPlaneUpdated(WebXRPlaneData plane) { }

  void OnPlaneRemoved(WebXRPlaneData plane) { }
}
```

Also available on `WebXRManager.Instance`:

- `isPlaneDetectionEnabled` - true when the browser granted `plane-detection` to the current session.
- `GetPlanes(List<WebXRPlaneData> result)` - the planes that are detected right now.
- `TryGetPlane(int id, out WebXRPlaneData plane)`.

## WebXRPlaneData

| Field | What it is |
| --- | --- |
| `id` | Stays the same for as long as the browser keeps the plane, in the current session |
| `orientation` | `HORIZONTAL`, `VERTICAL` or `UNKNOWN` |
| `position`, `rotation` | Pose of the plane, relative to the parent of the WebXR cameras (same space as the cameras, controllers and hit-test poses). The plane lies on the local X and Z of this pose, the local Y is its normal |
| `center`, `size` | Bounds of the outline on the local X and Z, in meters |
| `polygon`, `pointsCount` | Outline points in the local space of the plane (y is 0). Use the first `pointsCount` points. `GetPoint(i)` gives a point in the space of the pose |
| `lastChangedTime` | Browser time in milliseconds of the last change of the outline |

The same `WebXRPlaneData` object is used for a plane from the added event to the removed event, and its values are updated in place.

## Notes

- Up to 32 planes and up to 64 outline points for each plane are passed. An outline with more points is thinned evenly.
- All the planes are removed (with `OnPlaneRemoved`) when the XR session ends.
- Planes are found only while the device is moving and tracking. A phone that lies still finds no planes.
- Tested with Chrome on Android (ARCore). Other browsers that support the module (for example Meta Quest Browser) are expected to work, but were not tested.

## Sample

Import the `Plane Detection` sample of the WebXR Export package from the Package Manager, and add `WebXRPlanesVisualizer` to the parent of the WebXR cameras in your scene. It draws every plane with an outline and a see-through fill, horizontal planes in green and vertical planes in orange.
