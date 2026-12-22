using UnityEngine;

public class PlatformerCoin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SimplePlayerController player =
                other.GetComponent<SimplePlayerController>();

            if (player != null)
            {
                player.CollectCoin();
                Destroy(gameObject);
            }
        }
    }
}