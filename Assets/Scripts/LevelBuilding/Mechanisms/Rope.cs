using UnityEngine;

public class Rope : MonoBehaviour, IMechanism
{
    [Header("References")]
    [SerializeField] private SpriteRenderer rope1;
    [SerializeField] private SpriteRenderer rope2;
    [SerializeField] private int spriteWidthInPixels;

    [Header("Settings")]
    [SerializeField] private int length = 1;
    [SerializeField] private int ropeSeparationInPixels = 1;
    [SerializeField] private float offsetMultiplier = 1.0f;
    [SerializeField] private bool reverseBothDirections;
    [SerializeField] private bool alternateDirections;

    [Space]
    [SerializeField, Range(0.0f, 1.0f)] private float previewOffset;

    private Material rope1Material;
    private Material rope2Material;

    private void OnValidate()
    {
        if (!rope1 || !rope2) return;
        rope1Material = rope1.material;
        rope2Material = rope2.material;
        
        float yPos = length / 2.0f;
        rope1.transform.localPosition = new Vector2((ropeSeparationInPixels + spriteWidthInPixels)/-32.0f, yPos);
        rope2.transform.localPosition = new Vector2((ropeSeparationInPixels + spriteWidthInPixels)/32.0f, yPos);
        rope1.size = new Vector2(spriteWidthInPixels/16.0f, length);
        rope2.size = new Vector2(spriteWidthInPixels/16.0f, length);
        
        SetRopeOffsets(previewOffset);
    }

    private void OnAwake()
    {
        rope1Material = rope1.material;
        rope2Material = rope2.material;
    }

    public bool ValidateMechanism()
    {
        return true;
    }

    public void OnMechanismProgressUpdated(MechanismSystem system, float progress)
    {
        SetRopeOffsets(progress);
    }

    private void SetRopeOffsets(float normalizedOffset)
    {
        float rope1Offset = normalizedOffset * (reverseBothDirections ? -1.0f : 1.0f);
        float rope2Offset = normalizedOffset * (reverseBothDirections ? -1.0f : 1.0f);
        if (alternateDirections) rope2Offset *= -1.0f;

        rope1Offset *= offsetMultiplier;
        rope2Offset *= offsetMultiplier;
        
        rope1Material?.SetFloat("_Offset", rope1Offset);
        rope2Material?.SetFloat("_Offset", rope2Offset);
    }
}
