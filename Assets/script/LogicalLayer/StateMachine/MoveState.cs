using UnityEngine;

public class MoveState : IState
{
    private FSM fsm;
    private PlayerBlackboard bb;
    public MoveState(FSM fsm)
    {
        this.fsm = fsm;
        this.bb = fsm.bb as PlayerBlackboard;
    }
    public void OnEnter()
    {
        //进入Move状态的逻辑
        Debug.Log("Entering Move State");
        bb.animator.SetBool("IsMove",true);
    }
    public void OnExit()
    {
        //退出Move状态的逻辑
        Debug.Log("Exiting Move State");
        bb.animator.SetBool("IsMove",false);
    }
    public void OnUpdate()
    {
        //Move状态的更新逻辑
        //例如：检测输入，切换到Idle状态
        if (Mathf.Abs(Input.GetAxis("Horizontal")) <=0.1 && Mathf.Abs(Input.GetAxis("Vertical")) <=0.1)
        {
            fsm.SwitchToState(PlayerStateType.Idle);
        }
    }
}