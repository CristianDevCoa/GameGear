using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GameGear.Web.Filters
{
    // Se coloca sobre un controlador o una acción para limitarlo a ciertos roles:
    //     [RolRequerido("Administrador")]
    //     [RolRequerido("Administrador", "Cliente")]
    // Si no hay sesión iniciada -> va al login.
    // Si hay sesión pero el rol no alcanza -> pantalla de "acceso denegado".
    public class RolRequeridoAttribute : ActionFilterAttribute
    {
        private readonly string[] rolesPermitidos;

        public RolRequeridoAttribute(params string[] rolesPermitidos)
        {
            this.rolesPermitidos = rolesPermitidos;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string rol = context.HttpContext.Session.GetString("UsuarioRol");

            if (rol == null)
            {
                context.Result = new RedirectToActionResult("Login", "Cuenta", null);
                return;
            }

            if (!rolesPermitidos.Contains(rol))
            {
                context.Result = new RedirectToActionResult("AccesoDenegado", "Cuenta", null);
            }
        }
    }
}
