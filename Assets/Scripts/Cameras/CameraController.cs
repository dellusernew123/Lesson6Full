using UnityEngine;

public class CameraController : MonoBehaviour
{
    private CameraChanger _cameraChanger;

    private void Start()
    {
        _cameraChanger = GetComponent<CameraChanger>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            _cameraChanger.ChangeCamera();
    }
}
