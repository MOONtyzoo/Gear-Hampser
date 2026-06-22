using System;
using UnityEngine;
using StateMachine;

public partial class Player
{
    public class GearState : BaseState<StateKey, Player>
    {
        public GearState(Player runnerObject) : base(runnerObject) { }
        
        public override void Enter()
        {

        }

        public override void Update()
        {
            
        }

        public override void FixedUpdate()
        {
            
        }

        // Runs immediately after Update(). Use this to define your transition logic.
        public override bool TryGetTransitions(out StateKey targetState)
        {
            // Default if no transition is triggered
            targetState = StateKey.Gear;
            return false;
        }
        
        public override void Exit()
        {

        }
    }
}