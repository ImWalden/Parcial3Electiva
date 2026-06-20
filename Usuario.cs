namespace Parcial3Electiva
{
    public class Usuario
    {
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Cedula { get; set; }
        public int Edad { get; set; }
        public string Correo { get; set; }

        public Usuario(string nombres, string apellidos, string cedula, int edad, string correo)
        {
            Nombres   = nombres;
            Apellidos = apellidos;
            Cedula    = cedula;
            Edad      = edad;
            Correo    = correo;
        }
    }
}
