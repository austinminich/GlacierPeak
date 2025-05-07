using System;
using System.Data;
using FishNet;
using FishNet.Managing;
using FishNet.Transporting;
using HeathenEngineering.SteamworksIntegration;
using Steamworks;
using UnityEngine;

public class NetworkConnectionManager : MonoBehaviour
{
    public static NetworkConnectionManager Instance { get; private set; }
    [SerializeField] private FishySteamworks.FishySteamworks _fishySteamworks;
    private NetworkManager _networkManager;
    private LobbyData? _currentLobby;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        _networkManager = InstanceFinder.SceneManager.NetworkManager;
        _fishySteamworks.OnClientConnectionState += OnClientConnectionState;
    }

    public void StartHost(string ownerSteamId)
    {
        _fishySteamworks.StartConnection(true); // a server connection
        Debug.Log($"Starting host connection for owner: {ownerSteamId}");
    }

    public void StartClient(string ownerSteamid)
    {
        _fishySteamworks.SetClientAddress(ownerSteamid);
        _fishySteamworks.StartConnection(false); // not a server connection
        Debug.Log($"Starting client connection to owner: {ownerSteamid}");
    }

    private void OnClientConnectionState(ClientConnectionStateArgs args)
    {
        if (args.ConnectionState == LocalConnectionState.Started)
        {
            NetworkLobbyManager.Instance.OnClientConnected(_networkManager.ClientManager.Connection);
            //Debug.Log($"Client connection started: {args.Connection.ClientId}");
        }
        else if (args.ConnectionState == LocalConnectionState.Stopped)
        {
            //NetworkLobbyManager.Instance.OnClientDisconnected(args.ConnectionState.)
            //NetworkPlayerManager.Instance.OnClientDisconnected(args.ConnectionState.clientId)
            //Debug.Log($"Client {args.Connection.ClientId} disconnected");
        }
    }

    private void OnDestroy()
    {
        if (_fishySteamworks != null) {
            _fishySteamworks.OnClientConnectionState -= OnClientConnectionState;
        }

        if (Instance == this) {
            Instance = null;
        }
    }
}
