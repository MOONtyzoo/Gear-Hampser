using System;
using UnityEngine;
using StateMachine;

public partial class Player
{
    public class GearState : BaseState<StateKey, Player>
    {
        private Gear gear;
        
        public GearState(Player runnerObject) : base(runnerObject) { }
        
        public override void Enter()
        {
            gear = runnerObject.riddenGear;
            
            runnerObject.rbody.simulated = false;
            runnerObject.rbody.linearVelocity = Vector2.zero;
            runnerObject.rbody.angularVelocity = 0.0f;
            runnerObject.transform.SetParent(gear.playerRideParent);
            runnerObject.transform.localPosition = Vector3.zero;
            
            runnerObject.interactor.ExcludeTag("Gear");

            runnerObject.visual.SetActive(false);
            gear.ShowGearHampsterSprite();
            gear.EnablePlayerHitbox(runnerObject);
        }

        public override void Update()
        {
            gear.SetAnimationBlendX(runnerObject.animInputBlendX);
        }

        public override void FixedUpdate()
        {
            gear.Move(runnerObject.moveInput);
        }

        // Runs immediately after Update(). Use this to define your transition logic.
        public override bool TryGetTransitions(out StateKey targetState)
        {
            if (runnerObject.jumpAction.triggered)
            {
                runnerObject.hamsterState.jumpOnEnter = true;
                targetState = StateKey.Hamster;
                return true;
            }
            
            // Default if no transition is triggered
            targetState = StateKey.Gear;
            return false;
        }
        
        public override void Exit()
        {
            runnerObject.rbody.simulated = true;
            runnerObject.transform.SetParent(null);
            runnerObject.transform.rotation = Quaternion.identity;
            runnerObject.rbody.linearVelocity = gear.GetComponent<Rigidbody2D>().linearVelocity;
            
            runnerObject.interactor.ResetExcludedTags();
            
            runnerObject.visual.SetActive(true);
            gear.HideGearHampsterSprite();
            gear.DisablePlayerHitbox(runnerObject);
        }
    }
}