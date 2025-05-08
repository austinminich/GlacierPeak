using System;
using FishNet;
using FishNet.Managing;
using HeathenEngineering.SteamworksIntegration;
using Steamworks;
using UnityEngine;
using API = HeathenEngineering.SteamworksIntegration.API;

// Add achievments and other Heathenengineering stuff here.
public class SteamIntegrationManager : MonoBehaviour
{
    public static SteamIntegrationManager Instance { get; private set; }

    [SerializeField] private FishySteamworks.FishySteamworks _fishySteamworks;
    private NetworkManager _networkManager;
    private LobbyManager _lobbyManager;
    private LobbyData _selectedLobby;
    private NetworkGameManager _hostGame;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        _lobbyManager = GetComponent<LobbyManager>();
        _networkManager = InstanceFinder.NetworkManager;
    }

    void Start()
    {
        if (_lobbyManager == null) {
            Debug.LogError($"{this.name} failed to intialize LobbyManager");
        }

        if (_fishySteamworks == null)
        {
            Debug.LogError($"{this.name} doesn't have FishySteamworks assigned in the inspector!");
        }

        if (_networkManager == null) {
            Debug.LogError($"{this.name} FishNet NetworkManager instance cannot be found!");
        }

        _lobbyManager.evtCreated.AddListener(OnLobbyCreated);
        _lobbyManager.evtEnterSuccess.AddListener(OnLobbyEntered);
        _lobbyManager.evtEnterFailed.AddListener(OnLobbyEnterFailed);
        _lobbyManager.evtGameCreated.AddListener(LobbyGameServerEvent);

        _hostGame = GameObject.FindObjectsByType<NetworkGameManager>(FindObjectsSortMode.None)[0];
        if (_hostGame == null) {
            Debug.LogError($"{this.name} could not find HostGame object!");
        }
    }

    public void CreateLobby(int maxPlayers = 4)
    {
        Debug.Log("Creating steam lobby...");
        var user = API.User.Client.Id; // cSteamId
        Debug.Log($"Lobby host cSteamId: {user}");

        string lobbyName = user.Name + "'s lobby";
        _lobbyManager.createArguments.name = lobbyName;
        _lobbyManager.createArguments.type = ELobbyType.k_ELobbyTypeFriendsOnly;

        MetadataTempalate scene = new();
        scene.key = "scene";
        scene.value = "GameScene";

        _lobbyManager.createArguments.metadata.Add(scene);
        _lobbyManager.Create();
    }

    public void StartGame()
    {
        Debug.Log($"{this.name} StartGame called.");
        if (_selectedLobby != null)
        {
            // Active lobby
            Debug.Log($"{this.name} StartGame: lobby detected and active.");
            
            if (_selectedLobby.IsOwner)
            {
                Debug.Log("host attempting to start game");
                // I am host so start game
                if (_hostGame)
                {
                    _hostGame.StartHostingGame(_selectedLobby);
                }
            }
            else Debug.LogWarning("Not the owner attempted to start game");
        } else { 
            Debug.LogError($"{this.name} _selectedLobby is null!"); 
        }
    }

    public void LobbyGameServerEvent(LobbyGameServer lobbyGameServer)
    {
        // Everyone in the lobby gets this message including the player hosting the game

        if (_selectedLobby != null)
        {
            // Get the steam id of host to connect to
            string hostId = lobbyGameServer.id.ToString();
            // CONNECT PLS
            Debug.Log($"Connecting to {hostId}");
            _networkManager.ClientManager.StartConnection(hostId);
        }
    }

    private void OnLobbyCreated(LobbyData lobby)
    {
        Debug.Log("Lobby created");

        if(lobby.IsOwner)
        {
            lobby.IsReady = true;
            _selectedLobby = lobby;
            StartGame();
        }
    }

    private void OnLobbyEntered(LobbyData lobby)
    {
        Debug.Log("Entered lobby");
        _selectedLobby = lobby;

    }

    private void OnLobbyEnterFailed(EChatRoomEnterResponse arg0)
    {
        Debug.LogWarning("Failed to enter lobby");
    }

    private void OnApplicationQuit()
    {
        if(SteamAPI.IsSteamRunning())
        {
            #if !UNITY_EDITOR
                SteamAPI.Shutdown();
            #endif
        }
    }
}
