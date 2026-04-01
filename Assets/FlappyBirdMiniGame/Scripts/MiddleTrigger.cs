using UnityEngine;
using UnityEngine.SceneManagement;

public class MiddleTrigger : MonoBehaviour
{
    public Logic logic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logic>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.layer == 3))
        {
            logic.addScore(1);
        }


    }
}
