using System.Collections.Generic;
using ScriptableObjects;
using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
    public SpriteRenderer AccessoryRenderer;
    public SpriteRenderer BodyRenderer;
    public SpriteRenderer EyesRenderer;
    public SpriteRenderer HairstyleRenderer;
    public SpriteRenderer OutfitRenderer;
    public float FrameRate = 3f;
    private Character Character;
    public int CurrentIndex;
    public float CurrentTimer;

    void Start()
    {
        Character = GetComponent<Character>();
        AccessoryRenderer.sprite = null;
        EyesRenderer.sprite = null;
        BodyRenderer.sprite = null;
        HairstyleRenderer.sprite = null;
        OutfitRenderer.sprite = null;
    }

    void LateUpdate()
    {
        if (Character.CurrentAnimationAction == Character.AnimationActions.Idle || Character.CurrentAnimationAction == Character.AnimationActions.Sitting)
        {
            FrameRate = 3 * Character.Speed;
        }
        else
        {
            FrameRate = 16 * Character.Speed;
        }

        CurrentTimer += Time.deltaTime;
        if (CurrentTimer >= 1f / FrameRate)
        {
            CurrentIndex = (CurrentIndex + 1) % GetAnimations(Character.Body).Length;

            if (Character.Accessory != null)
                AccessoryRenderer.sprite = GetAnimations(Character.Accessory)[CurrentIndex];
            if (Character.Eyes != null)
                EyesRenderer.sprite = GetAnimations(Character.Eyes)[CurrentIndex];
            if (Character.Body != null)
                BodyRenderer.sprite = GetAnimations(Character.Body)[CurrentIndex];
            if (Character.Hairstyle != null)
                HairstyleRenderer.sprite = GetAnimations(Character.Hairstyle)[CurrentIndex];
            if (Character.Outfit != null)
                OutfitRenderer.sprite = GetAnimations(Character.Outfit)[CurrentIndex];

            CurrentTimer = 0f;
        }
    }

    private Sprite[] GetAnimations(Spritesheet spritesheet)
    {
        return spritesheet.Dictionary.GetValueOrDefault((Character.CurrentAnimationAction, Character.CurrentAnimationDirection));
    }
}