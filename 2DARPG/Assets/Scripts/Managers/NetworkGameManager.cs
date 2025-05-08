using System;
using System.Collections.Generic;
using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Object;
using FishNet.Transporting;
using HeathenEngineering.SteamworksIntegration;
using UnityEngine;
using UnityEngine.UIElements;

public class NetworkGameManager : MonoBehaviour
{
    public NetworkGameManager Instance { get; private set; }

    [SerializeField] private GameObject _playerPrefab;
    private NetworkManager _networkManager;
    private string _sceneName;
    private Transform[] _spawnLocations;
    private List<NetworkObject> _spawnedNetworkObjs;

    private UserData _hostUser;
    private int _spawnIndex = 0;
    private int _expectedNumberofPlayers, _connectedNumberofPlayers;
    private int _clientCount = 0;

    private List<NetworkConnection> _connectedClients;
    //private GamePlayers _gamePlayers;

    private bool _gameStarted = false;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        _networkManager = InstanceFinder.NetworkManager;
        //gameplayers = Gameplayers.instance;

        if (_networkManager == null) Debug.LogError($"{this.name} couldn't find FishNet NetworkManager!");
        
        _networkManager.ServerManager.OnServerConnectionState += ServerManager_OnServerConnectionState;
        _networkManager.ServerManager.OnRemoteConnectionState += ServerManager_OnRemoteConnectionState;

        _networkManager.SceneManager.OnClientLoadedStartScenes += SceneManager_OnClientLoadedStartScenes;
        _networkManager.SceneManager.OnClientPresenceChangeEnd += SceneManager_OnClientPresenceChangeEnd;

