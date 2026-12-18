using System;

namespace LM830BE.LM830BitacoraCambios
{
    public class LM830BitacoraCambioCliente
    {
        private int LM830idCambio;
        public int LM830IdCambio { get => LM830idCambio; set => LM830idCambio = value; }
        private int LM830idCliente;
        public int LM830IdCliente { get => LM830idCliente; set => LM830idCliente = value; }
        private string LM830dni = "";
        public string LM830Dni { get => LM830dni; set => LM830dni = value; }
        private string LM830nombre = "";
        public string LM830Nombre { get => LM830nombre; set => LM830nombre = value; }
        private string LM830apellido = "";
        public string LM830Apellido { get => LM830apellido; set => LM830apellido = value; }
        private string LM830email = "";
        public string LM830Email { get => LM830email; set => LM830email = value; }
        private string LM830telefono = "";
        public string LM830Telefono { get => LM830telefono; set => LM830telefono = value; }
        private DateTime LM830fechaInscripcion;
        public DateTime LM830FechaInscripcion { get => LM830fechaInscripcion; set => LM830fechaInscripcion = value; }
        private int LM830idNivel;
        public int LM830IdNivel { get => LM830idNivel; set => LM830idNivel = value; }
        private DateTime LM830fechaCambio;
        public DateTime LM830FechaCambio { get => LM830fechaCambio; set => LM830fechaCambio = value; }
        private string LM830operacion = "";
        public string LM830Operacion { get => LM830operacion; set => LM830operacion = value; }
        private bool LM830activo;
        public bool LM830Activo { get => LM830activo; set => LM830activo = value; }
    }
}
