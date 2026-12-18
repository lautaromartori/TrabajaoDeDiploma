using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace LM830BE.LM830RFN1
{
    [Serializable]
    [XmlRoot("ComprobanteVenta")]
    public class LM830ComprobanteVenta
    {
        private string LM830comercio = "";
        public string LM830Comercio { get => LM830comercio; set => LM830comercio = value; }
        private string LM830nroComprobante = "";
        public string LM830NroComprobante { get => LM830nroComprobante; set => LM830nroComprobante = value; }
        private DateTime LM830fecha;
        public DateTime LM830Fecha { get => LM830fecha; set => LM830fecha = value; }
        private string LM830vendedor = "";
        public string LM830Vendedor { get => LM830vendedor; set => LM830vendedor = value; }
        private string LM830dniCliente = "";
        public string LM830DniCliente { get => LM830dniCliente; set => LM830dniCliente = value; }
        private string LM830cliente = "";
        public string LM830Cliente { get => LM830cliente; set => LM830cliente = value; }
        private string LM830nivel = "";
        public string LM830Nivel { get => LM830nivel; set => LM830nivel = value; }
        private decimal LM830total;
        public decimal LM830Total { get => LM830total; set => LM830total = value; }
        private int LM830puntosAcreditados;
        public int LM830PuntosAcreditados { get => LM830puntosAcreditados; set => LM830puntosAcreditados = value; }
        private int LM830saldoVigente;
        public int LM830SaldoVigente { get => LM830saldoVigente; set => LM830saldoVigente = value; }
        private DateTime LM830fechaEmision;
        public DateTime LM830FechaEmision { get => LM830fechaEmision; set => LM830fechaEmision = value; }

        private List<LM830ItemComprobante> LM830items = new List<LM830ItemComprobante>();
        [XmlArray("Items")]
        [XmlArrayItem("Item")]
        public List<LM830ItemComprobante> LM830Items { get => LM830items; set => LM830items = value; }
    }

    [Serializable]
    public class LM830ItemComprobante
    {
        private string LM830producto = "";
        public string LM830Producto { get => LM830producto; set => LM830producto = value; }
        private string LM830categoria = "";
        public string LM830Categoria { get => LM830categoria; set => LM830categoria = value; }
        private int LM830cantidad;
        public int LM830Cantidad { get => LM830cantidad; set => LM830cantidad = value; }
        private decimal LM830precioUnitario;
        public decimal LM830PrecioUnitario { get => LM830precioUnitario; set => LM830precioUnitario = value; }
        private decimal LM830subtotal;
        public decimal LM830Subtotal { get => LM830subtotal; set => LM830subtotal = value; }
        private int LM830puntos;
        public int LM830Puntos { get => LM830puntos; set => LM830puntos = value; }
    }
}
