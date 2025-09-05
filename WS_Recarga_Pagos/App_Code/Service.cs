using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
public class Service : IService
{
    public Clase_Recarga_Pagos Recarga_Pago(Clase_Recarga_Pagos datos)
    {

        string Strconexion = "Data Source=DESKTOP-GL5BP93;User ID=Proveedor;Password=Proveedor1;Initial Catalog=Proyecto_Progra;Integrated Security=False;";

        using (SqlConnection con = new SqlConnection(Strconexion))
        {
            SqlCommand cmd = new SqlCommand("SP_Recarga_Pagos", con);
            cmd.CommandType = CommandType.StoredProcedure;

            // Parámetros de entrada
            cmd.Parameters.AddWithValue("@Tipo_Plan", datos.Tipo_Plan);
            cmd.Parameters.AddWithValue("@Num_Tel", datos.Num_Tel);

            if (datos.Saldo != null)
                cmd.Parameters.AddWithValue("@Saldo", datos.Saldo);
            else
                cmd.Parameters.AddWithValue("@Saldo", DBNull.Value);

            // Parámetro de salida
            SqlParameter paramResultado = new SqlParameter("@Resultado", SqlDbType.VarChar, 100);
            paramResultado.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(paramResultado);

            con.Open();
            cmd.ExecuteNonQuery();

           string  res = paramResultado.Value.ToString();

            if (res == "Recarga exitosa" || res == "Pago realizado")
            {
                datos.Resultado = true;
                datos.Mensaje = res;
                return datos;
            }
            else
            {
                datos.Resultado = false;
                datos.Mensaje = res;
                return datos;
            }
        }

    }


}
