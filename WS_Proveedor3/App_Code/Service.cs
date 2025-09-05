using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
public class Service : IService
{

    public Clase_Factura Calcular_Factura(Clase_Factura datos)
    {
        

        try
        {
            // Validaciones

           

            // Preparamos la Trama para Enviarla al Proveedor5

            string xmlTrama = "<factura>" +
             "<fechacalculo>" + datos.Fecha_Calculo.ToString("yyyy-MM-dd") + "</fechacalculo>" +
             "<fechamaxima>" + datos.Fecha_Maxima.ToString("yyyy-MM-dd") + "</fechamaxima>" +
             "<accion>calculotarifa</accion>" +
             "</factura>";

            // Enviamos por Socket al Proveedor 5

            using (TcpClient cliente = new TcpClient("localhost", 9090))
            using (NetworkStream stream = cliente.GetStream())
            {
                byte[] data = Encoding.UTF8.GetBytes(xmlTrama + "\n\n");
                stream.Write(data, 0, data.Length);

                byte[] buffer = new byte[1024];
                int leidos = stream.Read(buffer, 0, buffer.Length);
                string respuestaProveedor = Encoding.UTF8.GetString(buffer, 0, leidos).Trim();

                if (respuestaProveedor.ToLower().Contains("ok"))
                {
                    datos.Resultado = true;
                    datos.Mensaje = "Exitoso";
                }
                else
                {
                    datos.Resultado = false;
                    datos.Mensaje = "Problemas al realizar el cálculo";
                }
            }
        }
        catch (Exception ex)
        {
            datos.Resultado = false;
            datos.Mensaje = "Error: " + ex.Message;
        }

        return datos;
    }

   
}
