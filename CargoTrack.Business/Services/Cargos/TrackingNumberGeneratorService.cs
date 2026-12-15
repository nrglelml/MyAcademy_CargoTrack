using CargoTrack.DataAccess.Repositories.Cargos;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace CargoTrack.Business.Services.Cargos
{
    public class TrackingNumberGeneratorService(ICargoRepo _cargoRepo) : ITrackingNumberGeneratorService
    {
        // MYC-2026-849251 formatında, veritabanında olmayan bir numara üretir

        private const string Prefix = "MYC";
        private const int MaxAttempts = 10;
     
        private static readonly Regex FormatRegex = new(@"^MYC-\d{4}-\d{6}$", RegexOptions.Compiled);

        // Takip numarası biçimi doğru mu (QR kod, arama gibi dışarıdan gelen değerler için)
        public static bool IsValidFormat(string? trackCode)
            => trackCode is not null && FormatRegex.IsMatch(trackCode);

        public async Task<string> GenerateAsync()
        {
            for (var attempt = 0; attempt < MaxAttempts; attempt++)
            {
                var number = RandomNumberGenerator.GetInt32(100_000, 1_000_000); // 6 haneli
                var trackCode = $"{Prefix}-{DateTime.Now.Year}-{number}";

                if (!await _cargoRepo.TrackCodeExistsAsync(trackCode))
                    return trackCode;
            }

            throw new InvalidOperationException("Benzersiz takip numarası üretilemedi.");
        }
    }
}
