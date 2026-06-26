using UnityEngine;

public class Rope : MonoBehaviour, IMechanism
{
    [Header("References")]
    [SerializeField] private SpriteRenderer rope1;
    [SerializeField] private SpriteRenderer rope2;
    [SerializeField] private Material ropeMat;
    [SerializeField] private int spriteWidthInPixels;

    [Header("Settings")]
    [SerializeField] private int length = 1;
    [SerializeField] private int ropeSeparationInPixels = 1;
    [SerializeField] private float offsetMultiplier = 1.0f;
    [SerializeField] private bool reverseBothDirections;
    [SerializeField] private bool alternateDirections;

    private void OnValidate()
    {
        if (!rope1 || !rope2) return;
        
        float yPos = length / 2.0f;
        rope1.transform.localPosition = new Vector2((ropeSeparationInPixels + spriteWidthInPixels)/-32.0f, yPos);
        rope2.transform.localPosition = new Vector2((ropeSeparationInPixels + spriteWidthInPixels)/32.0f, yPos);
        rope1.size = new Vector2(spriteWidthInPixels/16.0f, length);
        rope2.size = new Vector2(spriteWidthInPixels/16.0f, length);
    }

    private void Awake()
    {
        rope1.material = ropeMat;
        rope2.material = ropeMat;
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
        if (!Application.isPlaying) return;
        float rope1Offset = normalizedOffset * (reverseBothDirections ? -1.0f : 1.0f);
        float rope2Offset = normalizedOffset * (reverseBothDirections ? -1.0f : 1.0f);
        if (alternateDirections) rope2Offset *= -1.0f;

        rope1Offset *= offsetMultiplier;
        rope2Offset *= offsetMultiplier;
        
        rope1.material?.SetFloat("_Offset", rope1Offset);
        rope2.material?.SetFloat("_Offset", rope2Offset);
    }
}
