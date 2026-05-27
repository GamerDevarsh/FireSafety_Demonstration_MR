using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialViewController : MonoBehaviour
{
    [System.Serializable]
    public class ScreenView
    {
        public UIScreen screen;
        public ScreenName screenName;
        public bool hasNavBar;
    }

    [SerializeField] private List<ScreenView> screens;
    [SerializeField] private UIScreen initScreen;

    private UIScreen currentView;
    private UIScreen previousView;
    private Transform cameraTransform;

    private void Awake()
    {
        // Find the camera transform (OVRCameraRig/TrackingSpace/CenterEyeAnchor)
        cameraTransform = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor")?.transform;
        if (cameraTransform == null)
        {
            Debug.LogError("Camera transform (OVRCameraRig/TrackingSpace/CenterEyeAnchor) not found!", this);
        }
    }

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        if (initScreen != null)
        {
            for (int i = 0; i < screens.Count; i++)
            {
                if (screens[i].screen != initScreen)
                {
                    //GraphicRaycaster grayDisable = screens[i].screen.gameObject.GetComponentInChildren<GraphicRaycaster>();
                    //if (grayDisable != null)
                    //{
                    //    grayDisable.enabled = false;
                    //}

                    screens[i].screen.gameObject.GetComponent<GraphicRaycaster>().enabled = false;
                }
            }
            currentView = initScreen;

            //GraphicRaycaster grayEnable = currentView.gameObject.GetComponentInChildren<GraphicRaycaster>();
            //if (grayEnable != null)
            //{
            //    grayEnable.enabled = false;
            //}

            currentView.Show();

            // Ensure the initial screen faces the user
            if (cameraTransform != null && currentView != null)
            {
                UpdateCanvasRotation();
            }
        }
    }

    public void EnableScreen()
    {
        for (int i = 0; i < screens.Count; i++)
        {
            screens[i].screen.gameObject.GetComponent<GraphicRaycaster>().enabled = true;

            GraphicRaycaster grayDisable = screens[i].screen.gameObject.GetComponentInChildren<GraphicRaycaster>();
            if (grayDisable != null)
            {
                grayDisable.enabled = true;
            }
        }
    }

    public void DisableScreen()
    {
        for (int i = 0; i < screens.Count; i++)
        {
            screens[i].screen.gameObject.GetComponent<GraphicRaycaster>().enabled = false;

            GraphicRaycaster grayEnable = screens[i].screen.gameObject.GetComponentInChildren<GraphicRaycaster>();
            if (grayEnable != null)
            {
                grayEnable.enabled = false;
            }
        }
    }

    public void HideScreen(ScreenName screenName)
    {
        int index = GetScreenIndex(screenName);
        if (index >= 0 && index < screens.Count)
        {
            currentView = screens[index].screen;
        }

        if (currentView != null)
        {
            GraphicRaycaster grayEnable = currentView.gameObject.GetComponentInChildren<GraphicRaycaster>();
            if (grayEnable != null)
            {
                grayEnable.enabled = false;
            }

            Collider currViewCollider = currentView.transform.parent.GetComponentInChildren<Collider>();

            if (currViewCollider != null)
            {
                currViewCollider.enabled = false;
            }

            currentView.Hide();
        }
    }

    public void ChangeScreen(ScreenName screen) //WhenToUseCanvas
    {
        if (currentView != null)
        {
            previousView = currentView;
            previousView.Hide();

            Collider prevViewCollider = previousView.transform.parent.GetComponentInChildren<Collider>();
            if (prevViewCollider != null)
            {
                prevViewCollider.enabled = false;
            }

        }

        int index = GetScreenIndex(screen);
        if (index >= 0 && index < screens.Count)
        {
            currentView = screens[index].screen;

            Collider currViewCollider = currentView.transform.parent.GetComponentInChildren<Collider>();
            if (currViewCollider != null)
            {
                currViewCollider.enabled = false;
            }


            currentView.Show();

            // Ensure the new screen faces the user
            if (cameraTransform != null && currentView != null)
            {
                UpdateCanvasRotation();
            }
        }
        else
        {
            Debug.LogError($"Screen {screen} not found in screens list.", this);
        }
    }

    private void Update()
    {
        // Continuously update the active canvas rotation to face the user
        if (cameraTransform != null && currentView != null)
        {
            UpdateCanvasRotation();
        }
    }

    private void UpdateCanvasRotation()
    {
        // Get the forward direction of the camera, ignoring the Y component to keep the canvas upright
        Vector3 forward = cameraTransform.forward;
        forward.y = 0;
        forward.Normalize();

        if (currentView != null)
        {
            //Transform colliderPos = currentView.transform.parent.GetComponentInChildren<Collider>().transform;
            //if (colliderPos != null)
            //    colliderPos.rotation = Quaternion.LookRotation(forward);

            ////Rotate the canvas to face the user
            //Transform canvasTransform = currentView.transform.parent;
            //canvasTransform.rotation = Quaternion.LookRotation(forward);



        }

    }

    public int GetScreenIndex(ScreenName screenName)
    {
        return screens.FindIndex(x => x.screenName == screenName);
    }
}