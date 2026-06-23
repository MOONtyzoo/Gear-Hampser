using System;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public event Action OnHit;
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Hazard")) OnHit?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Hazard")) OnHit?.Invoke();
    }
}
