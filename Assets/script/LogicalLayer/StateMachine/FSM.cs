using System.Collections.Generic;
using UnityEngine;

public class FSM
{
    //当前状态
    private IState currentState;
    public Blackboard bb;
    private Dictionary<PlayerStateType, IState> states;
    //构造函数
    public FSM(Blackboard bb)
    {
        this.bb = bb as PlayerBlackboard;
        this.states = new Dictionary<PlayerStateType, IState>();
    }
    public void AddState(PlayerStateType type, IState state)
    {
        if (states.ContainsKey(type))
        {
            Debug.Log("State already exists: " + type);
            return;
        }
        states[type] = state;
    }
    public bool IsCurrentState(PlayerStateType type)
    {
        return currentState == states[type];
    }
    public void SwitchToState(PlayerStateType newState)
    {
        currentState?.OnExit();
        currentState = states[newState];
        currentState.OnEnter();
    }
    public void OnEnter()
    {
        currentState?.OnEnter();
    }
    public void OnExit()
    {
        currentState?.OnExit();
    }
    public void OnUpdate()
    {
        currentState?.OnUpdate();
    }
}
