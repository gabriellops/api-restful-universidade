using System.ComponentModel;
using System.Reflection;

namespace Universidade.Domain.Utils
{
    public  static class EnumUtils
    {
        public static string Description(this Enum value)
        {
            return value.GetType()
                   .GetMember(value.ToString())
                   .First()
                   .GetCustomAttribute<DescriptionAttribute>()?
                   .Description ?? string.Empty;
        }
    }
}