using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MechanismSystem : MonoBehaviour
{
    [SerializeField, Range(0.0f, 1.0f)] private float initialMechanismProgress; 
    [SerializeField] private float gearCyclesToMove = 5.0f;

    private float mechanismProgress;

    [SerializeField] private List<GameObject> connectedMechanisms;

    private void Awake()
    {
        Setup();
    }
    
    public void Setup()
    {
        foreach (GameObject mechanismObject in connectedMechanisms)
        {
            
            IMechanism mechanism = mechanismObject.GetComponent<IMechanism>();
            if (mechanism == null)
            {
                Debug.LogError($"{mechanismObject.name} does not have have the mechanism interface!", mechanismObject);
                return;
            }
        }
        
        if (!ValidateSystem()) return;
        UpdateMechanismProgress(initialMechanismProgress);
    }
    
    public bool ValidateSystem()
    {
        foreach (GameObject mechanismObject in connectedMechanisms)
        {
            IMechanism mechanism = mechanismObject.GetComponent<IMechanism>();
            bool result = mechanism.ValidateMechanism();
            if (result)
            {
                Debug.Log($"Mechanism ({mechanismObject.name}) validated!");                
            }
            else
            {
                Debug.LogError($"Mechanism ({mechanismObject.name}) is not valid!");
                Debug.LogError($"Mechanism System ({name}) is not valid!");
                return false;
            } 
        }
        
        Debug.Log($"Mechanism System ({name}) validated!");
        return true;
    }

    private void OnValidate()
    {
        UpdateMechanismProgress(initialMechanismProgress);
    }

    public void UpdateMechanismProgress(float progress)
    {
        mechanismProgress = progress;
        foreach (GameObject mechanismObject in connectedMechanisms)
        {
            IMechanism mechanism = mechanismObject.GetComponent<IMechanism>();
            mechanism.OnMechanismProgressUpdated(this, mechanismProgress);
        }
    }
    
    public float GetGearCyclesToMove() => gearCyclesToMove;
}
