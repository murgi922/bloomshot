
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerYSort : MonoBehaviour
{
    public SpriteRenderer groundRenderer;

    private SpriteRenderer playerRenderer;

    void Awake()
    {
        playerRenderer = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        if (groundRenderer == null)
            return;

        // Use the bottom of the player's sprite as their feet.
        float feetY = playerRenderer.bounds.min.y;

        float groundTop = groundRenderer.bounds.max.y;

        /*playerRenderer.sortingOrder =
            1000 + Mathf.RoundToInt((groundTop - feetY) * 100);*/
    }
}
