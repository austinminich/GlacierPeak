using System.Collections.Generic;
using FishNet.Managing.Scened;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using HeathenEngineering.SteamworksIntegration;
using HeathenEngineering.SteamworksIntegration.API;
using UnityEditor.MemoryProfiler;
using System.Threading.Tasks;
using System.Collections;
using FishNet;
using FishNet.Managing.Server;

public class MainMenu_Controller : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] GameObject _mainMenu;
    [SerializeField] GameObject _multiplayerMenu;
    [SerializeField] GameObject _settingsMenu;
    [SerializeField] GameObject _confirmationMenu;

    [Header("Texts")]
    [SerializeField] TMP_Text _gameVersion;
    [SerializeField] TMP_Text _gameTitle;

    [Header("Navigation")]
    [SerializeField] GameObject _backButton;

    private Stack<GameObject> _menuStack;
    private SceneManager _fishSceneManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _fishSceneManager = InstanceFinder.SceneManager;

        _menuStack = new Stack<GameObject>();
        _menuStack.Push(_mainMenu);

        _gameVersion.text = "Version: " + Application.version.ToString();
        _mainMenu.SetActive(true);
        _multiplayerMenu.SetActive(false);
        _settingsMenu.SetActive(false);
        _confirmationMenu.SetActive(false);
        _backButton.SetActive(false);

        AudioManager.Instance.PlaySound("Myles Smith - Nice To Meet You", 
            AudioManager.Instance._musicGrp);
        
        //AudioManager.Instance.PlaySound("AK - HOLD TIGHT", AudioManager.Instance._musicGrp);
    }

    public void OpenSubMenu(GameObject menu)
    {
        _menuStack.Peek().SetActive(false);
        _menuStack.Push(menu);
        menu.SetActive(true);

        if(_menuStack.Count > 1) {
            _backButton.SetActive(true);
        }
        else if (_menuStack.Count <= 0) {
            Debug.LogError("Menustack got to size " + _menuStack.Count.ToString());
        }
    }

    public void GoBack()
    {
        if (_menuStack.Count > 1)
        {
            _menuStack.Pop().SetActive(false);
            var nextMenu = _menuStack.Peek();
            nextMenu.SetActive(true);

            if (nextMenu == _mainMenu) {
                _gameTitle.text = "Welcome to the game.";
            }
        }
        
        if (_menuStack.Count == 1) {
            _backButton.SetActive(false);
        }
        else if (_menuStack.Count < 1) {
            Debug.LogError("The GoBack button shouldn't be visible but was clicked without a menu being shown.");
        }
    }

    public void SelectCharacter()
    {
        // TODO: add a 'in-between' screen to allow for bootstrapnetwork_manager to boot up
            // utilize this to have the joining player select a character
    }

    public async void StartMultiplayerGame()
    {
        //TODO: won't force scene change because BootstrapNetwork_Manager doesn't respond to the network being created fast enough
        ConnectionManager._instance.StartHost(); // starts host and client

        await Task.Delay(200); // Seems to try and change scenes too quickly

        string[] scenesToClose = new string[] { "MainMenu" };
        BootstrapNetwork_Manager.ChangeNetworkScene("HomeTown", scenesToClose);
    }

    public void JoinMultiplayerGame(TMP_InputField hostID)
    {
        if (hostID.text != null) {
            ConnectionManager._instance.StartConnection(hostID);
        }
    }

    public void QuitButton()
    {
        OpenSubMenu(_confirmationMenu);
        _gameTitle.gameObject.SetActive(false);
        _backButton.SetActive(false); // I just want to make sure that the button doesnt show on this specific menu
        AudioManager.Instance.PlaySound("waah", AudioManager.Instance._sfxGrp);
    }

    public void NotQuitting()
    {
        GoBack();
        _gameTitle.gameObject.SetActive(true);
        _gameTitle.text = "Welcome BACK to the game.";
        // back button should already not be appearing and GoBack() should make sure it stays hidden
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game.");

        #if UNITY_STANDALONE
        Application.Quit(0);
        #endif
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // editor version of quit
        #endif
    }
}
