using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class Common 
{
    public enum PacketType:int
    {
        UseCard = 1,
        EndTurnButton,
        TryBlockButton,
        Alarm
    };

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct UseCardPacket
    {
        public PacketType type;
        public int cardId;
    };
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct EndTurnButtonPutted { public PacketType type; };
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TryBlockButtonPutted { public PacketType type; };

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct AlarmPacket
    {
        public PacketType type;

        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]//c++과 동일한 크기를 맞춰야함 그런데 char[128]이면 여기선 이렇게 맞춰야함
        public byte[] text;
    };


    public enum ZoneType
    {
        None = 0,
        PlayerHandZone,
        PlayerBlockZone,
        PlayerDeckZone,
        PlayerGraveZone,
        EnemyHandZone,
        EnemyBlockZone,
        EnemyDeckZone,
        EnemyGraveZone,
        PlayerAttackZone,
        EnemyAttackZone

    }
}
