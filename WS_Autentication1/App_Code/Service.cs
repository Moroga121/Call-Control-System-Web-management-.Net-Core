using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

public class Service : IService
{

    public Clase_Usuario_Autenticacion Autenticar_Usuario(Clase_Usuario_Autenticacion datos)
    {
        try
        {
            // Validación básica
            if (string.IsNullOrWhiteSpace(datos.usuario) ||
                string.IsNullOrWhiteSpace(datos.contrasena))
            {
                datos.Resultado = false;
                datos.Mensaje = "Datos incompletos o tipo inválido.";
                return datos;
            }

            // Conexión a MongoDB
            var cliente = new MongoClient("mongodb://localhost:27017");
            var db = cliente.GetDatabase("Proyecto_Progra");
            var coleccion = db.GetCollection<BsonDocument>("Usuarios");

            var filtro = Builders<BsonDocument>.Filter.Eq("Usuario", EncriptarTexto(datos.usuario));
            var resultado = coleccion.Find(filtro).FirstOrDefault();

            if (resultado == null)
            {
                datos.Resultado = false;
                datos.Mensaje = "Usuario y/o contraseña incorrectos.";
                return datos;
            }

            // Desencriptar todos los campos

            var usuario = Desencriptar(resultado);

            if (usuario["Estado"] != "activo")
            {
                datos.Resultado = false;
                datos.Mensaje = "Usuario inactivo.";
                return datos;
            }

            if (usuario["Contrasena"] == datos.contrasena)
            {
                datos.tipo = usuario["Tipo"].AsString;
                datos.identificacion = usuario["Identificacion"].AsString;
                datos.Resultado = true;
                datos.Mensaje = "Exitoso";
                return datos;
            }
            else
            {
                datos.Resultado = false;
                datos.Mensaje = "Usuario y/o contraseña incorrectos.";
                return datos;
            }
        }
        catch (Exception ex)
        {
            datos.Resultado = false;
            datos.Mensaje = "Error: " + ex.Message;
            return datos;
        }
    }

    private static readonly string ClaveSecreta = "1234567890123456";
    private static string EncriptarTexto(string texto)
    {
        byte[] clave = Encoding.UTF8.GetBytes(ClaveSecreta);
        using (Aes aes = Aes.Create())
        {
            aes.Key = clave;
            aes.IV = clave;

            using (var ms = new MemoryStream())
            using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(texto);
                sw.Close();
                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }

    private static string DesencriptarTexto(string cifrado)
    {
        byte[] clave = Encoding.UTF8.GetBytes(ClaveSecreta);
        byte[] buffer = Convert.FromBase64String(cifrado);

        using (Aes aes = Aes.Create())
        {
            aes.Key = clave;
            aes.IV = clave;

            using (var ms = new MemoryStream(buffer))
            using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
            using (var sr = new StreamReader(cs))
            {
                return sr.ReadToEnd();
            }
        }
    }

    private static BsonDocument Desencriptar(BsonDocument documentoCifrado)
    {
        BsonDocument descifrado = new BsonDocument();
        foreach (var elemento in documentoCifrado.Elements)
        {
            if (elemento.Value.IsString)
            {
                try
                {
                    string valorCifrado = elemento.Value.AsString;
                    string valorDescifrado = DesencriptarTexto(valorCifrado);
                    descifrado.Add(elemento.Name, valorDescifrado);
                }
                catch
                {
                    descifrado.Add(elemento.Name, elemento.Value);
                }
            }
            else
            {
                descifrado.Add(elemento.Name, elemento.Value);
            }
        }
        return descifrado;
    }



}
