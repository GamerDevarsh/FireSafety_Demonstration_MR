using UnityEngine;

public class MainMenuUiController : MonoBehaviour
{
    UiManager uiManager;
    void Start()
    {
        uiManager = UiManager.instance;
        B_MainMenu();
    }

    public void B_MainMenu() => uiManager.OpenCanvas("MainMenu");
    public void B_Store() => uiManager.OpenCanvas("Store");
    public void B_Gameplay() => uiManager.OpenCanvas("Gameplay");
    public void B_Pause() => uiManager.OpenCanvas("Pause");

}
