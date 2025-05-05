using System;
using System.Linq;
using FishNet;
using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Object;
using Unity.VisualScripting;
using UnityEngine;

public class BootstrapNetwork_Manager : NetworkBehaviour
{
    public static BootstrapNetwork_Manager Instance;

    private SceneManager _fishSceneManager;

    private void Awake()
    {
        if(Instance != null) {
            Destroy(this);
        }
        Instance = this;
    }

    void Start()
    {
        _fishSceneManager = InstanceFinder.SceneManager;
    }

    public static void ChangeNetworkScene(string sceneName, string[] scenesToClose)
    {
        Instance.CloseScenes(scenesToClose);
        SceneLoadData sld = new SceneLoadData(sceneName);
        
        NetworkConnection[] conns = Instance.ServerManager.Clients.Values.ToArray();
        Instance.SceneManager.LoadConnectionScenes(conns, sld);
        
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
            Debug.Log("Unloading scene: " + sceneName);
            UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
        }
    }
}
