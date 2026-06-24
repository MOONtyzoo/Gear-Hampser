using UnityEngine;

public class GearSlot : MonoBehaviour
{
    private Gear gear;

    public void OnGearAttached(Gear gear)
    {
        this.gear = gear;
    }

    public void OnGearDetached(Gear gear)
    {
        this.gear = null;
    }

    public Gear GetGear() => gear;
    public bool HasGear() => gear;
}
