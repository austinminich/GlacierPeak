using System;
using System.Collections.Generic;
using FishNet;
using FishNet.CodeGenerating;
using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using HeathenEngineering.SteamworksIntegration;
using Steamworks;
using TMPro;
using UnityEngine;

public class NetworkLobbyManager : NetworkBehaviour
{
    public static NetworkLobbyManager Instance { get; private set; }

    [SerializeField] private NetworkObject[] _playerPrefabs; // prefabs for each 'class'
    [SerializeField] private HeathenEngineering.SteamworksIntegration.LobbyManager _lobbyManager;
    private LobbyData? _currentLobby;
    private Dictionary<int, int> _characterChoices = new Dictionary<int, int>();
    [AllowMutableSyncType] private SyncList<int> _connectedClients = new SyncList<int>();
    private SceneManager _fishSceneManager;
    private bool _isGameSceneLoaded = false;

    private void Awake()
    {
        gameObject.SetActive(true);
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        //DontDestroyOnLoad(this);
        _fishSceneManager = InstanceFinder.NetworkManager.SceneManager;
    }

    private void Start()
    {
        _lobbyManager.evtCreated.AddListener(OnLobbyCreated);
        _lobbyManager.evtEnterSuccess.AddListener(OnLobbyEntered);
        _lobbyManager.evtEnterFailed.AddListener(OnLobbyEnterFailed);
    }

    public void CreateLobby(int maxPlayers = 4)
    {
        _lobbyManager.Create(ELobbyType.k_ELobbyTypeFriendsOnly, maxPlayers);
        Debug.Log("Creating steam lobby...");
    }

    public void JoinLobby(string lobbyId)
    {
        if(!ulong.TryParse(lobbyId, out ulong steamId))
        {
            Debug.LogError($"Invalid lobby id format: {lobbyId}");
            return;
        }
        CSteamID cSteamID = new(steamId);
        _lobbyManager.Join(cSteamID);
        Debug.Log($"Joining Steam Lobby: {lobbyId}");
        
    }

    private void OnLobbyCreated(LobbyData lobby)
    {
        _currentLobby = lobby;
        NetworkConnectionManager.Instance.StartHost(lobby.Owner.user.SteamId.ToString());
        Debug.Log($"Joined Steam lobby: {lobby.HexId}");
    }

    private void OnLobbyEntered(LobbyData lobby)
    {
        _currentLobby = lobby;
        NetworkConnectionManager.Instance.StartClient(lobby.Owner.user.SteamId.ToString());
        Debug.Log($"Joined Steam lobby: {lobby.HexId}");
    }

    private void OnLobbyEnterFailed(EChatRoomEnterResponse response)
    {
        Debug.LogError($"Failed to join Steam lobby: {response}");
        if (MainMenu_Controller.Instance != null)
            MainMenu_Controller.Instance.UpdateLobbyUI($"Failed to join lobby: {response}");
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        LoadGameScene();
    }

    public void OnClientConnected(NetworkConnection connection)
    {
        if (!_connectedClients.Contains(connection.ClientId))
        {
            _connectedClients.Add(connection.ClientId);
            _characterChoices[connection.ClientId] = 0; // 0th character type (Default)
            UpdateLobbyUI();
            Debug.Log($"Client {connection.ClientId} joined lobby");
        }
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void SelectCharacterServerRpc(int characterIndex, NetworkConnection connection = null)
    {
        _characterChoices[connection.ClientId] = characterIndex;
        Debug.Log($"Client {connection.ClientId} selected character: {characterIndex}");

        if (UnityEngine.SceneManagement.SceneManager.GetSceneByName("MainMenu").IsValid())
        {
            UnloadMainMenu(connection);
        }
    }

    [ObserversRpc]
    private void UpdateLobbyUIObserversRpc()
    {
        UpdateLobbyUI();
    }

    private void UpdateLobbyUI()
    {
        string status = $"Lobby: {string.Join(", ", _connectedClients)}";
        if (MainMenu_Controller.Instance != null)
        {
            MainMenu_Controller.Instance.UpdateLobbyUI(status);
        }
        Debug.Log(status);
    }

    private void LoadGameScene()
    {
        SceneLoadData sld = new("GameScene");
        sld.Options.AllowStacking = true;
        _fishSceneManager.LoadGlobalScenes(sld);
        _fishSceneManager.OnLoadEnd += OnGameSceneLoaded;
        Debug.Log("Loading GameScene");
    }

    private void OnGameSceneLoaded(SceneLoadEndEventArgs args)
    {
        foreach (var scene in args.LoadedScenes)
        {
            if (scene.name == "GameScene")
            {
                _isGameSceneLoaded = true;
                _fishSceneManager.OnLoadEnd -= OnGameSceneLoaded;
                Debug.Log("GameScene Loaded");
            }
        }
    }

    private void UnloadMainMenu(NetworkConnection connection)
    {
        SceneUnloadData sud = new("MainMenu");
        _fishSceneManager.UnloadConnectionScenes(connection, sud);
        Debug.Log($"Unloading MainMenu for client {connection.ClientId}");
    }

    public void ReturnToMainMenu()
    {
        SceneLoadData sld = new("MainMenu");
        sld.Options.AllowStacking = true;
        _fishSceneManager.LoadGlobalScenes(sld);
        SceneUnloadData sud = new("GameScene");
        _fishSceneManager.UnloadGlobalScenes(sud);
        _characterChoices.Clear();
        _connectedClients.Clear();
        _isGameSceneLoaded = false;
        Debug.Log("Returning to MainMenu");
    }

    public NetworkObject GetPlayerPrefab(int clientId)
    {
        return _playerPrefabs[_characterChoices[clientId]];
    }

    public void OnClientDisconnected(int clientId)
    {
        _characterChoices.Remove(clientId);
        _connectedClients.Remove(clientId);
        UpdateLobbyUI();
        Debug.Log($"Client {clientId} left lobby.");
    }

    private void OnDestroy()
    {
        if (_lobbyManager != null)
        {
            _lobbyManager.evtCreated.RemoveListener(OnLobbyCreated);
            _lobbyManager.evtEnterSuccess.RemoveListener(OnLobbyEntered);
            _lobbyManager.evtEnterFailed.RemoveListener(OnLobbyEnterFailed);
        }
        if (Instance == this)
            Instance = null;
    }
}
