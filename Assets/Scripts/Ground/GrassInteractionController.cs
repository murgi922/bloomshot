
using UnityEngine;

public class GrassInteractionController : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Interaction")]
    public float interactionRadius = 1.5f;
    public float interactionStrength = 0.5f;

    void Update()
    {
        if (player == null)
            return;

        Shader.SetGlobalVector(
            "_PlayerPosition",
            new Vector4(
                player.position.x,
                player.position.y,
                player.position.z,
                0
            )
        );

        Shader.SetGlobalFloat(
            "_InteractionRadius",
            interactionRadius
        );

        Shader.SetGlobalFloat(
            "_InteractionStrength",
            interactionStrength
        );
    }
}
