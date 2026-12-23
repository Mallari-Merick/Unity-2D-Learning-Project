using System.Text;
using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
    UI_SkillTree skillTree;

    [SerializeField] TextMeshProUGUI skillName;
    [SerializeField] TextMeshProUGUI skillDescription;
    [SerializeField] TextMeshProUGUI skillRequirements;

    [Space]
    [SerializeField] string metConditionHex;
    [SerializeField] string notMetConditionHex;
    [SerializeField] string importantInfoHex;
    [SerializeField] Color exampleColor;
    [SerializeField] string lockedSkillText = "You've taken a different path, this skill is now locked.";

    protected override void Awake()
    {
        base.Awake();
        skillTree = GetComponentInParent<UI_SkillTree>();
    }
    public override void ShowToolTip(bool show, RectTransform targetRect)
    {
        base.ShowToolTip(show, targetRect);

    }

    public void ShowToolTip(bool show, RectTransform targetRect, UI_TreeNode node)
    {
        base.ShowToolTip(show, targetRect);

        if(!show) return;

        skillName.text = node.skillData.displayName;
        skillDescription.text = node.skillData.description;
        
        string skillLockedText = $"<color={importantInfoHex}>{lockedSkillText} </color>";
        string requirements = node.isLocked ? skillLockedText : GetRequirements(node.skillData.cost, node.neededNodes, node.conflictNodes);

        skillRequirements.text = requirements;
    }

    string GetRequirements(int skillCost, UI_TreeNode[] neededNodes, UI_TreeNode[] conflictNodes)
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("Requirements:");

        string costColor = skillTree.EnoughSkillPoints(skillCost) ? metConditionHex : notMetConditionHex;

        sb.AppendLine($"<color={costColor}>- {skillCost} skill points(s) </color>");
        foreach(var node in neededNodes)
        {
            string nodeColor = node.isUnlocked ? metConditionHex : notMetConditionHex;
            sb.AppendLine($"<color={nodeColor}>- {node.skillData.displayName} skill points(s) </color>");
        }

        if(conflictNodes.Length <= 0) //Return if no conflicting nodes
            return sb.ToString();
        
        sb.AppendLine(); //Space
        sb.AppendLine($"<color={importantInfoHex}>Locks out: </color>");

        foreach(var node in conflictNodes)
        {
            sb.AppendLine($"<color={importantInfoHex}>- {node.skillData.displayName} </color>");
        }

        return sb.ToString();
    }
}
