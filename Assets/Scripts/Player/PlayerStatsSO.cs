using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSO", menuName = "Scriptable Objects/PlayerSO")]
public class PlayerStatsSO : ScriptableObject
{
    [Header("Hamster Mode")]
    [SerializeField, Range(1.0f, 20.0f)] public float walkSpeed;
    [SerializeField, Range(1.0f, 50.0f)] public float walkAccel;
    [SerializeField, Range(0.1f, 3.0f)] public float jumpDuration;
    [SerializeField, Range(0.1f, 10.0f)] public float jumpHeight;
    [Tooltip("What portion of velocity is cut off when releasing jump in mid-air")]
    [SerializeField, Range(0.0f, 1.0f)] public float jumpCutoff;
    [Tooltip("Multiplies gravity when falling")]
    [SerializeField, Range(1.0f, 10.0f)] public float downGravMult;

    [Header("Gear Mode")]
    [SerializeField, Range(0.5f, 10.0f)] public float gearGravityScale;
    [SerializeField] public float gearTorque;
    [SerializeField] public float gearDamping;
    [SerializeField] public PhysicsMaterial2D gearPhysicsMat;
    
    [Header("Assists")]
    [Tooltip("How much time the jump input is buffered for. Useful for pressing a jump input just before landing on ground.")]
    [SerializeField, Range(0.0f, 1.0f)] public float jumpBuffer;
    [SerializeField, Range(0.0f, 1.0f)] public float coyoteTime;
}
