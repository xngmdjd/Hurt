using UnityEngine;

public class Sleep : MonoBehaviour
{
    private bool playerInRange = false;

    void Update()
    {
        if (!playerInRange || TimeManager.Instance.IsSleeping) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            TimeManager.Instance.SleepUntilNextMorningWithSceneFade();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
