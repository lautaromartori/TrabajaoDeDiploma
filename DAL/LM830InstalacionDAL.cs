using Microsoft.Data.SqlClient;
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace LM830DAL
{
    public class LM830InstalacionDAL
    {
        public const string LM830BASE_DATOS = "LeMarchant_DB";

        public static string LM830CadenaConexion(string LM830servidor, string LM830base) =>
            $"Data Source={LM830servidor};Initial Catalog={LM830base};Integrated Security=True;TrustServerCertificate=True;Connect Timeout=60";

        public bool LM830PuedeConectar(string LM830servidor)
        {
            try
            {
                using (var LM830cn = new SqlConnection(LM830CadenaConexion(LM830servidor, "master")))
                {
                    LM830cn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool LM830ExisteBase(string LM830servidor)
        {
            using (var LM830cn = new SqlConnection(LM830CadenaConexion(LM830servidor, "master")))
            using (var LM830cmd = new SqlCommand("SELECT DB_ID(@base)", LM830cn))
            {
                LM830cmd.Parameters.AddWithValue("@base", LM830BASE_DATOS);
                LM830cn.Open();
                return LM830cmd.ExecuteScalar() != DBNull.Value;
            }
        }

        public void LM830CrearBase(string LM830servidor, string LM830rutaScript)
        {
            string LM830script = File.ReadAllText(LM830rutaScript, Encoding.UTF8);
            string[] LM830lotes = Regex.Split(LM830script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            using (var LM830cn = new SqlConnection(LM830CadenaConexion(LM830servidor, "master")))
            {
                LM830cn.Open();
                foreach (string LM830lote in LM830lotes)
                {
                    if (string.IsNullOrWhiteSpace(LM830lote)) continue;
                    using (var LM830cmd = new SqlCommand(LM830lote, LM830cn))
                    {
                        LM830cmd.CommandTimeout = 0;
                        LM830cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
