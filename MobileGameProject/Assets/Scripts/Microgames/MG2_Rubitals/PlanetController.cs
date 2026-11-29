using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlanetController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public InputActionAsset InputActions;
    public InputAction debugButton;
    private Camera cam;
    public ShipController ship;

    private Vector3 touchedScreenPosition;
    private bool isDragging;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (ship.hasLaunched == false)
        {
            isDragging = true;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (ship.hasLaunched == false)
        {
            isDragging = false;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;

        ship = GameObject.Find("Ship").GetComponent<ShipController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDragging)
        {
            GetTouchedPosition();
            ChangePosition();
        }
    }

    public void SetRandomTransform()
    {
        transform.position = new Vector2(Random.Range(-1, 1), Random.Range(-1, 1));

        float randomScale = Random.Range(0.5f, 1f);
        transform.localScale = new Vector3(randomScale, randomScale, randomScale);
    }

    private void GetTouchedPosition()
    {
        touchedScreenPosition = Pointer.current.position.ReadValue();
        Debug.Log(touchedScreenPosition);
    }

    private void ChangePosition()
    {
        transform.position = cam.ScreenToWorldPoint(new Vector2(touchedScreenPosition.x, touchedScreenPosition.y));
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);
    }
}
