using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;
    private InputAction interactAction;
    private InputAction prevAction;
    private InputAction attackAction;
    private void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
        if (interactAction != null) interactAction.Enable();
        else Debug.LogError("Interact action could not be found in player manager!");

        prevAction = InputSystem.actions.FindAction("Previous");
        if (prevAction != null) prevAction.Enable();
        else Debug.LogError("Previous action could not be found in player manager!");

        attackAction = InputSystem.actions.FindAction("Attack");
        if (attackAction != null) attackAction.Enable();
        else Debug.LogError("Attack action could not be found in player manager!");
    }
    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        if (interactAction.WasPressedThisFrame())
        {
            TileManager.Instance.InteractActionPressed();
            EquipmentManager.Instance.InteractActionPressed();
        }
        if (prevAction.WasPressedThisFrame())
        {
            EquipmentManager.Instance.CycleEquipment();
        }
        if (attackAction.WasPressedThisFrame())
        {
            EquipmentManager.Instance.AttackActionPressed();
        }
    }
}
