using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

/// <summary>
/// Descripción breve de Clase_Linea_Tel
/// </summary>

[DataContract]
public class Clase_Linea_Tel
{

    [DataMember]
    public string Num_Tel { get; set; }

    [DataMember]
    public string ID_telefono { get; set; }

    [DataMember]
    public string ID_Tarjeta { get; set; }

    [DataMember]
    public string Tipo_Plan { get; set; }  // prepago o postpago

    [DataMember]
    public string Estado { get; set; }  // disponible

    [DataMember]
    public bool Resultado { get; set; }
    [DataMember]
    public string Mensaje { get; set; }

    public Clase_Linea_Tel()
    {

    }
}