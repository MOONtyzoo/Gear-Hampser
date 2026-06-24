using UnityEngine;

public class GearSlot : MonoBehaviour
{
    private Gear gear;

    public void OnGearSlotted(Gear gear)
    {
        this.gear = gear;
    }

    public void OnGearUnslotted(Gear gear)
    {
        this.gear = null;
    }

    public Gear GetGear() => gear;
    public bool HasGear() => gear;
}
