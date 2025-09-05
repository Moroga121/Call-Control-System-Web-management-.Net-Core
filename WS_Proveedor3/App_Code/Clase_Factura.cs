using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

/// <summary>
/// Descripción breve de Clase_Factura
/// </summary>

[DataContract]
public class Clase_Factura
{

    [DataMember]
    public string Num_Tel { get; set; }

    [DataMember]
    public DateTime Fecha_Calculo { get; set; }

    [DataMember]
    public DateTime Fecha_Maxima { get; set; }

    [DataMember]
    public bool Resultado { get; set; }

    [DataMember]
    public string Mensaje { get; set; }

    public Clase_Factura()
    {
       
    }
}