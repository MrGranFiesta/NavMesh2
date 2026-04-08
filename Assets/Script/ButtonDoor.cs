using Unity.AI.Navigation;
using UnityEngine;

public class ButtonDoor : MonoBehaviour
{
    [SerializeField] private GameObject door;
    [SerializeField] private NavMeshSurface navMeshSurfacePlayer;
    [SerializeField] private NavMeshSurface navMeshSurfaceEnemy;

    private void OnTriggerEnter(Collider other)
    {
        if (TagUtils.IsPlayer(other.gameObject))
        {
            door?.SetActive(false);
            navMeshSurfacePlayer?.BuildNavMesh();
            navMeshSurfaceEnemy?.BuildNavMesh();
            Destroy(gameObject);
        }
    }
}
