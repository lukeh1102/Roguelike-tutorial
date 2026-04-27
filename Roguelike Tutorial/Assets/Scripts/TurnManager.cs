using Unity.Mathematics;
using UnityEngine;

public class TurnManager
{
    public event System.Action OnTick;
    private int m_turnCount;

    public TurnManager()
    {
        m_turnCount = 1;
    }

    public void Tick()
    {m_turnCount += 1;
    OnTick?.Invoke();//? is a special C# syntax used to test if OnTick is null. Same as if(OnTick != null). 
                     //Invokes event call back declared at top of class
    }
    
}
