using UnityEngine;

internal sealed class IceClearEffect : MonoBehaviour
{
    private const float Lifetime = 0.36f;
    private const int ShardCount = 32;

    private readonly SpriteRenderer[] shards = new SpriteRenderer[ShardCount];
    private readonly Vector3[] origins = new Vector3[ShardCount];
    private readonly float[] remaining = new float[ShardCount];
    private Sprite shardSprite;
    private int nextShard;

    private void Awake()
    {
        shardSprite = Sprite.Create(Texture2D.whiteTexture,
            new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        for (int i = 0; i < shards.Length; i++)
        {
            var shard = new GameObject("IceShard");
            shard.transform.SetParent(transform, false);
            shard.transform.localScale = new Vector3(0.13f, 0.21f, 1f);
            shard.transform.localRotation = Quaternion.Euler(0, 0, 22.5f + 45f * (i % 3));
            SpriteRenderer renderer = shard.AddComponent<SpriteRenderer>();
            renderer.sprite = shardSprite;
            renderer.sortingOrder = -2;
            renderer.enabled = false;
            shards[i] = renderer;
        }
    }

    internal void Play(int row)
    {
        for (int column = 0; column < 10; column++)
        {
            int index = nextShard;
            nextShard = (nextShard + 1) % shards.Length;
            origins[index] = new Vector3(column - 4.5f, row - 9.5f, 0f);
            remaining[index] = Lifetime;
            shards[index].transform.position = origins[index];
            shards[index].color = new Color(0.74f, 0.92f, 1f, 0.65f);
            shards[index].enabled = true;
        }
    }

    private void Update()
    {
        for (int i = 0; i < shards.Length; i++)
        {
            if (remaining[i] <= 0f)
            {
                continue;
            }

            remaining[i] -= Time.deltaTime;
            if (remaining[i] <= 0f)
            {
                shards[i].enabled = false;
                continue;
            }

            float progress = 1f - remaining[i] / Lifetime;
            shards[i].transform.position = origins[i] +
                new Vector3((i % 3 - 1) * 0.35f, 0.6f, 0f) * progress;
            shards[i].color = new Color(0.74f, 0.92f, 1f, 0.65f * (1f - progress));
        }
    }

    internal void Hide()
    {
        for (int i = 0; i < shards.Length; i++)
        {
            remaining[i] = 0f;
            shards[i].enabled = false;
        }
    }

    private void OnDestroy()
    {
        Destroy(shardSprite);
    }
}
