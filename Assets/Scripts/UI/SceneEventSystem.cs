using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(EventSystem))]
public class SceneEventSystem : MonoBehaviour
{
    private EventSystem _eventSystem;

    void Awake()
    {
        _eventSystem = GetComponent<EventSystem>();
    }

    void Start()
    {
        // Make this scene's EventSystem the active one instead of the pause menu's
        EventSystem.current = _eventSystem;

        // Select the button set in "First Selected" so the controller has a starting point
        _eventSystem.SetSelectedGameObject(_eventSystem.firstSelectedGameObject);
    }
}