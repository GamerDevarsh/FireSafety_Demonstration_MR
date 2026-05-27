using UnityEngine;
using UnityEngine.UI;

public class WhenToUseCanvasController : MonoBehaviour
{
    [SerializeField] private Text whenToUseText;
    [SerializeField] private Text whenNotToUseText;
    [SerializeField] private Button okayButton;
    private CanvasIdentity canvasIdentity;
    [SerializeField] private ExtinguisherTypeSO[] extinguisherTypes;
    private ExtinguisherComponent extinguisher;

    private void Awake()
    {
        extinguisher = GetComponentInParent<ExtinguisherComponent>();
    }

    private void OnEnable()
    {
        canvasIdentity = GetComponent<CanvasIdentity>();
        okayButton.onClick.AddListener(OnOkayButtonPressed);
    }

    public void DisplayExtinguisherInfo(ExtinguisherType type)
    {
        var extinguisherTypeSO = System.Array.Find(extinguisherTypes, et => et.Type == type);
        //if (extinguisherTypeSO != null)
        //{
        //    whenToUseText.text = $"When to Use: {extinguisherTypeSO.WhenToUse}";
        //    whenNotToUseText.text = $"When Not to Use: {extinguisherTypeSO.WhenNotToUse}";
        //}
    }

    private void OnOkayButtonPressed()
    {
        extinguisher.OnWhenToUseDismissed();
    }
}