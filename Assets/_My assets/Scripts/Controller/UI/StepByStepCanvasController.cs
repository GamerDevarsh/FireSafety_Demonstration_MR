using UnityEngine;
using UnityEngine.UI;

public class StepByStepCanvasController : MonoBehaviour
{
    [SerializeField] private GameObject pullPinUI;
    [SerializeField] private GameObject grabTriggerUI;
    [SerializeField] private GameObject grabHoseUI;
    private CanvasIdentity canvasIdentity;

    private void Start()
    {
        EventManager.OnPinRemoved += ShowGrabTriggerStep;
        EventManager.OnHoseGrabbed += ShowGrabHoseStep;
    }

    public void ShowStep(Step step)
    {
        pullPinUI.SetActive(step == Step.PullPin);
        grabTriggerUI.SetActive(step == Step.GrabTrigger);
        grabHoseUI.SetActive(step == Step.GrabHose);
    }

    private void ShowGrabTriggerStep()
    {
        ShowStep(Step.GrabTrigger);
    }

    private void ShowGrabHoseStep()
    {
        ShowStep(Step.GrabHose);
        Invoke(nameof(HideAllSteps), 1f);
    }

    private void HideAllSteps()
    {
        pullPinUI.SetActive(false);
        grabTriggerUI.SetActive(false);
        grabHoseUI.SetActive(false);
    }

    public enum Step
    {
        PullPin,
        GrabTrigger,
        GrabHose
    }
}