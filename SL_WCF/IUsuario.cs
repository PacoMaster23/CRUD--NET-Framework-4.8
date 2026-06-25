using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SL_WCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IUsuario" in both code and config file together.
    [ServiceContract]
    [ServiceKnownType(typeof(ML.Estado))]

    public interface IUsuario
    {
        [OperationContract]
        [ServiceKnownType(typeof(ML.Estado))]
        [ServiceKnownType(typeof(ML.Rol))]
       
        SL_WCF.Result AgregarUsuario(ML.Usuario Usuario);

        [OperationContract]
        [ServiceKnownType(typeof(ML.Estado))]   
        [ServiceKnownType(typeof(ML.Rol))]
        SL_WCF.Result ActualizarUsuario(ML.Usuario Usuario);

        [OperationContract]
        SL_WCF.Result EliminarUsuario(int IdUsuario);

        [OperationContract]
        [ServiceKnownType(typeof(ML.Usuario))]
        SL_WCF.Result GetById(int IdUsuario);

        [OperationContract]
        [ServiceKnownType(typeof(ML.Usuario))]
        SL_WCF.Result  GetAll(ML.Usuario Usuario);
        

    }

    //[DataContract]
    //public class Usuarioo
    //{

    //    [DataMember]
    //    public string UserName { get; set; }
    //    [DataMember]
    //    public string Nombre { get; set; }

    //    [DataMember]
    //    public string ApellidoPaterno { get; set; }
    //    [DataMember]
    //    public string ApellidoMaterno { get; set; }
    //    [DataMember]
    //    public string Email { get; set; }
    //    [DataMember]
    //    public string Sexo { get; set; }

    //    [DataMember]
    //    public string Password { get; set; }
    //    [DataMember]
    //    public string Telefono { get; set; }
    //    [DataMember]
    //    public string Celular { get; set; }
    //    [DataMember]
    //    public string CURP { get; set; }
    //    [DataMember]
    //    public string Rol { get; set; }


    //    [DataMember]
    //    public List<object> Usuarios { get; set; }
    //}
}
