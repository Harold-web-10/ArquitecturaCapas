using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;
using CapaDatos;
// Asegúrate de que este using esté presente y que el proyecto tenga referencia a CapaEntidad

namespace CapaReglaNegocio
{
    public class CRegCita
    {
        CDCita odatcita = new CDCita();

        public bool Guardar_cita(CECita oencita)
        {
            try
            {
                return odatcita.Guardar_cita(oencita);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
        public bool anular_cita(CECita oencita)
        {
            try
            {
                return odatcita.Anular_cita(oencita);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }

        }
        public DataSet consultar_cita(CECita oencita)
        {
            try
            {
                return odatcita.Consultar_cita(oencita);
            }
            catch (Exception err)
            {
                throw new Exception(err.Message);
            }
        }
    }
}
