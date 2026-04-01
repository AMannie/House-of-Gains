using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToCasino : MonoBehaviour
{
    public void LoadCasinoFloor()
    {
        
        SceneManager.LoadScene("Floor1");
    }
}