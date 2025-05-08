using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class PauseMenu_Controller : GameMenu
{
    public static PauseMenu_Controller Instance { get; private set; }

    [Header("Menus")]
    [SerializeField] private GameObject _settingsMenu;
    [SerializeField] private GameObject _lobbyView;
    [SerializeField] private GameObject _pauseMenu;
    [SerializeField] private GameObject _disconnectConfirmMenu;
    
    [SerializeField] private GameObject _uiInputSystem;
    private EventSystem _eventSystem;
    private InputSystemUIInputModule _uiInputModule;
    private TMP_Text _clientsPaused;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    private void Start()
    {
        _settingsMenu.SetActive(false);
        _pauseMenu.SetActive(false);
        _disconnectConfirmMenu.SetActive(false);
        _uiInputSystem.SetActive(false);

        _eventSystem = _uiInputSystem.GetComponent<EventSystem>();
        _uiInputModule = _uiInputSystem.GetComponent<InputSystemUIInputModule>();
        _eventSystem.enabled = false;
        _uiInputModule.enabled = false;
    }

    public void OpenPauseMenu()
    {
        OpenSubMenu(_pauseMenu);
    }
}
