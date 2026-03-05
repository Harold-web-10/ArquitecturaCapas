using System;
using System.Configuration;
using System.Data.SqlClient;


namespace CapaDatos
{
    public class Conexion
    {
        public SqlConnection conectar(string cnx)
        {
            try
            {
                string cadena = ConfigurationManager.ConnectionStrings[cnx].ConnectionString;
                SqlConnection oconectar = new SqlConnection(cadena);
                oconectar.Open();
                return oconectar;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
    }
}