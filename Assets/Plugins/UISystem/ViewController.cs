using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ViewController : MonoBehaviour
{
    public static ViewController Instance;
    UIScreen currentView;
    UIScreen previousView;
    [SerializeField] ScreenName initScreen;
    [SerializeField] List<ScreenView> screens = new List<ScreenView>();
    [SerializeField] List<PopupView> popups = new List<PopupView>();
    [SerializeField] Popup toast;

    [System.Serializable]
    public struct ScreenView
    {
        public UIScreen screen;
        public ScreenName screenName;
        public bool hasNavBar;
    }

    [System.Serializable]
    public struct PopupView
    {
        public Popup popup;
        public PopupName popupName;
    }

    private Transform cameraTransform;
    private Transform referencePoint; // Reference to the empty GameObject under OVRCameraRig
    [SerializeField] private float distanceAboveReference = 0.5f; // x distance above ReferencePoint (adjust as needed)
    private float distanceFromCamera = 2f;
    private float activeScreenOffset = 0.5f;
    [SerializeField] private float headHeight = 1.6f;
    bool isPlacedInFront = false;



    void Awake()
    {
        Instance = this;
        cameraTransform = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor").transform;
        referencePoint = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor/ReferencePoint").transform;

        if (cameraTransform == null)
        {
            Debug.LogError("CenterEyeAnchor not found!", this);
        }
        if (referencePoint == null)
        {
            Debug.LogError("ReferencePoint not found under OVRCameraRig/TrackingSpace/CenterEyeAnchor!", this);
        }
    }

    void Start()
    {
        // Position the ViewController (parent of all canvases) x distance above ReferencePoint on scene load
        if (referencePoint != null && !isPlacedInFront)
        {
            // Calculate the forward direction at the time of placement
            Vector3 forward = cameraTransform.forward;
            forward.y = 0;
            forward.Normalize();

            // Position the ViewController above ReferencePoint
            Vector3 position = referencePoint.position;
            position.y = headHeight + distanceAboveReference; // Move x distance above ReferencePoint
            transform.position = position;
            transform.rotation = Quaternion.LookRotation(forward);

            isPlacedInFront = true; // Mark as placed to prevent repositioning
            Debug.Log($"ViewController positioned at {transform.position} with rotation {transform.rotation.eulerAngles}");
        }

        Init();
    }

    public void ShowPopup(PopupName popupName)
    {
        for (int indexOfpopup = 0; indexOfpopup < popups.Count; indexOfpopup++)
            popups[indexOfpopup].popup.Disable();

        popups[GetPopupIndex(popupName)].popup.Show();
    }

    public void HidePopup(PopupName popupName)
    {
        popups[GetPopupIndex(popupName)].popup.Hide();
    }

    public void ShowToast(string description, float delay = 3f)
    {
        if (toast != null)
        {
            toast.Fill(description);
            toast.Show();
            StartCoroutine(HideToastAfterDelay(delay));
        }
    }

    private IEnumerator HideToastAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (toast != null && toast.isActive)
        {
            toast.Hide();
        }
    }

    public void ChangeScreen(ScreenName screen)
    {
        // Calculate forward direction (this will update with user movement)
        Vector3 forward = cameraTransform.forward;
        forward.y = 0;
        forward.Normalize();

        // Position all inactive screens at the camera's position (distance 0)
        foreach (var screenView in screens)
        {
            if (screenView.screenName != screen) // Inactive screens
            {
                Transform screenTransform = screenView.screen.transform;
                screenTransform.position = cameraTransform.position; // Distance 0
                screenTransform.rotation = Quaternion.LookRotation(forward);

                var canvas = screenView.screen.GetComponent<Canvas>();
                if (canvas != null)
                {
                    // Disable Ray Interactable
                    var rayInteractableGO = canvas.GetComponentInChildren<RayInteractable>();
                    if (rayInteractableGO != null)
                        rayInteractableGO.enabled = false;

                    // Disable GraphicRaycaster
                    var graphicRaycaster = canvas.GetComponent<GraphicRaycaster>();
                    if (graphicRaycaster != null)
                        graphicRaycaster.enabled = false;

                    // Disable colliders on child UI elements (e.g., buttons, toggles)
                    var childColliders = canvas.GetComponentsInChildren<Collider>();
                    foreach (var childCollider in childColliders)
                    {
                        childCollider.enabled = false;
                    }
                }
            }
        }

        if (currentView != null)
        {
            previousView = currentView;
            previousView.Hide();
        }

        currentView = screens[GetScreenIndex(screen)].screen;

        // Position the active screen relative to the fixed ViewController position
        Transform activeScreenTransform = currentView.transform;
        Vector3 activePosition = transform.position; // Use ViewController's fixed position as the base
        activeScreenTransform.position = activePosition;
        activeScreenTransform.rotation = transform.rotation; // Use ViewController's fixed rotation

        var currentCanvas = currentView.GetComponent<Canvas>();
        if (currentCanvas != null)
        {
            // Enable Ray Interactable
            var rayInteractableGO = currentCanvas.transform.GetComponentInChildren<RayInteractable>();
            if (rayInteractableGO != null)
                rayInteractableGO.enabled = true;

            // Enable GraphicRaycaster
            var graphicRaycaster = currentCanvas.GetComponent<GraphicRaycaster>();
            if (graphicRaycaster != null)
                graphicRaycaster.enabled = true;

            // Enable colliders on child UI elements (e.g., buttons, toggles)
            var childColliders = currentCanvas.GetComponentsInChildren<Collider>();
            foreach (var childCollider in childColliders)
            {
                // Move the child collider 0.5 units towards the user along the forward direction
                childCollider.transform.position = childCollider.transform.position + forward * activeScreenOffset;
                childCollider.enabled = true;
            }

            // Move the canvas 0.5 units towards the user along the forward direction
            currentCanvas.transform.position = currentCanvas.transform.position + forward * activeScreenOffset;
        }

        currentView.Show();
    }

    public void HideScreen(ScreenName screen)
    {
        foreach (var screenView in screens)
        {
            var canvas = screenView.screen.GetComponent<Canvas>();
            if (canvas != null)
            {
                // Disable Ray Interactable
                var rayInteractableGO = canvas.transform.GetComponentInChildren<RayInteractable>();
                if (rayInteractableGO != null)
                    rayInteractableGO.enabled = false;

                // Disable GraphicRaycaster
                var graphicRaycaster = canvas.GetComponent<GraphicRaycaster>();
                if (graphicRaycaster != null)
                    graphicRaycaster.enabled = false;

                // Disable colliders on child UI elements (e.g., buttons, toggles)
                var childColliders = canvas.GetComponentsInChildren<Collider>();
                foreach (var childCollider in childColliders)
                {
                    childCollider.enabled = false;
                }

                // Move the screen to the camera's position (distance 0)
                Vector3 forward = cameraTransform.forward;
                forward.y = 0;
                forward.Normalize();
                Vector3 basePosition = cameraTransform.position;
                basePosition.y = headHeight;
                canvas.transform.position = basePosition;
                canvas.transform.rotation = Quaternion.LookRotation(forward);
            }
        }

        if (currentView != null)
        {
            previousView = currentView;
            previousView.Hide();
        }
    }

    public void HideSelectedScreen(ScreenName screen)
    {
        currentView = screens[GetScreenIndex(screen)].screen;
        currentView.Hide();

        // Move the hidden screen to the camera's position (distance 0)
        var canvas = currentView.GetComponent<Canvas>();
        if (canvas != null)
        {
            Vector3 forward = cameraTransform.forward;
            forward.y = 0;
            forward.Normalize();
            Vector3 basePosition = cameraTransform.position;
            basePosition.y = headHeight;
            canvas.transform.position = basePosition;
            canvas.transform.rotation = Quaternion.LookRotation(forward);
        }
    }

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(0);
        }
