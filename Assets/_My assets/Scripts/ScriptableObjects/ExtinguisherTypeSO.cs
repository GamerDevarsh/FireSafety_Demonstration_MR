using UnityEngine;

[CreateAssetMenu(fileName = "NewExtinguisherType", menuName = "ScriptableObjects/ExtinguisherType")]
public class ExtinguisherTypeSO : ScriptableObject
{
    public ExtinguisherType Type;
    public FireType[] EffectiveAgainst;
    public GameObject ExtinguisherPrefab;
    public float spawnXOffset = 0f;
    public float spawnYOffset = 0f;
    //public Sprite WhenToUse;
    //public Sprite WhenNotToUse;
}