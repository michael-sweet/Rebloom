using UnityEngine;
using UnityEngine.EventSystems;

public class NextIslandObject : MonoBehaviour
{
    private SpriteRenderer SpriteRenderer;

    void Awake()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnMouseEnter()
    {
        if (Game.Instance.IsLighthouse && !EventSystem.current.IsPointerOverGameObject() && !Boat.Instance.Arriving)
            SpriteRenderer.color = new Color(0.75f, 0.75f, 0.75f);
    }

    void OnMouseExit()
    {
        if (Game.Instance.IsLighthouse)
            SpriteRenderer.color = new Color(1, 1, 1);
    }

    void OnMouseUpAsButton()
    {
        if (Game.Instance.IsLighthouse && !EventSystem.current.IsPointerOverGameObject() && !Boat.Instance.Arriving)
            RootUI.Instance.OpenNextIslandPopup();
    }
}