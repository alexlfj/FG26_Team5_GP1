using UnityEngine;

public class Trap : MonoBehaviour
{
    [SerializeField] private int contactScoreLoss = 100;
    [SerializeField] private Animator animator;

    private void Start()
    {
        Destroy(gameObject, 6f); // Cleanup trap after 6 seconds
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        animator.SetTrigger("Hit");

        GameManager.instance.RemoveScore(contactScoreLoss);
        CameraShake.Instance.Shake();
        ScreenFlash.Instance.Flash();
        PlayerFlash.Instance.FlashOnHit();
        SoundManager.instance.Play(SoundType.Trap);

        Destroy(gameObject, 0.5f);
    }

    public void isClosed()
    {
        animator.SetBool("isClosed", true);
    }
}
