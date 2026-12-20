using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KartColorChanger : MonoBehaviour
{
    public Renderer kartRenderer;
    public Color[] colors;
    private int currentColorIndex = 0;
    
    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(ChangeKartColor);
    }

    private void ChangeKartColor()
    {
        currentColorIndex++;
        if (currentColorIndex >= colors.Length)
        {
            currentColorIndex = 0;
        }
        kartRenderer.material.color = colors[currentColorIndex];
        
    }
}