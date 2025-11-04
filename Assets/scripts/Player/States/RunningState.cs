
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
namespace Player
{
    public class RunningState : State
    {
        // constructor
        public RunningState(PlayerScript player, StateMachine sm) : base(player, sm)
        {
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Exit()
        {
            base.Exit();
        }

        public override void HandleInput()
        {
            base.HandleInput();
        }

        public override void LogicUpdate()
        {
            player.CheckForJump();
            player.CheckForIdle();
        }

        public override void PhysicsUpdate()
        {
            player.rb.AddForce(new Vector2(Input.GetAxisRaw("Horizontal"), 0) * 7.5f);
        }
    }
}