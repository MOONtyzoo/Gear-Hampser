using UnityEngine;

public interface IMechanism
{
    public bool ValidateMechanism();
    public void OnMechanismProgressUpdated(MechanismSystem system, float progress);
}
