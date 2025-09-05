using System.Runtime.Serialization;


[DataContract]
public class Clase_Usuarios
{

    [DataMember]
    public string identificacion { get; set; }

    [DataMember]
    public string nombre { get; set; }

    [DataMember]
    public string primer_apellido { get; set; }

    [DataMember]
    public string segundo_apellido { get; set; }

    [DataMember]
    public string correo { get; set; }

    [DataMember]
    public string usuario { get; set; }

    [DataMember]
    public string contrasena { get; set; }

    [DataMember]
    public string estado { get; set; }

    [DataMember]
    public string tipo { get; set; }

    [DataMember]
    public bool Resultado { get; set; }

    [DataMember]
    public string Mensaje { get; set; }

    public Clase_Usuarios()
    {

    }
}