using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGame : MonoBehaviour
{
    public void EndGamenow()
    {
        SceneManager.LoadScene("EndScreen");
    }
}
