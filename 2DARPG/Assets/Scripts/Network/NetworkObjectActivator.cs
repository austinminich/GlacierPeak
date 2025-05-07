using Unity.VisualScripting;
using UnityEngine;

public class NetworkObjectActivator : MonoBehaviour
{
    [SerializeField] private GameObject[] _objectsToActivate;

    private void Awake()
    {
        if (_objectsToActivate != null)
        {
            foreach (GameObject obj in _objectsToActivate)
            {
                if (!obj.activeSelf)
                {
                    obj.SetActive(true);
                    Debug.Log($"{obj.name} activated in scene {obj.scene.name}");
                }
                else {
                    Debug.Log($"{obj.name} is already active in scene {obj.scene.name}");
                }
            }
        }
        else {
            Debug.LogError("The list of objects to activate is null! Check the inspector!");
        }
    }
}
