using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance;
    private Character FollowObject;
    private Vector2 Target;
    private bool HasTarget = false;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (FollowObject != null)
        {
            SetPosition(FollowObject.PositionCenter);
        }
        else if (HasTarget)
        {
            SetPosition(Target);
        }
    }

    public void SetFollowObject(Character obj)
    {
        ClearControl();
        FollowObject = obj;
        SetPositionInstant(FollowObject.PositionCenter);
    }

    public void SetFollowObjectSmooth(Character obj)
    {
        ClearControl();
        FollowObject = obj;
        SetPosition(FollowObject.PositionCenter);
    }

    public void SetTarget(Vector2 position)
    {
        ClearControl();
        Target = position;
        HasTarget = true;
    }

    private void ClearControl()
    {
        FollowObject = null;
        HasTarget = false;
    }

    public void SetPositionInstant(Vector2 position)
    {
        transform.position = new(position.x, position.y, transform.position.z);
    }

    private void SetPosition(Vector2 position)
    {
        Vector3 newPosition = new(
            position.x,
            position.y,
            transform.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            newPosition,
            Time.deltaTime / Game.Instance.Speed
        );
    }
}
