using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerColorChanger : MonoBehaviour
{
    public Renderer playerRenderer;
    public Color[] colors;
    private int currentColorIndex = 0;
    
    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(ChangePlayerColor);
    }

    private void ChangePlayerColor()
    {
        currentColorIndex++;
        if (currentColorIndex >= colors.Length)
        {
            currentColorIndex = 0;
        }
        playerRenderer.material.color = colors[currentColorIndex];
        
    }
}


