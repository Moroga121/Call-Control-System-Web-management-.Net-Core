using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
public class Service : IService
{

    #region "Mostrar Datos SQL Server"

    #region "Método para Obtener Lienas Disponibles"

    public List<Clase_Nuevas_Lineas> ObtenerLineas()
    {

        List<Clase_Nuevas_Lineas> nueva_linea = new List<Clase_Nuevas_Lineas>();

        string Strconexion = "Data Source=DESKTOP-GL5BP93;User ID=Proveedor;Password=Proveedor1;Initial Catalog=Proyecto_Progra;Integrated Security=False;";

        using (SqlConnection con = new SqlConnection(Strconexion))
        {

            SqlCommand _instruccion_sql = new SqlCommand("SP_Mostrar_Lineas_Disponibles", con);
            _instruccion_sql.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader reader = _instruccion_sql.ExecuteReader();

            while (reader.Read())
            {

                Clase_Nuevas_Lineas linea = new Clase_Nuevas_Lineas()
                {
                    Num_Tel = reader["Numero"].ToString(),
                    ID_Tarjeta = reader["ID_Tarjeta"].ToString(),
                    Tipo_Plan = reader["Tipo_Plan"].ToString(),
                    ID_Telefono = reader["ID_Telefono"].ToString(), 


                };

                nueva_linea.Add(linea);


            }

        }

        return nueva_linea;

    }

    #endregion

    #region "Método para Obtener Lineas en Uso"

    public List<Clase_Nuevas_Lineas> ObtenerLineasEnUso()
    {

        List<Clase_Nuevas_Lineas> linea_en_uso = new List<Clase_Nuevas_Lineas>();

        string Strconexion = "Data Source=DESKTOP-GL5BP93;User ID=Proveedor;Password=Proveedor1;Initial Catalog=Proyecto_Progra;Integrated Security=False;";

        using (SqlConnection con = new SqlConnection(Strconexion))
        {

            SqlCommand _instruccion_sql = new SqlCommand("SP_Mostrar_Lineas_En_Uso", con);
            _instruccion_sql.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader reader = _instruccion_sql.ExecuteReader();

            while (reader.Read())
            {

                Clase_Nuevas_Lineas linea = new Clase_Nuevas_Lineas()
                {
                    Cedula = reader["ID_Cliente"].ToString(),
                    Num_Tel = reader["Numero"].ToString(),
                    ID_Tarjeta = reader["ID_Tarjeta"].ToString(),
                    Tipo_Plan = reader["Tipo_Plan"].ToString(),
                    ID_Telefono = reader["ID_Telefono"].ToString(),


                };

                linea_en_uso.Add(linea);


            }

        }

        return linea_en_uso;

    }

    #endregion

    #region "Método para Obtener los Datos de la Factura"
    public List<Clase_Nuevas_Lineas> ObtenerDatosFactura()
    {

        List<Clase_Nuevas_Lineas> linea_en_uso = new List<Clase_Nuevas_Lineas>();

        string Strconexion = "Data Source=DESKTOP-GL5BP93;User ID=Proveedor;Password=Proveedor1;Initial Catalog=Proyecto_Progra;Integrated Security=False;";

        using (SqlConnection con = new SqlConnection(Strconexion))
        {

            SqlCommand _instruccion_sql = new SqlCommand("SP_Mostrar_Datos_Fatura", con);
            _instruccion_sql.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader reader = _instruccion_sql.ExecuteReader();

            while (reader.Read())
            {

                Clase_Nuevas_Lineas linea = new Clase_Nuevas_Lineas()
                {
                    Num_Tel = reader["Numero"].ToString(),
                    Tipo_Plan = reader["Tipo_Plan"].ToString(),
                    Saldo = reader["Saldo"].ToString(),
                    Fecha_Vencimiento = reader["Fecha_Vencimiento"].ToString(),
                    Nombre_Plan = reader["Nombre_Plan"].ToString(),
                    Tarifa_Plan = reader["Tarifa_Plan"].ToString(),


                };

                linea_en_uso.Add(linea);


            }

        }

        return linea_en_uso;

    }

    #endregion

    #region "Método para Mostrar Lineas Prepago"

                                  // ObtenerDatosLineasPrepago
    public List<Clase_Nuevas_Lineas> ObtenerNumeroPorCedula(string cedula)
    {
        List<Clase_Nuevas_Lineas> linea_prepago = new List<Clase_Nuevas_Lineas>();

        string Strconexion = "Data Source=DESKTOP-GL5BP93;User ID=Proveedor;Password=Proveedor1;Initial Catalog=Proyecto_Progra;Integrated Security=False;";

        using (SqlConnection con = new SqlConnection(Strconexion))
        {
            SqlCommand _instruccion_sql = new SqlCommand("SP_Mostrar_Lineas_Prepago", con);
            _instruccion_sql.CommandType = CommandType.StoredProcedure;
            _instruccion_sql.Parameters.AddWithValue("@ID_Cliente", cedula);

            con.Open();
            SqlDataReader reader = _instruccion_sql.ExecuteReader();

            while (reader.Read())
            {
                Clase_Nuevas_Lineas linea = new Clase_Nuevas_Lineas()
                {
                    Num_Tel = reader["Numero"].ToString(),
                    Saldo = reader["Saldo"].ToString()
                };

                linea_prepago.Add(linea);
            }
        }

        return linea_prepago;
    }

    #endregion

    #region "Método para Mostrar Lineas Postpago"

