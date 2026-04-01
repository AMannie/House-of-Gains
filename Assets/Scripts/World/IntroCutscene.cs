using UnityEngine;

namespace HouseOfGains.UI
{
    public class IntroCutscene : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                if (GameController.Instance != null)
                {
                    GameController.Instance.StartNewRun();
                }
                else
                {
                    Debug.LogError("[Cutscene] GameController is missing! Start from the StartScreen.");
                }
            }
        }
    }
}