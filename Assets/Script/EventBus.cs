using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventBus
{
    private static Dictionary<Type, Delegate> _events = new Dictionary<Type, Delegate>();//딕셔너리. 아무 타입이 키값이고 delegate이 값이다.  delegate는 함수를 담는다.



    // 구독
    // 이벤트의 구독은 템플릿으로, 밑에 모여있는 구조체중 하나를 선택하고,  ( ) 안엔 함수의 주소값을 전달. 함수는 T와 같은 인자 하나를 가져야한다.
    public static void Subscribe<T>(Action<T> handler)
    {
        if (_events.TryGetValue(typeof(T), out var existing))
            _events[typeof(T)] = Delegate.Combine(existing, handler);
        else
            _events[typeof(T)] = handler;
    }

    // 해제
    // 이벤트의 구독헤제 역시 템플릿으로 진행된다. 구독을 끊을 대상을 밑에 구조체중 하나 선택하고 ( ) 안엔 해제할 함수 대상의 주소를 전달한다. 
    public static void Unsubscribe<T>(Action<T> handler)
    {
        if (_events.TryGetValue(typeof(T), out var existing))
            _events[typeof(T)] = Delegate.Remove(existing, handler);
    }

    // 발행
    //이벤트를 실행시킨다. 
    public static void Publish<T>(T eventData)
    {
        if (_events.TryGetValue(typeof(T), out var handler))
            (handler as Action<T>)?.Invoke(eventData);
    }

    public static void Clear()//그동안 구독된 모든 이벤트를 구독 해제 시킬수 있는 버튼... 씬이 바뀔때 자동 실행되도록 만들었다.
    {
        _events.Clear();
    }







    // 이벤트는 템플릿으로 정의된다. 템플릿에 들어갈 수 있는 자료형들을 여기에 모아둔다.







    /////////////////////////////////////////////////////////// ///////////////////////////////////////////////////////////
    /// <summary>
    /// 뭔가 일이 발생했어요! 하는 이벤트들 
    /// 매니저들은 무슨 일이 발생하면 무슨 행동을 할지 지정받을 수 있는 구조가 됨
    /// </summary>
   


    //public struct FSMChanged { public string stateName; }//상태기 ???에서 ??? 로 바뀌었어요(서버)

    //public struct GraveOpenButtonClicked { }//무덤 버튼이 눌렸어요(클라전용?)
   
    public struct EndTurnButtonPutted { };//턴 엔드 버튼이 눌렸어요

    public struct AlarmGetted { public string text;  };//서버로부터 메시지가 날아왔어요


    /////////////////////////////////////////////////////////// ///////////////////////////////////////////////////////////



    /// <summary>
    /// 연출 관련 이벤트들. UI에 보여주는 것만을 바꾸거나, 이펙트 등이 들어갈수 있을듯함 
    /// 해당 이벤트들은 실행되어도 게임내 데이터를 바꾸지는 않음.
    /// </summary>



   


    /////////////////////////////////////////////////////////// ///////////////////////////////////////////////////////////




    /// <summary>
    /// 무언가를 해달라고 요청하는 이벤트. ) 플레이어 hp나 적hp또는 에너지를 바꿔달라고 요청하는 이벤트들이 있다. 
    /// //이 이벤트가 실행되면 실제로 데이터가 바뀐뒤, UI를 업데이트 해달라는 이벤트가 다음에 배치되어있을 가능성이 높다.
    /// </summary>

  









    /////////////////////////////////////////////////////////// ///////////////////////////////////////////////////////////










}
