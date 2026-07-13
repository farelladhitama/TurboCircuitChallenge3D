using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public CameraFollow cameraFollow;
    public float returnSpeed = 8f;
    public float dragMultiplier = 5f;

    private RectTransform rectTransform;
    private Canvas canvas;
    private Vector2 startPos;
    private bool isDragging = false;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        startPos = rectTransform.anchoredPosition;
    }

    void Update()
    {
        if (!isDragging)
        {
            rectTransform.anchoredPosition = Vector2.Lerp(
                rectTransform.anchoredPosition,
                startPos,
                Time.deltaTime * returnSpeed
            );
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        Debug.Log("DRAG MULAI");
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (cameraFollow != null)
        {
            cameraFollow.AddLookInput(
                eventData.delta.x * dragMultiplier,
                -eventData.delta.y * dragMultiplier
            );
        }
        Debug.Log("DRAG...");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        Debug.Log("DRAG SELESAI");
    }
}