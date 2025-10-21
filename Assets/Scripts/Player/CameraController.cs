using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Transform _target;
    
    [Header("Input Settings")]
    [SerializeField] private float _sensitivity = 2f;
    [SerializeField] private float _smoothing = 15f;
    [SerializeField] private float _cameraMinClamp = 70f;
    [SerializeField] private float _cameraMaxClamp = 70f;
    
    void Start()
    {
        _target = GameObject.FindGameObjectWithTag("Player").transform.Find("Camera Offset").transform;
        
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Rotation();
    }

    private float x;
    private float y;
    private float sx;
    private float sy;
    private void Rotation()
    {
        x -= Input.GetAxisRaw("Mouse X") * _sensitivity;
        y -= Input.GetAxisRaw("Mouse Y") * _sensitivity;
        
        y = Mathf.Clamp(y, -_cameraMinClamp, _cameraMaxClamp);
        
        sx = Mathf.Lerp(sx, x, Time.deltaTime * _smoothing);
        sy = Mathf.Lerp(sy, y, Time.deltaTime * _smoothing);
        
        transform.rotation = Quaternion.Euler(sy, -sx, 0);
    }

    private void LateUpdate()
    {
        transform.position = _target.position;
    }
}
