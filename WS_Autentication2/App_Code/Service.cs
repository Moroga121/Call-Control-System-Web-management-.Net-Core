using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

public class Service : IService
{
    public Clase_Usuarios Registrar_Usuarios(Clase_Usuarios datos)
    {

        try
        {
            // Validación campos obligatorios
            if (string.IsNullOrWhiteSpace(datos.identificacion) ||
                string.IsNullOrWhiteSpace(datos.nombre) ||
                string.IsNullOrWhiteSpace(datos.primer_apellido) ||
                string.IsNullOrWhiteSpace(datos.segundo_apellido) ||
                string.IsNullOrWhiteSpace(datos.correo) ||
                string.IsNullOrWhiteSpace(datos.usuario) ||
                string.IsNullOrWhiteSpace(datos.contrasena) ||
                string.IsNullOrWhiteSpace(datos.estado) ||
                (datos.tipo != "Cliente" && datos.tipo != "Administrador"))
            {
                datos.Resultado = false;
                datos.Mensaje = "Datos incompletos o tipo inválido.";
                return datos;
            }

            // Validar nombres y apellidos (solo letras y espacios)

            if (!Regex.IsMatch(datos.nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$") ||
                !Regex.IsMatch(datos.primer_apellido, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$") ||
                !Regex.IsMatch(datos.segundo_apellido, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                datos.Resultado = false;
                datos.Mensaje = "Nombre o apellidos inválidos.";
                return datos;
            }

            // Validar correo electrónico

            if (!Regex.IsMatch(datos.correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                datos.Resultado = false;
                datos.Mensaje = "Correo inválido.";
                return datos;
            }

            // Validar contraseña (14 caracteres, con mayúscula, minúscula, número y símbolo)

            if (datos.contrasena.Length < 14 ||
                !Regex.IsMatch(datos.contrasena, @"[A-Z]") ||
                !Regex.IsMatch(datos.contrasena, @"[a-z]") ||
                !Regex.IsMatch(datos.contrasena, @"[0-9]") ||
                !Regex.IsMatch(datos.contrasena, @"[\W_]"))
            {
                datos.Resultado = false;
                datos.Mensaje = "Contraseña no cumple con los requisitos.";
                return datos;
            }

            // Conexión MongoDB

            var cliente = new MongoClient("mongodb://localhost:27017");
            var db = cliente.GetDatabase("Proyecto_Progra");
            var coleccion = db.GetCollection<BsonDocument>("Usuarios");

            // Verificar si el usuario ya existe

            var filtro = Builders<BsonDocument>.Filter.Eq("Usuario", datos.usuario);
            var existe = coleccion.Find(filtro).FirstOrDefault();

            if (existe != null)
            {
                datos.Resultado = false;
                datos.Mensaje = "Usuario ya existe.";
                return datos;
            }

            // Crear documento para insertar
            var nuevoUsuario = new BsonDocument
            {
                { "Identificacion", datos.identificacion },
                { "Nombre", datos.nombre },
                { "PrimerApellido", datos.primer_apellido },
                { "SegundoApellido", datos.segundo_apellido },
                { "Correo", datos.correo },
                { "Usuario", datos.usuario },
                { "Contrasena", datos.contrasena },
                { "Estado", "activo" },
                { "Tipo", datos.tipo }
            };
            // Encriptar los datos
            var UsuarioEncriptado = new BsonDocument();

            UsuarioEncriptado = Encriptar(nuevoUsuario);
            //Insertar a mongo
            coleccion.InsertOne(UsuarioEncriptado);

            datos.Resultado = true;
            datos.Mensaje = "Registro exitoso.";
            return datos;
        }
        catch (Exception ex)
        {
            datos.Resultado = false;
            datos.Mensaje = "Error: " + ex.Message;
            return datos;
        }
    }
    private static readonly string ClaveSecreta = "1234567890123456";
    public static BsonDocument Encriptar(BsonDocument original)
    {
        BsonDocument cifrado = new BsonDocument();
        foreach (var elemento in original.Elements)
        {
            // Solo cifrar usuario y contraseña
            if (elemento.Name == "Usuario" || elemento.Name == "Contrasena")
            {
                string valor = elemento.Value.ToString();
                string valorCifrado = EncriptarTexto(valor);
                cifrado.Add(elemento.Name, valorCifrado);
            }
            else
            {
                // Guardar los demás campos tal cual
                cifrado.Add(elemento.Name, elemento.Value);
            }
        }
        return cifrado;
    }

    private static string EncriptarTexto(string texto)
    {
        byte[] clave = Encoding.UTF8.GetBytes(ClaveSecreta);
        using (Aes aes = Aes.Create())
        {
            aes.Key = clave;
            aes.IV = clave;

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (MemoryStream ms = new MemoryStream())
            using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (StreamWriter sw = new StreamWriter(cs))
            {
                sw.Write(texto);
                sw.Close();
                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }

    public static BsonDocument Desencriptar(BsonDocument documentoCifrado)
    {
        BsonDocument descifrado = new BsonDocument();
        foreach (var elemento in documentoCifrado.Elements)
        {
            if ((elemento.Name == "Usuario" || elemento.Name == "Contrasena") && elemento.Value.IsString)
            {
                try
                {
                    string valorCifrado = elemento.Value.AsString;
                    string valorDescifrado = DesencriptarTexto(valorCifrado);
                    descifrado.Add(elemento.Name, valorDescifrado);
                }
                catch
                {
                    // Si falla, deja el valor tal cual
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

    private static string DesencriptarTexto(string cifrado)
    {
        byte[] clave = Encoding.UTF8.GetBytes(ClaveSecreta);
        byte[] buffer = Convert.FromBase64String(cifrado);

        using (Aes aes = Aes.Create())
        {
            aes.Key = clave;
            aes.IV = clave;

            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

            using (MemoryStream ms = new MemoryStream(buffer))
            using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
            using (StreamReader sr = new StreamReader(cs))
            {
                return sr.ReadToEnd();
            }
        }
    }
}