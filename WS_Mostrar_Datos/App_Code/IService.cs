using System.Collections.Generic;
using System.Numerics;
using System.ServiceModel;

// NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
[ServiceContract]
public interface IService
{

    [OperationContract]
    List<Clase_Nuevas_Lineas> ObtenerLineas();

    [OperationContract]
    List<Clase_Nuevas_Lineas> ObtenerLineasEnUso();

    [OperationContract]
    List<Clase_Nuevas_Lineas> ObtenerDatosFactura();

    [OperationContract]
    List<Clase_Nuevas_Lineas> ObtenerAdmins();

    [OperationContract]
    List<Clase_Nuevas_Lineas> ObtenerNumeroPorCedula(string cedula);
    [OperationContract]
    List<Clase_Nuevas_Lineas> ObtenerLineasPostpago(string cedula);
    [OperationContract]
    List<Clase_Nuevas_Lineas> Obtener_Devo(string cedula, string num_tel);
}


