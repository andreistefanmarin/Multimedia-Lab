using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private bool endsLevel = true;
    [SerializeField] private AudioClip poleClip;

    private bool triggered;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player")) return;
        triggered = true;

        if (endsLevel)
        {
            GameManager.Instance.LevelComplete();
        }
        else if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(poleClip);
        }
    }
}