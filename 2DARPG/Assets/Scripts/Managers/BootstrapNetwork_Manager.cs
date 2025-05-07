using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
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

    private HashSet<string> _clientsLoaded = new HashSet<string>();
    private HashSet<int> _clientsSpawned = new HashSet<int>();
    private Scene? _gameScene;
    private string _gameSceneName = "GameScene";
    private string _mainMenuSceneName = "MainMenu";
    public bool _isLoading = false;
    private bool _isGameSceneLoaded = false;
    private bool _isUnloadingMainMenu = false;

    private void Awake()
    {
        if(Instance != null) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // DontDestroyOnLoad() since this is a network behaviour it sends an error as 
            // network behaviours have to be active
        
        // Use BootstrapManager to activate NetworkManager
        if (Bootstrap_Manager.Instance != null)
        {
            Bootstrap_Manager.Instance.ActivateGameObject("NetworkManager", "BootStrap");
        }
        else
        {
            Debug.LogWarning("BootstrapManager not found! Activating NetworkManager directly.");
            var networkManagerGO = GameObject.Find("NetworkManager");
            if (networkManagerGO != null && !networkManagerGO.activeSelf)
            {
                networkManagerGO.SetActive(true);
                Debug.Log("Activated NetworkManager GameObject.");
            }
        }
        Debug.Log("bootstrapnetwork_manager awaking");
    }

    private bool Initialize()
    {
        var nwm = InstanceFinder.NetworkManager;
        if (nwm == null)
        {
            Debug.LogError("NetworkManager not found. Ensure NetworkManager is active!");
            return false;
        }
        _fishSceneManager = InstanceFinder.SceneManager;
        if (_fishSceneManager == null)
        {
            Debug.LogError("SceneManager not found. Ensure SceneManager is active!");
            return false;
        }
        _respawnPoint = _spawnPoint;

        _fishSceneManager.OnLoadEnd += OnSceneLoadEnd;
        _fishSceneManager.OnClientLoadedStartScenes += OnClientLoadScene;
        nwm.ServerManager.OnRemoteConnectionState += OnRemoteConnectionState;
        Debug.Log("BootstrapNetwork_Manager initialized successfully");
        return true;
    }

    public void StartMultiplayerGame()
    {
        Debug.Log("StartMultiplayer called");
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
            Debug.Log("Activated BootstrapNetwork_Manager gameobject");
        }

        if (_isLoading) return;

        var nwm = InstanceFinder.NetworkManager;
        if (nwm == null)
        {
            Debug.LogError("NetworkManager is null! Ensure Fishnet is initialized!");
            _isLoading = false;
            return;
        }

        if (nwm.IsServerStarted)
        {
            Debug.LogWarning("Server already started");
            _isLoading = false;
            return;
        }

        if (_playerPrefab == null)
        {
            Debug.LogError("Player prefab not assigned in the BootstrapNetworkManager!");
            _isLoading = false;
            return;
        }

        // Validate scene names
        bool gameSceneExists = false;
        bool mainMenuExists = false;
        for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            if (sceneName == _gameSceneName)
                gameSceneExists = true;
            if (sceneName == "MainMenu")
                mainMenuExists = true;
        }
        if (!gameSceneExists)
        {
            Debug.LogError($"Scene {_gameSceneName} not found in Build Settings!");
            _isLoading = false;
            return;
        }
        if (!mainMenuExists)
        {
            Debug.LogError($"Scene MainMenu not found in Build Settings!");
            _isLoading = false;
            return;
        }

        _isLoading = true;
        StartCoroutine(StartMultiplayerGameCoroutine());
    }

    private void SpawnPlayer(NetworkConnection connection)
    {
        var networkManager = InstanceFinder.NetworkManager;
        if (networkManager == null)
        {
            Debug.LogError("NetworkManager is null in SpawnPlayer!");
            return;
        }

        if (_playerPrefab == null)
        {
            Debug.LogError($"Player prefab is null for client {connection.ClientId}!");
            return;
        }

        // Spawn only once per client ID
        if (!_clientsSpawned.Contains(connection.ClientId))
        {
            NetworkObject playerInstance = Instantiate(_playerPrefab, _spawnPoint, Quaternion.identity);
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(playerInstance.gameObject, _gameScene.Value);
            networkManager.ServerManager.Spawn(playerInstance, connection);
            _clientsSpawned.Add(connection.ClientId);
            Debug.Log($"Spawned player for client {connection.ClientId} in {_gameScene.Value.name}.");
        }
        else
        {
            Debug.LogWarning($"Client {connection.ClientId} already spawned, skipping.");
        }

        // Unload MainMenu when all clients (client and server calls) are processed
        int uniqueClients = networkManager.ServerManager.Clients.Count;
        int expectedLoads = uniqueClients * 2; // Client and server calls per client
        Debug.Log($"Checking MainMenu unload: Loaded entries: {_clientsLoaded.Count}, Expected: {expectedLoads}, Unique clients: {uniqueClients}");
        if (!_isUnloadingMainMenu && _clientsLoaded.Count >= expectedLoads)
        {
            _isUnloadingMainMenu = true;
            SceneUnloadData sud = new SceneUnloadData(_mainMenuSceneName);
            Scene mainMenuScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(_mainMenuSceneName);
            Debug.Log($"Before unloading MainMenu: isLoaded: {mainMenuScene.isLoaded}, isValid: {mainMenuScene.IsValid()}");
            _fishSceneManager.UnloadGlobalScenes(sud);
            Debug.Log("Requested unload of MainMenu scene for all clients.");
            mainMenuScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(_mainMenuSceneName);
            Debug.Log($"After unloading MainMenu: isLoaded: {mainMenuScene.isLoaded}, isValid: {mainMenuScene.IsValid()}");
            _clientsLoaded.Clear();
            _clientsSpawned.Clear();
            _isLoading = false;
        }
    }

    private IEnumerator StartMultiplayerGameCoroutine()
    {
        if (!Initialize())
        {
            _isLoading = false;
            yield break;
        }
        var nwm = InstanceFinder.NetworkManager;
        if (nwm == null)
        {
            Debug.LogError("NetworkManager is null AFTER initialization!");
            _isLoading = false;
            yield break;
        }

        _clientsLoaded.Clear();
        _isGameSceneLoaded = false;
        _isUnloadingMainMenu = false;
        ConnectionManager.Instance.StartHost();

        // Wait for host to start (Server and client connections)
        yield return new WaitUntil(() => nwm.IsServerStarted && nwm.IsClientStarted);
        Debug.Log($"Host and client started. Active clients: {nwm.ServerManager.Clients.Count}");
        foreach (var client in nwm.ServerManager.Clients.Values)
            Debug.Log($"Client ID: {client.ClientId}");

        SceneLoadData sld = new SceneLoadData(_gameSceneName);
        sld.Options.AllowStacking = false;

        _fishSceneManager.LoadGlobalScenes(sld);
        Debug.Log($"Loading {_gameSceneName} globally.");

        // Wait for GameScene to load
        float timeout = 10f;
        float startTime = Time.time;
        while (!_isGameSceneLoaded)
        {
            if (Time.time - startTime > timeout)
            {
                Debug.LogError("Timed out waiting for GameScene to load!");
                _isLoading = false;
                yield break;
            }
            yield return null;
        }
        Debug.Log("GameScene load confirmed.");
    }

    private IEnumerator<WaitUntil> WaitForGameScene(NetworkConnection connection, bool isServer)
    {
        string clientKey = $"{connection.ClientId}_{isServer}";
        Debug.Log($"WaitForGameScene started for client {connection.ClientId} (isServer: {isServer}).");

        float timeout = 5f;
        float startTime = Time.time;
        while(!_isGameSceneLoaded || _gameScene == null || !_gameScene.Value.IsValid())
        {
            if (Time.time - startTime > timeout)
            {
                Debug.LogError($"Timed out waiting for GameScene for client {connection.ClientId} (isServer: {isServer})!");
                _clientsLoaded.Remove(clientKey);
                _isLoading = false;
                yield break;
            }
            yield return null;
        }
        Debug.Log($"GameScene now valid for client {connection.ClientId} (isServer: {isServer}).");
        SpawnPlayer(connection);
    }

    private void OnSceneLoadEnd(SceneLoadEndEventArgs args)
    {
        foreach (var scene in args.LoadedScenes)
        {
            Debug.Log($"{scene.name} scene loaded locally.");

            if(scene.name == "GameScene") 
            {
                _gameScene = scene;
                _isGameSceneLoaded = true;
                Debug.Log("Gamescene set and marked as loaded");
            }
        }
        // Log all loaded scenes
        for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
        {
            Scene scene = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
            Debug.Log($"OnSceneLoadEnd: Loaded scene {i}: {scene.name}, isLoaded: {scene.isLoaded}");
        }
    }

    private void OnClientLoadScene(NetworkConnection connection, bool isServer)
    {
        var nwm = InstanceFinder.NetworkManager;
        if (nwm == null || !nwm.IsServerStarted) 
        {
            Debug.LogWarning("NetworkManager null or server not started in OnClientLoadScene.");
            return;
        }

        // Track client and server calls separately
        string clientKey = $"{connection.ClientId}_{isServer}";
        if (_clientsLoaded.Contains(clientKey))
        {
            Debug.Log($"Client {connection.ClientId} (isServer: {isServer}) already processed, skipping. frame: {Time.frameCount}");
            return;
        }

        _clientsLoaded.Add(clientKey);
        Debug.Log($"Client {connection.ClientId} (isServer: {isServer}) loaded scenes, frame: {Time.frameCount}, clientsLoaded: {string.Join(",", _clientsLoaded)}");
        
        // Find GameScene
        if (_gameScene == null || !_gameScene.Value.IsValid())
        {
            Debug.Log($"GameScene not yet loaded for client {connection.ClientId}. Waiting...");
            StartCoroutine(WaitForGameScene(connection, isServer));
            return;
        }

        if (!isServer) // Spawn only for clients
            SpawnPlayer(connection);
    }

    private void OnRemoteConnectionState(NetworkConnection connection, RemoteConnectionStateArgs args)
    {
        if (args.ConnectionState == RemoteConnectionState.Stopped)
        {
            _clientsLoaded.Remove($"{connection.ClientId}_True");
            _clientsLoaded.Remove($"{connection.ClientId}_False");
            _clientsSpawned.Remove(connection.ClientId);
            Debug.Log($"Client {connection.ClientId} disconnected");
        }
    }

    private void OnDestroy()
    {
        if(_fishSceneManager != null)
        {
            _fishSceneManager.OnLoadEnd -= OnSceneLoadEnd;
            _fishSceneManager.OnClientLoadedStartScenes -= OnClientLoadScene;
        }

        var nwm = InstanceFinder.NetworkManager;
        if (nwm != null && nwm.ServerManager != null) {
            nwm.ServerManager.OnRemoteConnectionState -= OnRemoteConnectionState;
        }
    }
}
