using System.ServiceModel;

[ServiceContract]
public interface IService
{

    [OperationContract]
    Clase_Usuario_Autenticacion Autenticar_Usuario(Clase_Usuario_Autenticacion datos);
}
