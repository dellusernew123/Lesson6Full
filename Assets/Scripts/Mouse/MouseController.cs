using UnityEngine;

public class MouseController : MonoBehaviour
{
    [SerializeField] private float _explosionRadius = 2f;
    private float _screenDepth;

    private ItemExploder _itemExploder;
    private ItemTaker _itemTaker;

    [SerializeField] private ExplosionParticle _explosionParticle;

    private void Start()
    {
        _itemExploder = new ItemExploder(_explosionParticle);
        _itemTaker = new ItemTaker();
    }

    private void Update()
    {
        ItemTakerUpdate();
        ExplodeUpdate();
    }

    private void ItemTakerUpdate()
    {
        if(LeftMouseButtonWasPressedDown())
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f) && hit.collider.TryGetComponent(out ItemPhysics item))
            {
                _screenDepth = Camera.main.WorldToScreenPoint(hit.transform.position).z;
                _itemTaker.AskToStartDragging(item);
            }
        }

        if (LeftMouseButtonWasPressedUp())
            _itemTaker.AskToStopDragging();

        
        Vector3 mousePosition = new(Input.mousePosition.x, Input.mousePosition.y, _screenDepth);
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePosition);


        _itemTaker.UpdateDraggedItemPosition(mouseWorldPos);
    }

    private void ExplodeUpdate()
    {
        if (RightMouseButtonWasPressed())
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                _itemExploder.Explode(hit.point, _explosionRadius);
            }
        }
    }


    private bool LeftMouseButtonWasPressedDown() => Input.GetMouseButtonDown(0);

    private bool LeftMouseButtonWasPressedUp() => Input.GetMouseButtonUp(0);
    private bool RightMouseButtonWasPressed() => Input.GetMouseButtonDown(1);
}
