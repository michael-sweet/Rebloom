using UnityEngine;
using UnityEngine.EventSystems;

public class OldManObject : MonoBehaviour
{
    private SpriteRenderer[] SpriteRenderers;

    void Awake()
    {
        SpriteRenderers = GetComponentsInChildren<SpriteRenderer>();
    }

    void OnMouseEnter()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
            foreach (SpriteRenderer SpriteRenderer in SpriteRenderers)
                SpriteRenderer.color = new Color(0.75f, 0.75f, 0.75f);
    }

    void OnMouseExit()
    {
        foreach (SpriteRenderer SpriteRenderer in SpriteRenderers)
            SpriteRenderer.color = new Color(1, 1, 1);
    }

    void OnMouseUpAsButton()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
            RootUI.Instance.DialogBoxPopup(Language.Phrase.old_man_dialog_lighthouse);
    }
}