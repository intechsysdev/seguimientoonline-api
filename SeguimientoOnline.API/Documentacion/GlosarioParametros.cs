#nullable enable
using System;
using System.Collections.Generic;

namespace SeguimientoOnline.API.Documentacion
{
    /// <summary>
    /// Qué significa cada parámetro de ruta o consulta. Para describir uno distinto
    /// en un controlador, use la clave "Controlador.parametro"; un comentario
    /// &lt;param&gt; en la acción tiene prioridad sobre este glosario.
    /// </summary>
    public static class GlosarioParametros
    {
        public record Entrada(string Descripcion, string? Ejemplo = null);

        private static readonly Dictionary<string, Entrada> Entradas = new(StringComparer.OrdinalIgnoreCase)
        {
        };

        public static Entrada? Buscar(string? controlador, string? parametro) =>
            Entradas.TryGetValue($"{controlador}.{parametro}", out var propia) ? propia
            : Entradas.TryGetValue(parametro ?? "", out var general) ? general
            : null;
    }
}
