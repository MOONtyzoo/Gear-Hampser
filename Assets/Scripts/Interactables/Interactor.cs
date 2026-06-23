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
            
            IInteractable nearestInteractable = null;
            float nearestDistance = Mathf.Infinity;
            
            foreach (Collider2D overlappedCollider in colliders)
            {
                if (excludedTags.Contains(overlappedCollider.gameObject.tag)) continue;
                if (overlappedCollider.TryGetComponent(out IInteractable interactable))
                {
                    if (!interactable.CanInteract()) continue;
                    
                    float distance = Vector3.Distance(transform.position, overlappedCollider.transform.position);
                    if (distance < nearestDistance)
                    {
                        nearestInteractable = interactable;
                        nearestDistance = distance;
                    }
                }
                else
                {
                    Debug.LogWarning($"{overlappedCollider.gameObject.name} is on the Interactable layer, but does not implement IInteractable!", overlappedCollider.gameObject);
                }
            }
            
            return nearestInteractable;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, interactRadius);
        }
    }
}
