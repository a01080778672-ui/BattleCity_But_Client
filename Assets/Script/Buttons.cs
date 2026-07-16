using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Buttons : MonoBehaviour
{
    [SerializeField] Button TurnEndButton;


    private void Start()
    {
        if(TurnEndButton!=null)
        {
            TurnEndButton.onClick.AddListener(EndTurnPut);
        }
    }
    void EndTurnPut()
    {
        EventBus.Publish<EventBus.EndTurnButtonPutted>(new EventBus.EndTurnButtonPutted { });
    }


}
