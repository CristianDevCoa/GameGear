using System.Collections.Generic;
using System.Text.Json;
using GameGear.Web.Models;
using Microsoft.AspNetCore.Http;

namespace GameGear.Web.Helpers
{
    // ISession de ASP.NET Core solo guarda texto, números e int por defecto.
    // Estas extensiones permiten guardar y leer objetos completos (como la
    // lista del carrito) convirtiéndolos a JSON por debajo.
    public static class SessionExtensions
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T Get<T>(this ISession session, string key)
        {
            string valor = session.GetString(key);
            return valor == null ? default : JsonSerializer.Deserialize<T>(valor);
        }

        public static int ContarItems(this ISession session)
        {
            List<CarritoItemSesion> items = session.Get<List<CarritoItemSesion>>("Carrito");

            if (items == null)
            {
                return 0;
            }

            int total = 0;
            foreach (CarritoItemSesion item in items)
            {
                total += item.Cantidad;
            }

            return total;
        }
    }
}
