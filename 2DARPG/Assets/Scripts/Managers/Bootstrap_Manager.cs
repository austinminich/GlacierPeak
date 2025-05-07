using System.Threading.Tasks;
using FishNet;
using FishNet.Managing;
using FishNet.Managing.Scened;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap_Manager : MonoBehaviour
{
    public static Bootstrap_Manager Instance { get; private set; }
    private FishNet.Managing.Scened.SceneManager _networkSceneManager;

    [Header("Spawn Locations")]
    [SerializeField] private Vector3 _spawnPoint = Vector3.zero;
    [SerializeField] private Vector3 _respawnPoint;

    private void Awake()
    {
        if (Instance != null) {
            Destroy(this);
        }
        Instance = this;
        DontDestroyOnLoad(this);
    }

    public void Start()
    {
        _networkSceneManager = InstanceFinder.SceneManager;
    }

    public bool ActivateGameObject(string objectName, string sceneName = null)
    {
        bool sceneFound = false;
        // if sceneName is provided search said scene otherwise we have to search all loaded scenes
        if (!string.IsNullOrEmpty(sceneName))
        {
            Scene scene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(sceneName);
            if (!scene.IsValid())
            {
                sceneFound = true;
                GameObject[] rootObjects = scene.GetRootGameObjects();
                foreach (var obj in rootObjects)
                {
                    if (obj.name == objectName && !obj.activeSelf)
                    {
                        obj.SetActive(true);
                        Debug.Log($"Activated {objectName} in scene {sceneName}");
                        return true;
                    }
                }
                if (sceneFound)
                {
                    Debug.LogWarning($"Scene {sceneName} was found but the object {objectName} was NOT found in that scene.");
                }
            }
        }
        
        // Search all loaded scenes since no specifc scane was given
        for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
        {
            Scene scene = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;
            
            GameObject[] rootObjects = scene.GetRootGameObjects();
            foreach (var go in rootObjects)
            {
                if (go.name == objectName)
                {
                    if (!go.activeSelf)
                    {
                        go.SetActive(true);
                        Debug.Log($"Activated {objectName} in scene {scene.name}.");
                    }
                    return true;
                }
            }
        }

        Debug.LogError($"GameObject {objectName} not found in any loaded scene!");
        return false;
    }

    public void LoadMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu", LoadSceneMode.Additive);
    }

    public void UnloadLocalScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
    }
    
    
}
