using UnityEngine;

public class AwakeToggle : MonoBehaviour
{
    public GameObject[] targets;

    private void Awake()
    {
        foreach (var target in targets)
        {
            target.SetActive(!target.activeSelf);
        }
    }
}