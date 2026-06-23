using System;
using System.Linq;
using UnityEngine;

public class Boxcaster : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Vector2 boxScale = Vector2.one;
    [SerializeField] private Vector2 boxOffset = Vector2.zero;

    [SerializeField] private Color offColor;
    [SerializeField] private Color onColor;

    private SpriteRenderer spriteRenderer;

    private void OnValidate()
    {
        transform.localScale = boxScale;
        transform.localPosition = boxOffset;
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        transform.localScale = boxScale;
        transform.localPosition = boxOffset;
        
        if (IsHitting())
        {
            spriteRenderer.color = onColor;
        }
        else
        {
            spriteRenderer.color = offColor;
        }
    }

    public bool IsHitting()
    {
        Vector2 bottomLeftCorner = (Vector2)transform.position - 0.5f * (Vector2)transform.localScale;
        Vector2 topRightCorner = (Vector2)transform.position + 0.5f * (Vector2)transform.localScale;
        Collider2D[] overlappedColliders = Physics2D.OverlapAreaAll(bottomLeftCorner, topRightCorner, groundLayer);
        return overlappedColliders.Any(overlappedCollider => !overlappedCollider.isTrigger);
    }
}
