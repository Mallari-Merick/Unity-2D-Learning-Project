using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_TreeNode : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    UI ui;
    RectTransform rect;
    UI_SkillTree skillTree;

    [Header("Unlock details")]
    public UI_TreeNode[] neededNodes;
    public UI_TreeNode[] conflictNodes;
    public bool isUnlocked;
    public bool isLocked;

    [Header("Skill Details")]
    public Skill_DataSO skillData;
    [SerializeField] string skillName;
    [SerializeField] int skillCost;
    [SerializeField] Image skillIcon;
    string lockedColorHex = "#878787";
    Color lastColor;

    void Awake()
    {
        ui = GetComponentInParent<UI>();
        rect = GetComponent<RectTransform>();
        skillTree = GetComponentInParent<UI_SkillTree>();

        UpdateIconColor(GetColorByHex(lockedColorHex));
    }
    void Unlock()
    {
        // This method will interact with Player_SkillManager and the UI when unlocking new skills
        isUnlocked = true;
        UpdateIconColor(Color.white);
        skillTree.RemoveSkillPoints(skillData.cost);
        LockConflictNodes();

        //Find Player ManagerSkills
        // Unlock skill on skill manager
    }

    bool CanBeUnlocked()
    {
        if(isLocked || isUnlocked) return false;

        if(skillTree.EnoughSkillPoints(skillData.cost) == false) return false;

        foreach(var node in neededNodes)
        {
            if(!node.isUnlocked) return false;
        }

        foreach(var node in conflictNodes)
        {
            if(node.isUnlocked) return false;
        }

        return true;
    }

    void LockConflictNodes()
    {
        foreach(var node in conflictNodes)
            node.isLocked = true;
    }

    void UpdateIconColor(Color color)
    {
        if(!skillIcon) return;

        lastColor = skillIcon.color;
        skillIcon.color = color;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(true, rect, this);

        if(!isUnlocked)
            UpdateIconColor(Color.white * .9f);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(false, null); //Doesn't matter what value we give on the rect transform as it invalidates it if it's false anyway.
        if(!isUnlocked) 
            UpdateIconColor(lastColor);
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if(CanBeUnlocked()) 
            Unlock();
        else
            Debug.Log("Cannot be unlocked!");
    }

    Color GetColorByHex(string hexNumber)
    {
        ColorUtility.TryParseHtmlString(hexNumber, out Color color);
        return color;
    }

    void OnValidate() 
    {
        if(!skillData) return;

        skillName = skillData.displayName;
        skillCost = skillData.cost;
        skillIcon.sprite = skillData.icon;
        gameObject.name = "UI_TreeNode - " + skillData.displayName;
    }
}
