using System;
using DG.Tweening;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>Weapon in the chef's off (left) hand: hidden until a skill grants it. Knows its muzzle point.</summary>
    public class OffhandWeapon : MonoBehaviour
    {
        [SerializeField] private GameObject weapon;
        [SerializeField] private Transform muzzle;
        [SerializeField, Min(0.05f)] private float appearTime = 0.3f;

        public Transform Muzzle => muzzle;
        public bool Equipped { get; private set; }

        /// <summary>A shot from the off hand - for the animation.</summary>
        public event Action Fired;

        private void Awake()
        {
            if (weapon != null) weapon.SetActive(false);
        }

        public void Equip()
        {
            if (Equipped || weapon == null) return;
            Equipped = true;
            weapon.SetActive(true);
            Vector3 scale = weapon.transform.localScale;
            weapon.transform.localScale = Vector3.zero;
            weapon.transform.DOScale(scale, appearTime).SetEase(Ease.OutBack).SetLink(weapon);
        }

        public void NotifyFired() => Fired?.Invoke();
    }
}
