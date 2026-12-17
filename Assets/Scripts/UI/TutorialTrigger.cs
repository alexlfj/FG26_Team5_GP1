using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.VisualScripting;


public enum TutorialType
{
    MoveLeft,
    MoveRight,
    Button
}


public class TutorialTrigger : MonoBehaviour
{

    [SerializeField] private GameObject _uiCanvas;

    [SerializeField] private InputActionReference _closeAction;
    
    [SerializeField] private TutorialType _tutorialType;

    [SerializeField] private float _lockoutTimer = 1.5f;
    
    private bool _isTutorialTriggered;
    
    private bool _isInputLocked;
    
    private bool _isGamePaused;
    
    private PlayerMovement _playerMovement;
    private PlayerMeleeCombat _playerMeleeCombat;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerMovement = other.gameObject.GetComponent<PlayerMovement>();
            _playerMeleeCombat = other.gameObject.GetComponent<PlayerMeleeCombat>();
            
            _uiCanvas.SetActive(true);
            Time.timeScale = 0.0f;
            _isTutorialTriggered = true;
            
            StartCoroutine(LockOutInput(_lockoutTimer));
        }
        

    }

    private void Update()
    {
        _isGamePaused = PauseMenu.instance.IsPaused;
        
        if (IsDone() && _isTutorialTriggered && !_isInputLocked && !_isGamePaused)
        {
            _uiCanvas.SetActive(false);
            Time.timeScale = 1;
            _isTutorialTriggered = false;
            
            StopCoroutine(LockOutInput(_lockoutTimer));
            
            _playerMeleeCombat.EnableControls();
            _playerMovement.EnableControls();
        }
    }

    private bool IsDone()
    {
        switch (_tutorialType)
        {
            case TutorialType.MoveLeft:
                return _closeAction.action.ReadValue<Vector2>().x < 0;
            
            case TutorialType.MoveRight:
                return _closeAction.action.ReadValue<Vector2>().x > 0;
            
            case TutorialType.Button:
                return _closeAction.action.ReadValue<float>() > 0;
        }

        return false;
    }

    private IEnumerator LockOutInput(float t)
    {
        _isInputLocked = true;
        _playerMeleeCombat.DisableControls();
        _playerMovement.DisableControls();
        
        yield return new WaitForSecondsRealtime(t);
        
        _isInputLocked = false;
    }
}
