using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

public class Service : IService
{
    public Clase_Linea_Tel AgregarLinea(Clase_Linea_Tel datos)
    {
       

        try
        {
            if (string.IsNullOrWhiteSpace(datos.Num_Tel) ||
                string.IsNullOrWhiteSpace(datos.ID_telefono) ||
                string.IsNullOrWhiteSpace(datos.ID_Tarjeta) ||
                string.IsNullOrWhiteSpace(datos.Tipo_Plan) ||
                string.IsNullOrWhiteSpace(datos.Estado))
            {
                datos.Resultado = false;
                datos.Mensaje = "Datos incompletos.";
                return datos;
            }

            string trama = "<Linea>\n" +
                "    <numTel>" + datos.Num_Tel + "</numTel>\n" +
                "    <identificadorTel>" + datos.ID_telefono + "</identificadorTel>\n" +
                "    <identificadorChip>" + datos.ID_Tarjeta + "</identificadorChip>\n" +
                "    <tipo>" + datos.Tipo_Plan + "</tipo>\n" +
                "    <estado>" + datos.Estado + "</estado>\n" +
                "    <accion>agregar_linea</accion>\n" +
                "</Linea>";

            // Clave y vector de inicialización (deben ser iguales en el receptor)

            string clave = "0123456789abcdef"; 
            string iv = "abcdef0123456789";    

            // Cifrar la trama

            string xmlCifrado = CifrarAES(trama, clave, iv);

            using (TcpClient cliente = new TcpClient("localhost", 9090))
            using (NetworkStream stream = cliente.GetStream())
            {
                byte[] data = Encoding.UTF8.GetBytes(xmlCifrado + "\n\n");  // Línea vacía para que el servidor sepa que terminó
                stream.Write(data, 0, data.Length);

                byte[] buffer = new byte[1024];
                int bytesLeidos = stream.Read(buffer, 0, buffer.Length);
                string respuestaProveedor = Encoding.UTF8.GetString(buffer, 0, bytesLeidos).Trim();

                if (respuestaProveedor.Contains("\"estado\":\"OK\""))
                {
                    datos.Resultado = true;
                    datos.Mensaje = "Exitoso";
                }
                else
                {
                    datos.Resultado = false;
                    datos.Mensaje = "Problemas al incluir la información";
                }

                return datos;
            }
        }
        catch (Exception ex)
        {
            datos.Resultado = false;
            datos.Mensaje = "Error al enviar la información: " + ex.Message;
            return datos;
        }
    }

    public Clase_Linea_Tel EliminarLinea(string num_tel)
    {

        var datos = new Clase_Linea_Tel();
        try
        {
            if (string.IsNullOrWhiteSpace(num_tel))
            {
                datos.Resultado = false;
                datos.Mensaje = "Número de teléfono no válido.";
                return datos;
            }

            string trama = "<Linea>\n" +
                "    <numTel>" + num_tel + "</numTel>\n" +
                "    <accion>eliminar_linea</accion>\n" +
                "</Linea>";

            string clave = "0123456789abcdef";
            string iv = "abcdef0123456789";
            string xmlCifrado = CifrarAES(trama, clave, iv);

            using (TcpClient cliente = new TcpClient("localhost", 9090))
            using (NetworkStream stream = cliente.GetStream())
            {
                byte[] data = Encoding.UTF8.GetBytes(xmlCifrado + "\n\n");
                stream.Write(data, 0, data.Length);

                byte[] buffer = new byte[1024];
                int bytesLeidos = stream.Read(buffer, 0, buffer.Length);
                string respuestaProveedor = Encoding.UTF8.GetString(buffer, 0, bytesLeidos).Trim();

                if (respuestaProveedor.Contains("\"estado\":\"OK\""))
                {
                    datos.Resultado = true;
                    datos.Mensaje = "Línea eliminada correctamente.";
                }
                else
                {
                    datos.Resultado = false;
                    datos.Mensaje = "Problemas al eliminar la línea.";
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

    public static string CifrarAES(string textoPlano, string clave, string iv)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(clave);
            aes.IV = Encoding.UTF8.GetBytes(iv);
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            byte[] textoBytes = Encoding.UTF8.GetBytes(textoPlano);
            byte[] encrypted = encryptor.TransformFinalBlock(textoBytes, 0, textoBytes.Length);

            return Convert.ToBase64String(encrypted);
        }
    }


}