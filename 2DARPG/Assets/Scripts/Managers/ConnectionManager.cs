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
    public static ConnectionManager _instance; // Singleton
    private string _hostHex;
    [SerializeField] private FishySteamworks.FishySteamworks fishySteamworks;

    public void Awake()
    {
        if (_instance != null) {
            Destroy(_instance);
        }
        _instance = this;
        DontDestroyOnLoad(this);
        
        fishySteamworks.OnClientConnectionState += OnConnectionAttempt;
    }

    

    public void StartHost() 
    {
        var user = UserData.Get();
        _hostHex = user.ToString();

        fishySteamworks.StartConnection(true); // First start server (true)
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
        fishySteamworks.StartConnection(false);
        Debug.Log("Connecting to: " + hostUser.Name + "...");
    }

    private void OnConnectionAttempt(ClientConnectionStateArgs args)
    {
        
    }

    public static string GetHostID()
    {
        return _instance._hostHex;
    }
}
