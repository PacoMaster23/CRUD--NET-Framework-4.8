using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace BL
//{
//    public class Direccion
//    {


//        public static ML.Result Add(ML.Usuario Usuario)
//        {
//            ML.Result result = new ML.Result();
//            try
//            {
//                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
//                {
//                    var query = context.UsuarioAdd(Usuario.UserName, Usuario.Nombre, Usuario.ApellidoPaterno, Usuario.ApellidoMaterno, Usuario.Email, Usuario.Password, Usuario.Sexo, Usuario.Telefono, Usuario.Celular, Usuario.FechaNacimiento, Usuario.CURP, Usuario.Rol.IdRol, Usuario.Direccion.Calle, Usuario.Direccion.NumeroInterior, Usuario.Direccion.NumeroExterior, Usuario.Direccion.Colonia.IdColonia);
//                    if(query > 0)
//                    {
//                        result.ErrorMessage = "Se agrego Correctamente";
//                        result.Correct = true;
//                    }
//                    else
//                    {
//                        result.ErrorMessage = "Ocurrio un error al agregar";
//                        result.Correct = false;
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                result.Correct = false;
//                result.ErrorMessage = e.Message;
//                result.Ex = e;
//            }






//            return result;

//        }
//    }
//}
