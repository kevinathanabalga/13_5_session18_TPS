
using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{
    public float MoveSpeed = 10f;
    public float JumpForce = 7f;

    public Transform GroundCheck;
    public float GroundCheckRadius = 0.25f;
    public LayerMask GroundLayer;

    public GameObject Bullet;
    public Transform BulletSpawnPoint;
    public float BulletSpeed = 100f;

    // Gunshot Audio
    public AudioClip GunshotSound;
    private AudioSource _audioSource;

    private Rigidbody _rb;

    private float _vInput;
    private float _hInput;

    private bool _jumpPressed;
    private bool _shootPressed;

    private bool _isGrounded;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();

        _rb.freezeRotation = true;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Initialize AudioSource
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        _vInput = Input.GetAxis("Vertical");
        _hInput = Input.GetAxis("Horizontal");

        _isGrounded = Physics.CheckSphere(
            GroundCheck.position,
            GroundCheckRadius,
            GroundLayer
        );

        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            _jumpPressed = true;
        }

        if (Input.GetMouseButtonDown(0))
        {
            _shootPressed = true;
        }
    }

    void FixedUpdate()
    {
        // TPS Movement
        Vector3 moveDirection =
            (
                transform.forward * _vInput +
                transform.right * _hInput
            ).normalized;

        _rb.MovePosition(
            _rb.position +
            moveDirection *
            MoveSpeed *
            Time.fixedDeltaTime
        );

        // Jump
        if (_jumpPressed)
        {
            _rb.linearVelocity = new Vector3(
                _rb.linearVelocity.x,
                0f,
                _rb.linearVelocity.z
            );

            _rb.AddForce(
                Vector3.up * JumpForce,
                ForceMode.Impulse
            );

            _jumpPressed = false;
        }

        // Shoot
        if (_shootPressed)
        {
            // Play Gunshot Sound
            if (GunshotSound != null && _audioSource != null)
            {
                _audioSource.PlayOneShot(GunshotSound);
            }

            GameObject newBullet = Instantiate(
                Bullet,
                BulletSpawnPoint.position,
                BulletSpawnPoint.rotation
            );

            Rigidbody bulletRB =
                newBullet.GetComponent<Rigidbody>();

            if (bulletRB != null)
            {
                bulletRB.useGravity = false;

                bulletRB.collisionDetectionMode =
                    CollisionDetectionMode.ContinuousDynamic;

                bulletRB.interpolation =
                    RigidbodyInterpolation.Interpolate;

                bulletRB.linearVelocity =
                    BulletSpawnPoint.forward *
                    BulletSpeed;
            }

            Collider playerCollider =
                GetComponent<Collider>();

            Collider bulletCollider =
                newBullet.GetComponent<Collider>();

            if (playerCollider != null &&
                bulletCollider != null)
            {
                Physics.IgnoreCollision(
                    playerCollider,
                    bulletCollider
                );
            }

            _shootPressed = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (GroundCheck == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            GroundCheck.position,
            GroundCheckRadius
        );
    }
}
