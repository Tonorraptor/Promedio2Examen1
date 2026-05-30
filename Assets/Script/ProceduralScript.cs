using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class ProceduralScript : MonoBehaviour
{
    [SerializeField] private List<GameObject> prefabs;
    [SerializeField] private GameObject firstLevel;
    [SerializeField] private GameObject endLevel;
    [SerializeField] private int levelLength;
    [SerializeField] private float tileSize;
    [SerializeField] private NavMeshSurface surface;

    private HashSet<Vector2Int> occupiedPositions = new HashSet<Vector2Int>();

    private void Awake()
    {
        GenerateMaze();
        surface.BuildNavMesh();
    }

    private void GenerateMaze()
    {
        Vector2Int currentPos = Vector2Int.zero;

        Instantiate(firstLevel, GridToWorld(currentPos), Quaternion.identity);
        occupiedPositions.Add(currentPos);

        for (int i = 0; i < levelLength; i++)
        {
            List<Vector2Int> directions = new List<Vector2Int>
            {
                Vector2Int.up,
                Vector2Int.down,
                Vector2Int.left,
                Vector2Int.right
            };

            bool placed = false;

            while (directions.Count > 0 && !placed)
            {
                int randomIndex = Random.Range(0, directions.Count);
                Vector2Int newPos = currentPos + directions[randomIndex];

                directions.RemoveAt(randomIndex);

                if (!occupiedPositions.Contains(newPos))
                {
                    GameObject randomPrefab =
                        prefabs[Random.Range(0, prefabs.Count)];

                    Instantiate(
                        randomPrefab,
                        GridToWorld(newPos),
                        Quaternion.identity
                    );

                    occupiedPositions.Add(newPos);
                    currentPos = newPos;
                    placed = true;
                }
            }
        }

        Instantiate(
            endLevel,
            GridToWorld(currentPos),
            Quaternion.identity
        );
    }

    private Vector3 GridToWorld(Vector2Int gridPos)
    {
        return transform.position +
               new Vector3(gridPos.x * tileSize, 0, gridPos.y * tileSize);
    }
}