#endif
    }

    int GetScreenIndex(ScreenName screen)
    {
        return screens.FindIndex(
            delegate (ScreenView screenView)
            {
                return screenView.screenName.Equals(screen);
            });
    }

    int GetPopupIndex(PopupName popup)
    {
        return popups.FindIndex(
            delegate (PopupView popupView)
            {
                return popupView.popupName.Equals(popup);
            });
    }

    public void RedrawView() => currentView.Redraw();

    private void Init()
    {
        for (int indexOfScreen = 0; indexOfScreen < screens.Count; indexOfScreen++)
            screens[indexOfScreen].screen.Disable();

        for (int indexOfpopup = 0; indexOfpopup < popups.Count; indexOfpopup++)
            popups[indexOfpopup].popup.Disable();

        if (initScreen != ScreenName.None)
        {
            ChangeScreen(initScreen);
        }
    }

    public void DisableScreen()
    {
        for (int i = 0; i < screens.Count; i++)
        {
            screens[i].screen.gameObject.GetComponent<GraphicRaycaster>().enabled = false;
        }
    }

    public void EnableScreen()
    {
        for (int i = 0; i < screens.Count; i++)
        {
            screens[i].screen.gameObject.GetComponent<GraphicRaycaster>().enabled = true;
        }
    }

    public T GetScreen<T>(ScreenName sName) => (T)screens[GetScreenIndex(sName)].screen.GetComponent<T>();
    public T GetPopup<T>(PopupName sName) => (T)popups[GetPopupIndex(sName)].popup.GetComponent<T>();

    public static Color GetColorFromHashCode(string _colorCode)
    {
        if (ColorUtility.TryParseHtmlString(_colorCode, out Color newColor))
        {
            return newColor;
        }
        Debug.LogError($"Invalid Color Code: {_colorCode}");
        return Color.white;
    }

    public static void SetRTLForChildren(GameObject parant, bool rtlValue)
    {
        TextMeshProUGUI[] textComponents = parant.GetComponentsInChildren<TextMeshProUGUI>();
        foreach (TextMeshProUGUI text in textComponents)
        {
            text.isRightToLeftText = rtlValue;
        }
    }
}
#region "OLD CODE"
//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;
//using System.Collections.Generic;
//using UnityEngine.SceneManagement;
//namespace UISystem
//{

