using System.Runtime.Serialization;


[DataContract]
public class Clase_Usuario_Autenticacion
{

    [DataMember]
    public string usuario { get; set; }

    [DataMember]
    public string contrasena { get; set; }

    [DataMember]
    public string identificacion { get; set; }

    [DataMember]
    public string tipo { get; set; }

    [DataMember]
    public bool Resultado { get; set; }

    [DataMember]
    public string Mensaje { get; set; }


    public Clase_Usuario_Autenticacion()
    {

    }
}