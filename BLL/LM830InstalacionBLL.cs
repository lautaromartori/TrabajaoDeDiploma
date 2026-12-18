using LM830DAL;
using LM830Servicios;
using System;
using System.IO;

namespace LM830BLL
{
    public class LM830InstalacionBLL
    {
        public const string LM830SERVIDOR_LOCAL = @"(localdb)\MSSQLLocalDB";

        private readonly LM830InstalacionDAL LM830_dal = new LM830InstalacionDAL();

        public string LM830RutaScript =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BD", "LeMarchant_DB.sql");

        public bool LM830ExisteBase(string LM830servidor) => LM830_dal.LM830ExisteBase(LM830servidor);

        public bool LM830HayScript() => File.Exists(LM830RutaScript);

        public void LM830CrearBase(string LM830servidor)
        {
            if (!LM830HayScript())
                throw new Exception("No se encontró el script de la base de datos: " + LM830RutaScript);
            LM830_dal.LM830CrearBase(LM830servidor, LM830RutaScript);
        }

        public string LM830CadenaConexion(string LM830servidor) =>
            LM830InstalacionDAL.LM830CadenaConexion(LM830servidor, LM830InstalacionDAL.LM830BASE_DATOS);

        public bool LM830ConfigurarAutomatico()
        {
            try
            {
                if (!LM830HayScript() || !LM830_dal.LM830PuedeConectar(LM830SERVIDOR_LOCAL)) return false;
                if (!LM830_dal.LM830ExisteBase(LM830SERVIDOR_LOCAL)) LM830CrearBase(LM830SERVIDOR_LOCAL);
                LM830ConexionConfig.LM830GuardarCadenaConexion(LM830CadenaConexion(LM830SERVIDOR_LOCAL));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
