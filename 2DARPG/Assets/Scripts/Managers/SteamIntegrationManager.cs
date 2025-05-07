using Steamworks;
using Unity.VisualScripting;
using UnityEngine;

public class SteamIntegrationManager : MonoBehaviour
{
    [SerializeField] private int _appId = 480; // replace with future appid

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        try
        {
            if(SteamAPI.Init()) {
                Debug.Log($"Steamworks initialized successfully. App id: {_appId}");
            }
            else {
                Debug.LogError("Failed to initialize Steamworks. Ensure Steam is running and app id is correct.");
            }
        } catch (System.Exception e)
        {
            Debug.LogError($"Steamworks init exception: {e.Message}");
        }
    }

    private void OnDestroy()
    {
        if(SteamAPI.IsSteamRunning())
        {
            SteamAPI.Shutdown();
            Debug.Log("Steamworks shutdown.");
        }
    }
}
