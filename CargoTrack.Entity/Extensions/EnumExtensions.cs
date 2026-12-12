using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CargoTrack.Entity.Extensions
{
    public static class EnumExtensions
    {

        // [Flags] enum'larda seçili değerleri birleştirir: "Sigorta, Kırılabilir Ambalaj"

        public static string GetDisplayName(this Enum value)
        {
            var type = value.GetType();

            if (type.IsDefined(typeof(FlagsAttribute), false) && Convert.ToInt64(value) != 0)
            {
                var names = Enum.GetValues(type)
                    .Cast<Enum>()
                    .Where(flag => Convert.ToInt64(flag) != 0 && value.HasFlag(flag))
                    .Select(GetSingleDisplayName);

                return string.Join(", ", names);
            }

            return GetSingleDisplayName(value);
        }

        private static string GetSingleDisplayName(Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
        }
    }
}
