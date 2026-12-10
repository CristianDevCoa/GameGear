using System;

namespace GameGear.Web.Helpers
{
    public static class Estrellas
    {
        // 4.4 -> "★★★★☆"   (se redondea al entero más cercano)
        public static string Texto(double promedio)
        {
            int llenas = (int)Math.Round(promedio, MidpointRounding.AwayFromZero);

            if (llenas < 0) llenas = 0;
            if (llenas > 5) llenas = 5;

            return new string('★', llenas) + new string('☆', 5 - llenas);
        }
    }
}
