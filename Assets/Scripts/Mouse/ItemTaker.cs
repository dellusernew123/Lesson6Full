using UnityEngine;

public class ItemTaker
{
    private IDraggable _draggedItem;

    public void AskToStartDragging(IDraggable item)
    {
        _draggedItem = item;
        _draggedItem.StartDragging();
    }

    public void AskToStopDragging()
    {
        if (_draggedItem != null)
        {
            _draggedItem.StopDragging();
            _draggedItem = null;
        }
    }

    public void UpdateDraggedItemPosition(Vector3 mouseWorldPos)
    {
        if (_draggedItem != null)
        {
            _draggedItem.UpdateTargetPosition(mouseWorldPos);
        }
    }
}
