using System;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AnimatedButton : Button
{
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite highlightedSprite;

    [SerializeField] private MMF_Player hoverFeedback;
    [SerializeField] private MMF_Player clickFeedback;
    
    private Image img;

    private bool isHovered;
    private bool isSelected;

    private float hoverFeedbackCooldown = 0.2f;
    private float hoverFeedbackCooldownTimer = 0.0f;

    protected override void OnValidate()
    {
        base.OnValidate();
        
        img = GetComponent<Image>();
        img.sprite = normalSprite;
    }

    protected override void Awake()
    {
        base.Awake();
        img = GetComponent<Image>();
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        base.OnPointerEnter(eventData);
        isHovered = true;
        if (hoverFeedbackCooldownTimer <= 0.0f)
        {
            hoverFeedback.PlayFeedbacks();
            hoverFeedbackCooldownTimer = hoverFeedbackCooldown;
        }
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);
        clickFeedback.PlayFeedbacks();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        base.OnPointerExit(eventData);
        isHovered = false;
    }

    public override void OnSelect(BaseEventData eventData)
    {
        isSelected = true;
        base.OnSelect(eventData);
        if (hoverFeedbackCooldownTimer <= 0.0f)
        {
            hoverFeedback.PlayFeedbacks();
            hoverFeedbackCooldownTimer = hoverFeedbackCooldown;
        }
    }

    public override void OnDeselect(BaseEventData eventData)
    {
        isSelected = false;
        base.OnDeselect(eventData);
    }

    private void Update()
    {
        if (isHovered || isSelected)
        {
            img.sprite = highlightedSprite;            
        }
        else
        {
            img.sprite = normalSprite;
        }
        
        if (hoverFeedbackCooldownTimer > 0.0f) hoverFeedbackCooldownTimer -= Time.deltaTime;
    }
}
