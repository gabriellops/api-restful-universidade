using System.ComponentModel;
using System.Reflection;
using Universidade.Domain.Enums;

namespace Universidade.Domain.Utils
{
    public  static class TextUtils
    {
        public static int GetStatusCode(this EStatusException status)
        {
            switch (status)
            {
                case EStatusException.FormatoIncorreto:
                case EStatusException.Obrigatoriedade:
                    return 400;
                case EStatusException.NaoAutorizado:
                    return 401;
                case EStatusException.AcessoProibido:
                    return 403;
                case EStatusException.NaoEncontrado:
                    return 404;
                case EStatusException.NaoProcessado:
                    return 422;
                default:
                    return 500;
            }
        }

        public static int? ToInt(this string value)
        {
            int result;

            if (int.TryParse(value, out result))
                return result;

            return null;
        }
    }
}