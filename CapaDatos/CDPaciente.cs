using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CDPaciente
    {
        Conexion oconexion = new Conexion();
        SqlCommand ocmd = new SqlCommand();

        public bool Guardar_paciente(CEPaciente opaciente)
        {
            try
            {
                ocmd.CommandType = System.Data.CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Insertar_paciente";
                ocmd.Parameters.AddWithValue("@id_paciente", opaciente.Id_paciente);
                ocmd.Parameters.AddWithValue("@nom_paciente", opaciente.Nom_paciente);
                ocmd.Parameters.AddWithValue("@dir_paciente", opaciente.Dir_paciente);
                ocmd.Parameters.AddWithValue("@tel_paciente", opaciente.Tel_paciente);
                ocmd.Parameters.AddWithValue("@cel_paciente", opaciente.Cel_paciente);
                ocmd.Parameters.AddWithValue("@activo", opaciente.Activo);
                ocmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            } }
         public bool Actualizar_paciente(CEPaciente opaciente)
        {
            try
            {
                ocmd = new SqlCommand();
                ocmd.CommandType = System.Data.CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Actualizar_paciente";
                ocmd.Parameters.AddWithValue("@id_paciente", opaciente.Id_paciente);
                ocmd.Parameters.AddWithValue("@nom_paciente", opaciente.Nom_paciente);
                ocmd.Parameters.AddWithValue("@dir_paciente", opaciente.Dir_paciente);
                ocmd.Parameters.AddWithValue("@tel_paciente", opaciente.Tel_paciente);
                ocmd.Parameters.AddWithValue("@cel_paciente", opaciente.Cel_paciente);
                ocmd.Parameters.AddWithValue("@activo", opaciente.Activo);

                ocmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
             public bool Anular_paciente(CEPaciente opaciente)
        {
            try
            {
                ocmd = new SqlCommand();
                ocmd.CommandType = System.Data.CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Anular_paciente";
                ocmd.Parameters.AddWithValue("@id_paciente", opaciente.Id_paciente);
                ocmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }


        }
        public DataSet Consultar_paciente()
        {
            try
            {
                ocmd = new SqlCommand();
                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Consultar_paciente";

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

