using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GameGear.Core;
using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;
using GameGear.Web.Filters;
using GameGear.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameGear.Web.Controllers
{
    // Todo el controlador es solo para el rol Administrador.
    [RolRequerido("Administrador")]
    public class AdminController : Controller
    {
        private readonly IGestorProductos gestorProductos;

        public AdminController(IGestorProductos gestorProductos)
        {
            this.gestorProductos = gestorProductos;
        }

        // ----- Panel principal: resumen y alertas de reposición -----
        public IActionResult Index()
        {
            List<Producto> todos = gestorProductos.ObtenerTodosAdmin();
            ViewBag.TotalProductos = todos.Count;
            ViewBag.ProductosActivos = todos.Count(p => p.Activo);

            return View(gestorProductos.ObtenerStockBajo());
        }

        // ----- Listado completo de productos -----
        public IActionResult Productos()
        {
            return View(gestorProductos.ObtenerTodosAdmin());
        }

        // ----- Crear -----
        [HttpGet]
        public IActionResult Crear()
        {
            PrepararFormulario("Nuevo producto", "Crear", 0);
            return View("Formulario", new ProductoFormulario());
        }

        [HttpPost]
        public IActionResult Crear(ProductoFormulario formulario)
        {
            string resultado = ConstruirProducto(formulario, null, out Producto producto);

            if (resultado == null)
            {
                resultado = gestorProductos.Crear(producto);
            }

            if (resultado.StartsWith("Error"))
            {
                PrepararFormulario("Nuevo producto", "Crear", 0);
                ViewBag.Mensaje = resultado;
                return View("Formulario", formulario);
            }

            TempData["Exito"] = resultado;
            return RedirectToAction("Productos");
        }

        // ----- Editar -----
        [HttpGet]
        public IActionResult Editar(int id)
        {
            Producto producto = gestorProductos.ObtenerPorId(id);
            if (producto == null)
            {
                return NotFound();
            }

            PrepararFormulario("Editar producto", "Editar", producto.Stock);
            return View("Formulario", ProductoFormulario.Desde(producto));
        }

        [HttpPost]
        public IActionResult Editar(ProductoFormulario formulario)
        {
            Producto existente = gestorProductos.ObtenerPorId(formulario.Id);
            if (existente == null)
            {
                return NotFound();
            }

            string resultado = ConstruirProducto(formulario, existente, out Producto producto);

            if (resultado == null)
            {
                resultado = gestorProductos.Actualizar(producto);
            }

            if (resultado.StartsWith("Error"))
            {
                PrepararFormulario("Editar producto", "Editar", existente.Stock);
                ViewBag.Mensaje = resultado;
                return View("Formulario", formulario);
            }

            TempData["Exito"] = resultado;
            return RedirectToAction("Productos");
        }

        // ----- Control de stock: agregar y quitar son acciones separadas -----
        [HttpPost]
        public IActionResult AgregarStock(int productoId, string cantidad, string volver)
        {
            return CambiarStock(productoId, cantidad, volver, 1);
        }

        [HttpPost]
        public IActionResult QuitarStock(int productoId, string cantidad, string volver)
        {
            return CambiarStock(productoId, cantidad, volver, -1);
        }

        private IActionResult CambiarStock(int productoId, string cantidad, string volver, int signo)
        {
            string resultado;

            // NumberStyles.None: solo dígitos (sin signo). El "agregar" o "quitar" lo decide el botón.
            if (!int.TryParse(cantidad?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int unidades) || unidades == 0)
            {
                resultado = signo > 0
                    ? "Error: la cantidad a agregar debe ser un número entero mayor a 0."
                    : "Error: la cantidad a quitar debe ser un número entero mayor a 0.";
            }
            else
            {
                resultado = gestorProductos.AjustarStock(productoId, unidades * signo);
            }

            if (resultado.StartsWith("Error"))
            {
                TempData["Error"] = resultado;
            }
            else
            {
                TempData["Exito"] = resultado;
            }

            return RedirectToAction(volver == "Index" ? "Index" : "Productos");
        }

        // ----- Auxiliares -----

        private void PrepararFormulario(string titulo, string accion, int stockActual)
        {
            ViewBag.Titulo = titulo;
            ViewBag.Accion = accion;
            ViewBag.StockActual = stockActual;
            ViewBag.Categorias = gestorProductos.ObtenerCategorias();
            ViewBag.Marcas = gestorProductos.ObtenerMarcas();
        }

        // Convierte los textos del formulario en un Producto. Devuelve el mensaje
        // de error, o null si todo se pudo convertir. (Las reglas de negocio las
        // valida después el servicio: aquí solo se convierten los tipos.)
        private string ConstruirProducto(ProductoFormulario f, Producto existente, out Producto producto)
        {
            producto = null;

            if (!decimal.TryParse(f.Precio?.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal precio))
            {
                return "Error: el precio debe ser un número positivo con punto decimal (ejemplo: 79.90).";
            }

            if (!int.TryParse(f.StockMinimo?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int stockMinimo))
            {
                return "Error: el stock mínimo debe ser un número entero.";
            }

            int stock;
            if (existente != null)
            {
                stock = existente.Stock; // al editar, el stock NO cambia desde la ficha
            }
            else if (!int.TryParse(f.Stock?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out stock))
            {
                return "Error: el stock inicial debe ser un número entero.";
            }

            string errorFicha = ReglasProducto.ParsearAtributos(f.FichaTecnica, out List<AtributoProducto> atributos);
            if (errorFicha != null)
            {
                return errorFicha;
            }

            producto = new Producto(existente != null ? existente.Id : 0, f.Nombre ?? "", f.Categoria ?? "", precio, stock);
            producto.Marca = f.Marca ?? "";
            producto.Descripcion = f.Descripcion ?? "";
            producto.ImagenUrl = f.ImagenUrl ?? "";
            producto.StockMinimo = stockMinimo;
            producto.Activo = f.Activo;
            producto.Atributos = atributos;

            return null;
        }
    }
}
