using Interactables;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gear : MonoBehaviour, IInteractable
{
    [SerializeField] private float torque;
    [SerializeField] private TextMeshPro text;
    [SerializeField] public Transform playerRideParent;

    private Rigidbody2D rbody;
    
    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
        
        Deselect();
    }

    public void Move(Vector2 moveInput)
    {
        float finalTorque = -moveInput.x * torque;
        rbody.AddTorque(finalTorque);
        rbody.AddForce(moveInput * 0.1f);
    }

    public void Interact(Player player)
    {
        player.RideGear(this);
    }

    public void Select()
    {
        text.gameObject.SetActive(true);
    }

    public void Deselect()
    {
        text.gameObject.SetActive(false);
    }
}
