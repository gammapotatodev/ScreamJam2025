using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private CharacterController _characterController;
    private Vector3 _movement;
    
    private Animator _animator;
    private Transform _playerModel;
    
    [Header("Settings")]
    [SerializeField] private float _movementSpeed = 3.0f;
    [SerializeField] private float _interpolation = 10f;
    [SerializeField] private float _angularModelSmoothing = 10f;
    [SerializeField] private float _linearModelSmoothing = 10f;
    
    void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _animator = transform.GetChild(1).GetChild(0).gameObject.GetComponent<Animator>();
        _playerModel = GameObject.FindGameObjectWithTag("Player").transform.Find("Model Holder").transform;
    }

    void Update()
    {
        ApplyCharacterControllerMove();
        FrontFacingRotation();
        Animation();
    }
    
    private Vector3 Move()
    {
        _movement.x = Input.GetAxisRaw("Horizontal");
        _movement.z = Input.GetAxisRaw("Vertical");

        var forward = Vector3.ProjectOnPlane(Camera.main.transform.forward, Camera.main.transform.up);
        var right = Vector3.ProjectOnPlane(Camera.main.transform.right, Camera.main.transform.up);

        forward.Normalize();
        right.Normalize();

        forward.y = 0;
        right.y = 0;

        var fin = right * _movement.x + forward * _movement.z;

        return fin.normalized;
    }

    private Vector3 interpolated;
    private void ApplyCharacterControllerMove()
    {
        interpolated = Vector3.Lerp(interpolated, Move(), Time.deltaTime * _interpolation);

        _characterController.Move(interpolated * (Time.deltaTime * _movementSpeed));
    }

    private float x;
    private float z;
    private float angleX;
    private float angleZ;
    private void FrontFacingRotation()
    {
        if (Move().magnitude > 0.05f)
        {
            x = Mathf.Lerp(x, Move().x, Time.deltaTime * _angularModelSmoothing);
            z = Mathf.Lerp(z, Move().z, Time.deltaTime * _angularModelSmoothing);
            
            angleX = Mathf.LerpAngle(angleX, x, Time.deltaTime * _angularModelSmoothing);
            angleZ = Mathf.LerpAngle(angleZ, z, Time.deltaTime * _angularModelSmoothing);
            
            Vector3 direction = new Vector3(angleX, 0, angleZ);
            Vector3 dir = Vector3.Slerp(_playerModel.forward, direction, Time.deltaTime * _linearModelSmoothing);

            _playerModel.forward = dir;
        }
    }

    private void Animation()
    {
        if (Move().magnitude > 0.1f)
        {
            _animator.SetBool("move", true);
        }
        else
        {
            _animator.SetBool("move", false);
        }
    }
}
