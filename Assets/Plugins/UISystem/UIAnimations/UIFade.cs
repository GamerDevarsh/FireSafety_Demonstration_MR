using UnityEngine;
using UnityEngine.UI;

public class UIFade : UIAnimation
{
    public float initialAlpha;
    public float targetAlpha;

    public override void OnAnimationStarted()
    {
        base.OnAnimationStarted();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = initialAlpha;
        }
    }

    public override void OnAnimationRunning(float animPerc)
    {
        if (canvasGroup != null)
        {
            float newAlpha = Mathf.LerpUnclamped(initialAlpha, targetAlpha, animPerc);
            canvasGroup.alpha = newAlpha;
        }
        base.OnAnimationRunning(animPerc);
    }

    public override void OnAnimationEnded()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = targetAlpha;
        }
        base.OnAnimationEnded();
    }
}

#region "OLD CODE"
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UISystem;
//using UnityEngine.UI;
//namespace UISystem
//{
//    public class UIFade : UIAnimation
//    {
//        public float initialAlpha;
//        public float targetAlpha;
//        CanvasGroup canvasGroup;
//        public override void Awake()
//        {
//            base.Awake();
//            canvasGroup = content.GetComponent<CanvasGroup>();
//        }
//        public override void OnAnimationStarted()
//        {
//            base.OnAnimationStarted();
//        }
//        public override void OnAnimationRunning(float animPerc)
//        {
//            canvasGroup.alpha = Mathf.LerpUnclamped(initialAlpha, targetAlpha, animPerc);
//            base.OnAnimationRunning(animPerc);
//        }
//        public override void OnAnimationEnded()
//        {
//            canvasGroup.alpha=targetAlpha;
//            base.OnAnimationEnded();
//        }
//    }
//}
#endregion