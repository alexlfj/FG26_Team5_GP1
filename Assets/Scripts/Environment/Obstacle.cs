using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private int scorePenalty = 1;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.RemoveScore(scorePenalty);
            CameraShake.Instance.Shake();
            ScreenFlash.Instance.Flash();
            PlayerFlash.Instance.FlashOnHit();
            SoundManager.instance.Play(SoundType.ObstacleHit);
        }
    }

}
