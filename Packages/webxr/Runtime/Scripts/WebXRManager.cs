using System.Collections.Generic;
using UnityEngine;

namespace WebXR
{
  public enum WebXRState { VR, AR, NORMAL }
  public enum WebXRVisibilityState
  {
    VISIBLE,
    VISIBLE_BLURRED,
    HIDDEN
  }

  [DefaultExecutionOrder(-2020)]
  #if UNITY_XR_MANAGEMENT_4_3_1_OR_NEWER
  public class WebXRManager : SubsystemLifecycleManager<WebXRSubsystem, WebXRSubsystemDescriptor, WebXRSubsystemProvider>
  #else
  public class WebXRManager : SubsystemLifecycleManager<WebXRSubsystem, WebXRSubsystemDescriptor>
  #endif
  {
    private static readonly Rect defaultRect = new Rect(0, 0, 1, 1);

    public static WebXRManager Instance { get; private set; }

    public WebXRState XRState => subsystem == null ? WebXRState.NORMAL : subsystem.xrState;
    public int ViewsCount => subsystem == null ? 1 : subsystem.viewsCount;
    public Rect ViewsLeftRect => subsystem == null ? defaultRect : subsystem.leftRect;
    public Rect ViewsRightRect => subsystem == null ? defaultRect : subsystem.rightRect;

    public static event WebXRSubsystem.XRCapabilitiesUpdate OnXRCapabilitiesUpdate
    {
      add => WebXRSubsystem.OnXRCapabilitiesUpdate += value;
      remove => WebXRSubsystem.OnXRCapabilitiesUpdate -= value;
    }

    public static event WebXRSubsystem.XRChange OnXRChange
    {
      add => WebXRSubsystem.OnXRChange += value;
      remove => WebXRSubsystem.OnXRChange -= value;
    }

    public static event WebXRSubsystem.VisibilityChange OnVisibilityChange
    {
      add => WebXRSubsystem.OnVisibilityChange += value;
      remove => WebXRSubsystem.OnVisibilityChange -= value;
    }

    public static event WebXRSubsystem.ControllerUpdate OnControllerUpdate
    {
      add => WebXRSubsystem.OnControllerUpdate += value;
      remove => WebXRSubsystem.OnControllerUpdate -= value;
    }

    public static event WebXRSubsystem.HandUpdate OnHandUpdate
    {
      add => WebXRSubsystem.OnHandUpdate += value;
      remove => WebXRSubsystem.OnHandUpdate -= value;
    }

    public static event WebXRSubsystem.HeadsetUpdate OnHeadsetUpdate
    {
      add => WebXRSubsystem.OnHeadsetUpdate += value;
      remove => WebXRSubsystem.OnHeadsetUpdate -= value;
    }

    public static event WebXRSubsystem.ViewsDistanceEvent OnViewsDistanceChange
    {
      add => WebXRSubsystem.OnViewsDistanceChange += value;
      remove => WebXRSubsystem.OnViewsDistanceChange -= value;
    }

    public static event WebXRSubsystem.HitTestUpdate OnViewerHitTestUpdate
    {
      add => WebXRSubsystem.OnViewerHitTestUpdate += value;
      remove => WebXRSubsystem.OnViewerHitTestUpdate -= value;
    }

    /// <summary>A new plane was detected. Needs the plane_detection optional feature in WebXRSettings.</summary>
    public static event WebXRSubsystem.PlaneUpdate OnPlaneAdded
    {
      add => WebXRSubsystem.OnPlaneAdded += value;
      remove => WebXRSubsystem.OnPlaneAdded -= value;
    }

    /// <summary>The pose, size or outline of a detected plane changed.</summary>
    public static event WebXRSubsystem.PlaneUpdate OnPlaneUpdated
    {
      add => WebXRSubsystem.OnPlaneUpdated += value;
      remove => WebXRSubsystem.OnPlaneUpdated -= value;
    }

    /// <summary>A plane is no longer detected, or the XR session ended.</summary>
    public static event WebXRSubsystem.PlaneUpdate OnPlaneRemoved
    {
      add => WebXRSubsystem.OnPlaneRemoved += value;
      remove => WebXRSubsystem.OnPlaneRemoved -= value;
    }

    /// <summary>True when the browser granted the plane-detection feature to the current XR session.</summary>
    public bool isPlaneDetectionEnabled
    {
      get
      {
        return subsystem != null && subsystem.planeDetectionEnabled;
      }
    }

    public bool isSupportedAR
    {
      get
      {
        return subsystem != null && subsystem.capabilities.canPresentAR;
      }
    }

    public bool isSupportedVR
    {
      get
      {
        return subsystem != null && subsystem.capabilities.canPresentVR;
      }
    }

    public WebXRVisibilityState visibilityState
    {
      get
      {
        if (subsystem == null)
        {
          return WebXRVisibilityState.VISIBLE;
        }
        return subsystem.visibilityState;
      }
    }

    public void ToggleAR()
    {
      subsystem?.ToggleAR();
    }

    public void ToggleVR()
    {
      subsystem?.ToggleVR();
    }

    // duration in milliseconds
    public void HapticPulse(WebXRControllerHand hand, float intensity, float duration)
    {
      subsystem?.HapticPulse(hand, intensity, duration);
    }

    public void PreRenderSpectatorCamera()
    {
      subsystem?.PreRenderSpectatorCamera();
    }

    public void StartViewerHitTest()
    {
      subsystem?.StartViewerHitTest();
    }

    public void StopViewerHitTest()
    {
      subsystem?.StopViewerHitTest();
    }

    /// <summary>Fills the list with the planes that are detected right now.</summary>
    public void GetPlanes(List<WebXRPlaneData> result)
    {
      if (subsystem == null)
      {
        result.Clear();
        return;
      }
      subsystem.GetPlanes(result);
    }

    public bool TryGetPlane(int id, out WebXRPlaneData planeData)
    {
      if (subsystem == null)
      {
        planeData = null;
        return false;
      }
      return subsystem.TryGetPlane(id, out planeData);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void TryAutoLoad()
    {
      WebXRSettings settings = WebXRSettings.GetSettings();
      if (settings?.AutoLoadWebXRManager == true)
      {
        var webXRManager = new GameObject("WebXRManager");
        webXRManager.AddComponent<WebXRManager>();
        DontDestroyOnLoad(webXRManager);
      }
    }

    protected override void Awake()
    {
      base.Awake();
      if (Instance != null)
      {
        Debug.LogError("More than one WebXRManager components in scene. Disabling previous one.");
        Instance.enabled = false;
      }
      Instance = this;
      enabled = subsystem != null;
    }

    private void Update()
    {
      subsystem.OnUpdate();
    }
  }
}
