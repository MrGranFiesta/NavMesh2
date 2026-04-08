using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ChasingEnemyByArea : MonoBehaviour
{
    [SerializeField] private Transform player;
    private NavMeshAgent navMeshagent;
    private Vector3 origin;
    [NonSerialized] public bool isChasing = false;

    private void Awake()
    {
        origin = transform.position;
        navMeshagent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (isChasing)
        {
            navMeshagent.SetDestination(player.position);
        }
        else
        {
            navMeshagent.SetDestination(origin);
        }
    }
}
