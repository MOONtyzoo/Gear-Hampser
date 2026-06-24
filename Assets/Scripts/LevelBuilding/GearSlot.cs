using UnityEngine;

public class GearSlot : MonoBehaviour
{
    [SerializeField] private float cyclesToFullyMoveMechanism = 5.0f;
    
    private Gear gear;
    private Rigidbody2D gearRbody;

    private float gearStartRotation;
    private float mechanismStartProgress;
    private float mechanismProgress;

    public void OnGearAttached(Gear gear)
    {
        this.gear = gear;
        gearRbody = gear.GetComponent<Rigidbody2D>();
        gearStartRotation = gearRbody.rotation;
        mechanismStartProgress = mechanismProgress;
    }

    public void OnGearDetached()
    {
        this.gear = null;
        gearRbody = null;
    }

    public Gear GetGear() => gear;
    public bool HasGear() => gear;

    private void Update()
    {
        if (HasGear())
        {
            mechanismProgress = mechanismStartProgress + GetNumCyclesCompleted() / cyclesToFullyMoveMechanism;
            LockMechanismProgress();
            Debug.Log(mechanismProgress);
        }
    }

    private void LockMechanismProgress()
    {
        if (mechanismProgress < 0.0f)
        {
            gearRbody.angularVelocity = 0.0f;
            gearRbody.rotation = ProgressToGearRotation(0.0f);
        }

        if (mechanismProgress > 1.0f)
        {
            gearRbody.angularVelocity = 0.0f;
            gearRbody.rotation = ProgressToGearRotation(1.0f);
        }
    }

    private float GetNumCyclesCompleted() => -(gearRbody.rotation - gearStartRotation) / 360.0f;
    private float ProgressToGearRotation(float progress)
    {
        float progressDiff = progress - mechanismStartProgress;
        float rotationDiff = progressDiff * cyclesToFullyMoveMechanism * 360.0f;
        return gearStartRotation - rotationDiff;
    }
    
    public float GetMechanismProgress() => mechanismProgress;
    public void SetMechanismProgress(float progress) => mechanismProgress = progress;
}
