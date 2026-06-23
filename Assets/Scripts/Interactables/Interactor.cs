using System;
using System.Collections.Generic;
using UnityEngine;

namespace Interactables
{
    public class Interactor : MonoBehaviour
    {
        [SerializeField] private Player player;
        [SerializeField, Range(0.0f, 5.0f)] private float interactRadius = 1.0f;
        [SerializeField] private LayerMask layerMask;
        [SerializeField] private bool startActive = true;
        
        private IInteractable selectedInteractable;
        private bool isActive;
        
        private List<String> excludedTags = new List<String>();

        private void Awake()
        {
            isActive = startActive;
        }

        private void FixedUpdate()
        {
            IInteractable interactable = SearchForNearestInteractable();
            if (interactable != selectedInteractable)
            {
                selectedInteractable?.Deselect();
                selectedInteractable = interactable;
                selectedInteractable?.Select();
            }
        }
        
        public void Activate()
        {
            isActive = true;
        }

        public void Deactivate()
        {
            isActive = false;
            selectedInteractable?.Deselect();
            selectedInteractable = null;
        }

        public void Interact()
        {
            selectedInteractable?.Interact(player);
        }

        public void ExcludeTag(String tag) => excludedTags.Add(tag);
        public void IncludeTag(String tag) => excludedTags.Remove(tag);
        public void ResetExcludedTags() => excludedTags.Clear();

        private IInteractable SearchForNearestInteractable()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactRadius, layerMask);
            
            Collider2D nearestCollider = null;
            float nearestDistance = Mathf.Infinity;
            
            foreach (Collider2D collider in colliders)
            {
                if (excludedTags.Contains(collider.gameObject.tag)) continue;
                float distance = Vector3.Distance(transform.position, collider.transform.position);
                if (distance < nearestDistance)
                {
                    nearestCollider = collider;
                    nearestDistance = distance;
                }
            }
            
            if (!nearestCollider) return null;
            
            if (nearestCollider.TryGetComponent(out IInteractable interactable)) return interactable;
            
            Debug.LogWarning($"{nearestCollider.gameObject.name} is on the Interactable layer, but does not implement IInteractable!", nearestCollider.gameObject);
            return null;
            
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, interactRadius);
        }
    }
}
