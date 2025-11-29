using System;
using Unity.Collections;
using Unity.Netcode;

public struct LeaderboardEntityState : INetworkSerializable, IEquatable<LeaderboardEntityState>
{
    public ulong ClientId;
    public FixedString32Bytes PlayerName;
    public int Score;
    public int ColorIndex;
    
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref ClientId);
        serializer.SerializeValue(ref PlayerName);
        serializer.SerializeValue(ref Score);
        serializer.SerializeValue(ref ColorIndex);
    }

    public bool Equals(LeaderboardEntityState other)
    {
        return ClientId == other.ClientId && 
               PlayerName.Equals(other.PlayerName) &&
               Score == other.Score &&
               ColorIndex == other.ColorIndex;
    }
}
