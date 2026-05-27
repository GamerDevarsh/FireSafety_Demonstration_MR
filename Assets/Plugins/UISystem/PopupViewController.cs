using UnityEngine;
using System.Collections.Generic;

public class PopupViewController : MonoBehaviour
{
    [SerializeField] List<PopupView> popups = new List<PopupView>();

    [System.Serializable]
    public struct PopupView
    {
        public Popup popup;
        public PopupName popupName;
    }

    void Start()
    {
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

    int GetPopupIndex(PopupName popup)
    {
        return popups.FindIndex(
            delegate (PopupView popupView)
            {
                return popupView.popupName.Equals(popup);
            });
    }

    private void Init()
    {
        for (int indexOfpopup = 0; indexOfpopup < popups.Count; indexOfpopup++)
            popups[indexOfpopup].popup.Disable();
    }
}