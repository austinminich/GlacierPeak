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

public class HostGame : MonoBehaviour
{
    [SerializeField] private GameObject _playerPrefab;
    private NetworkManager _networkManager;
    private LobbyData _selectedLobby;
    private string _sceneName;
    private Transform[] _spawnLocations;

    private int _spawnIndex = 0;

    void Start()
    {
        _networkManager = InstanceFinder.NetworkManager;

        if (_networkManager == null) Debug.LogError($"{this.name} couldn't find FishNet NetworkManager!");

    }

    public void StartHostingGame(LobbyData lobby)
    {
        if (lobby != null && _networkManager != null)
        {
            Dictionary<string, string> lobbyMetaData = lobby.GetMetadata();

            _sceneName = lobbyMetaData["scene"];
            Debug.Log($"Storing Scene name: {_sceneName}");

            _networkManager.ServerManager.OnServerConnectionState += ServerManager_OnServerConnectionState;
            _networkManager.SceneManager.OnClientLoadedStartScenes += SceneManager_OnClientLoadedStartScenes;
            _networkManager.ServerManager.StartConnection();

            // Need to tell connected clients where to connect to
            var user = HeathenEngineering.SteamworksIntegration.API.User.Client.Id;
            lobby.SetGameServer(user.id);
        }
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

    private void SceneManager_OnClientLoadedStartScenes(NetworkConnection connection, bool isServer)
    {
        Debug.Log("SceneManager_OnClientLoadedStartScenes called");

        if (!isServer) return;
        Debug.Log("SceneManager_OnClientLoadedStartScenes running on server...");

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

        NetworkObject player = _networkManager.GetPooledInstantiated(_playerPrefab, true);
        player.transform.SetPositionAndRotation(pos, rotation);
        _networkManager.ServerManager.Spawn(player, connection);
    }

    private void ServerManager_OnServerConnectionState(ServerConnectionStateArgs obj)
    {
        // When server starts load online scene as global. Since this is a global scene, clients will automatically join when connecting
        if (obj.ConnectionState == LocalConnectionState.Started)
        {
            Debug.Log("Server connection state: Started");

            // Now load global scene where the game is player. Optional: grab dynamic scene name from lobby meta data
            Debug.Log($"Loading scene: {_sceneName}");
            SceneLoadData sld = new(_sceneName);
            sld.Options.AllowStacking = false;
            sld.ReplaceScenes = ReplaceOption.All;

            Debug.Log("Now load the global map...");
            _networkManager.SceneManager.LoadGlobalScenes(sld);
        }
    }
}
