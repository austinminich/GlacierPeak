using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FishNet;
using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Object;
using FishNet.Transporting;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapNetwork_Manager : NetworkBehaviour
{
    public static BootstrapNetwork_Manager Instance;

    private FishNet.Managing.Scened.SceneManager _fishSceneManager;

    [SerializeField] private NetworkObject _playerPrefab;
    [SerializeField] private Vector3 _spawnPoint = Vector3.zero;
    [SerializeField] private Vector3 _respawnPoint;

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
        _respawnPoint = _spawnPoint;
    }

    public override void OnStartServer()
    {
        base.OnStartClient();
        NetworkManager.SceneManager.OnLoadEnd += HandleTransitionedScenes;
    }
    public override void OnStopServer()
    {
        base.OnStopServer();
        NetworkManager.SceneManager.OnLoadEnd -= HandleTransitionedScenes;
    }

    private void HandleTransitionedScenes(SceneLoadEndEventArgs args)
    {
        if (!IsServer) return;

        foreach (NetworkConnection connection in ServerManager.Clients.Values)
        {
            if (connection.FirstObject != null) continue;
            NetworkObject playerInstance = Instantiate(_playerPrefab);
            Scene newScene = args.LoadedScenes[args.LoadedScenes.Length - 1];
            SceneUnloadData sld = new SceneUnloadData(newScene);
            //SceneManager.MoveObjectToScene(playerInstance.gameObject, newScene);
            ServerManager.Spawn(playerInstance, connection);
            SceneManager.UnloadConnectionScenes(connection, sld);
        }
    }

    public void ChangeNetworkScene(string sceneName, string[] scenesToClose)
    {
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

    public void StartMultiplayerGame()
    {
        ConnectionManager._instance.StartHost(); // starts host and client

        string[] scenesToClose = new string[] { "MainMenu" };
        ChangeNetworkScene("GameScene", scenesToClose);
    }
}
