using System;
using FishNet;
using FishNet.CodeGenerating;
using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.InputSystem;

public class NetworkPlayerManager : NetworkBehaviour
{
    public static NetworkPlayerManager Instance { get; private set; }
    [AllowMutableSyncType] private SyncList<int> _spawnedClients = new();
    [SerializeField] private Vector3 _spawnPoint = Vector3.zero;
    private SceneManager _sceneManager;

    private void Awake()
    {
        gameObject.SetActive(true);
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // DontDestroyOnLoad();
        _sceneManager = InstanceFinder.NetworkManager.SceneManager;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SpawnPlayerServerRpc(NetworkConnection conn = null)
    {
        SpawnPlayer(conn);
    }

    private void SpawnPlayer(NetworkConnection conn)
    {
        if (_spawnedClients.Contains(conn.ClientId))
        {
            Debug.Log($"Client {conn.ClientId} already spawned, skipping.");
            return;
        }

        var gameScene = UnityEngine.SceneManagement.SceneManager.GetSceneByName("GameScene");
        if (!gameScene.IsValid())
        {
            Debug.LogWarning($"GameScene not loaded for client {conn.ClientId}, cannot spawn player");
            return;
        }

        NetworkObject prefab = NetworkLobbyManager.Instance.GetPlayerPrefab(conn.ClientId);
        NetworkObject player = Instantiate(prefab, _spawnPoint, Quaternion.identity);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(player.gameObject, gameScene);
        _sceneManager.NetworkManager.ServerManager.Spawn(player, conn);
        _spawnedClients.Add(conn.ClientId);
        Debug.Log($"Spawned palyer for client {conn.ClientId} in GameScene");

        var playerInput = player.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            playerInput.SwitchCurrentControlScheme("Keyboard&Mouse", UnityEngine.InputSystem.Keyboard.current);
            Debug.Log($"Assigned Keyboard&Mouse to player for client {conn.ClientId}");
        }
    }

    public void OnClientDisconnected(int clientId)
    {
        _spawnedClients.Remove(clientId);
        Debug.Log($"Removed spawned client {clientId}");
    }
}
