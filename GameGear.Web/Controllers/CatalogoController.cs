using System;
using System.Collections.Generic;
using System.Linq;
using GameGear.Core;
using GameGear.Core.Busqueda;
using GameGear.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameGear.Web.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly IGestorProductos gestorProductos;
        private readonly IGestorCalificaciones gestorCalificaciones;
        private readonly IGestorPedidos gestorPedidos;

        public CatalogoController(IGestorProductos gestorProductos, IGestorCalificaciones gestorCalificaciones, IGestorPedidos gestorPedidos)
        {
            this.gestorProductos = gestorProductos;
            this.gestorCalificaciones = gestorCalificaciones;
            this.gestorPedidos = gestorPedidos;
        }

        // Recomendaciones mientras se escribe en la barra de búsqueda (la usa wwwroot/js/buscador.js)
        [HttpGet]
        public IActionResult Sugerencias(string q)
        {
            List<Sugerencia> sugerencias = BuscadorProductos.Sugerir(gestorProductos.ObtenerTodos(), q, 8);

            var resultado = sugerencias.Select(s => new
            {
                texto = s.Texto,
                detalle = s.Detalle,
                tipo = s.Tipo,
                url = s.Tipo == "Producto"
                    ? Url.Action("Detalle", "Catalogo", new { id = s.ProductoId })
                    : s.Tipo == "Categoria"
                        ? Url.Action("Index", "Catalogo", new { categoria = s.Valor })
                        : Url.Action("Index", "Catalogo", new { marca = s.Valor })
            });

            return Json(resultado);
        }

        public IActionResult Index(string categoria, string busqueda, string marca, string[] attr)
        {
            List<Producto> productos = gestorProductos.ObtenerTodos();

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                productos = productos
                    .Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                productos = BuscadorProductos.Filtrar(productos, busqueda);
            }

            // Las marcas del combobox son SOLO las de los productos que quedan con la categoría
            // (y búsqueda) elegidas; así en "Celulares" no aparece una marca de laptops.
            List<string> marcasDisponibles = productos
                .Select(p => p.Marca)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Distinct()
                .OrderBy(m => m)
                .ToList();

            if (!string.IsNullOrWhiteSpace(marca))
            {
                productos = productos
                    .Where(p => p.Marca.Equals(marca, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Opciones de filtros técnicos (socket, capacidad, RGB...): se calculan con los
            // productos que quedan ANTES de aplicar el filtro de atributo, para que el cliente
            // siempre vea las demás opciones disponibles.
            SortedDictionary<string, List<string>> atributos = new SortedDictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (AtributoProducto a in productos.SelectMany(p => p.Atributos))
            {
                if (!atributos.ContainsKey(a.Nombre))
                {
                    atributos[a.Nombre] = new List<string>();
                }

                if (!atributos[a.Nombre].Contains(a.Valor, StringComparer.OrdinalIgnoreCase))
                {
                    atributos[a.Nombre].Add(a.Valor);
                }
            }

            foreach (List<string> valores in atributos.Values)
            {
                valores.Sort(StringComparer.OrdinalIgnoreCase);
            }

            // Cada combobox envía "Nombre:Valor". Se pueden combinar varios y el producto
            // debe cumplir TODOS (por ejemplo Capacidad: 16GB y Tipo: DDR4).
            List<string> filtrosAtributo = (attr ?? new string[0]).Where(f => !string.IsNullOrWhiteSpace(f)).ToList();

            foreach (string filtro in filtrosAtributo)
            {
                int posicion = filtro.IndexOf(':');
                if (posicion <= 0)
                {
                    continue;
                }

                string nombreAtributo = filtro.Substring(0, posicion);
                string valorAtributo = filtro.Substring(posicion + 1);

                productos = productos
                    .Where(p => p.Atributos.Any(a =>
                        a.Nombre.Equals(nombreAtributo, StringComparison.OrdinalIgnoreCase) &&
                        a.Valor.Equals(valorAtributo, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            ViewBag.Categorias = gestorProductos.ObtenerCategorias();
            ViewBag.Marcas = marcasDisponibles;
            ViewBag.Atributos = atributos;
            ViewBag.CategoriaActual = categoria;
            ViewBag.MarcaActual = marca;
            ViewBag.AtributosSeleccionados = new HashSet<string>(filtrosAtributo, StringComparer.OrdinalIgnoreCase);
            ViewBag.BusquedaActual = busqueda;
            ViewBag.Resumenes = gestorCalificaciones.ObtenerResumenes();

            // Flyer de bienvenida (S/ 25 en la primera compra): se muestra a los visitantes y a los
            // clientes que todavía no compraron; se oculta cuando ya usaron el descuento.
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            ViewBag.MostrarFlyer = !usuarioId.HasValue || gestorPedidos.EsPrimeraCompra(usuarioId.Value);
            ViewBag.FlyerInvitado = !usuarioId.HasValue;

            return View(productos);
        }

        public IActionResult Detalle(int id)
        {
            Producto producto = gestorProductos.ObtenerPorId(id);

            // Un producto oculto por el administrador no se muestra en la tienda
            if (producto == null || !producto.Activo)
            {
                return NotFound();
            }

            ViewBag.Resumen = gestorCalificaciones.ObtenerResumen(id);
            ViewBag.Calificaciones = gestorCalificaciones.ObtenerPorProducto(id);

            // Quién puede calificar: solo un cliente con sesión iniciada
            string rol = HttpContext.Session.GetString("UsuarioRol");
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            ViewBag.EstadoCalificar = rol == null ? "SinSesion" : (rol == "Cliente" ? "Cliente" : "OtroRol");
            ViewBag.MiCalificacion = (rol == "Cliente" && usuarioId.HasValue)
                ? gestorCalificaciones.ObtenerDeUsuario(usuarioId.Value, id)
                : null;

            return View(producto);
        }
    }
}
