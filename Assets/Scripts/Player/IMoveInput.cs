using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>Source of the movement direction. Vector length 0..1 - how far the stick is pushed.</summary>
    public interface IMoveInput
    {
        Vector2 Move { get; }
    }
}
