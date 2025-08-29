using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
    public ObstacleGrid obsgrid;
    public List<Vector2Int> FindPath(Vector2Int startPos, Vector2Int endPos)
    {
        List<Vector2Int> path = new List<Vector2Int>(); //to keep adding paths 
        List<Vector2Int> visitedPositions = new List<Vector2Int>(); //not to repeat going on the same cube again 
        
        Vector2Int currentPos = startPos;
        path.Add(currentPos);
        visitedPositions.Add(currentPos);

        while (currentPos != endPos)
        {
            List<Vector2Int> neighbors = GetValidNeighbors(currentPos, visitedPositions);

        

            Vector2Int bestNeighbor = neighbors[0];
            float minDistance = Vector2Int.Distance(bestNeighbor, endPos);

            foreach (Vector2Int neighbor in neighbors)
            {
                float distance = Vector2Int.Distance(neighbor, endPos);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    bestNeighbor = neighbor;
                }
            }

            currentPos = bestNeighbor;
            path.Add(currentPos);
            visitedPositions.Add(currentPos);
        }

        return path;
    }

    private List<Vector2Int> GetValidNeighbors(Vector2Int pos, List<Vector2Int> visited)
    {
        List<Vector2Int> validNeighbors = new List<Vector2Int>();

        Vector2Int[] potentialNeighbors = new Vector2Int[]
        {
            new Vector2Int(pos.x, pos.y + 1),
            new Vector2Int(pos.x, pos.y - 1),
            new Vector2Int(pos.x - 1, pos.y),
            new Vector2Int(pos.x + 1, pos.y)
        };

        foreach (var neighbor in potentialNeighbors)
        {
            if (neighbor.x < 0 || neighbor.x > 9 || neighbor.y < 0 || neighbor.y > 9)
            {
                continue;
            }
            int index = neighbor.y * 10 + neighbor.x;
            if (obsgrid.togglebool[index] == true)
            {
                continue;
            }

            if (visited.Contains(neighbor))
            {
                continue;
            }

            validNeighbors.Add(neighbor);
        }

        return validNeighbors;
    }
}