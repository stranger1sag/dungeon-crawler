public class DeathState : IState
{
    private FSM fsm;
    private PlayerBlackboard bb;
    public DeathState(FSM fsm)
    {
        this.fsm = fsm;
        bb = fsm.bb as PlayerBlackboard;
    }
    public void OnEnter()
    {
        
        bb.animator.SetTrigger("Die");
        //禁用碰撞和攻击
        foreach (var col in bb.hitBox.collider2Ds)
        {
            col.enabled = false;
        }
        foreach (var col in bb.hurtBox.collider2Ds)
        {
            col.enabled = false;
        }
    }

    public void OnExit()
    {
        
    }

    public void OnUpdate()
    {
        
    }
}