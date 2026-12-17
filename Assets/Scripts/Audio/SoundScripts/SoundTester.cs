using UnityEngine;
using UnityEngine.InputSystem;

public class SoundTester : MonoBehaviour
{

    void Update()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            SoundManager.instance.Play(SoundType.Attack);
        }

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            SoundManager.instance.Play(SoundType.LaneSwitch);
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            SoundManager.instance.StartRunning();
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            SoundManager.instance.StopRunning();
        }

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            SoundManager.instance.Play(SoundType.SpecialAttack);
        }
    }
}