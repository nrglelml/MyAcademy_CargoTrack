namespace CargoTrack.Business.Rules
{
    public static class CargoMeasurement
    {
        public const decimal DesiDivisor = 3000m;

        //Desi = En × Boy × Yükseklik / 3000
        public static decimal CalculateDesi(decimal width, decimal length, decimal height)
            => Math.Round(width * length * height / DesiDivisor, 2, MidpointRounding.AwayFromZero);

        //Ücret, gerçek ağırlık ile desiden büyük olana göre hesaplanır
        public static decimal CalculateChargeableWeight(decimal weight, decimal desi)
            => Math.Max(weight, desi);
    }
}
