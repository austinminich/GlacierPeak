using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _dashSpeed;
    [SerializeField] private float _groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask _groundLayer;

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _velocity;
    private Vector2 _lastMoveDirection;

    //SyncVar for Sprite fdirection
    //private SyncVar<int> _facingDirection = new SyncVar<int>(0); // (0-7)

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        // Kinematic enabled for prediction
        _rb.useFullKinematicContacts = true;
        _lastMoveDirection = Vector2.down;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        if(!IsOwner)
        {
            // Disable physics for non-owner
            _rb.useFullKinematicContacts = false;
        }
    }

/*
    private void Update()
    {
        if (!IsOwner) return;

        // get x position from moving horizontal input
        float moveX;
        float moveY;
        Vector2 move = new Vector2(moveX, moveY).normalized * _moveSpeed;

        // Update sprite facing direction
        if (move != Vector2.Zero)
        {
            _lastMoveDirection = move;
            int newDirection = GetFacingDirection(_lastMoveDirection);
            if (newDirection != _facingDirection)
            {
                UpdateDirectionServer(newDirection);
            }
        }

        // perform the move
        _rb.MovePosition(_rb.position + move * Time.deltaTime);
    }
*/
    private void LateUpdate()
    {
        // Update sprite direction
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

    // Prediction and reconciliation
    public void Move() 
    {
        if (!IsOwner) return;

        // Collect inputs
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;

        // Update direction if moving
        int direction = 0;// TODO: 0 shoiuld be _facingDirection once syncvar<int> is figured out
        if (moveDirection != Vector2.zero)
        {
            direction = GetFacingDirection(moveDirection);
        }

        // Create move data
        MoveData md = new MoveData
        {
            MoveDirection = moveDirection,
            FacingDirection = direction
        };
    }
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