//    public class ViewController : MonoBehaviour
//    {
//        public static ViewController Instance;
//        Screen currentView;
//        Screen previousView;
//        [SerializeField] ScreenName initScreen;
//        [SerializeField] List<ScreenView> screens = new List<ScreenView>();
//        [SerializeField] List<PopupView> popups = new List<PopupView>();
//        [SerializeField] NavBar navBar;
//        [SerializeField] Popup toast;

//        #region custom msg

//        [HideInInspector] public string loadingMsg = "Loading...";
//        [HideInInspector] public string tipMsg = string.Empty;
//        [HideInInspector] public float tipShowTime = 3;
//        [HideInInspector] public bool locationGif = false;


//        #endregion

//        [System.Serializable]
//        public struct ScreenView
//        {
//            public Screen screen;
//            public ScreenName screenName;
//            public bool hasNavBar;
//        }

//        [System.Serializable]
//        public struct PopupView
//        {
//            public Popup popup;
//            public PopupName popupName;
//        }

//        void Awake() => Instance = this;

//        void Start() => Init();

//        public void ShowPopup(PopupName popupName)
//        {
//            for (int indexOfpopup = 0; indexOfpopup < popups.Count; indexOfpopup++)
//                popups[indexOfpopup].popup.Disable();

//            popups[GetPopupIndex(popupName)].popup.Show();
//        }
//        public void ShowTipPopupOnly(PopupName popupName, string msg, float sec, bool gifValue)
//        {
//            tipMsg = msg;
//            tipShowTime = sec;
//            locationGif = gifValue;
//            popups[GetPopupIndex(popupName)].popup.Show();
//        }

