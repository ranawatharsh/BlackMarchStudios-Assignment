using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("References")]
    public Transform playerTransform;
    public PathFinder pathFinder;

    [Header("Settings")]
    public float moveSpeed = 3f;

    private bool isMoving = false;
    private Vector2Int lastPlayerGridPos;

    void Start()
    {
        if (playerTransform != null)
        {
            lastPlayerGridPos = new Vector2Int(
                Mathf.RoundToInt(playerTransform.position.x),
                Mathf.RoundToInt(playerTransform.position.z)
            );
        }
    }

    void Update()
    {
        if (playerTransform == null || isMoving)
        {
            return;
        }

        Vector2Int currentPlayerGridPos = new Vector2Int(
            Mathf.RoundToInt(playerTransform.position.x),
            Mathf.RoundToInt(playerTransform.position.z)
        );

        if (currentPlayerGridPos != lastPlayerGridPos)
        {
            lastPlayerGridPos = currentPlayerGridPos;
            TakeTurn();
        }
    }

    private void TakeTurn()
    {
        Vector2Int targetPos = FindBestAdjacentTile(lastPlayerGridPos);

        if (targetPos != new Vector2Int(-1, -1))
        {
            Vector2Int startPos = new Vector2Int(
                Mathf.RoundToInt(transform.position.x),
                Mathf.RoundToInt(transform.position.z)
            );

            List<Vector2Int> path = pathFinder.FindPath(startPos, targetPos);

            if (path != null)
            {
                StartCoroutine(MoveAlongPath(path));
            }
        }
    }

    private Vector2Int FindBestAdjacentTile(Vector2Int playerPos)
    {
        Vector2Int enemyPos = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.z)
        );

        List<Vector2Int> validTiles = new List<Vector2Int>();

        Vector2Int[] potentialTiles = new Vector2Int[]
        {
            new Vector2Int(playerPos.x, playerPos.y + 1),
            new Vector2Int(playerPos.x, playerPos.y - 1),
            new Vector2Int(playerPos.x - 1, playerPos.y),
            new Vector2Int(playerPos.x + 1, playerPos.y)
        };

        foreach (var tile in potentialTiles)
        {
            if (tile.x >= 0 && tile.x <= 9 && tile.y >= 0 && tile.y <= 9)
            {
                validTiles.Add(tile);
            }
        }

        if (validTiles.Count == 0)
        {
            return new Vector2Int(-1, -1);
        }

        Vector2Int bestTile = validTiles[0];
        float minDistance = Vector2.Distance(enemyPos, bestTile);

        foreach (var tile in validTiles)
        {
            float distance = Vector2.Distance(enemyPos, tile);
            if (distance < minDistance)
            {
                minDistance = distance;
                bestTile = tile;
            }
        }

        return bestTile;
    }

    IEnumerator MoveAlongPath(List<Vector2Int> path)
    {
        isMoving = true;

        foreach (Vector2Int waypoint in path)
        {
            Vector3 targetWorldPos = new Vector3(waypoint.x, transform.position.y, waypoint.y);

            while (Vector3.Distance(transform.position, targetWorldPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetWorldPos, moveSpeed * Time.deltaTime);
                yield return null;
            }
            transform.position = targetWorldPos;
        }

        isMoving = false;
    }
}