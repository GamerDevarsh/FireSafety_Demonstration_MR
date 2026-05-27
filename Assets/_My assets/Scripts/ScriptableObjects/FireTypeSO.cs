using UnityEngine;

[CreateAssetMenu(fileName = "NewFireType", menuName = "ScriptableObjects/FireType")]
public class FireTypeSO : ScriptableObject
{
    public FireType Type;
    public string Description;
    public GameObject FirePrefab;
    public float spawnXOffset = 0f;
    public float spawnYOffset = 0f;
    public float spawnZOffset = 0f;
}