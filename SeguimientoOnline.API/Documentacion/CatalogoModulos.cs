using System.Collections.Generic;

namespace SeguimientoOnline.API.Documentacion
{
    /// <summary>
    /// Orden, tema y nombre visible de cada controlador en la documentación. Un
    /// controlador que no esté aquí no se pierde: sale al final, en "Otros".
    /// </summary>
    public static class CatalogoModulos
    {
        public const string GrupoPorDefecto = "Otros";

        public record Modulo(string Controlador, string Nombre);

        public static readonly IReadOnlyList<(string Grupo, Modulo[] Modulos)> Grupos = new[]
        {
            ("Registros", new Modulo[]
            {
                new("Reports", "Reportes y actas"),
            }),
        };
    }
}
