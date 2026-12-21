using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Skill Data Setup", fileName = "Skill Data - ")]
public class Skill_DataSO : ScriptableObject
{
    public int cost;

    [Header("Skill Description")]
    public string displayName;
    [TextArea]
    public string description;
    public Sprite icon;
}
