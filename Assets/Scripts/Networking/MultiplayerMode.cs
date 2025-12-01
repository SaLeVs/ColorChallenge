using UnityEngine;

public static class MultiplayerMode
{
    public static bool IsOnline { get; private set; }
    
    public static void SetOnline() => IsOnline = true;
    public static void SetLan() => IsOnline = false;
}
