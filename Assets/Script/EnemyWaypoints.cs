using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyWaypoints : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    private NavMeshAgent navMeshagent;
    private int index = 0;
    [SerializeField] private Transform player;
    Vector3 destination;

    private void Awake()
    {
        navMeshagent = GetComponent<NavMeshAgent>();
        destination = waypoints[index].position;
        navMeshagent.SetDestination(destination);
    }

    private void Update()
    {
        if(Vector3.Distance(transform.position, player.position) < 3.5f) {
            navMeshagent.SetDestination(player.position);
            return;
        }

        if (Vector3.Distance(transform.position, destination) < 1.5f)
        {
            UpdateIndex();
            destination = waypoints[index].position;
            navMeshagent.SetDestination(destination);
        }
    }

    private void UpdateIndex()
    {
        if (index >= waypoints.Length - 1)
        {
            index = 0;
        }
        else
        {
            index++;
        }
    }
}