    // ObtenerDatosLineasPostpago
    public List<Clase_Nuevas_Lineas> ObtenerLineasPostpago(string cedula)
    {
        List<Clase_Nuevas_Lineas> linea_prepago = new List<Clase_Nuevas_Lineas>();

        string Strconexion = "Data Source=DESKTOP-GL5BP93;User ID=Proveedor;Password=Proveedor1;Initial Catalog=Proyecto_Progra;Integrated Security=False;";

        using (SqlConnection con = new SqlConnection(Strconexion))
        {
            SqlCommand _instruccion_sql = new SqlCommand("SP_Mostrar_Lineas_Postpago", con);
            _instruccion_sql.CommandType = CommandType.StoredProcedure;
            _instruccion_sql.Parameters.AddWithValue("@ID_Cliente", cedula);

            con.Open();
            SqlDataReader reader = _instruccion_sql.ExecuteReader();

            while (reader.Read())
            {
                Clase_Nuevas_Lineas linea = new Clase_Nuevas_Lineas()
                {
                    Num_Tel = reader["Numero"].ToString(),
                    Tarifa_Plan = reader["Tarifa_Plan"].ToString()
                };

                linea_prepago.Add(linea);
            }
        }

        return linea_prepago;
    }

    #endregion

    #region "Método para Obtener Devolución"

    // ObtenerDatosLineasPostpago
    public List<Clase_Nuevas_Lineas> Obtener_Devo(string cedula, string num_tel)
    {
        List<Clase_Nuevas_Lineas> linea_prepago = new List<Clase_Nuevas_Lineas>();

        string Strconexion = "Data Source=DESKTOP-GL5BP93;User ID=Proveedor;Password=Proveedor1;Initial Catalog=Proyecto_Progra;Integrated Security=False;";

        using (SqlConnection con = new SqlConnection(Strconexion))
        {
            SqlCommand _instruccion_sql = new SqlCommand("SP_OBtener_Datos_Desactivar", con);
            _instruccion_sql.CommandType = CommandType.StoredProcedure;
            _instruccion_sql.Parameters.AddWithValue("@ID_Cliente", cedula);
            _instruccion_sql.Parameters.AddWithValue("@Num_Tel", num_tel);

            con.Open();
            SqlDataReader reader = _instruccion_sql.ExecuteReader();

            while (reader.Read())
            {
                Clase_Nuevas_Lineas linea = new Clase_Nuevas_Lineas()
                {
                    Num_Tel = reader["Numero"].ToString(),
                    ID_Tarjeta = reader["ID_Tarjeta"].ToString(),
                    ID_Telefono = reader["ID_Telefono"].ToString(),
                    Tipo_Plan = reader["Tipo_Plan"].ToString(),
                    Cedula = reader["ID_Cliente"].ToString()
                };

                linea_prepago.Add(linea);
            }
        }

        return linea_prepago;
    }

    #endregion

    #endregion


    #region "Mostrar Datos de Mongo"

    #region "Método para Obtener Todos los Admins"
    public List<Clase_Nuevas_Lineas> ObtenerAdmins()
    {
        List<Clase_Nuevas_Lineas> listaAdmins = new List<Clase_Nuevas_Lineas>();

        string cadenaConexion = "mongodb://localhost:27017";
        var cliente = new MongoClient(cadenaConexion);
        var baseDatos = cliente.GetDatabase("Proyecto_Progra");
        var coleccion = baseDatos.GetCollection<BsonDocument>("Usuarios");

        // Filtrar solo usuarios cuyo tipo sea "Administrador"
        var filtro = Builders<BsonDocument>.Filter.Eq("Tipo", "Administrador");

        var documentos = coleccion.Find(filtro).ToList();

        foreach (var doc in documentos)
        {
            // Desencriptar usuario y contraseña
            var docDescifrado = Service.Desencriptar(doc);

            // Mapear a la clase
            var admin = new Clase_Nuevas_Lineas
            {
                Cedula = docDescifrado.GetValue("Identificacion", "").AsString,
                Nombre = docDescifrado.GetValue("Nombre", "").AsString,
                PrimerApellido = docDescifrado.GetValue("PrimerApellido", "").AsString,
                SegundoApellido = docDescifrado.GetValue("SegundoApellido", "").AsString,
                Correo = docDescifrado.GetValue("Correo", "").AsString,
                Usuario = docDescifrado.GetValue("Usuario", "").AsString,
                Contrasena = docDescifrado.GetValue("Contrasena", "").AsString
            };

            listaAdmins.Add(admin);
        }

        return listaAdmins;
    }

    #endregion

    #region "Clave del Descifrado"

    private static readonly string ClaveSecreta = "1234567890123456"; // misma clave que en el cifrado

    #endregion

    #region "Método para Desencriptar de Mongo"

    public static string DesencriptarTexto(string cifrado)
    {
        byte[] clave = Encoding.UTF8.GetBytes(ClaveSecreta);
        byte[] buffer = Convert.FromBase64String(cifrado);

        using (Aes aes = Aes.Create())
        {
            aes.Key = clave;
            aes.IV = clave;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using (ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
            using (MemoryStream ms = new MemoryStream(buffer))
            using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
            using (StreamReader sr = new StreamReader(cs))
            {
                return sr.ReadToEnd();
            }
        }
    }

    #endregion

    #region  "Método para desencriptar campos 'Usuario' y 'Contraseña'"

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

    #endregion

    #endregion

}
