using System.Security.Cryptography;

namespace CargoTrack.Business.Rules
{
    // Dağıtıma çıkan kargo için alıcıya iletilen 6 haneli teslimat kodu.
    public static class DeliveryCodeGenerator
    {
        public const int Length = 6;

        public static string Generate()
            => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
    }
}