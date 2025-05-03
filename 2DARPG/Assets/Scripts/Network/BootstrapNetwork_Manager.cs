using System.Linq;
using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Object;
using Unity.VisualScripting;
using UnityEngine;

public class BootstrapNetwork_Manager : NetworkBehaviour
{
    private static BootstrapNetwork_Manager _instance;

    private void Awake()
    {
        if(_instance != null) {
            Destroy(this);
        }
        _instance = this;
    }

    public static void ChangeNetworkScene(string sceneName, string[] scenesToClose)
    {
        _instance.CloseScenes(scenesToClose);
        SceneLoadData sld = new SceneLoadData(sceneName);
        NetworkConnection[] conns = _instance.ServerManager.Clients.Values.ToArray();
        _instance.SceneManager.LoadConnectionScenes(conns, sld);
    }

    [ServerRpc(RequireOwnership = false)]
    void CloseScenes(string[] scenes)
    {
        CloseScenesObserver(scenes);
    }

    [ObserversRpc]
    void CloseScenesObserver(string[] scenes)
    {
        foreach (var sceneName in scenes)
        {
            UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
        }
    }
}
