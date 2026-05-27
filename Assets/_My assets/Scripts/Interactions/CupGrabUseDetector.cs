using Oculus.Interaction.HandGrab;
using TMPro;
using UnityEngine;

public class CupGrabUseDetector : MonoBehaviour, IHandGrabUseDelegate
{
    [SerializeField] private TextMeshProUGUI _textMeshPro;
    public void BeginUse()
    {
        _textMeshPro.text = string.Empty;
    }

    public float ComputeUseStrength(float strength)
    {
        _textMeshPro.text = $"STRENGTH: {strength.ToString("0.00")}";
        return strength;
    }

    public void EndUse()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
