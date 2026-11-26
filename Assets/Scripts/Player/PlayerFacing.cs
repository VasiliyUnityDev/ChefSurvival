using SurvivalGame.Combat;
using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>Chef turning: towards the target he is shooting at, otherwise along the movement direction.</summary>
    public class PlayerFacing : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;
        [SerializeField] private AutoShooter shooter;
        [SerializeField] private PlayerMovement movement;

        private void Reset()
        {
            shooter = GetComponent<AutoShooter>();
            movement = GetComponent<PlayerMovement>();
        }

        private void Update()
        {
            Vector3 look = shooter != null && shooter.HasTarget
                ? shooter.CurrentTarget.transform.position - transform.position
                : movement != null ? movement.Velocity : Vector3.zero;

            look.y = 0f;
            if (look.sqrMagnitude < 0.0001f) return;

            Quaternion goal = Quaternion.LookRotation(look);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, config.turnSpeed * Time.deltaTime);
        }
    }
}
