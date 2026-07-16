using System;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using UnityEditor.Sprites;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UI;
using static Common;

public class NetworkManager : MonoBehaviour
{
    TcpClient client;
    NetworkStream stream;
    Thread receiveThread;

    public string serverIP = "127.0.0.1";

    public int port = 8080;

    public struct UserInform
    {

        public string id;
    }
    public UserInform userInform = new UserInform { id = "HelloUser" };


    public static NetworkManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else if (instance != null)
        {
            Destroy(this);
        }



    }



    void Start()
    {
        //TryConnect()
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Send("Hello");
        }
    }




    private void OnEnable()
    {
        EventBus.Subscribe<EventBus.EndTurnButtonPutted>(e_SendEndTurnButtonPutted);
        EventBus.Subscribe<EventBus.AlarmGetted>(e_GetedTextAlarm);

    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<EventBus.EndTurnButtonPutted>(e_SendEndTurnButtonPutted);
        EventBus.Unsubscribe<EventBus.AlarmGetted>(e_GetedTextAlarm);
    }









    public void ChangeInform(string serverIP, int serverPort, UserInform userInform)
    {
        this.serverIP = serverIP;

        this.port = serverPort;

        this.userInform = userInform;

    }

    public bool TryConnect()
    {
        try
        {
            client = new TcpClient(serverIP, port);
            stream = client.GetStream();

            Debug.Log("서버 연결 성공!");


            byte[] data = Encoding.UTF8.GetBytes(userInform.id);
            stream.Write(data, 0, data.Length);


            receiveThread = new Thread(ReceiveLoop);
            receiveThread.IsBackground = true;
            receiveThread.Start();

            return true;
        }
        catch (Exception e)
        {
            Debug.Log("연결 실패 : " + e.Message);

            return false;
        }
    }

    void Send(string message)
    {
        if (stream == null) return;

        byte[] data = Encoding.UTF8.GetBytes(message);

        stream.Write(data, 0, data.Length);

        Debug.Log("보냄 : " + message);
    }

    void Send(byte[] message)
    {
        if (stream == null) return;

     
        stream.Write(message, 0, message.Length);

        Debug.Log("보냄 : " + message);
    }

    void ReceiveLoop()//스레드에서 실행할것이다. 클라에서 날아온 패킷을 처리하기.
    {
        byte[] buffer = new byte[1024];





        while (client != null && client.Connected)
        {
            try
            {
                int size = stream.Read(buffer, 0, buffer.Length);

                if (size > 0)
                {
                    //string msg = Encoding.UTF8.GetString(buffer, 0, size); 서버는 바이너리로 오므로 먹통이 되서 주석처리
                    Debug.Log("무언갈 받았다");
                    HandlePacket(buffer);

                }




            }
            catch
            {
                break;
            }
        }
    }

    void HandlePacket(byte[]buffer)//서버측에서 뭐가 날아오면 어떻게 처리할지에 대해서.
    {
        PacketType type = (PacketType)BitConverter.ToInt32(buffer, 0);//패킷의 타입을 받을수 있을지도

        switch (type)
        {
            case PacketType.UseCard:
                {
                    Common.UseCardPacket packet =
                        BytesToStruct<Common.UseCardPacket>(buffer, Marshal.SizeOf<Common.UseCardPacket>()); //가져온 값을 패킷(구조체)복원함.

                    Debug.Log(packet.cardId);
                    break;
                }

            case PacketType.EndTurnButton:
                {
                    Common.EndTurnButtonPutted packet =
                        BytesToStruct<Common.EndTurnButtonPutted>(buffer, Marshal.SizeOf<Common.EndTurnButtonPutted>());//가져온 값을 패킷(구조체)복원함.

                    Debug.Log("상대 턴 종료");
                    break;
                }

            case PacketType.TryBlockButton:
                {
                    Common.TryBlockButtonPutted packet =
                        BytesToStruct<Common.TryBlockButtonPutted>(buffer, Marshal.SizeOf<Common.TryBlockButtonPutted>());//가져온 값을 패킷(구조체)복원함.




                    Debug.Log("방어 시도");
                    break;
                }

            case PacketType.Alarm:
                {
                    Common.AlarmPacket packet = BytesToStruct<Common.AlarmPacket>(buffer, Marshal.SizeOf<Common.AlarmPacket>());//가져온 값을 패킷(구조체)복원함.


               
                    //string bufferText = Encoding.UTF8.GetString(packet.text).TrimEnd('\0');//바이너리면 이렇게 변환해야 정상적일것이다.


                    string bufferText = Encoding.UTF8.GetString(packet.text).TrimEnd('\0');
                    EventBus.Publish<EventBus.AlarmGetted>(new EventBus.AlarmGetted { text = bufferText });
                    Debug.Log("메시지를받음");








                    break;
                }
        }
    }

    void OnDestroy()
    {
        if (receiveThread != null)
            receiveThread.Abort();

        if (stream != null)
            stream.Close();

        if (client != null)
            client.Close();
    }



    public static byte[] StructToBytes<T>(T packet) where T : struct//어떤 값을 바이러니화하는 함수라 보자. ai가 만들었다.
    {
        int size = Marshal.SizeOf(typeof(T));

        byte[] bytes = new byte[size];

        IntPtr ptr = Marshal.AllocHGlobal(size);

        try
        {
            Marshal.StructureToPtr(packet, ptr, false);
            Marshal.Copy(ptr, bytes, 0, size);
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }

        return bytes;
    }
    public static T BytesToStruct<T>(byte[] bytes, int size)//바이너리로 받아진걸 구조체화
    {
        IntPtr ptr = Marshal.AllocHGlobal(size);

        Marshal.Copy(bytes, 0, ptr, size);

        T result = Marshal.PtrToStructure<T>(ptr);

        Marshal.FreeHGlobal(ptr);

        return result;
    }
    public void e_SendEndTurnButtonPutted(EventBus.EndTurnButtonPutted e)//엔드턴 버튼을 누르면 서버쪽에 내가 엔드턴버튼 눌렀다고 알려주기 위해서..
    {
        Debug.Log("통신시도..");

        if (client == null || !client.Connected || stream == null)
            return;


        Debug.Log("통신시도 2차..");


        EndTurnButtonPutted packet = new EndTurnButtonPutted
        {
            type = Common.PacketType.EndTurnButton
        };


        Send(StructToBytes(packet));
 
    }

    public void e_GetedTextAlarm(EventBus.AlarmGetted e)
    {
 
        Debug.Log(e.text);
    }


}