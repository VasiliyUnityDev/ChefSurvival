using System;
using UnityEngine;

namespace SurvivalGame.Economy
{
    /// <summary>Coin: adds gold when picked up.</summary>
    public class CoinPickup : Pickup
    {
        [SerializeField, Min(0f)] private float spinSpeed = 180f;

        public int Value { get; private set; } = 1;

        /// <summary>Any coin was picked up (for sound and other feedback).</summary>
        public static event Action<CoinPickup> AnyCollected;

        public void SetValue(int value) => Value = Mathf.Max(1, value);

        protected override void Update()
        {
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
            base.Update();
        }

        protected override void OnCollected(PickupCollector by)
        {
            by.Wallet?.Add(Value);
            AnyCollected?.Invoke(this);
        }
    }
}
