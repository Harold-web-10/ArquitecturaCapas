using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CDMedico
    {
        Conexion oconexion = new Conexion();
        SqlCommand ocmd = new SqlCommand();

        public bool Guardar_medico(CEMedico omedico)
        {
            try
            {
                ocmd.CommandType = System.Data.CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Insertar_medico";
                ocmd.Parameters.AddWithValue("@id_medico", omedico.Id_medico);
                ocmd.Parameters.AddWithValue("@nom_medico", omedico.Nom_medico);
                ocmd.Parameters.AddWithValue("@especialidad", omedico.Especialidad);
                ocmd.Parameters.AddWithValue("@tel_medico", omedico.Tel_medico);
                ocmd.Parameters.AddWithValue("@activo", omedico.Activo);
                ocmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        public bool Actualizar_medico(CEMedico omedico)
        {
            try
            {
                ocmd = new SqlCommand();
                ocmd.CommandType = System.Data.CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Actualizar_medico";
                ocmd.Parameters.AddWithValue("@id_medico", omedico.Id_medico);
                ocmd.Parameters.AddWithValue("@nom_medico", omedico.Nom_medico);
                ocmd.Parameters.AddWithValue("@especialidad", omedico.Especialidad);
                ocmd.Parameters.AddWithValue("@tel_medico", omedico.Tel_medico);
                ocmd.Parameters.AddWithValue("@activo", omedico.Activo);
                ocmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        public bool Anular_medico(CEMedico omedico)
        {
            try
            {
                ocmd = new SqlCommand();
                ocmd.CommandType = System.Data.CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Anular_medico";
                ocmd.Parameters.AddWithValue("@id_medico", omedico.Id_medico);
                ocmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        public DataSet Consultar_medico()
        {
            try
            {
                ocmd = new SqlCommand();
                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Consultar_medico";

                SqlDataAdapter da = new SqlDataAdapter(ocmd);
                DataSet dt = new DataSet();
                da.Fill(dt);

                return dt;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
    }
}
