using UnityEngine;
using UnityEngine.Rendering;

public class UltimateIcon : MonoBehaviour
{
    [SerializeField] private PlayerMeleeCombat player;
    [SerializeField] private Renderer iconSword;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material goldMaterial;
    [SerializeField] private Volume greyVolume;

    private void Update()
    {
        if (player.HasPowerUp)
        {
            iconSword.sharedMaterial = goldMaterial;
            greyVolume.weight = 0f;
        }
        else
        {
            iconSword.sharedMaterial = normalMaterial;
            greyVolume.weight = 1f;
        }
    }
}