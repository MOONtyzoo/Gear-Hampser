using UnityEngine;

public interface IMechanism
{
    public bool ValidateMechanism();
    public void OnMechanismProgressUpdated(float progress);
}
