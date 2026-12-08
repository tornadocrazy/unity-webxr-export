# Plane Detection sample

Draws the planes that the browser detects in an AR session: an outline and a see-through fill.
Horizontal planes are green, vertical planes are orange.

1. In `Project Settings > XR Plug-in Management > WebXR`, make sure `AR Optional Features` includes `plane_detection` (`Everything` includes it).
2. Open a scene that already has a WebXR camera rig (for example one of the WebXR Interactions samples).
3. Add `WebXRPlanesVisualizer` to the parent of the cameras, or to any GameObject and set that parent as its `Origin`.
4. Build for Web, open the page on a phone with Chrome and ARCore, enter AR and move the phone slowly over the floor and the walls.

Planes are added, updated and removed with a log line in the browser console.
See `Documentation/Plane-Detection.md` in the repository for the API.
