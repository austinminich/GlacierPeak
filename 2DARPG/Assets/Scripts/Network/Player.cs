using System;
using System.Runtime.CompilerServices;
using FishNet.Component.Transforming;
using FishNet.Component.Transforming.Beta;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using Steamworks;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : NetworkBehaviour
{
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private float _dashMultiplier = 2f;
    [SerializeField] private float _groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask _groundLayer;

    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _attkDmg = 10f;
    [SerializeField] private float _attkCooldown = 0.5f;
 
    [SerializeField] private PlayerInput _playerInput;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private GameObject _mainCamera;

    private Vector2 _moveInput;
    private float _lastAttkTime;
    private bool _isDashing = false;

    // Network
    private readonly SyncVar<CSteamID> _steamID = new SyncVar<CSteamID>();
    private readonly SyncVar<string> _playerName = new SyncVar<string>();
    private readonly SyncVar<float> _currHealth = new SyncVar<float>();
    
    
    private Vector3 _spawnPosition; // track distance from spawn
    private Vector3 _targetPosition;
    private bool _hasNewPosition;

    //SyncVar for Sprite fdirection
    //private SyncVar<int> _facingDirection = new SyncVar<int>(); // (0-7)

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        if (_playerInput == null)
        {
            Debug.LogError("PlayerInput component missing on player prefab!");
            return;
        }
        _playerInput.neverAutoSwitchControlSchemes = true;

        Debug.Log($"Player {gameObject.name} assigned control scheme: {_playerInput.currentControlScheme}");
    }

    private void Start()
    {
        if (GetComponent<NetworkTransform>() == null) {
            Debug.LogError("NetworkTransform missing on player prefab");
        }
        else {
            Debug.Log("NetworkTransform configured for player");
        }
    }

    private void OnEnable()
    {
        if (_playerInput != null) {
            Debug.Log("Subscribed to PlayerInput.onActionTriggered");
            // Subscribe to input events
            _playerInput.onActionTriggered += HandleInput;
        }
        else {
            Debug.LogError("PlayerInput component is not assigned.");
        }
        
    }

    private void OnDisable()
    {
        _playerInput.onActionTriggered -= HandleInput;
        Debug.Log("UNSUBSCRIBED INPUT");
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        InitComponents();

        if(IsOwner && IsClientInitialized)
        {
            string steamName = SteamFriends.GetPersonaName();
            ServerSetPlayerData(steamName, SteamUser.GetSteamID());
            
        }
        else {
            // Disable physics for non-owner
            _rb.useFullKinematicContacts = false;
        }
    }

    private void InitComponents()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType = RigidbodyType2D.Dynamic;
        _rb.useFullKinematicContacts = true; // Kinematic enabled for prediction? TODO
        _rb.gravityScale = 0f; // disabling gravity so make the assumption that it's spawned on the ground
        _rb.linearDamping = 0f; // same as _rb.drag?
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        _rb.interpolation = RigidbodyInterpolation2D.None;

        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        _mainCamera.transform.position = new Vector3(transform.position.x, transform.position.y, _mainCamera.transform.position.z);

        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();

        if(IsServerStarted)
        {
            _currHealth.Value = _maxHealth;
        }
        _spawnPosition = transform.position;

        Debug.Log($"Initialized moveSpeed: {_moveSpeed}, Rigidbody2D Interpolation: {_rb.interpolation}");
    }

    private void HandleInput(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;
        // Debug.Log($"Input Action Triggered: {context.action.name}, Phase: {context.phase}, Value: {context.ReadValueAsObject()}");
        switch(context.action.name)
        {
            
            case "Move": // Need to check if held down
                if (context.performed || context.started)
                {
                    //Debug.Log("Moving");
                    _moveInput = context.ReadValue<Vector2>();
                }
                else if (context.canceled)
                {
                    _moveInput = Vector2.zero; // Reset input when move action is released
                }
                break;

            case "Dash":
                Debug.Log("Player Dashed");
                break;

            case "Attack":
                if (context.performed && Time.time >= _lastAttkTime + _attkCooldown)
                {
                    ServerAttack();
                    _lastAttkTime = Time.time;
                }
                break;
            case "Look":
                break;

            case "Pause":
                PauseMenu_Controller.Instance.OpenPauseMenu();
                break;

            default:
                Debug.Log($"Unahndled input for action: {context.action.name}");
                break;
        }
    }

    private void Update()
    {
        if (!IsOwner) return; // Only handle updating your own object

        if(_moveInput.x != 0)
        {
            _spriteRenderer.flipX = (_moveInput.x < 0);
        }

        // UpdateAnimator();

        // Log distance from spawn to track jitter
        float distanceFromSpawn = Vector3.Distance(transform.position, _spawnPosition);
        // Debug.Log($"Distance from spawn: {distanceFromSpawn}, MovementInput: {movementInput}, Position: {rb.position}");
    }

    private void FixedUpdate()
    {
        if(_rb == null) return;
        if (IsOwner)
        {
            //Move player
            float currSpeed = _moveSpeed * (_isDashing ? _dashMultiplier : 1f);
            _rb.linearVelocity = _moveInput.normalized * currSpeed;

            // Update Camera
            _mainCamera.transform.position = new Vector3(transform.position.x, transform.position.y, _mainCamera.transform.position.z);

            if (_moveInput == Vector2.zero) {
                // No input
                _rb.linearVelocity = Vector2.zero;
            }
        }

        // Non-owner movement handled by NetworkTransform
    }

    private void UpdateAnimator()
    {
        throw new NotImplementedException();
    }

    private int GetFacingDirection(Vector2 direction)
    {
        // Calculate angle in degrees
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        // Normalize angle to 0-360
        if (angle < 0) angle += 360;

        // Map angle to 8 directions (each direction covers 45 degrees)
        // 0 = N (337.5-22.5), 1 = NE (22.5-67.5), ..., 7 = NW (292.5-337.5)
        return Mathf.RoundToInt(angle / 45f) % 8;
    }

    // [ServerRpc(RequireOwnership = true)]
    private void ServerAttack()
    {
        //throw new NotImplementedException();
    }

    [ServerRpc(RequireOwnership = true)] // Owner of this object (player) sending the following method as a message to the server
    private void ServerSetPlayerData(string name, CSteamID id)
    {
        _playerName.Value = name;
        _steamID.Value = id;
    }

    [Server]
    public void TakeDamage(float dmg)
    {
        if (!IsServerInitialized) return; // Don't die if we're not connected to a server and it isnt started
        _currHealth.Value = Mathf.Max(0, _currHealth.Value - dmg);
        ObserversUpdateHealth(_currHealth.Value);

        if (_currHealth.Value <= 0)
        {
            ObserversDie();
        }
    }

    [ObserversRpc]
    private void ObserversPlayAnimation(string animName)
    {
        _animator.SetTrigger(animName);
    }

    [ObserversRpc]
    private void ObserversUpdateHealth(float value)
    {
        // Update any UI elements for receving object
    }

    [ObserversRpc]
    private void ObserversDie()
    {
        gameObject.SetActive(false);
        // Deal with respawning here
    }

    private void OnDestroy()
    {
        if(_playerInput != null)
        {
            _playerInput.DeactivateInput();
        }
    }

    public float GetCurrentHealth() => _currHealth.Value;
    public string GetPlayerName() => _playerName.Value;
    public CSteamID GetSteamID() => _steamID.Value;
}

// Data structs for network prediction?
public struct MoveData
{
    public Vector2 MoveDirection;
    public int FacingDirection;
}

public struct ReconcileData
{
    public Vector2 Position;
    public int FacingDirection;
}
