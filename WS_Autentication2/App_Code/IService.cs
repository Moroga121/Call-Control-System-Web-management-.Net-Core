using System.ServiceModel;

[ServiceContract]
public interface IService
{

    [OperationContract]

    Clase_Usuarios Registrar_Usuarios(Clase_Usuarios datos);
}


