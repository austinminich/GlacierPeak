using System;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Transporting;
using FishNet.Object;
using FishNet.Transporting;
using Unity.Mathematics;
using UnityEngine;

public class MyPlayerSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Vector3 _spawnPoint = Vector3.zero;
    [SerializeField] private Vector3 _respawnPoint;

    public override void OnStartServer()
    {
        base.OnStartClient();
        ServerManager.OnRemoteConnectionState += HandleConnectionState;
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
        ServerManager.OnRemoteConnectionState -= HandleConnectionState;
    }

    private void HandleConnectionState(NetworkConnection connection, RemoteConnectionStateArgs args)
    {
        if (args.ConnectionState == RemoteConnectionState.Started)
        {
            if (connection.FirstObject != null) return; // already has a player

            GameObject player = Instantiate(_playerPrefab, _spawnPoint, Quaternion.identity);
            ServerManager.Spawn(player, connection);
        }
    }

/*
    private void SpawnPlayers() // cant actually spawn the player because in order for the client to be active it needs to own an object (the player itself) which means there will be no valid connections until i already spawn the charactrs
    {
        foreach (NetworkConnection conn in _fishSceneManager.NetworkManager.ServerManager.Clients.Values)
        {
            if (conn == null || !conn.IsValid)
                continue;

            // Prevent double spawning
            if (conn.FirstObject != null)
                continue;

            GameObject player = Instantiate(_playerPrefab, GetSpawnPoint(), Quaternion.identity);
            _fishSceneManager.NetworkManager.ServerManager.Spawn(player, conn);
            Debug.Log($"Spawned player for connection {conn.ClientId}.");
        }
    }
*/
    private Vector3 GetSpawnPoint()
    {
        return Vector3.zero; // TODO
    }
}
