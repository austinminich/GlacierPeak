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

    public void LoadMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu", LoadSceneMode.Additive);
    }

    public void UnloadLocalScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
    }

    public void LoadSceneGlobal(string sceneName)
    {
        SceneLoadData sld = new SceneLoadData(sceneName);
        _networkSceneManager.LoadGlobalScenes(sld);
    }

    public void UnloadSceneGlobal(string sceneName)
    {
        SceneUnloadData sld = new SceneUnloadData(sceneName);
        _networkSceneManager.UnloadGlobalScenes(sld);
    }
}
