using UnityEngine;
using UnityEngine.SceneManagement;

namespace HouseOfGains.UI
{
    public class BossFightUI : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                SceneManager.LoadScene("FloorBoss");
            }
        }
    }
}