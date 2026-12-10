using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace GameGear.Core.Busqueda
{
    // Búsqueda "tolerante" para la tienda: ignora mayúsculas y tildes, entiende
    // plurales ("mouses") y algunas escrituras comunes en español ("mau" -> mouse).
    // La usan tanto las recomendaciones de la barra de búsqueda como la página
    // de resultados, para que ambas den el mismo resultado.
    public static class BuscadorProductos
    {
        // Palabras que la gente usa como sinónimo de lo que está en el catálogo
        private static readonly Dictionary<string, string> Sinonimos = new Dictionary<string, string>
        {
            { "auricular", "audifonos" },
            { "auriculares", "audifonos" },
            { "headset", "audifonos" },
            { "gpu", "video" },
            { "grafica", "video" },
            { "celu", "celular" },
            { "pc", "procesador" }
        };

        // Minúsculas y sin tildes: "Teclado Mecánico" -> "teclado mecanico"
        public static string Simplificar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return "";
            }

            string descompuesto = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            StringBuilder resultado = new StringBuilder();

            foreach (char c in descompuesto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    resultado.Append(c);
                }
            }

            return resultado.ToString().Normalize(NormalizationForm.FormC);
        }

        // Forma "fonética": en español "mouse" suena como "maus", así que "ou" se trata como "au"
        private static string Fonetica(string textoSimple)
        {
            return textoSimple.Replace("ou", "au");
        }

        // ¿Cada palabra de la consulta aparece en el texto? (en su forma normal o fonética)
        public static bool Coincide(string texto, string consulta, bool relajado)
        {
            string textoSimple = Simplificar(texto);
            string textoFonetico = Fonetica(textoSimple);

            string[] palabras = Simplificar(consulta).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (palabras.Length == 0)
            {
                return false;
            }

            foreach (string palabraOriginal in palabras)
            {
                string palabra = palabraOriginal;

                if (Sinonimos.ContainsKey(palabra))
                {
                    palabra = Sinonimos[palabra];
                }

                // Modo relajado: "mouses" -> "mouse", "teclados" -> "teclado"
                if (relajado && palabra.Length > 3)
                {
                    if (palabra.EndsWith("es"))
                    {
                        palabra = palabra.Substring(0, palabra.Length - 2);
                    }
                    else if (palabra.EndsWith("s"))
                    {
                        palabra = palabra.Substring(0, palabra.Length - 1);
                    }
                }

                bool encontrada = textoSimple.Contains(palabra) || textoFonetico.Contains(Fonetica(palabra));
                if (!encontrada)
                {
                    return false;
                }
            }

            return true;
        }

        private static string TextoDeBusqueda(Producto producto)
        {
            return producto.Nombre + " " + producto.Marca + " " + producto.Categoria;
        }

        // Productos que coinciden con la consulta, los más parecidos primero
        public static List<Producto> Filtrar(List<Producto> productos, string consulta)
        {
            if (string.IsNullOrWhiteSpace(consulta))
            {
                return productos;
            }

            List<Producto> resultado = productos.Where(p => Coincide(TextoDeBusqueda(p), consulta, false)).ToList();

            if (resultado.Count == 0)
            {
                resultado = productos.Where(p => Coincide(TextoDeBusqueda(p), consulta, true)).ToList();
            }

            string inicio = Fonetica(Simplificar(consulta));

            return resultado
                .OrderBy(p => Fonetica(Simplificar(p.Nombre)).StartsWith(inicio) ? 0 : 1)
                .ThenBy(p => p.Nombre)
                .ToList();
        }

        public static List<Sugerencia> Sugerir(List<Producto> productos, string consulta, int maximo)
        {
            List<Sugerencia> sugerencias = new List<Sugerencia>();

            if (string.IsNullOrWhiteSpace(consulta) || consulta.Trim().Length < 2)
            {
                return sugerencias;
            }

            // Primero los productos (hasta dejar lugar a una categoría y una marca)
            foreach (Producto producto in Filtrar(productos, consulta).Take(maximo - 2))
            {
                sugerencias.Add(new Sugerencia
                {
                    Texto = producto.Nombre,
                    Detalle = producto.Categoria + (string.IsNullOrWhiteSpace(producto.Marca) ? "" : " · " + producto.Marca),
                    Tipo = "Producto",
                    ProductoId = producto.Id
                });
            }

            // Luego una categoría y una marca que coincidan
            string categoria = productos.Select(p => p.Categoria).Distinct()
                .FirstOrDefault(c => Coincide(c, consulta, true));
            if (categoria != null)
            {
                sugerencias.Add(new Sugerencia { Texto = categoria, Detalle = "Categoría", Tipo = "Categoria", Valor = categoria });
            }

            string marca = productos.Select(p => p.Marca).Where(m => !string.IsNullOrWhiteSpace(m)).Distinct()
                .FirstOrDefault(m => Coincide(m, consulta, true));
            if (marca != null)
            {
                sugerencias.Add(new Sugerencia { Texto = marca, Detalle = "Marca", Tipo = "Marca", Valor = marca });
            }

            return sugerencias.Take(maximo).ToList();
        }
    }
}
