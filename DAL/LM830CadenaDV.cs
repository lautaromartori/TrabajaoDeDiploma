using LM830BE.LM830RFN1;
using LM830BE.LM830RFN2;
using LM830Servicios;
using System;
using System.Globalization;

namespace LM830DAL
{
    public static class LM830FormatoDV
    {
        public static string LM830Fecha(DateTime LM830f) => LM830f.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        public static string LM830FechaHora(DateTime LM830f) => LM830f.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        public static string LM830FechaHora(DateTime? LM830f) => LM830f.HasValue ? LM830FechaHora(LM830f.Value) : "";
        public static string LM830Importe(decimal LM830d) => LM830d.ToString("0.00", CultureInfo.InvariantCulture);
        public static string LM830Entero(int? LM830n) => LM830n.HasValue ? LM830n.Value.ToString(CultureInfo.InvariantCulture) : "";
        public static string LM830Texto(string? LM830s) => LM830s ?? "";
    }

    public static class LM830CadenaDV
    {
        public static string LM830CadenaDVH(this LM830Cliente LM830x) =>
            LM830FormatoDV.LM830Entero(LM830x.LM830IdCliente) + LM830x.LM830Dni + LM830x.LM830Nombre + LM830x.LM830Apellido + LM830x.LM830Email + LM830x.LM830Telefono +
            LM830FormatoDV.LM830Fecha(LM830x.LM830FechaInscripcion) + LM830FormatoDV.LM830Entero(LM830x.LM830Nivel.LM830IdNivel);

        public static string LM830CadenaDVH(this LM830DetalleVenta LM830x) =>
            LM830FormatoDV.LM830Entero(LM830x.LM830IdDetalle) + LM830FormatoDV.LM830Entero(LM830x.LM830IdVenta) + LM830FormatoDV.LM830Entero(LM830x.LM830Producto.LM830IdProducto) +
            LM830FormatoDV.LM830Entero(LM830x.LM830Cantidad) + LM830FormatoDV.LM830Importe(LM830x.LM830PrecioUnitario) + LM830FormatoDV.LM830Importe(LM830x.LM830Subtotal) +
            LM830FormatoDV.LM830Entero(LM830x.LM830PuntosCalculados);

        public static string LM830CadenaDVH(this LM830LotePuntos LM830x) =>
            LM830FormatoDV.LM830Entero(LM830x.LM830IdLote) + LM830FormatoDV.LM830Entero(LM830x.LM830IdCliente) + LM830FormatoDV.LM830Entero(LM830x.LM830IdVenta) +
            LM830FormatoDV.LM830Entero(LM830x.LM830IdReclamo) + LM830FormatoDV.LM830Entero(LM830x.LM830PuntosOriginales) + LM830FormatoDV.LM830Entero(LM830x.LM830PuntosDisponibles) +
            LM830FormatoDV.LM830Fecha(LM830x.LM830FechaAcreditacion) + LM830FormatoDV.LM830Fecha(LM830x.LM830FechaVencimiento) + LM830x.LM830Origen.LM830ATexto();

        public static string LM830CadenaDVH(this LM830Reclamo LM830x) =>
            LM830FormatoDV.LM830Entero(LM830x.LM830IdReclamo) + LM830FormatoDV.LM830Entero(LM830x.LM830Cliente.LM830IdCliente) + LM830FormatoDV.LM830Entero(LM830x.LM830Venta.LM830IdVenta) +
            LM830FormatoDV.LM830FechaHora(LM830x.LM830FechaReclamo) + LM830FormatoDV.LM830Entero(LM830x.LM830PuntosReclamados) + LM830x.LM830Motivo + LM830x.LM830Estado.LM830ATexto() +
            LM830FormatoDV.LM830Texto(LM830x.LM830Vendedor?.LM830DNI) + LM830FormatoDV.LM830Texto(LM830x.LM830Supervisor?.LM830DNI) + LM830FormatoDV.LM830Texto(LM830x.LM830MotivoResolucion) +
            LM830FormatoDV.LM830FechaHora(LM830x.LM830FechaResolucion);

        public static string LM830CadenaDVH(this LM830Venta LM830x) =>
            LM830FormatoDV.LM830Entero(LM830x.LM830IdVenta) + LM830x.LM830NroComprobante + LM830FormatoDV.LM830FechaHora(LM830x.LM830Fecha) +
            LM830FormatoDV.LM830Entero(LM830x.LM830Cliente?.LM830IdCliente) + LM830FormatoDV.LM830Texto(LM830x.LM830Vendedor?.LM830DNI) +
            LM830FormatoDV.LM830Importe(LM830x.LM830Total) + LM830FormatoDV.LM830Entero(LM830x.LM830PuntosAcreditados);

        public static string LM830CadenaDVH(this LM830Canje LM830x) =>
            LM830FormatoDV.LM830Entero(LM830x.LM830IdCanje) + LM830x.LM830NroCanje + LM830FormatoDV.LM830Entero(LM830x.LM830Cliente.LM830IdCliente) + LM830FormatoDV.LM830Entero(LM830x.LM830Premio.LM830IdPremio) +
            LM830FormatoDV.LM830Entero(LM830x.LM830PuntosRequeridos) + LM830FormatoDV.LM830Importe(LM830x.LM830ValorReferencia) + LM830FormatoDV.LM830FechaHora(LM830x.LM830FechaSolicitud) +
            LM830x.LM830Estado.LM830ATexto() + LM830FormatoDV.LM830Texto(LM830x.LM830Vendedor?.LM830DNI) + LM830FormatoDV.LM830Texto(LM830x.LM830Supervisor?.LM830DNI) +
            LM830FormatoDV.LM830Texto(LM830x.LM830MotivoResolucion) + LM830FormatoDV.LM830FechaHora(LM830x.LM830FechaResolucion) + LM830FormatoDV.LM830FechaHora(LM830x.LM830FechaEntrega) +
            LM830FormatoDV.LM830Texto(LM830x.LM830SupervisorAnulacion?.LM830DNI) + LM830FormatoDV.LM830Texto(LM830x.LM830MotivoAnulacion) + LM830FormatoDV.LM830FechaHora(LM830x.LM830FechaAnulacion);

        public static string LM830CadenaDVH(this LM830DetalleCanje LM830x) =>
            LM830FormatoDV.LM830Entero(LM830x.LM830IdDetalleCanje) + LM830FormatoDV.LM830Entero(LM830x.LM830IdCanje) +
            LM830FormatoDV.LM830Entero(LM830x.LM830Lote.LM830IdLote) + LM830FormatoDV.LM830Entero(LM830x.LM830PuntosDescontados);
    }
}
