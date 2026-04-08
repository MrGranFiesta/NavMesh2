using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class ManagerChainButton : MonoBehaviour
{
    [SerializeField] private GameObject door;
    [SerializeField] private NavMeshSurface navMeshSurfacePlayer;
    [SerializeField] private NavMeshSurface navMeshSurfaceEnemy;
    [SerializeField] private Queue<GameObject> buttons = new Queue<GameObject>();
    private GameObject currentButton;

    public void Start()
    {
        foreach (Transform child in transform)
        {
            buttons.Enqueue(child.gameObject);
        }
        currentButton = buttons.Dequeue();
        currentButton.SetActive(true);
        currentButton?.GetComponent<ChainButton>()
            .OnDownButton
            .AddListener(DownButton);
    }

    public void DownButton()
    {
        Destroy(currentButton.gameObject);
        
        if (buttons.Count == 0)
        {
            door.SetActive(false);
            navMeshSurfacePlayer.BuildNavMesh();
            navMeshSurfaceEnemy.BuildNavMesh();
            return;
        }

        currentButton = buttons.Dequeue();
        currentButton.SetActive(true);
        currentButton?.GetComponent<ChainButton>()
            .OnDownButton
            .AddListener(DownButton);
    }
}
