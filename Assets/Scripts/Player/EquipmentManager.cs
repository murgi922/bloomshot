using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance;
    #region Variables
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
    [SerializeField] private ToolType currentHarvestTool;
    public ToolType CurrentHarvestTool => currentHarvestTool;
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
            }
            else data.gameObject.SetActive(false);
            if (currentEquipment.Data.equipName == "Hoe") currentHarvestTool = ToolType.Hoe;
            else if (currentEquipment.Data.equipName == "Watering Can") currentHarvestTool = ToolType.WateringCan;
            else if (currentEquipment.Data.equipName == "Seed") currentHarvestTool = ToolType.Seed;
            else currentHarvestTool = ToolType.None;
        }
    }
    #endregion
}