        _spawnedNetworkObjs = new List<NetworkObject>();
        _connectedClients = new List<NetworkConnection>();
        Debug.Log("Initiated server");

    }

    void Update()
    {
        
    }

    public void StartHostingGame(LobbyData lobby)
    {
        _hostUser = lobby.Owner.user;
        _connectedNumberofPlayers = 0;
        _expectedNumberofPlayers = lobby.MemberCount;

        if (lobby != null && _networkManager != null)
        {
            Dictionary<string, string> lobbyMetaData = lobby.GetMetadata();

            _sceneName = lobbyMetaData["scene"];
            Debug.Log($"Storing Scene name: {_sceneName}");

            
            
            _networkManager.ServerManager.StartConnection();

            // Need to tell connected clients where to connect to
            var user = HeathenEngineering.SteamworksIntegration.API.User.Client.Id;
            lobby.SetGameServer(user.id);
        }
    }

    public void StopHostingGame(UserData host)
    {
        if(DoesUserHostTheGame(host))
        {
            if (_networkManager != null)
            {
                // Remove all game players this is the class tracking all players and their connections to the match.
                // Send chat msg to server
                StartCoroutine(StopGameAfterTime(5f));
            }
            else { Debug.LogError($"{this.name}.StopHostingGame: network manager not found!"); }
        }
        else { Debug.LogError($"{this.name}.StopHostingGame: someone who is not the host tried to end the game."); }
    }

    public void FindSpawns(string sceneName)
    {
        Debug.Log("Finding potential spawns for player...");
        GameObject[] spawners = GameObject.FindGameObjectsWithTag("Respawn");
        _spawnLocations = new Transform[spawners.Length];

        for (int i = 0; i < spawners.Length; i++)
        {
            _spawnLocations[i] = spawners[i].transform;
        }
    }

    IEnumerator<WaitForSeconds> StopGameAfterTime(float time)
    {
        yield return new WaitForSeconds(time - 1f);
        // Send another chat msg 'shutting down now'
        yield return new WaitForSeconds(1f);

        Debug.Log("Server Unloading scene");
        SceneUnloadData sud = new(_sceneName);
        _networkManager.SceneManager.UnloadGlobalScenes(sud);

        yield return null;
        _gameStarted = false;
    }

    private void SceneManager_OnClientPresenceChangeEnd(ClientPresenceChangeEventArgs obj)
    {
        if (!obj.Added) {
            Debug.Log($"Client has unloaded scene {obj.Scene.name}");
        } else {
            Debug.Log($"Client has loaded scene {obj.Scene.name}");
        }
    }

    private void SceneManager_OnClientLoadedStartScenes(NetworkConnection connection, bool isServer)
    {
        Debug.Log("SceneManager_OnClientLoadedStartScenes called");
        if (!isServer) return;

        Debug.Log("SceneManager_OnClientLoadedStartScenes running on server...");

        _connectedClients.Add(connection);
        _connectedNumberofPlayers++;

        if (_playerPrefab == null)
        {
            Debug.LogWarning($"Player prefab is empty and cannot be spawned for connection {connection.ClientId}");
            return;
        }

        FindSpawns(_sceneName); // Populates _spawnLocations

        Vector3 pos;
        Quaternion rotation = Quaternion.identity;

        if (_spawnLocations.Length > 0)
        {
            pos = _spawnLocations[_spawnIndex].position;
            _spawnIndex++;
            if (_spawnIndex >= _spawnLocations.Length) _spawnIndex = 0;
        }
        else{
            pos = _playerPrefab.transform.position;
        }

        Debug.Log("Server spawning player");
        NetworkObject player = _networkManager.GetPooledInstantiated(_playerPrefab, true);
        player.transform.SetPositionAndRotation(pos, rotation);
        _networkManager.ServerManager.Spawn(player, connection);
        _spawnedNetworkObjs.Add(player); // in order to keep track of all game objects on the server's end.
    }

    private void ServerManager_OnServerConnectionState(ServerConnectionStateArgs obj)
    {
        if (obj.ConnectionState == LocalConnectionState.Starting) {
            Debug.Log("Server starting");
        }
        if (obj.ConnectionState == LocalConnectionState.Stopped) {
            Debug.Log("Server stopped");
        }   
        // When server starts load online scene as global. Since this is a global scene, clients will automatically join when connecting
        else if (obj.ConnectionState == LocalConnectionState.Started)
        {
            Debug.Log("Server connection state: Started");

            // Now load global scene where the game is player. Optional: grab dynamic scene name from lobby meta data
            Debug.Log($"{this.name}.ServerManager_OnServerConnectionState: Loading scene '{_sceneName}'");
            
            SceneLoadData sld = new(_sceneName);
            sld.Options.AllowStacking = false;
            sld.ReplaceScenes = ReplaceOption.All;

            Debug.Log($"{this.name}.ServerManager_OnServerConnectionState: Now load the global map...");
            _networkManager.SceneManager.LoadGlobalScenes(sld);
        }
        else if (obj.ConnectionState == LocalConnectionState.Stopping) {
            Debug.Log("Server stopping");
        }
    }

    private void ServerManager_OnRemoteConnectionState(NetworkConnection connection, RemoteConnectionStateArgs obj)
    {
        if (obj.ConnectionState == RemoteConnectionState.Started)
        {
            // Client JUST connected
            _clientCount++;
            Debug.Log($"{this.name}.ServerManager_OnRemoteConnectionState: Connection detected. ClientCount: {_clientCount}");
        }
        else if (obj.ConnectionState == RemoteConnectionState.Stopped)
        {
            // A client JUST disconnected.
            _clientCount--;
            Debug.Log($"{this.name}.ServerManager_OnRemoteConnectionState: Disconnect detected. ClientCount: {_clientCount}");
            
            if (_clientCount == 0)
            {
                // When the last client disconnects we can safely stop the server
                Debug.LogWarning($"Client count reached 0. Stopping server connection");

                _networkManager.ServerManager.StopConnection(true);
            }
        }
    }

    public bool DoesUserHostTheGame(UserData user) => _hostUser == user;

    private void OnDestroy()
    {
        _networkManager.ServerManager.OnServerConnectionState -= ServerManager_OnServerConnectionState;
        _networkManager.ServerManager.OnRemoteConnectionState -= ServerManager_OnRemoteConnectionState;

        _networkManager.SceneManager.OnClientLoadedStartScenes -= SceneManager_OnClientLoadedStartScenes;
        _networkManager.SceneManager.OnClientPresenceChangeEnd -= SceneManager_OnClientPresenceChangeEnd;
    }
}
