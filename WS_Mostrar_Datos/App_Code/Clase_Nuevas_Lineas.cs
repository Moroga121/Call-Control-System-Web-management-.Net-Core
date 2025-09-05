using MongoDB.Bson.Serialization.Attributes;
using System.Runtime.Serialization;

/// <summary>
/// Descripción breve de Clase_Nuevas_Lineas
/// </summary>

[BsonIgnoreExtraElements]
public class Clase_Nuevas_Lineas
{

    [DataMember]
    public string Num_Tel { get; set; }

    [BsonElement("Identificacion")]
    [DataMember]
    public string Cedula { get; set; }

    [DataMember]
    public string ID_Tarjeta { get; set; }

    [DataMember]
    public string ID_Telefono { get; set; }

    [DataMember]
    public string Tipo_Plan { get; set; }  // prepago o postpago

    [DataMember]
    public string Saldo { get; set; }

    [DataMember]
    public string Fecha_Vencimiento { get; set; }

    [DataMember]
    public string Nombre_Plan { get; set; }

    [DataMember]
    public string Tarifa_Plan { get; set; }

    [DataMember]
    public string Nombre { get; set; }

    [DataMember]
    public string PrimerApellido { get; set; }

    [DataMember]
    public string SegundoApellido { get; set; }

    [DataMember]
    public string Correo { get; set; }

    [DataMember]
    public string Usuario { get; set; }

    [DataMember]
    public string Contrasena { get; set; }

    [DataMember]
    public bool Resultado { get; set; }
    [DataMember]
    public string Mensaje { get; set; }


    public Clase_Nuevas_Lineas()
    {

    }
}