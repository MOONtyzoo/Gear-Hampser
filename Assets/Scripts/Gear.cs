using UnityEngine;
using UnityEngine.InputSystem;

public class Gear : MonoBehaviour
{
    [SerializeField] private float torque;

    private Rigidbody2D rbody;
    
    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
    }
    
    private void Update()
    {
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
}
