using UnityEngine;
using UnityEngine.EventSystems;

public class RecycleSeedObject : MonoBehaviour
{
    private SpriteRenderer SpriteRenderer;

    void Awake()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnMouseEnter()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
            SpriteRenderer.color = new Color(1, 1, 1, 0.25f);
    }

    void OnMouseExit()
    {
        SpriteRenderer.color = new Color(1, 1, 1, 0);
    }

    void OnMouseUpAsButton()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
            RootUI.Instance.RenderIngameMenu(IngameMenuUI.Tab.RecycleSeed);
    }
}