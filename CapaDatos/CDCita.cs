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
    public class CDCita
    {
        Conexion oconexion = new Conexion();
        SqlCommand ocmd = new SqlCommand();

        public bool Guardar_cita(CECita ocitas)
        {
            try
            {
                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Insertar_cita";
                ocmd.Parameters.AddWithValue("@cod_cita", ocitas.Cod_cita);
                ocmd.Parameters.AddWithValue("@fecha", ocitas.Fecha);
                ocmd.Parameters.AddWithValue("@hora", ocitas.Hora);
                ocmd.Parameters.AddWithValue("@id_paciente", ocitas.Id_paciente);
                ocmd.Parameters.AddWithValue("@id_doctor", ocitas.Id_medico);
                ocmd.Parameters.AddWithValue("@valor", ocitas.Valor);
                ocmd.Parameters.AddWithValue("@diagnostico", ocitas.Diagnostico);
                ocmd.Parameters.AddWithValue("@nom_acompanante", ocitas.Nom_acompanante);
                ocmd.Parameters.AddWithValue("@activo", ocitas.Activo);

                ocmd.ExecuteNonQuery(); 
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        public bool Actualizar_cita(CECita ocitas)
        {
            try
            {
                ocmd = new SqlCommand();
                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Actualizar_cita";

                ocmd.Parameters.AddWithValue("@cod_cita", ocitas.Cod_cita);
                ocmd.Parameters.AddWithValue("@fecha", ocitas.Fecha);
                ocmd.Parameters.AddWithValue("@hora", ocitas.Hora);
                ocmd.Parameters.AddWithValue("@id_paciente", ocitas.Id_paciente);
                ocmd.Parameters.AddWithValue("@id_doctor", ocitas.Id_medico);
                ocmd.Parameters.AddWithValue("@valor", ocitas.Valor);
                ocmd.Parameters.AddWithValue("@diagnostico", ocitas.Diagnostico);
                ocmd.Parameters.AddWithValue("@nom_acompanante", ocitas.Nom_acompanante);
                ocmd.Parameters.AddWithValue("@activo", ocitas.Activo);

                ocmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.ToString());
            }
        }
        public bool Anular_cita(CECita ocitas)
        {
            try
            {
                ocmd = new SqlCommand();
                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Anular_cita";

                ocmd.Parameters.AddWithValue("@cod_cita", ocitas.Cod_cita);

                ocmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception err)
            {
                throw new Exception(err.ToString());
            }
        }

        public DataSet Consultar_cita(CECita ocita)
        {
            try
            {
                ocmd = new SqlCommand();
                ocmd.CommandType = CommandType.StoredProcedure;
                ocmd.Connection = oconexion.conectar("ConexionDB");
                ocmd.CommandText = "Consultar_cita";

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
