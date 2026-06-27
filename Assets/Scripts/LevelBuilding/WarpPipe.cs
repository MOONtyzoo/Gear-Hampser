using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using Unity.VisualScripting;
using UnityEngine;

public class WarpPipe : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform teleportTransform;
    
    [Header("Settings")]
    [SerializeField] private Colors color;
    [SerializeField, Range(0.0f, 150.0f)] private float minWarpVelocityH = 25.0f;
    [SerializeField, Range(0.0f, 30.0f)] private float minWarpVelocityV = 10.0f;
    [SerializeField, Range(0.0f, 1.0f)] private float warpVelocityCarry = 0.5f;
    [SerializeField, Range(0.0f, 5.0f)] private float warpCooldown = 0.5f;

    [Header("Feedbacks")]
    [SerializeField] private MMF_Player enterFeedback;
    [SerializeField] private MMF_Player exitFeedback;

    private Coroutine cooldownRoutine;
    private bool isOnCooldown;
    
    public enum Colors
    {
        Blue,
        Green,
        Purple,
    }

    [Header("Visual")]
    [SerializeField] private List<Sprite> colorSprites;
    
    private WarpPipe connectedWarpPipe;
    
    private void OnValidate()
    {
        spriteRenderer.sprite = colorSprites[(int)color];
        ValidateConnection();
    }

    private void Awake()
    {
        ValidateConnection();
    }

    private void OnDrawGizmos()
    {
        if (connectedWarpPipe == null) return;
        if (color == Colors.Blue) Gizmos.color = Color.cornflowerBlue;
        if (color == Colors.Green) Gizmos.color = Color.mediumSeaGreen;
        if (color == Colors.Purple) Gizmos.color = Color.mediumPurple;
        Gizmos.DrawLine(transform.position, connectedWarpPipe.transform.position);
    }

    public void WarpPlayer(Player player)
    {
        Rigidbody2D playerRbody = player.GetComponent<Rigidbody2D>();
        playerRbody.position = connectedWarpPipe.teleportTransform.position;
        player.ClearTrail();
        LevelManager.Instance.UpdateRoomPosition(instant: true);
        
        Vector4 transformedVelocity = new Vector4(playerRbody.linearVelocityX, playerRbody.linearVelocityY, 0.0f, 0.0f);
        transformedVelocity = transform.InverseTransformDirection(transformedVelocity);
        transformedVelocity.x = 0.0f; // Removes all movement lateral to the pipe's direction
        float velocityCarryOver = Mathf.Max(-transformedVelocity.y, 0.0f); // Only carry over velocity pointing into the pipe
        velocityCarryOver *= warpVelocityCarry;

        float minWarpVelocity = Mathf.Abs(connectedWarpPipe.transform.up.x) > Mathf.Abs(connectedWarpPipe.transform.up.y) ? minWarpVelocityH : minWarpVelocityV;
        playerRbody.linearVelocity = connectedWarpPipe.transform.up * Mathf.Max(minWarpVelocity, velocityCarryOver);
        
        StartCooldown();
        connectedWarpPipe.StartCooldown();
        
        enterFeedback?.PlayFeedbacks();
        connectedWarpPipe?.exitFeedback.PlayFeedbacks();
    }
    
    public bool IsOnCooldown() => isOnCooldown;

    private void StartCooldown()
    {
        if (cooldownRoutine != null) StopCoroutine(cooldownRoutine);
        StartCoroutine(CooldownCoroutine());
    }

    private IEnumerator CooldownCoroutine()
    {
        float timer = 0.0f;
        isOnCooldown = true;
        spriteRenderer.color = Color.grey;
        while (timer < warpCooldown)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        isOnCooldown = false;
        spriteRenderer.color = Color.white;
        cooldownRoutine = null;
    }

    private void ValidateConnection()
    {
        if (connectedWarpPipe && color != connectedWarpPipe.color) DisconnectPipe(this);
        if (connectedWarpPipe) return;
        
        GameObject[] warpPipes = GameObject.FindGameObjectsWithTag("WarpPipe");
        foreach (GameObject warpPipe in warpPipes)
        {
            WarpPipe warpPipeComponent = warpPipe.GetComponent<WarpPipe>();
            if (warpPipeComponent == this) continue;
            if (warpPipeComponent.connectedWarpPipe != null) continue;
            if (warpPipeComponent.color == color)
            {
                ConnectPipes(this, warpPipeComponent, color);
                break;
            }
        }
    }

    private static void ConnectPipes(WarpPipe a, WarpPipe b, Colors color)
    {
        a.color = color;
        b.color = color;
        a.connectedWarpPipe = b;
        b.connectedWarpPipe = a;
    }

    private static void DisconnectPipe(WarpPipe a)
    {
        WarpPipe b = a.connectedWarpPipe;
        a.connectedWarpPipe = null;
        b.connectedWarpPipe = null;
    }
}
