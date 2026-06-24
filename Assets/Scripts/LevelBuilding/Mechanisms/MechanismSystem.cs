using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MechanismSystem : MonoBehaviour
{
    [SerializeField, Range(0.0f, 1.0f)] private float initialMechanismProgress; 
    [SerializeField] private float gearCyclesToMove = 5.0f;

    private float mechanismProgress;
    
    private List<GameObject> connectedMechanisms = new();
    
    public void Setup()
    {
        connectedMechanisms.Clear();
        foreach (Transform child in transform)
        {
            
            IMechanism mechanism = child.GetComponent<IMechanism>();
            if (mechanism == null)
            {
                Debug.LogError($"{child.name} does not have have the mechanism interface!", child.gameObject);
                return;
            }
            connectedMechanisms.Add(child.gameObject);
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

    private void UpdateMechanismProgress(float progress)
    {
        mechanismProgress = progress;
        foreach (GameObject mechanismObject in connectedMechanisms)
        {
            IMechanism mechanism = mechanismObject.GetComponent<IMechanism>();
            mechanism.OnMechanismProgressUpdated(mechanismProgress);
        }
    }
}
