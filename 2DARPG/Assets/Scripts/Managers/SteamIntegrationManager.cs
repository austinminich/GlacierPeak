using System;
using HeathenEngineering.SteamworksIntegration;
using Steamworks;
using UnityEngine;
using API = HeathenEngineering.SteamworksIntegration.API;

// Add achievments and other Heathenengineering stuff here.
public class SteamIntegrationManager : MonoBehaviour
{
    public static SteamIntegrationManager Instance { get; private set; }

    [SerializeField] private FishySteamworks.FishySteamworks _fishySteamworks;
    private LobbyManager _lobbyManager;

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

        _lobbyManager.evtCreated.AddListener(OnLobbyCreated);
        _lobbyManager.evtEnterSuccess.AddListener(OnLobbyEntered);
        _lobbyManager.evtEnterFailed.AddListener(OnLobbyEnterFailed);
    }

    public void CreateLobby(int maxPlayers = 4)
    {
        Debug.Log("Creating steam lobby...");
        _lobbyManager.Create();
    }

    private void OnLobbyCreated(LobbyData arg0)
    {
        Debug.Log("Lobby created");
    }

    private void OnLobbyEntered(LobbyData arg0)
    {
        Debug.Log("Entered lobby");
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
