using UnityEngine;

public class Bar : MonoBehaviour
{
    public Animator anim;
    private bool playerInRange;
    public CanvasGroup shopCanvasGroup;
    public CanvasGroup promptCanvasGroup;
    private bool isShopOpen;

    void Update()
    {
        if (playerInRange)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (!isShopOpen)
                {
                    shopCanvasGroup.alpha = 1;
                    shopCanvasGroup.blocksRaycasts = true;
                    shopCanvasGroup.interactable = true;
                    isShopOpen = true;
                }
                else
                {
                    shopCanvasGroup.alpha = 0;
                    shopCanvasGroup.blocksRaycasts = false;
                    shopCanvasGroup.interactable = false;
                    isShopOpen = false;
                }
            }
        }

        //     if (playerTransform == null)
        //     {
        //         GameObject player = GameObject.FindGameObjectWithTag("Player");
        //         if (player != null) playerTransform = player.transform;
        //         else return;
        //     }

        //     float dist = Vector2.Distance(transform.position, playerTransform.position);
        //     bool inRange = dist <= 5f;

        //     if (inRange)
        //     {
        //         playerInRange = true;
        //         anim.SetBool("playerInRange", true);
        //     }
        //     else
        // {
        //     playerInRange = false;
        //     anim.SetBool("playerInRange", false);
        // }

        //     if (inRange && Input.GetKeyDown(KeyCode.E))
        //     {
        //         if (!isShopOpen)
        //         {
        //             shopCanvasGroup.alpha = 1;
        //             shopCanvasGroup.blocksRaycasts = true;
        //             shopCanvasGroup.interactable = true;
        //             isShopOpen = true;
        //         }
        //         else
        //         {
        //             shopCanvasGroup.alpha = 0;
        //             shopCanvasGroup.blocksRaycasts = false;
        //             shopCanvasGroup.interactable = false;
        //             isShopOpen = false;
        //         }
        //     }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange", true);
            playerInRange = true;
            promptCanvasGroup.alpha = 1;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange", false);
            playerInRange = false;
            if (promptCanvasGroup != null)
            {
                promptCanvasGroup.alpha = 0;
            }
            if (shopCanvasGroup != null)
            {
                shopCanvasGroup.alpha = 0;
                shopCanvasGroup.blocksRaycasts = false;
                shopCanvasGroup.interactable = false;
            }
            isShopOpen = false;
        }
    }
}
