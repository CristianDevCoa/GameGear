namespace GameGear.Core.Reglas
{
    public static class ReglasCalificacion
    {
        public const int PuntajeMinimo = 1;
        public const int PuntajeMaximo = 5;
        public const int LargoMaximoComentario = 500;

        public static string Validar(int puntaje, string comentario)
        {
            if (puntaje < PuntajeMinimo || puntaje > PuntajeMaximo)
            {
                return "Error: la calificación debe ser de 1 a 5 estrellas.";
            }

            if (comentario != null && comentario.Trim().Length > LargoMaximoComentario)
            {
                return "Error: el comentario no puede superar los 500 caracteres.";
            }

            return null; // null = sin errores
        }
    }
}
