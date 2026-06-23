using System;
using System.Collections.Generic;
using UnityEngine;

public class WarpPipe : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Colors color;
    [SerializeField] private Transform teleportTransform;
    [SerializeField] private SpriteRenderer spriteRenderer;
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

    private void OnDrawGizmos()
    {
        if (connectedWarpPipe == null) return;
        if (color == Colors.Blue) Gizmos.color = Color.cornflowerBlue;
        if (color == Colors.Green) Gizmos.color = Color.mediumSeaGreen;
        if (color == Colors.Purple) Gizmos.color = Color.mediumPurple;
        Gizmos.DrawLine(transform.position, connectedWarpPipe.transform.position);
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