//        public void HidePopup(PopupName popupName)
//        {
//            popups[GetPopupIndex(popupName)].popup.Hide();
//        }

//        public void ShowToast(string description, float delay = 3)
//        {
//            toast.Fill(description);
//            toast.Show();
//        }

//        public void ChangeScreen(ScreenName screen)
//        {
//            if (currentView != null)
//            {
//                previousView = currentView;
//                previousView.Hide();

//                currentView = screens[GetScreenIndex(screen)].screen;

//                currentView.Show();
//            }
//            else
//            {
//                Debug.Log(GetScreenIndex(screen) + " -- " + screen);
//                currentView = screens[GetScreenIndex(screen)].screen;
//                currentView.Show();
//            }
//        }
//        public void HideScreen(ScreenName screen)
//        {
//            currentView.Hide();

//        }
//        public void HideSelectedScreen(ScreenName screen)
//        {
//            currentView = screens[GetScreenIndex(screen)].screen;
//            currentView.Hide();
//        }
//        void Update()
//        {
//            /* if (Input.GetKeyDown (KeyCode.Escape)) {
//                 for (int i = 0; i < popups.Count; i++) {
//                     if (popups[i].popup.isActive) {
//                         popups[i].popup.Hide ();
//                         return;
//                     }
//                 }
//             }*/

//            //Temporary Code.
//#if UNITY_EDITOR
//            if (Input.GetKeyDown(KeyCode.Space))
//            {
//                SceneManager.LoadScene(0);
//            }
//#endif
//        }

//        int GetScreenIndex(ScreenName screen)
//        {
//            return screens.FindIndex(
//                delegate (ScreenView screenView)
//                {
//                    return screenView.screenName.Equals(screen);
//                });
//        }

//        int GetPopupIndex(PopupName popup)
//        {
//            return popups.FindIndex(
//                delegate (PopupView popupView)
//                {
//                    return popupView.popupName.Equals(popup);
//                });
//        }

//        public void RedrawView() => currentView.Redraw();

//        private void Init()
//        {
//            for (int indexOfScreen = 0; indexOfScreen < screens.Count; indexOfScreen++)
//                screens[indexOfScreen].screen.Disable();

//            for (int indexOfpopup = 0; indexOfpopup < popups.Count; indexOfpopup++)
//                popups[indexOfpopup].popup.Disable();

//            if (initScreen != ScreenName.None)
//            {
//                ChangeScreen(initScreen);
//            }
//            // popups[GetPopupIndex(PopupName.LoadingPopup)].popup.Show();
//        }

//        public void DisableScreen()
//        {
//            for (int i = 0; i < screens.Count; i++)
//            {
//                screens[i].screen.gameObject.GetComponent<GraphicRaycaster>().enabled = false;
//            }
//        }
//        public void EnableScreen()
//        {
//            for (int i = 0; i < screens.Count; i++)
//            {
//                screens[i].screen.gameObject.GetComponent<GraphicRaycaster>().enabled = true;
//            }
//        }

//        // public void ShowPopup(string title, string description)
//        // {
//        //     toast.Show(title, description);
//        // }

//        // public void HidePopup()
//        // {
//        //     toast.Hide();
//        // }

//        // ViewManager.Instance.GetViewComponent<ViewHunting>().ToggleChipsPopup(true);
//        public T GetScreen<T>(ScreenName sName) => (T)screens[GetScreenIndex(sName)].screen.GetComponent<T>();
//        public T GetPopup<T>(PopupName sName) => (T)popups[GetPopupIndex(sName)].popup.GetComponent<T>();


//        #region Convert Hascode to color

