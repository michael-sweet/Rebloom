using UnityEngine;
using UnityEngine.InputSystem;

public class Cursor : MonoBehaviour
{
    public static Cursor Instance;
    public Texture2D CursorPoint;
    public Texture2D CursorClicked;
    public Texture2D CursorHold;
    private InputAction LeftClickAction;
    private InputAction RightClickAction;
    private bool Pressed = false;
    public bool Held = false;
    private bool IsHolding = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LeftClickAction = InputSystem.actions.FindAction("Click");
        RightClickAction = InputSystem.actions.FindAction("RightClick");
        UnityEngine.Cursor.SetCursor(CursorPoint, Vector2.zero, CursorMode.Auto);
    }
    void Update()
    {
        if (ShouldBeHeld())
        {
            Pressed = false;
            IsHolding = true;
            UnityEngine.Cursor.SetCursor(CursorHold, Vector2.zero, CursorMode.Auto);
        }
        else if (ShouldBePressed())
        {
            Pressed = true;
            Held = false;
            IsHolding = false;
            UnityEngine.Cursor.SetCursor(CursorClicked, Vector2.zero, CursorMode.Auto);
        }
        else if (ShouldBePoint())
        {
            Pressed = false;
            Held = false;
            IsHolding = false;
            UnityEngine.Cursor.SetCursor(CursorPoint, Vector2.zero, CursorMode.Auto);
        }
    }

    private bool ShouldBePoint()
    {
        return (Pressed || (!Held && IsHolding)) && LeftClickAction.ReadValue<float>() == 0 && RightClickAction.ReadValue<float>() == 0;
    }

    private bool ShouldBePressed()
    {
        return (!Pressed || (!Held && IsHolding)) && (LeftClickAction.ReadValue<float>() == 1 || RightClickAction.ReadValue<float>() == 1);
    }

    private bool ShouldBeHeld()
    {
        return Held && !IsHolding;
    }
}