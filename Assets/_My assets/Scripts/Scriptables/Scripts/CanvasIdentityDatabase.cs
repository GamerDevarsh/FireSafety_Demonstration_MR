using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CanvasIdentityDatabase", menuName = "Scriptable/Canvas identity database")]
public class CanvasIdentityDatabase : ScriptableObject
{
    public List<string> canvasIdentities = new List<string>();
}
