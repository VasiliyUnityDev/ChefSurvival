namespace SurvivalGame.UI
{
    /// <summary>Price label: zero is shown as a word.</summary>
    public static class PriceText
    {
        public static string Format(int price) => price <= 0 ? "Free" : price.ToString();
    }
}
