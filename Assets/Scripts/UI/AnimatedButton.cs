using System;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AnimatedButton : Button
{
    [SerializeField] protected Sprite normalSprite;
    [SerializeField] protected Sprite highlightedSprite;

    [SerializeField] private MMF_Player hoverFeedback;
    [SerializeField] private MMF_Player clickFeedback;
    
    private Image img;
    
    private bool isSelected;

    private float selectFeedbackCooldown = 0.2f;
    private float selectFeedbackCooldownTimer = 0.0f;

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
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);
        clickFeedback.PlayFeedbacks();
    }

    public override void OnSelect(BaseEventData eventData)
    {
        isSelected = true;
        base.OnSelect(eventData);
        if (selectFeedbackCooldownTimer <= 0.0f)
        {
            hoverFeedback.PlayFeedbacks();
            selectFeedbackCooldownTimer = selectFeedbackCooldown;
        }
    }

    public override void OnDeselect(BaseEventData eventData)
    {
        isSelected = false;
        base.OnDeselect(eventData);
    }

    private void Update()
    {
        if (isSelected)
        {
            img.sprite = highlightedSprite;            
        }
        else
        {
            img.sprite = normalSprite;
        }
        
        if (selectFeedbackCooldownTimer > 0.0f) selectFeedbackCooldownTimer -= Time.unscaledDeltaTime;
    }
}
