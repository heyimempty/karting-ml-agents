using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;

public class RaceController : MonoBehaviour
{

    public TextMeshProUGUI[] positionsText;
    public static RaceController instance;

    public List<Kart> racers;
    public List<Kart> Positions;
    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        SetPositionsText();
        InvokeRepeating("UpdatePositions",0.5f,0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void UpdatePositions(){
        Positions = racers.OrderByDescending(racer => racer.totalCheckpoints).ThenBy(racer => racer.lastTime).ToList();
        SetPositionsText();
    }

    void SetPositionsText(){
        for(int i = 0; i < positionsText.Length;i++ ){
            positionsText[i].text = Positions[i].Name;
        }
    }
}