//        public static Color GetColorFromHashCode(string _colorCode)
//        {
//            if (ColorUtility.TryParseHtmlString(_colorCode, out Color newColor))
//            {
//                return newColor; // Successfully parsed the color
//            }
//            Debug.LogError($"Invalid Color Code: {_colorCode}");
//            return Color.white;
//        }
//        public static void SetRTLForChildren(GameObject parant, bool rtlValue)
//        {
//            //Debug.Log($"****SetRTLForChildren : parant {parant} = bool {rtlValue}");
//            TextMeshProUGUI[] textComponents = parant.GetComponentsInChildren<TextMeshProUGUI>();
//            foreach (TextMeshProUGUI text in textComponents)
//            {
//                //Debug.Log("**** :" + text.name);
//                text.isRightToLeftText = rtlValue;
//            }
//        }

//        #endregion
//    }
//}



//    public static ViewController Instance;
//    UIScreen currentView;
//    UIScreen previousView;
//    [SerializeField] ScreenName initScreen;
//    [SerializeField] List<ScreenView> screens = new List<ScreenView>();
//    [SerializeField] List<PopupView> popups = new List<PopupView>();
//    [SerializeField] Popup toast;

//    [System.Serializable]
//    public struct ScreenView
//    {
//        public UIScreen screen;
//        public ScreenName screenName;
//        public bool hasNavBar;
//    }

//    [System.Serializable]
//    public struct PopupView
//    {
//        public Popup popup;
//        public PopupName popupName;
//    }

//    private Transform cameraTransform;
//    private float distanceFromCamera = 2f;
//    private float activeScreenOffset = 0.5f;
//    private float headHeight = 1.6f;

//    void Awake()
//    {
//        Instance = this;
//        cameraTransform = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor").transform;
//    }

//    void Start()
//    {
//        Init();
//    }

//    public void ShowPopup(PopupName popupName)
//    {
//        for (int indexOfpopup = 0; indexOfpopup < popups.Count; indexOfpopup++)
//            popups[indexOfpopup].popup.Disable();

//        popups[GetPopupIndex(popupName)].popup.Show();
//    }

//    public void HidePopup(PopupName popupName)
//    {
//        popups[GetPopupIndex(popupName)].popup.Hide();
//    }

//    public void ShowToast(string description, float delay = 3f)
//    {
//        if (toast != null)
//        {
//            toast.Fill(description);
//            toast.Show();
//            StartCoroutine(HideToastAfterDelay(delay));
//        }
//    }

//    private IEnumerator HideToastAfterDelay(float delay)
//    {
//        yield return new WaitForSeconds(delay);
//        if (toast != null && toast.isActive)
//        {
//            toast.Hide();
//        }
//    }

//    public void ChangeScreen(ScreenName screen)
//    {


//        //TESTCODE
//        foreach (var screenView in screens)
//        {
//            var canvas = screenView.screen.GetComponent<Canvas>();
//            if (canvas != null)
//            {
//                // Disable GraphicRaycaster
//                var graphicRaycaster = canvas.GetComponent<GraphicRaycaster>();
//                if (graphicRaycaster != null)
//                    graphicRaycaster.enabled = false;

//                // Disable colliders on child UI elements (e.g., buttons, toggles)
//                var childColliders = canvas.transform.parent.GetComponentInChildren<Collider>();

//                childColliders.transform.position = transform.position;
//                canvas.transform.position = transform.position;
//                childColliders.enabled = false;

//            }
//        }
//        //











//        if (currentView != null)
//        {
//            previousView = currentView;
//            previousView.Hide();
//        }

//        currentView = screens[GetScreenIndex(screen)].screen;


//        //TESTCODE
//        var currentCanvas = currentView.GetComponent<Canvas>();
//        if (currentCanvas != null)
//        {
//            //// Enable GraphicRaycaster
//            var graphicRaycaster = currentCanvas.GetComponent<GraphicRaycaster>();
//            if (graphicRaycaster != null)
//                graphicRaycaster.enabled = true;

//            // Enable colliders on child UI elements (e.g., buttons, toggles)
//            var childCollider = currentCanvas.transform.parent.GetComponentInChildren<Collider>();

//            childCollider.transform.position = childCollider.transform.position - new Vector3(0f, 0f, 0.05f);
//            currentCanvas.transform.position = currentCanvas.transform.position - new Vector3(0f, 0f, 0.05f);


