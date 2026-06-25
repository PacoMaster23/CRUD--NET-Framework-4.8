using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Estado
    {


        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();


            try
            {

                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var query = context.EstadoGetAll().ToList();

                    if (query.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (var itemEstado in query)
                        {

                            ML.Estado estado = new ML.Estado();

                            estado.IdEstado = itemEstado.IdEstado;
                            estado.Nombre = itemEstado.Nombre;

                            result.Objects.Add(estado);
                        }
                        result.Correct = true;

                    }
                }


            }
            catch (Exception ex)
            {

                result.Correct = true;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }


            return result;
        }
    }
}
