using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class StartManager : MonoBehaviour
{
    [SerializeField] TMP_InputField severIp;
    [SerializeField] TMP_InputField severPort;
    [SerializeField] TMP_InputField userId;
    [SerializeField] Button startButton;
    [SerializeField] StartSceneController startSceneController;



    private void Start()
    {
        startButton.onClick.AddListener(TryConnectServer);
    }

    void TryConnectServer()
    {
        if (NetworkManager.instance == null)
        {
            Debug.LogWarning("서버매니저가 없다!");
            return;
        }


        if (severIp.text == "" || severPort.text == "" || userId.text == "")
        {
            Debug.LogWarning("입력이 안된 칸이 있다");
            return;
        }
        int port;
        if (int.TryParse(severPort.text, out port) == false)
        {
            Debug.LogWarning("포트번호는 숫자여야한다");
            return;
        }

        NetworkManager.instance.ChangeInform(severIp.text, port, new NetworkManager.UserInform { id = userId.text });//연결전 우선 정보를 인풋에 맞게 변경하기

        if (NetworkManager.instance.TryConnect())//연결시도
        {

            startSceneController?.LoadGameScene();



        }
        else
        {
            //연결실패
        }




    }


}
