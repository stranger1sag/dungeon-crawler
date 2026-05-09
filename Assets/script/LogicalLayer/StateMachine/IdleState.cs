using UnityEngine;

public class IdleState : IState
{
    private FSM fsm;
    private PlayerBlackboard bb;
    public IdleState(FSM fsm)
    {
        this.fsm = fsm;
        this.bb = fsm.bb as PlayerBlackboard;
    }
    public void OnEnter()
    {
        //进入Idle状态的逻辑
        Debug.Log("Entering Idle State");
        bb.animator.SetBool("IsIdle",true);
    }
    public void OnExit()
    {
        //退出Idle状态的逻辑
        Debug.Log("Exiting Idle State");
        bb.animator.SetBool("IsIdle",false);
    }
    public void OnUpdate()
    {
        //Idle状态的更新逻辑
        //例如：检测输入，切换到Move状态
        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            fsm.SwitchToState(PlayerStateType.Move);
        }
    }
}