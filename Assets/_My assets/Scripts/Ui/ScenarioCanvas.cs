using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScenarioCanvas : UIScreen
{
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Button startButton;

    public override void Awake()
    {
        base.Awake();
        if (startButton != null)
            startButton.onClick.AddListener(OnStartButtonPressed);
    }

    public override void Show()
    {
        base.Show();
        UpdateDescription();
        // Auto-start the scenario
        OnStartButtonPressed();
    }

    public override void Hide()
    {
        base.Hide();
    }

    public override void Redraw()
    {
        base.Redraw();
        UpdateDescription();
    }

    private void UpdateDescription()
    {
        switch (FireGameManager.Instance.CurrentState)
        {
            case ScenarioState.Scenario1:
                descriptionText.text = "Scenario 01: Office Fire\nSmoking printer, sparks flying\nFire Type: Electrical\nCorrect Extinguisher: CO2";
                break;
            case ScenarioState.Scenario2:
                descriptionText.text = "Scenario 02: Warehouse Fire\nCardboard boxes ablaze\nFire Type: Paper, Wood\nCorrect Extinguisher: Water";
                break;
            case ScenarioState.Scenario3:
                descriptionText.text = "Scenario 03: Mixed Lab Fire\nElectrical + Chemicals\nFire Type: Mixed Fire\nCorrect Extinguisher: Foam";
                break;
            case ScenarioState.Scenario4:
                descriptionText.text = "Scenario 04: Fuel Station Fire\nSpilled petrol on fire\nFire Type: Flammable Liquid\nCorrect Extinguisher: Dry Powder";
                break;
        }
    }

    public void OnStartButtonPressed()
    {
        // Placeholder for future use; currently, scenarios start automatically
    }
}