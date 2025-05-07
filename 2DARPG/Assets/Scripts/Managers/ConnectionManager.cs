using System;
using FishNet.Managing;
using FishNet.Transporting;
using HeathenEngineering.SteamworksIntegration;
using HeathenEngineering.SteamworksIntegration.API;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ConnectionManager : MonoBehaviour
{
    public static ConnectionManager Instance; // Singleton
    private string _hostHex;
    [SerializeField] private FishySteamworks.FishySteamworks fishySteamworks;
    private bool _isServerStarted, _isClientStarted, _isStartingServer;

    public bool IsHostReady => _isServerStarted && _isClientStarted;

    public void Awake()
    {
        if (Instance != null) {
            Destroy(Instance);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        fishySteamworks.OnClientConnectionState += OnConnectionAttempt;
    }

    

    public void StartHost() 
    {
        var user = UserData.Get();
        if (user == null)
        {
            Debug.LogError("Invalid user data for host");
        }
        _hostHex = user.ToString();
        _isServerStarted = false;
        _isClientStarted = false;
        _isStartingServer = true;

        fishySteamworks.StartConnection(true); // First start server (true)
        _isStartingServer = false;
        fishySteamworks.StartConnection(false); // then connect as client
    }

    public void StartConnection(TMP_InputField connectionHex)
    {
        _hostHex = connectionHex.text;
        var hostUser = UserData.Get(_hostHex);

        if (!hostUser.IsValid)
        {
            Debug.LogError("Hostuser is not a valid person.");
            return;
        }

        fishySteamworks.SetClientAddress(hostUser.id.ToString());
        _isStartingServer = false; // Client connection
        fishySteamworks.StartConnection(false);
        Debug.Log($"Connecting to: {hostUser.Name}...");
    }

    private void OnConnectionAttempt(ClientConnectionStateArgs args)
    {
        if (args.ConnectionState == LocalConnectionState.Started) 
        {
            if (_isStartingServer)
            {
                _isServerStarted = true;
                Debug.Log("Server connection started");
            }
            else {
                _isClientStarted = true;
                Debug.Log("Client connection started");
            }
        }
        else if (args.ConnectionState == LocalConnectionState.Stopped)
        {
            if (_isStartingServer)
                _isServerStarted = false;
            else
                _isServerStarted = true;
            Debug.Log($"{(_isStartingServer ? "Server" : "Client")} connection stopped.");
        }
    }

    public static string GetHostID()
    {
        return Instance._hostHex;
    }

    private void OnDestroy()
    {
        if (fishySteamworks != null)
            fishySteamworks.OnClientConnectionState -= OnConnectionAttempt;
    }
}
