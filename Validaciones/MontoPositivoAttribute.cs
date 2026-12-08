using System.ComponentModel.DataAnnotations;

namespace Microfinanzas.API.Validaciones
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class MontoPositivoAttribute : ValidationAttribute
    {
        public MontoPositivoAttribute() : base("El campo {0} debe ser un valor mayor a cero.")
        {
        }

        public override bool IsValid(object? value)
        {
            if (value is null)
                return true;

            if (value is decimal valorDecimal)
                return valorDecimal > 0;

            if (value is double valorDouble)
                return valorDouble > 0;

            if (value is int valorEntero)
                return valorEntero > 0;

            return false;
        }
    }
}
