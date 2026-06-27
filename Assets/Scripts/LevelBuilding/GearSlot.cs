using System;
using UnityEngine;

public class GearSlot : MonoBehaviour, IMechanism
{
    public event Action OnGearAttachedEvent;
    public event Action OnGearDetachedEvent;
    
    private Gear gear;
    private Rigidbody2D gearRbody;
    private MechanismSystem mechanismSystem;

    [SerializeField] private bool reverseGearRotation;

    private float gearStartRotation;
    private float mechanismStartProgress;
    private float mechanismProgress;

    public void OnGearAttached(Gear gear)
    {
        this.gear = gear;
        gearRbody = gear.GetComponent<Rigidbody2D>();
        gearStartRotation = gearRbody.rotation;
        mechanismStartProgress = mechanismProgress;
        OnGearAttachedEvent?.Invoke();
    }

    public void OnGearDetached()
    {
        gear = null;
        gearRbody = null;
        OnGearDetachedEvent?.Invoke();
    }

    public Gear GetGear() => gear;
    public bool HasGear() => gear;

    private void Update()
    {
        if (HasGear() && gear.isPlayerRiding && mechanismSystem)
        {
            float offset = GetNumCyclesCompleted() / mechanismSystem.GetGearCyclesToMove();
            if (reverseGearRotation) offset *= -1.0f;
            mechanismProgress = mechanismStartProgress + offset;
            LockMechanismProgress();
            mechanismSystem?.UpdateMechanismProgress(mechanismProgress);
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
        float rotationDiff = progressDiff * mechanismSystem.GetGearCyclesToMove() * 360.0f;
        if (reverseGearRotation) rotationDiff *= -1.0f;
        return gearStartRotation - rotationDiff;
    }

    public bool ValidateMechanism()
    {
        return true;
    }

    public void OnMechanismProgressUpdated(MechanismSystem system, float progress)
    {
        mechanismSystem = system;
        mechanismProgress = progress;
        if (HasGear() && !gear.isPlayerRiding)
        {
            gearRbody.rotation = ProgressToGearRotation(mechanismProgress);
        }
    }
}
