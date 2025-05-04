using FishNet.Managing;
using HeathenEngineering.SteamworksIntegration;
using Steamworks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrap_Manager : MonoBehaviour
{
    private static Bootstrap_Manager _instance;

    [SerializeField] private string _menuScene = "MainMenu";
    [SerializeField] private NetworkManager _networkManager;
    [SerializeField] private FishySteamworks.FishySteamworks _fishySteamworks;

    protected Callback<LobbyCreated_t> LobbyCreated;
    protected Callback<GameLobbyJoinRequested_t> JoinRequest;
    protected Callback<LobbyEnter_t> LobbyEntered;

    private void Awake()
    {
        if (_instance != null) {
            Destroy(this);
        }
        _instance = this;
    }

    public void Start()
    {
        
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(_menuScene, LoadSceneMode.Additive);
    }
}
