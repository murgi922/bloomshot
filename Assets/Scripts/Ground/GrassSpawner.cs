
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class GrassSpawner : MonoBehaviour
{
    [Header("Grass Sprites")]
    public Sprite[] shortGrass;
    public Sprite[] tallGrass;

    [Header("Generation")]
    public float spacing = 0.7f;
    public float noiseScale = 0.8f;
    [Range(0f, 1f)]
    public float densityThreshold = 0.48f;
    [Range(0f, 1f)]
    public float tallGrassThreshold = 0.68f;

    [Header("Randomness")]
    public int seed = 42;
    [Header("Wind Material")]
    public Material grassWindMaterial;

    private SpriteRenderer ground;

    Dictionary<Vector3, SpriteRenderer> grassInfo = new Dictionary<Vector3, SpriteRenderer>();

    [SerializeField] private Transform player;
    private void Update()
    {
        foreach(KeyValuePair<Vector3, SpriteRenderer> dict in grassInfo)
        {
            if (player.position.y - 1 > dict.Key.y) dict.Value.sortingOrder = 2;
            else dict.Value.sortingOrder = -3;
        }
    }
    private void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform obj = transform.GetChild(i);
            grassInfo[obj.position] = obj.GetComponent<SpriteRenderer>();
        }
    }

    [ContextMenu("Generate Grass")]
    private void GenerateGrass()
    {
        ground = GetComponent<SpriteRenderer>();

        if (ground == null)
        {
            Debug.LogError("GrassSpawner needs a SpriteRenderer!");
            return;
        }

        // Remove previously generated grass
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        Random.InitState(seed);

        Bounds bounds = ground.bounds;

        for (float x = bounds.min.x; x < bounds.max.x; x += spacing)
        {
            for (float y = bounds.min.y; y < bounds.max.y; y += spacing)
            {
                float noise = Mathf.PerlinNoise(
                    x * noiseScale + seed,
                    y * noiseScale + seed
                );

                if (noise < densityThreshold)
                    continue;

                bool useTallGrass = noise > tallGrassThreshold;

                Sprite sprite = GetGrassSprite(useTallGrass);

                if (sprite == null)
                    continue;

                Vector3 position = new Vector3(
                    x + Random.Range(-0.2f, 0.2f),
                    y + Random.Range(-0.2f, 0.2f),
                    transform.position.z
                );

                GameObject grass = new GameObject("Grass");
                grass.transform.SetParent(transform);
                grass.transform.position = position;

                SpriteRenderer sr = grass.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                // Higher on screen = further back
                // Lower on screen = further forward
                sr.sprite = sprite;
                sr.material = grassWindMaterial;
                sr.sortingOrder = -3;

                /*sr.sortingOrder = 1000 + Mathf.RoundToInt(
                    (bounds.max.y - position.y) * 100
                );*/
            }
        }

        Debug.Log("Grass generation complete!");
    }

    private Sprite GetGrassSprite(bool tall)
    {
        Sprite[] sprites = tall ? tallGrass : shortGrass;

        if (sprites == null || sprites.Length == 0)
            return null;

        return sprites[Random.Range(0, sprites.Length)];
    }
}
