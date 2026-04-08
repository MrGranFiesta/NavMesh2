using UnityEngine;
using UnityEngine.SceneManagement;

public class MetaAreaManager : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        if (TagUtils.IsPlayer(other.gameObject)) {
            SceneManager.LoadScene("Victory");  
        }
    }
}
