using UnityEngine;

public interface IDraggable
{
    void StartDragging();
    void StopDragging();
    void UpdateTargetPosition(Vector3 targetPos);
}
