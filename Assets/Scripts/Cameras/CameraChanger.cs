using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraChanger : MonoBehaviour
{
    private Queue<CinemachineCamera> _cameraQueue = new();
    private CinemachineCamera _activeCamera;

    [SerializeField] private List<CinemachineCamera> _cameras;

    private void Start()
    {
        foreach (CinemachineCamera camera in _cameras)
        {
            _cameraQueue.Enqueue(camera);
        }

        ChangeCamera();
    }

    public void ChangeCamera()
    {
        if (_activeCamera != null)
            _activeCamera.enabled = false;

        _activeCamera = _cameraQueue.Dequeue();
        _activeCamera.enabled = true;
        
        _cameraQueue.Enqueue(_activeCamera);
    }
}
