using UnityEngine;
    using System.Collections.Generic;

public class PlatformVisuals : MonoBehaviour
{
    public enum Theme { Level1, Level2 }

    [SerializeField] Theme theme;
    [SerializeField] List<GameObject> level1Visuals = new();
    [SerializeField] List<GameObject> level2Visuals = new();

    void Awake() => Apply();
    void OnValidate() => Apply(); // preview in the editor

    void Apply()
    {
        SetAll(level1Visuals, theme == Theme.Level1);
        SetAll(level2Visuals, theme == Theme.Level2);
    }

    void SetAll(List<GameObject> visuals, bool active)
    {
        foreach (var visual in visuals)
        {
            if (visual) visual.SetActive(active);
        }
    }
}