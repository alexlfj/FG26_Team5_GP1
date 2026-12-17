using UnityEngine;

public class LevelCorner : MonoBehaviour
{
    [Tooltip("Use -90 to turn Left, or 90 to turn Right")]
    [SerializeField] private float turnAngle = 90f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        // Check if the object that touched this trigger has PlayerMovement
        if (other.TryGetComponent(out PlayerMovement player))
        {
            hasTriggered = true;
            player.TurnCorner(turnAngle, transform.position);
        }
    }
}
