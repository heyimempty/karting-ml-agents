using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KartGame.KartSystems;

public class Kart : MonoBehaviour
{
    public Renderer kartRenderer;
    Color kartDefaultColor;
    bool isPowerupOn;
    public float PowerUpTime = 5;
    ArcadeKart arcadeKart;
    float defaultspeed;
    float powerupSpeed = 30;
    public string Name;
    GameObject lastCheckPoint;
    public int totalCheckpoints;
    public float lastTime;
    float timer;

    // Start is called before the first frame update
    void Start()
    {
        kartDefaultColor = kartRenderer.material.color;
        arcadeKart = GetComponent<ArcadeKart>();
        defaultspeed = arcadeKart.baseStats.TopSpeed;
    }

    // Update is called once per frame
    void Update()
    {
         timer += Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            StartCoroutine(ActivatePowerUp());
        }else if(other.CompareTag("Checkpoint")){
            lastCheckPoint= other.gameObject;
            totalCheckpoints++;
            lastTime = timer;
        }
        ArcadeKart otherKart = other.GetComponent<ArcadeKart>();
        if(otherKart != null){
            otherKart.ChangeSpeed(5);
        }
        
    }
    
    IEnumerator ActivatePowerUp()
    {
       
        
        isPowerupOn = true;
        float powerupTimer = 0;
        while (powerupTimer <= PowerUpTime)
        {
            arcadeKart.baseStats.TopSpeed = powerupSpeed;
            powerupTimer += 0.1f;
            kartRenderer.material.color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
            yield return new WaitForSeconds(0.1f);
        }
        arcadeKart.baseStats.TopSpeed = defaultspeed;
        kartRenderer.material.color = kartDefaultColor;
        isPowerupOn = false;

    }
}
