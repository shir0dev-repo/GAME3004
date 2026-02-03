using System;
using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;

public class NavigationManager : MonoBehaviour
{
    public NavMeshSurface surface;
    public GameObject RobotPrefab;

    public Transform player;
    private NavMeshAgent agent;

    private void Update()
    {
        if (agent != null)
        {
            agent.SetDestination(player.position);
        }
    }

    private void Awake()
    {
        MazeGenerator.OnMazeGenerated += BakeNavMesh;
    }

    private void OnDisable()
    {
        MazeGenerator.OnMazeGenerated -= BakeNavMesh;
    }

    private void BakeNavMesh(Vector2Int spawnPosition)
    {
        surface.BuildNavMesh();
        SpawnRobot(spawnPosition);
    }

    private void SpawnRobot(Vector2Int spawnPosition)
    {
        GameObject robot = Instantiate(RobotPrefab, new Vector3(spawnPosition.x, 1, spawnPosition.y), Quaternion.identity);
        agent = robot.GetComponent<NavMeshAgent>();
    }
}
