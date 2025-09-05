using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

/// <summary>
/// Descripción breve de Clase_Recarga_Pagos
/// </summary>
public class Clase_Recarga_Pagos
{
    public Clase_Recarga_Pagos()
    {}
    [DataMember]
    public string Num_Tel { get; set; }

    [DataMember]
    public Int32 Saldo { get; set; }

    [DataMember]
    public string Tipo_Plan { get; set; }

    [DataMember]
    public bool Resultado { get; set; }

    [DataMember]
    public string Mensaje { get; set; }


}