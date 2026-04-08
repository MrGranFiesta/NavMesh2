using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaEnemyManager : MonoBehaviour
{
    [SerializeField] private ChasingEnemyByArea Enemy;

    private void OnTriggerEnter(Collider other)
    {
        if (TagUtils.IsPlayer(other.gameObject)) {
            Enemy.isChasing = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (TagUtils.IsPlayer(other.gameObject))
        {
            Enemy.isChasing = false;
        }
    }
}