//            childCollider.enabled = true;

//        }
//        //

//        Vector3 forward = cameraTransform.forward;
//        forward.y = 0;
//        forward.Normalize();
//        Vector3 position = cameraTransform.position + forward * distanceFromCamera;
//        position.y = headHeight;
//        transform.position = position;
//        transform.rotation = Quaternion.LookRotation(forward);

//        currentView.Show();
//    }

//    public void HideScreen(ScreenName screen)
//    {
//        foreach (var screenView in screens)
//        {
//            var canvas = screenView.screen.GetComponent<Canvas>();
//            if (canvas != null)
//            {
//                // Disable GraphicRaycaster
//                var graphicRaycaster = canvas.GetComponent<GraphicRaycaster>();
//                if (graphicRaycaster != null)
//                    graphicRaycaster.enabled = false;

//                // Disable colliders on child UI elements (e.g., buttons, toggles)
//                var childColliders = canvas.transform.parent.GetComponentInChildren<Collider>();

//                childColliders.transform.position = transform.position;
//                canvas.transform.position = transform.position;
//                childColliders.enabled = false;

//            }
//        }

//        if (currentView != null)
//        {
//            previousView = currentView;
//            previousView.Hide();
//        }
//    }

//    public void HideSelectedScreen(ScreenName screen)
//    {
//        currentView = screens[GetScreenIndex(screen)].screen;
//        currentView.Hide();
//    }

//    void Update()
//    {
//#if UNITY_EDITOR
//        if (Input.GetKeyDown(KeyCode.Space))
//        {
//            SceneManager.LoadScene(0);
//        }
//#endif
//    }

//    int GetScreenIndex(ScreenName screen)
//    {
//        return screens.FindIndex(
//            delegate (ScreenView screenView)
//            {
//                return screenView.screenName.Equals(screen);
//            });
//    }

//    int GetPopupIndex(PopupName popup)
//    {
//        return popups.FindIndex(
//            delegate (PopupView popupView)
//            {
//                return popupView.popupName.Equals(popup);
//            });
//    }

//    public void RedrawView() => currentView.Redraw();

//    private void Init()
//    {
//        for (int indexOfScreen = 0; indexOfScreen < screens.Count; indexOfScreen++)
//            screens[indexOfScreen].screen.Disable();

//        for (int indexOfpopup = 0; indexOfpopup < popups.Count; indexOfpopup++)
//            popups[indexOfpopup].popup.Disable();

//        if (initScreen != ScreenName.None)
//        {
//            ChangeScreen(initScreen);
//        }
//    }

//    public void DisableScreen()
//    {
//        for (int i = 0; i < screens.Count; i++)
//        {
//            screens[i].screen.gameObject.GetComponent<GraphicRaycaster>().enabled = false;
//        }
//    }

//    public void EnableScreen()
//    {
//        for (int i = 0; i < screens.Count; i++)
//        {
//            screens[i].screen.gameObject.GetComponent<GraphicRaycaster>().enabled = true;
//        }
//    }

//    public T GetScreen<T>(ScreenName sName) => (T)screens[GetScreenIndex(sName)].screen.GetComponent<T>();
//    public T GetPopup<T>(PopupName sName) => (T)popups[GetPopupIndex(sName)].popup.GetComponent<T>();

//    public static Color GetColorFromHashCode(string _colorCode)
//    {
//        if (ColorUtility.TryParseHtmlString(_colorCode, out Color newColor))
//        {
//            return newColor;
//        }
//        Debug.LogError($"Invalid Color Code: {_colorCode}");
//        return Color.white;
//    }

//    public static void SetRTLForChildren(GameObject parant, bool rtlValue)
//    {
//        TextMeshProUGUI[] textComponents = parant.GetComponentsInChildren<TextMeshProUGUI>();
//        foreach (TextMeshProUGUI text in textComponents)
//        {
//            text.isRightToLeftText = rtlValue;
//        }
//    }
#endregion