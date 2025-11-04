using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.VFX;

namespace Player
{


    public class PlayerScript : MonoBehaviour
    {
        public Rigidbody2D rb;
        public BoxCollider2D box2d;

        // variables holding the different player states
        public IdleState idleState;
        public RunningState runningState;
        public JumpingState jumpingState;

        public StateMachine sm;

        public float jumpHeight;
        public bool grounded;
        public bool moving;
        public LayerMask groundLayer;
        public float speed;
        private float oldPosition;
        private float newPosition;

        // Start is called before the first frame update
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            sm = gameObject.AddComponent<StateMachine>();
            box2d = GetComponent<BoxCollider2D>();

            // add new states here
            idleState = new IdleState(this, sm);
            runningState = new RunningState(this, sm);
            jumpingState = new JumpingState(this, sm);

            // initialise the statemachine with the default state
            sm.Init(idleState);
        }

        // Update is called once per frame
        public void Update()
        {
            sm.CurrentState.LogicUpdate();

            //output debug info to the canvas
            string s;
            s = string.Format("last state={0}\ncurrent state={1}", sm.LastState, sm.CurrentState);

            UIscript.ui.DrawText(s);

            UIscript.ui.DrawText("Press I for idle / R for run");
            print(speed);
        }

        void FixedUpdate()
        {
            grounded = GroundCheck();
            sm.CurrentState.PhysicsUpdate();

            if (Input.GetAxisRaw("Horizontal") >= 1)
            {
                moving = true;
                transform.rotation = Quaternion.Euler(0, 0, 0); 
            }
            else if (Input.GetAxisRaw("Horizontal") <= -1)
            {
                moving = true;
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
            else
            {
                moving = false;
            }
            speed = MathF.Abs(oldPosition - transform.position.x);
            oldPosition = transform.position.x;
        }

        public bool GroundCheck()
        {
            float rayLength = 0.1f;
            bool hitSomething = false;

            Vector3 offset = new Vector3(0, 0, 0);
            RaycastHit2D hit;

            hit = Physics2D.Raycast(transform.position + offset, Vector2.down, rayLength, groundLayer);

            if (hit.collider != null)
            {
                hitSomething = true;
            }

            return hitSomething;
        }

        public void CheckForJump()
        {
            if (Input.GetKey("z"))
            {   
                if (grounded == true)
                {
                    sm.ChangeState(jumpingState);
                }
                else { print("cant jump, in air"); }
                return;
            }
            else if (!grounded) { sm.ChangeState(jumpingState); }
        }

        public void CheckForRun()
        {
            if (moving && grounded)
            {
                sm.ChangeState(runningState);
                return;
            }
        }
        public void CheckForIdle()
        {
            if (!moving && grounded)
            {
                sm.ChangeState(idleState);
            }
        }
    }
}