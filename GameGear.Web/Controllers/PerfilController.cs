using System;
using System.Collections.Generic;
using System.Globalization;
using GameGear.Core;
using GameGear.Core.Interfaces;
using GameGear.Web.Filters;
using GameGear.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameGear.Web.Controllers
{
    // "Mi cuenta": perfil principal, mis compras y cupones. Requiere sesión iniciada.
    [RolRequerido("Administrador", "Cliente")]
    public class PerfilController : Controller
    {
        private readonly IGestorUsuarios gestorUsuarios;
        private readonly IGestorPedidos gestorPedidos;

        public PerfilController(IGestorUsuarios gestorUsuarios, IGestorPedidos gestorPedidos)
        {
            this.gestorUsuarios = gestorUsuarios;
            this.gestorPedidos = gestorPedidos;
        }

        // ----- Perfil principal: ver datos -----
        public IActionResult Index()
        {
            Usuario usuario = ObtenerUsuarioActual();
            if (usuario == null)
            {
                return RedirectToAction("Logout", "Cuenta");
            }

            return View(usuario);
        }

        // ----- Editar datos personales -----
        [HttpGet]
        public IActionResult Editar()
        {
            Usuario usuario = ObtenerUsuarioActual();
            if (usuario == null)
            {
                return RedirectToAction("Logout", "Cuenta");
            }

            return View(PerfilFormulario.Desde(usuario));
        }

        [HttpPost]
        public IActionResult Editar(PerfilFormulario formulario)
        {
            Usuario actual = ObtenerUsuarioActual();
            if (actual == null)
            {
                return RedirectToAction("Logout", "Cuenta");
            }

            string resultado = ConstruirUsuario(formulario, actual, out Usuario datos);

            if (resultado == null)
            {
                resultado = gestorUsuarios.ActualizarPerfil(datos);
            }

            if (resultado.StartsWith("Error"))
            {
                ViewBag.Mensaje = resultado;
                return View(formulario);
            }

            // El nombre del encabezado sale de la sesión: se actualiza
            HttpContext.Session.SetString("UsuarioNombre", datos.Nombre.Trim());

            TempData["Exito"] = resultado;
            return RedirectToAction("Index");
        }

        // ----- Cambiar contraseña -----
        [HttpGet]
        public IActionResult CambiarPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CambiarPassword(string passwordActual, string passwordNueva, string confirmarPassword)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (!usuarioId.HasValue)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            string resultado = gestorUsuarios.CambiarPassword(usuarioId.Value, passwordActual, passwordNueva, confirmarPassword);

            if (resultado.StartsWith("Error"))
            {
                ViewBag.Mensaje = resultado;
                return View();
            }

            TempData["Exito"] = resultado;
            return RedirectToAction("Index");
        }

        // ----- Mis compras -----
        public IActionResult MisCompras()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (!usuarioId.HasValue)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            List<Pedido> pedidos = gestorPedidos.ObtenerHistorial(usuarioId.Value);
            return View(pedidos);
        }

        // ----- Cupones -----
        public IActionResult Cupones()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (!usuarioId.HasValue)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            ViewBag.CuponDisponible = gestorPedidos.EsPrimeraCompra(usuarioId.Value);
            return View();
        }

        // ----- Auxiliares -----

        private Usuario ObtenerUsuarioActual()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            return usuarioId.HasValue ? gestorUsuarios.ObtenerPorId(usuarioId.Value) : null;
        }

        // Convierte los textos del formulario en un Usuario (solo tipos: la fecha). Las reglas
        // de negocio (DNI de 8 dígitos, teléfono, edad...) las valida después el servicio.
        private string ConstruirUsuario(PerfilFormulario f, Usuario actual, out Usuario datos)
        {
            datos = null;

            DateTime? fechaNacimiento = null;
            if (!string.IsNullOrWhiteSpace(f.FechaNacimiento))
            {
                if (!DateTime.TryParseExact(f.FechaNacimiento.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out DateTime fecha))
                {
                    return "Error: la fecha de nacimiento no es válida.";
                }

                fechaNacimiento = fecha;
            }

            datos = new Usuario(actual.Id, f.Nombre ?? "", f.Email ?? "", actual.Password, actual.Rol);
            datos.Apellidos = f.Apellidos ?? "";
            datos.Dni = f.Dni ?? "";
            datos.Telefono = f.Telefono ?? "";
            datos.FechaNacimiento = fechaNacimiento;
            datos.Direccion = f.Direccion ?? "";
            datos.Ciudad = f.Ciudad ?? "";

            return null;
        }
    }
}
