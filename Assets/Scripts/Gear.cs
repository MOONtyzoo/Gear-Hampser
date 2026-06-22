using Interactables;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gear : MonoBehaviour, IInteractable
{
    [SerializeField] private float torque;
    [SerializeField] private TextMeshPro text;

    private Rigidbody2D rbody;
    
    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
        
        Deselect();
    }
    
    private void Update()
    {
        text.transform.position = transform.position + Vector3.up * 2.0f;
        text.transform.rotation = Quaternion.identity;
        
        if (Keyboard.current.jKey.isPressed)
        {
            rbody.AddTorque(torque);
            rbody.AddForce(Vector2.left * 0.1f);
        }

        if (Keyboard.current.lKey.isPressed)
        {
            rbody.AddTorque(-torque);
            rbody.AddForce(Vector2.right * 0.1f);
        }
    }

    public void Interact()
    {
        throw new System.NotImplementedException();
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
