using SurvivalGame.UI;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>Movement input - the on-screen joystick only.</summary>
    public class PlayerInputReader : MonoBehaviour, IMoveInput
    {
        [SerializeField] private VirtualJoystick joystick;

        public Vector2 Move => joystick != null && joystick.IsPressed ? joystick.Value : Vector2.zero;
    }
}
