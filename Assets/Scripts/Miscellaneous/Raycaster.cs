using System;
using System.Collections.Generic;
using UnityEngine;

public class Raycaster : MonoBehaviour
{
    [Header("Gizmos")]
    [SerializeField] private float sphereRadius = 0.1f;
    [SerializeField] private Color offColor;
    [SerializeField] private Color onColor;
    
    [Header("Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Vector2 direction;
    [SerializeField] private float raycastDistance = 1.0f;

    private bool isHitting;
    private RaycastHit2D hitInfo;

    private void OnDrawGizmosSelected()
    {
        Raycast();
        Gizmos.color = IsHitting() ? onColor : offColor;
        Gizmos.DrawSphere(transform.position, sphereRadius);
        Gizmos.DrawRay(transform.position, direction.normalized * raycastDistance);
    }

    private void FixedUpdate()
    {
        Raycast();
    }

    private void Raycast()
    {
        hitInfo = Physics2D.Raycast(transform.position, direction, raycastDistance, groundLayer);
        isHitting = hitInfo.collider;
    }

    public bool IsHitting() => isHitting;
    public float GetHitDistance() => hitInfo.distance;
    public Vector3 GetSlopeNormal() => hitInfo.normal;
    public float GetSlopeAngle() => Vector3.Angle(Vector3.up, hitInfo.normal);
}