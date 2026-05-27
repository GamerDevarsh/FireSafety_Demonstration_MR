using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Popup : BaseUI
{
    [SerializeField] public TextMeshProUGUI messageText;

    public override void Awake()
    {
        base.Awake();
    }

    public override void Show()
    {
        base.Show();
    }

    public override void Hide()
    {
        base.Hide();
    }

    public void Fill(string description)
    {
        if (messageText != null)
        {
            messageText.text = description;
        }
    }
}


#region "OLD CODE"
//using UnityEngine;
//namespace UISystem
//{

//    public class Popup : BaseUI
//    {
//        [HideInInspector]
//        public GameObject overlay;
//        public override void Awake()
//        {
//            content = transform.GetChild(0).gameObject;
//            //overlay = transform.GetChild (0).gameObject;

//            canvas = GetComponent<Canvas>();
//            canvasGroup = content.GetComponent<CanvasGroup>();

//            uiAnimator = GetComponent<UIAnimator>();
//            uiAnimation = GetComponent<UIAnimation>();
//        }
//        public void Fill(string description)
//        {
//            // content.transform.GetChild (0).transform.GetChild (0).GetComponent<Text> ().text = description.ToUpper ();
//        }

//    }
//}
#endregion