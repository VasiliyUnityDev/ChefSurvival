using DG.Tweening;
using SurvivalGame.Core;
using SurvivalGame.Economy;
using UnityEngine;

namespace SurvivalGame.Buildings
{
    /// <summary>
    /// Building payment: when the chef stands on an empty pad and has enough coins for the whole price,
    /// the price is taken at once and the coins fly out of him in a stream and arc into the pad;
    /// when the last one lands the building appears. Without enough coins nothing is taken.
    /// </summary>
    public class BuildPayment : MonoBehaviour
    {
        [SerializeField] private BuildingSystem buildings;
        [SerializeField] private Wallet wallet;
        [SerializeField] private GameContext context;
        [Tooltip("Flying coin model (no pickup logic)")]
        [SerializeField] private Transform coinPrefab;
        [SerializeField, Min(0.01f)] private float interval = 0.07f;
        [Tooltip("How many coin flights pay any price (expensive ones in bigger chunks)")]
        [SerializeField, Min(1)] private int flightsPerBuild = 15;
        [SerializeField, Min(0.05f)] private float flightTime = 0.35f;
        [SerializeField, Min(0f)] private float jumpPower = 1.6f;
        [Tooltip("Pause before payment starts once the chef steps on the pad")]
        [SerializeField, Min(0f)] private float startDelay = 0.25f;

        private float timer;
        private BuildPad current;

        private void Update()
        {
            BuildPad pad = buildings.ActivePad;
            if (pad != current)
            {
                current = pad;
                timer = startDelay;
            }
            if (pad == null || !pad.CanPay || pad.Pending > 0) return;

            if (pad.BuildCost == 0)
            {
                pad.Deposit(0);
                return;
            }

            timer -= Time.deltaTime;
            if (timer > 0f) return;

            int total = pad.ToSend;
            if (total <= 0 || !wallet.CanAfford(total) || !wallet.TrySpend(total)) return;
            pad.Reserve(total);

            // Split the price into a stream of coin flights (expensive ones in bigger chunks).
            int flights = Mathf.Min(total, flightsPerBuild);
            int left = total;
            for (int i = 0; i < flights; i++)
            {
                int amount = i == flights - 1 ? left : Mathf.Max(1, total / flights);
                left -= amount;
                int sent = amount;
                DOVirtual.DelayedCall(i * interval, () => Fly(pad, sent)).SetLink(pad.gameObject);
            }
        }

        private void Fly(BuildPad pad, int amount)
        {
            Vector3 from = context.Player != null ? context.Player.Position + Vector3.up * 1.2f : pad.transform.position;
            Transform coin = Instantiate(coinPrefab, from, Quaternion.Euler(90f, Random.Range(0f, 360f), 0f), context.EffectsRoot);
            Vector3 to = pad.transform.position + Vector3.up * 0.2f + (Vector3)(Random.insideUnitCircle * 0.3f);
            coin.DOJump(to, jumpPower, 1, flightTime).SetEase(Ease.Linear).SetLink(coin.gameObject);
            coin.DORotate(new Vector3(0f, 720f, 0f), flightTime, RotateMode.LocalAxisAdd).SetLink(coin.gameObject)
                .OnComplete(() =>
                {
                    Destroy(coin.gameObject);
                    pad.Deposit(amount);
                    pad.transform.DOKill(true);
                    pad.transform.DOPunchScale(Vector3.one * 0.05f, 0.15f, 4, 0.5f).SetLink(pad.gameObject);
                });
        }
    }
}
