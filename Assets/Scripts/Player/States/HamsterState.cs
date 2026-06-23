using System;
using UnityEngine;
using StateMachine;

public partial class Player
{
    public class HamsterState : BaseState<StateKey, Player>
    {
        private PlayerStatsSO playerStats;
        private Rigidbody2D rbody;
        private Boxcaster groundBoxcaster;
        
        private float gravity;
        private float gravityMult;
        private float jumpVelocity;
        
        private float timeSinceLastJump;
        private float timeSinceLastGrounded;

        private bool isJumpBuffered;
        private float jumpBufferTimer;

        public bool jumpOnEnter;

        private float walkBlend;
        
        public HamsterState(Player runnerObject) : base(runnerObject) { }
        
        public override void Enter()
        {
            playerStats = runnerObject.playerStats;
            rbody = runnerObject.rbody;
            groundBoxcaster = runnerObject.groundBoxcaster;
            
            runnerObject.interactor.ResetExcludedTags();
            runnerObject.interactor.ExcludeTag("Gearbox");
            
            runnerObject.animator.Play("Idle");

            if (jumpOnEnter)
            {
                Jump();
                jumpOnEnter = false;
            }
        }

        public override void Update()
        {
            timeSinceLastGrounded += Time.deltaTime;
            if (IsGrounded()) timeSinceLastGrounded = 0.0f;
            
            jumpBufferTimer += Time.deltaTime;
            if (jumpBufferTimer >= playerStats.jumpBuffer) isJumpBuffered = false;
            if (runnerObject.jumpAction.triggered) SetJumpBuffer();
        
            timeSinceLastJump += Time.deltaTime;
            
            if (isJumpBuffered && CanJump()) Jump();
            if (runnerObject.jumpAction.WasReleasedThisFrame() && rbody.linearVelocityY > 0) rbody.linearVelocityY *= 1.0f - playerStats.jumpCutoff;
            
            runnerObject.animator.SetBool("IsGrounded", IsGrounded());
        }

        public override void FixedUpdate()
        {
            CalibrateJumpSettings();
            
            float targetVelocityX = runnerObject.moveInput.x * playerStats.walkSpeed;
            ApplyMovementForceX(targetVelocityX, playerStats.walkAccel);
            
            gravityMult = rbody.linearVelocityY < 0 ? playerStats.downGravMult : 1.0f;
            rbody.gravityScale = gravity * gravityMult;
        }

        // Runs immediately after Update(). Use this to define your transition logic.
        public override bool TryGetTransitions(out StateKey targetState)
        {
            // Default if no transition is triggered
            targetState = StateKey.Hamster;
            return false;
        }
        
        public override void Exit()
        {
            isJumpBuffered = false;
            timeSinceLastJump = 100.0f;
            timeSinceLastGrounded = 100.0f;
            
            runnerObject.animator.ResetTrigger("Jump");
        }
        
        private void ApplyMovementForceX(float targetVelocityX, float forceMultiplier)
        {
            float forceX = (targetVelocityX - rbody.linearVelocityX) * forceMultiplier;
            rbody.AddForce(new Vector2(forceX, 0));
        }
        
        private void Jump()
        {
            rbody.linearVelocityY = jumpVelocity;
            timeSinceLastJump = 0.0f;
        
            // Ensures that jump buffering and coyote time are disabled after a jump
            isJumpBuffered = false;
            timeSinceLastGrounded = playerStats.coyoteTime + 0.1f;
            
            runnerObject.animator.SetTrigger("Jump");
        }
        
        private bool CanJump() => timeSinceLastGrounded <= playerStats.coyoteTime && timeSinceLastJump >= 0.15f;
        private bool IsGrounded() => groundBoxcaster.IsHitting() && timeSinceLastJump >= 0.1f;
        public void SetJumpBuffer() { isJumpBuffered = true; jumpBufferTimer = 0.0f; }
        
        // Jump Settings based on https://www.desmos.com/calculator/eru1tmlz7m
        private void CalibrateJumpSettings()
        {
            jumpVelocity = 4 * playerStats.jumpHeight / playerStats.jumpDuration;
            gravity = -8 * playerStats.jumpHeight / Mathf.Pow(playerStats.jumpDuration, 2) / Physics2D.gravity.y;
        }
    }
}