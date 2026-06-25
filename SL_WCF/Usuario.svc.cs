using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace SL_WCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Usuario" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Usuario.svc or Usuario.svc.cs at the Solution Explorer and start debugging.
    public class Usuario : IUsuario
    {
        public SL_WCF.Result AgregarUsuario(ML.Usuario Usuario)
        {

            ML.Result resultAdd = BL.Usuario.AddEFSP(Usuario);

            return new SL_WCF.Result
            {
                Correct = resultAdd.Correct,
                ErrorMessage = resultAdd.ErrorMessage,
                Ex = resultAdd.Ex,
                Object = resultAdd.Object,
                Objects = resultAdd.Objects,
            };
        }

        public SL_WCF.Result EliminarUsuario(int IdUsuario)
        {
            ML.Result resultDelete = BL.Usuario.DeleteEFSP(IdUsuario);

            return new SL_WCF.Result
            {
                Correct = resultDelete.Correct,
                ErrorMessage = resultDelete.ErrorMessage,
                Ex = resultDelete.Ex,
                Object = resultDelete.Object,
                Objects = resultDelete.Objects,
            };
        }

        public SL_WCF.Result ActualizarUsuario(ML.Usuario Usuario)
        {
            ML.Result resultActualizar = BL.Usuario.UpdateEFSP(Usuario);

            return new SL_WCF.Result
            {
                Correct = resultActualizar.Correct,
                ErrorMessage = resultActualizar.ErrorMessage,
                Ex = resultActualizar.Ex,
                Object = resultActualizar.Object,
                Objects = resultActualizar.Objects,
            };
        }

        public SL_WCF.Result GetById(int IdUsuario) 
        {
             ML.Result  resultId =  BL.Usuario.GetByIdEFSP(IdUsuario);

            return new SL_WCF.Result
            {
                Correct = resultId.Correct,
                ErrorMessage = resultId.ErrorMessage,
                Ex = resultId.Ex,
                Object = resultId.Object,
                Objects = resultId.Objects
            };
        }

        public SL_WCF.Result GetAll(ML.Usuario Usuario) 
        {
            ML.Result resultGetAll = BL.Usuario.GetAllEFSP(Usuario);

            return new SL_WCF.Result
            {
                Correct = resultGetAll.Correct,
                ErrorMessage = resultGetAll.ErrorMessage,
                Ex = resultGetAll.Ex,
                Object = resultGetAll.Object,
                Objects = resultGetAll.Objects
            };
        }
    }

}
