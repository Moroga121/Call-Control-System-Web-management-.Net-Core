using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

/// <summary>
/// Descripción breve de Clase_Activar_Descativar
/// </summary>
[DataContract]
public class Clase_Activar_Desactivar
{

    [DataMember]
    public string Num_Tel { get; set; }

    [DataMember]
    public string ID_telefono { get; set; }

    [DataMember]
    public string ID_Tarjeta { get; set; }

    [DataMember]
    public string Tipo_Plan { get; set; }

    [DataMember]
    public string ID_Cliente { get; set; }

    [DataMember]
    public string Estado { get; set; }

    [DataMember]
    public bool Resultado { get; set; }

    [DataMember]
    public string Mensaje { get; set; }

    public Clase_Activar_Desactivar()
    {

    }
}