using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class MainMenu_Controller : GameMenu
{
    public static MainMenu_Controller Instance { get; private set; }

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _menuStack.Push(_mainMenu);

        _gameVersion.text = "Version: " + Application.version.ToString();
        _mainMenu.SetActive(true);
        _multiplayerMenu.SetActive(false);
        _settingsMenu.SetActive(false);
        _confirmationMenu.SetActive(false);
        _backButton.SetActive(false);

        //AudioManager.Instance.PlaySound("Myles Smith - Nice To Meet You", 
            //AudioManager.Instance._musicGrp);
        
        var clipNames = AudioManager.Instance.GetMusic();
        AudioManager.Instance.PlaySound(clipNames.ElementAt(Random.Range(0, clipNames.Count)).Key, true, AudioManager.Instance._musicGrp);
    }

    public override void OpenSubMenu(GameObject menu)
    {
        base.OpenSubMenu(menu);
        if (_menuStack.Count >= 1)
            _backButton.SetActive(true);
    }
/*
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
    */

    public void UpdateLobbyUI(string status)
    {
        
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

    public void OnStartMultiplayerGameButton()
    {   
        // clicked audio?
        SteamIntegrationManager.Instance.CreateLobby();
    }

    public void JoinMultiplayerGame(TMP_InputField hostID)
    {
        
    }

    public void QuitButton()
    {
        OpenSubMenu(_confirmationMenu);
        _gameTitle.gameObject.SetActive(false);
        _backButton.SetActive(false); // I just want to make sure that the button doesnt show on this specific menu
        AudioManager.Instance.PlaySound("waah", false, AudioManager.Instance._sfxGrp);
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
