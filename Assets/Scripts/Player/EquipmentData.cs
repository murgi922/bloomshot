using UnityEngine;

public class EquipmentData : MonoBehaviour
{
    [SerializeField] private Equipment data;
    public Equipment Data => data;
    public void AnimationEnd()
    {
        EquipmentManager.Instance.AnimationEnd();
    }
}
