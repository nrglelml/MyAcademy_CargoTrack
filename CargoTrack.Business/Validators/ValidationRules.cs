namespace CargoTrack.Business.Validators
{
    public static class ValidationRules
    {
        public const string PhoneNumberPattern = @"^0\d{10}$";
        public const string PhoneNumberMessage = "Telefon numarası 0 ile başlayan 11 haneli olmalıdır (örn. 05321234567).";
    }
}
