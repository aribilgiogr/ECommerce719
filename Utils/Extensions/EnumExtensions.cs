using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Utils.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDisplayName<TEnum>(this object? value) where TEnum : struct, Enum
        {
            if (value is null)
            {
                return string.Empty;
            }

            TEnum enumValue;
            if (value is TEnum direct)
            {
                enumValue = direct;
            }
            else
            {
                if (Enum.TryParse<TEnum>(value.ToString(), true, out var parsed))
                {
                    enumValue = parsed;
                }
                else
                {
                    enumValue = default;
                }
            }

            return typeof(TEnum).GetMember(enumValue.ToString())
                                .FirstOrDefault()?
                                .GetCustomAttribute<DisplayAttribute>()?
                                .GetName() ?? value.ToString() ?? string.Empty;
        }
    }
}
