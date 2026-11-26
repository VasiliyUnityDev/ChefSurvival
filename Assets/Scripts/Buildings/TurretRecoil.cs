using DG.Tweening;
using SurvivalGame.Combat;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>Recoil after a shot: the top part kicks back and returns, the loaded bolt disappears until reloaded.</summary>
    public class TurretRecoil : MonoBehaviour
    {
        [SerializeField] private AutoShooter shooter;
        [SerializeField] private Transform head;
        [SerializeField] private GameObject loadedProjectile;
        [SerializeField, Min(0f)] private float distance = 0.22f;
        [Tooltip("Where the top part kicks to (in the turning part's axes): crossbow - back, mortar - down")]
        [SerializeField] private Vector3 kickDirection = Vector3.back;
        [Tooltip("Squash on a shot (the mortar \"spits\" a can). 0 - none")]
        [SerializeField, Min(0f)] private float squash;
        [SerializeField, Min(0.01f)] private float kickTime = 0.05f;
        [SerializeField, Min(0.01f)] private float returnTime = 0.25f;
        [Tooltip("After what fraction of the fire interval the new bolt is visible again")]
        [SerializeField, Range(0f, 1f)] private float reloadShare = 0.5f;

        private Vector3 rest;
        private Vector3 restScale;
        private Sequence sequence;

        private void Awake()
        {
            rest = head.localPosition;
            restScale = head.localScale;
        }

        private void OnEnable()
        {
            shooter.Fired += OnFired;
            head.localPosition = rest;
            if (loadedProjectile != null) loadedProjectile.SetActive(true);
        }

        private void OnDisable()
        {
            shooter.Fired -= OnFired;
            sequence?.Kill();
        }

        private void OnFired(Health target, Vector3 direction)
        {
            sequence?.Kill();
            head.localPosition = rest;
            head.localScale = restScale;
            float reload = shooter.Config != null ? shooter.Config.fireInterval / Mathf.Max(0.01f, shooter.FireRateMultiplier) * reloadShare : 0.3f;
            if (loadedProjectile != null) loadedProjectile.SetActive(false);

            sequence = DOTween.Sequence().SetLink(gameObject)
                .Append(head.DOLocalMove(rest + kickDirection.normalized * distance, kickTime).SetEase(Ease.OutQuad))
                .Append(head.DOLocalMove(rest, returnTime).SetEase(Ease.OutBack))
                .Insert(0f, squash > 0f ? head.DOPunchScale(new Vector3(squash, -squash, squash), kickTime + returnTime, 4, 0.6f) : DOTween.Sequence())
                .InsertCallback(reload, () => { if (loadedProjectile != null) loadedProjectile.SetActive(true); });
        }
    }
}
