using Player;
using System;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

namespace Player
{
    public class JumpingState : State
    {
        public JumpingState(PlayerScript player, StateMachine sm) : base(player, sm)
        {

        }

        void Awake()
        {
            
        }
        public override void Enter()
        {
            if (player.grounded)
            {
                player.rb.linearVelocityY = player.jumpHeight;
            }
        }
        public override void Exit()
        {
            
        }
        public override void LogicUpdate()
        {
            player.CheckForRun();
            player.CheckForIdle();
        }
        public override void PhysicsUpdate()
        {
            player.rb.AddForce(new Vector2(Input.GetAxisRaw("Horizontal"), 0) * 5);
        }
    }
}