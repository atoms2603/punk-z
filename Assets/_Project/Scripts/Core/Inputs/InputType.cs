using UnityEngine;

namespace Core.Inputs
{
    public enum InputType
    {
        MoveUp = 0,
        MoveDown = 1,
        MoveLeft = 2,
        MoveRight = 3,

        Pause = 10,
        Inventory = 11,

        Attack = 100,
        HeavyAttack = 103,
        Dash = 101,
        Interact = 102,
    }
}