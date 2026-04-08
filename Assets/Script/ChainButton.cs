using UnityEngine;
using UnityEngine.Events;

public class ChainButton : MonoBehaviour
{
    public UnityEvent OnDownButton;

    private void Awake()
    {
        OnDownButton = new UnityEvent();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (TagUtils.IsPlayer(other.gameObject)) {
            OnDownButton.Invoke();
        }
    }
}
