using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Rol
    {

        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();


            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var store = context.RolGetAll().ToList();


                    if (store.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (var item in store)
                        {

                            ML.Rol rol = new ML.Rol();

                            rol.IdRol = item.IdRol;
                            rol.Nombre = item.NombreRol;

                            result.Objects.Add(rol);

                        }
                        result.Correct = true;
                    }

                }
            }
            catch (Exception e)
            {

                result.Correct = false;
                result.ErrorMessage = e.Message;
                result.Ex = e;
            }



            return result;


        }



        public static ML.Result GetById(int IdRol)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var query = context.RolGetById(IdRol).ToList();

                    if (query.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (var itemUsuario in query)
                        {
                            ML.Rol rol = new ML.Rol();

                            itemUsuario.IdRol = rol.IdRol;
                            itemUsuario.NombreRol = rol.Nombre;

                            result.Objects.Add(rol);
                        }
                        result.Correct = true;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }



            return result;
        }



    }


}
