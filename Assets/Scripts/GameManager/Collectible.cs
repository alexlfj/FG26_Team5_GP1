using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private int _points;
    [SerializeField] private GameObject _pickupVfxPrefab;
    [SerializeField] private float _vfxLifetime = 1f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddScore(_points);
            SoundManager.instance.Play(SoundType.Pickup);

            if (_pickupVfxPrefab != null)
            {
                GameObject vfx = Instantiate(_pickupVfxPrefab, transform.position,
                                             _pickupVfxPrefab.transform.rotation);
                Destroy(vfx, _vfxLifetime);
            }

            Destroy(gameObject);
        }
    }
}