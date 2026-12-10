using System;
using System.Collections.Generic;
using System.Linq;

namespace GameGear.Core.Reglas
{
    // Reglas de negocio de productos, compartidas por la implementación en
    // memoria y la de SQL Server.
    public static class ReglasProducto
    {
        public const int AjusteMaximoStock = 10000;
        private const int MaximoAtributos = 20;

        public static string Validar(string nombre, string marca, string categoria, string descripcion,
                                     decimal precio, int stock, int stockMinimo, string imagenUrl)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(categoria))
            {
                return "Error: el nombre y la categoría son obligatorios.";
            }

            if (nombre.Trim().Length > 150)
            {
                return "Error: el nombre no puede superar los 150 caracteres.";
            }

            if (categoria.Trim().Length > 50)
            {
                return "Error: la categoría no puede superar los 50 caracteres.";
            }

            if (marca != null && marca.Trim().Length > 50)
            {
                return "Error: la marca no puede superar los 50 caracteres.";
            }

            if (descripcion != null && descripcion.Trim().Length > 1000)
            {
                return "Error: la descripción no puede superar los 1000 caracteres.";
            }

            if (precio <= 0)
            {
                return "Error: el precio debe ser mayor a 0.";
            }

            if (precio > 99999999.99m)
            {
                return "Error: el precio es demasiado alto.";
            }

            if (decimal.Round(precio, 2) != precio)
            {
                return "Error: el precio admite como máximo 2 decimales.";
            }

            if (stock < 0)
            {
                return "Error: el stock no puede ser negativo.";
            }

            if (stockMinimo < 0)
            {
                return "Error: el stock mínimo no puede ser negativo.";
            }

            if (!string.IsNullOrWhiteSpace(imagenUrl))
            {
                string url = imagenUrl.Trim();
                bool urlValida = Uri.TryCreate(url, UriKind.Absolute, out Uri uri)
                                 && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

                if (!urlValida || url.Length > 500)
                {
                    return "Error: la URL de la imagen no es válida (debe empezar con http:// o https://).";
                }
            }

            return null; // null = sin errores
        }

        public static string ValidarAjusteStock(int ajuste)
        {
            if (ajuste == 0)
            {
                return "Error: el ajuste de stock no puede ser 0.";
            }

            if (Math.Abs(ajuste) > AjusteMaximoStock)
            {
                return $"Error: el ajuste máximo por operación es de {AjusteMaximoStock} unidades.";
            }

            return null;
        }

        // Convierte el texto de la ficha técnica (una línea por atributo, con
        // el formato "Nombre: valor") en una lista de atributos.
        // Devuelve el mensaje de error, o null si todo está bien.
        public static string ParsearAtributos(string texto, out List<AtributoProducto> atributos)
        {
            atributos = new List<AtributoProducto>();

            if (string.IsNullOrWhiteSpace(texto))
            {
                return null;
            }

            string[] lineas = texto.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }

                int posicion = linea.IndexOf(':');
                string nombre = posicion > 0 ? linea.Substring(0, posicion).Trim() : "";
                string valor = posicion > 0 ? linea.Substring(posicion + 1).Trim() : "";

                if (nombre == "" || valor == "")
                {
                    return $"Error: la línea '{linea.Trim()}' de la ficha técnica debe tener el formato 'Nombre: valor'.";
                }

                if (nombre.Length > 50 || valor.Length > 100)
                {
                    return $"Error: en la ficha técnica el nombre admite 50 caracteres y el valor 100 ('{nombre}').";
                }

                if (atributos.Any(a => a.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
                {
                    return $"Error: el atributo '{nombre}' está repetido en la ficha técnica.";
                }

                if (atributos.Count >= MaximoAtributos)
                {
                    return $"Error: la ficha técnica admite como máximo {MaximoAtributos} atributos.";
                }

                atributos.Add(new AtributoProducto(nombre, valor));
            }

            return null;
        }

        public static string AtributosATexto(List<AtributoProducto> atributos)
        {
            if (atributos == null)
            {
                return "";
            }

            return string.Join(Environment.NewLine, atributos.Select(a => $"{a.Nombre}: {a.Valor}"));
        }
    }
}
