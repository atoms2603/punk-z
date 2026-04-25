using Core.StateMachine;
using Games;
using UnityEngine;

public abstract class StateBase : IState
{
    protected ObjectController _controller;

    public StateBase(ObjectController characterController)
    {
        _controller = characterController;
    }

    public virtual bool CanTransitionTo(IState next)
    {
        return true;
    }

    public abstract void OnEnter();
    public abstract void OnExit();
    public abstract void OnUpdate();
}