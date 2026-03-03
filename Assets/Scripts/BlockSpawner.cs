using System.Collections.Generic;
using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public GameObject blockPrefab;
    public Transform agent;
    public Transform blockTracker;

    public float arenaHalfWidth = 6f;
    public float spawnHeight = 10f;
    public float spawnInterval = 0.6f;

    private readonly List<Transform> aliveBlocks = new();
    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnBlock();
        }

        UpdateTracker();
        aliveBlocks.RemoveAll(t => t == null);
    }

    void SpawnBlock()
    {
        float x = Random.Range(-arenaHalfWidth, arenaHalfWidth);
        var go = Instantiate(blockPrefab, new Vector3(x, spawnHeight, 0f), Quaternion.identity);
        aliveBlocks.Add(go.transform);
    }

    void UpdateTracker()
    {
        if (agent == null || blockTracker == null) return;

        Transform best = null;
        float bestScore = float.PositiveInfinity;

        foreach (var b in aliveBlocks)
        {
            if (b == null) continue;
            float dy = b.position.y - agent.position.y;
            if (dy < -1f) continue;

            float score = Mathf.Abs(b.position.x - agent.position.x) + dy * 0.2f;
            if (score < bestScore)
            {
                bestScore = score;
                best = b;
            }
        }

        blockTracker.position = (best != null) ? best.position : (agent.position + Vector3.up * 5f);
    }
}

