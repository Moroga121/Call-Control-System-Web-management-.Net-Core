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
    public Clase_Activar_Desactivar Activar_Descativar_Linea(Clase_Activar_Desactivar datos)
    {


        try
        {
            // Validaciones

            if (string.IsNullOrWhiteSpace(datos.Num_Tel) ||
                string.IsNullOrWhiteSpace(datos.ID_telefono) ||
                string.IsNullOrWhiteSpace(datos.ID_Tarjeta) ||
                string.IsNullOrWhiteSpace(datos.Tipo_Plan) ||
                string.IsNullOrWhiteSpace(datos.ID_Cliente) ||
                string.IsNullOrWhiteSpace(datos.Estado))
            {
                datos.Resultado = false;
                datos.Mensaje = "Datos incompletos.";
                return datos;
            }

            // Preparamos la Trama para Enviarla al Proveedor4

            string xmlTrama = "<solicitud>" +
             "<numTel>" + datos.Num_Tel + "</numTel>" +
             "<identificadorTel>" + datos.ID_telefono + "</identificadorTel>" +
             "<identificadorChip>" + datos.ID_Tarjeta + "</identificadorChip>" +
             "<tipo>" + datos.Tipo_Plan + "</tipo>" +
             "<idCliente>" + datos.ID_Cliente + "</idCliente>" +
             "<estado>" + datos.Estado + "</estado>" +
             "<accion>activar_servicio</accion>" +
             "</solicitud>";


            string clave = "0123456789abcdef"; 
            string iv = "abcdef0123456789";    

            // Cifrar la trama

            string xmlCifrado = CifrarAES(xmlTrama, clave, iv);


            // Enviamos por Socket al Proveedor 4

            using (TcpClient cliente = new TcpClient("localhost", 9090))
            using (NetworkStream stream = cliente.GetStream())
            {
                byte[] data = Encoding.UTF8.GetBytes(xmlCifrado + "\n\n");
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
                    datos.Mensaje = "Problemas al activar la línea";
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
