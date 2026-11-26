using SurvivalGame.Combat;
using SurvivalGame.Player;
using UnityEngine;

namespace SurvivalGame.Feedback
{
    /// <summary>
    /// Muzzle flash on a shot: a sprite for a couple of frames with a random rotation and size.
    /// One flash object per hand, reused - no objects created per shot.
    /// </summary>
    public class MuzzleFlash : MonoBehaviour
    {
        [SerializeField] private AutoShooter shooter;
        [SerializeField] private OffhandWeapon offhand;
        [SerializeField] private Transform flashPrefab;
        [SerializeField, Min(0.01f)] private float duration = 0.07f;
        [SerializeField] private Vector2 sizeRange = new Vector2(1.3f, 1.7f);
        [Tooltip("Flash offset forward from the muzzle point")]
        [SerializeField] private float forwardOffset = 0.25f;

        private Flash main;
        private Flash second;
        private Transform view;

        private class Flash
        {
            public Transform Body;
            public float Timer;
        }

        private void Reset()
        {
            shooter = GetComponent<AutoShooter>();
            offhand = GetComponent<OffhandWeapon>();
        }

        private void Awake()
        {
            main = Create();
            second = Create();
        }

        private Flash Create()
        {
            var body = Instantiate(flashPrefab, transform);
            body.gameObject.SetActive(false);
            return new Flash { Body = body };
        }

        private void OnEnable()
        {
            if (shooter != null) shooter.Fired += OnMainFired;
            if (offhand != null) offhand.Fired += OnOffhandFired;
        }

        private void OnDisable()
        {
            if (shooter != null) shooter.Fired -= OnMainFired;
            if (offhand != null) offhand.Fired -= OnOffhandFired;
        }

        private void OnMainFired(Health target, Vector3 direction) => Show(main, shooter.Muzzle, direction);

        private void OnOffhandFired()
        {
            Vector3 direction = shooter.CurrentTarget != null ? shooter.CurrentTarget.transform.position - offhand.Muzzle.position : transform.forward;
            direction.y = 0f;
            Show(second, offhand.Muzzle, direction.normalized);
        }

        private void Show(Flash flash, Transform muzzle, Vector3 direction)
        {
            if (muzzle == null) return;
            flash.Body.position = muzzle.position + direction * forwardOffset;
            flash.Body.localScale = Vector3.one * Random.Range(sizeRange.x, sizeRange.y);
            flash.Body.gameObject.SetActive(true);
            flash.Timer = duration;
            Face(flash);
        }

        private void LateUpdate()
        {
            Tick(main);
            Tick(second);
        }

        private void Tick(Flash flash)
        {
            if (flash == null || flash.Timer <= 0f) return;
            flash.Timer -= Time.deltaTime;
            if (flash.Timer <= 0f) flash.Body.gameObject.SetActive(false);
        }

        private void Face(Flash flash)
        {
            if (view == null && Camera.main != null) view = Camera.main.transform;
            if (view == null) return;
            flash.Body.rotation = view.rotation * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        }
    }
}
