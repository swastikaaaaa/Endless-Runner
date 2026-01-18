using System; 
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class gameEvent
{
    public static event Action OnPlayerAccident;

    public static void TriggerPlayerAccident()
    {
        OnPlayerAccident?.Invoke();
    }

}