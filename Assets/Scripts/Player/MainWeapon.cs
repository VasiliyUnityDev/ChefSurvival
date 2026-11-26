using DG.Tweening;
using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>Weapon in the chef's right hand: can be swapped (shotgun) - the model and the muzzle point change.</summary>
    public class MainWeapon : MonoBehaviour
    {
        [SerializeField] private GameObject current;
        [SerializeField] private AutoShooter shooter;
        [Tooltip("Name of the child object with the muzzle point")]
        [SerializeField] private string muzzleName = "Muzzle";
        [SerializeField, Min(0.05f)] private float appearTime = 0.3f;

        private void Reset() => shooter = GetComponent<AutoShooter>();

        /// <summary>Removes the current weapon and puts the new one in its place in the hand.</summary>
        public void Replace(GameObject weaponPrefab)
        {
            if (weaponPrefab == null || current == null) return;
            Transform slot = current.transform;
            var weapon = Instantiate(weaponPrefab, slot.parent);
            weapon.name = weaponPrefab.name;
            weapon.transform.SetLocalPositionAndRotation(slot.localPosition, slot.localRotation);
            Vector3 scale = slot.localScale;
            weapon.transform.localScale = Vector3.zero;
            weapon.transform.DOScale(scale, appearTime).SetEase(Ease.OutBack).SetLink(weapon);

            current.SetActive(false);
            current = weapon;
            if (shooter != null) shooter.SetMuzzle(weapon.transform.Find(muzzleName));
        }
    }
}
