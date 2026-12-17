using UnityEngine;

public class FinishLine : MonoBehaviour
{
   
    [SerializeField] GameObject confetti; // disabled object in the scene

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            confetti.SetActive(true);
    }
}