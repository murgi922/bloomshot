using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance;
    #region Variables
    #region Changing equipment variables
    [SerializeField] private Transform weaponsParent;
    [SerializeField] private Transform harvestToolsParent;
    private List<EquipmentData> equipments = new List<EquipmentData>();
    private EquipmentData currentEquipment;
    public enum ToolType
    {
        None,
        WateringCan,
        Hoe,
        Seed
    }
    private ToolType currentHarvestTool;
    public ToolType CurrentHarvestTool => currentHarvestTool;
    #endregion
    #region Equipment Animation Variables
    private string currentAnimation;
    private Animator currentAnimator;
    public enum AnimationStates
    {
        Idle,
        Shoot,
        Reload,
        Tool
    }
    private AnimationStates animState;
    #endregion
    #endregion
    #region Built in functions
    private void Awake()
    {
        Instance = this;
        foreach(EquipmentData data in weaponsParent.GetComponentsInChildren<EquipmentData>(true))
        {
            equipments.Add(data);
        }
        foreach (EquipmentData data in harvestToolsParent.GetComponentsInChildren<EquipmentData>(true))
        {
            equipments.Add(data);
        }
        foreach(EquipmentData data in equipments)
        {
            if (data.gameObject.activeSelf)
            {
                currentEquipment = data;
                Equip(currentEquipment.Data);
            }
        }
    }
    #endregion
    #region Custom functions
    #region Equipment Changing
    public void CycleEquipment()
    {
        for(int i = 0; i < equipments.Count; i++)
        {
            int ind;
            if (currentEquipment != equipments[i])
            {
                continue;
            }
            else
            {
                ind = i;
            }
            if (ind == equipments.Count - 1)
            {
                Equip(equipments[0].Data);
            }
            else
            {
                Equip(equipments[ind + 1].Data);
            }
            break;
        }
    }
    public void Equip(Equipment toEquip)
    {
        foreach(EquipmentData data in equipments)
        {
            if (toEquip == data.Data)
            {
                currentEquipment = data;
                data.gameObject.SetActive(true);

                currentAnimator = currentEquipment.GetComponent<Animator>();
            }
            else data.gameObject.SetActive(false);
            if (currentEquipment.Data.equipName == "Hoe") currentHarvestTool = ToolType.Hoe;
            else if (currentEquipment.Data.equipName == "Watering Can") currentHarvestTool = ToolType.WateringCan;
            else if (currentEquipment.Data.equipName == "Seed") currentHarvestTool = ToolType.Seed;
            else currentHarvestTool = ToolType.None;
        }
    }
    #endregion
    #region Equipment Animations
    public void AttackActionPressed()
    {
        if (currentEquipment.Data.equipmentType == Equipment.EquipmentType.Weapon)
        {
            animState = AnimationStates.Shoot;
            CheckAnimation(animState);
        }
    }
    public void ReloadActionPressed()
    {
        if (currentEquipment.Data.equipmentType == Equipment.EquipmentType.Weapon)
        {
            animState = AnimationStates.Reload;
            CheckAnimation(animState);
        }
    }
    public void InteractActionPressed()
    {
        if (currentEquipment.Data.equipmentType == Equipment.EquipmentType.Tool)
        {
            animState = AnimationStates.Tool;
            CheckAnimation(animState);
        }
    }
    private void CheckAnimation(AnimationStates state)
    {
        if (currentAnimator != null)
        {
            if (currentEquipment.Data.equipmentType == Equipment.EquipmentType.Weapon)
            {
                if (state == AnimationStates.Shoot && HasAnimationState(currentAnimator, "Shoot"))
                {
                    ChangeAnimation(currentAnimator, "Shoot");
                }
                else if (state == AnimationStates.Reload && HasAnimationState(currentAnimator, "Reload"))
                {
                    ChangeAnimation(currentAnimator, "Reload");
                }
                else if (state == AnimationStates.Idle && HasAnimationState(currentAnimator, "Idle"))
                {
                    ChangeAnimation(currentAnimator, "Idle");
                }
            }
            else if (currentEquipment.Data.equipmentType == Equipment.EquipmentType.Tool)
            {
                if (state == AnimationStates.Tool && HasAnimationState(currentAnimator, "ToolAnim"))
                {
                    ChangeAnimation(currentAnimator, "ToolAnim");
                }
                else if (state == AnimationStates.Idle && HasAnimationState(currentAnimator, "Idle"))
                {
                    ChangeAnimation(currentAnimator, "Idle");
                }
            }
        }
    }
    private void ChangeAnimation(Animator animator, string animName)
    {
        if (currentAnimation != animName)
        {
            animator.CrossFade(animName, 0f);
        }
    }
    public void AnimationEnd()
    {
        animState = AnimationStates.Idle;
        CheckAnimation(animState);
    }
    private bool HasAnimationState(Animator animator, string name, int layerIndex = 0)
    {
        int hash;
        hash = Animator.StringToHash(name);
        return animator.HasState(layerIndex, hash);
    }
    #endregion
    #region Miscellaneous
    public void ExchangeWeaponInd(SpriteRenderer playerSpriteRend)
    {
        int ind = playerSpriteRend.sortingOrder;
        int ind1 = equipments[0].GetComponent<SpriteRenderer>().sortingOrder;
        foreach (EquipmentData obj in equipments)
        {
            obj.GetComponent<SpriteRenderer>().sortingOrder = ind;
        }
        playerSpriteRend.sortingOrder = ind1;
    }
    #endregion
    #endregion
}
