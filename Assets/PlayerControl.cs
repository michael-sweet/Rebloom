using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    public static PlayerControl Instance;
    public event Action ControlLost;
    public event Action<bool, Vector2Int, float> LeftMouseClick;
    public event Action<bool, Vector2Int, float> RightMouseClick;
    public event Action<Vector2> Movement;
    public event Action<Vector2> Scroll;
    public event Action<Vector2Int> Point;
    public event Action Cancel;
    public bool HighlightSelection { get; set; } = false;
    public int HighlightSelectionSizeX { get; set; } = 1;
    public int HighlightSelectionSizeY { get; set; } = 1;
    [SerializeField]
    private GameObject _HighlightSelectionObj;
    private bool PointerOverUI = false;
    private InputAction LeftClickAction;
    private InputAction RightClickAction;
    private InputAction MoveAction;
    private InputAction ScrollAction;
    private InputAction CancelAction;
    private Guid CurrentControlToken;
    private Vector2Int? PreviousRightMousePosition;
    private float RightMouseHeldTime;
    private Vector2Int? PreviousLeftMousePosition;
    private float LeftMouseHeldTime;
    private Camera Camera;

    void Awake()
    {
        Instance = this;

        LeftClickAction = InputSystem.actions.FindAction("Click");
        RightClickAction = InputSystem.actions.FindAction("RightClick");
        MoveAction = InputSystem.actions.FindAction("Move");
        ScrollAction = InputSystem.actions.FindAction("ScrollWheel");
        CancelAction = InputSystem.actions.FindAction("Cancel");

        Camera = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        PointerOverUI = EventSystem.current.IsPointerOverGameObject();
        Movement?.Invoke(MoveAction.ReadValue<Vector2>());
        if (!PointerOverUI)
        {
            Vector2Int mousePosition = GetMousePosition();

            Point?.Invoke(mousePosition);

            bool leftClickPressed = LeftClickAction.ReadValue<float>() == 1;
            if (leftClickPressed)
            {
                LeftMouseHeldTime += Time.deltaTime;

                if (PreviousLeftMousePosition != mousePosition)
                {
                    PreviousLeftMousePosition = mousePosition;
                    LeftMouseHeldTime = 0;
                }
            }
            else
            {
                PreviousLeftMousePosition = null;
                LeftMouseHeldTime = 0;
            }
            LeftMouseClick?.Invoke(leftClickPressed, mousePosition, LeftMouseHeldTime);

            bool rightClickPressed = RightClickAction.ReadValue<float>() == 1;
            if (rightClickPressed)
            {
                RightMouseHeldTime += Time.deltaTime;

                if (PreviousRightMousePosition != mousePosition)
                {
                    PreviousRightMousePosition = mousePosition;
                    RightMouseHeldTime = 0;
                }
            }
            else
            {
                PreviousRightMousePosition = null;
                RightMouseHeldTime = 0;
            }
            RightMouseClick?.Invoke(rightClickPressed, mousePosition, RightMouseHeldTime);

        }

        if (CancelAction.WasPressedThisFrame())
        {
            Cancel?.Invoke();
        }

        if (ScrollAction.ReadValue<Vector2>() != Vector2.zero)
            {
                Scroll?.Invoke(ScrollAction.ReadValue<Vector2>());
            }
    }

    public Guid TakeControl
    (
        Action controlGained = null,
        Action controlLost = null,
        Action<bool, Vector2Int, float> leftClick = null,
        Action<bool, Vector2Int, float> rightClick = null,
        Action<Vector2> movement = null,
        Action<Vector2Int> point = null,
        Action<Vector2> scroll = null,
        Action cancel = null
    )
    {
        ControlLost?.Invoke();
        ResetControls();
        controlGained?.Invoke();

        ControlLost = controlLost;
        LeftMouseClick = leftClick;
        RightMouseClick = rightClick;
        Movement = movement;
        Point = point;
        Scroll = scroll;
        Cancel = cancel;

        CurrentControlToken = Guid.NewGuid();
        return CurrentControlToken;
    }

    public void ReleaseControl(Guid controlToken)
    {
        if (controlToken == CurrentControlToken)
        {
            TakeControl();
        }
    }

    private void ResetControls()
    {
        HighlightSelection = false;
        HighlightSelectionSizeX = 1;
        HighlightSelectionSizeY = 1;
    }

    public Vector2Int GetMousePosition()
    {
        return Vector2Int.FloorToInt(
            Camera.ScreenToWorldPoint(
                Pointer.current.position.ReadValue()
            )
        );
    }
}
