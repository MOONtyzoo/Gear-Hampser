using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gearboxTrackerText;

    public void SetGearboxesActivated(int gearboxesActivated, int gearboxesTotal)
    {
        gearboxTrackerText.text = $"{gearboxesActivated.ToString()}/{gearboxesTotal.ToString()}";
    }
}
