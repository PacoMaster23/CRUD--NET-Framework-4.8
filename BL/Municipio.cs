using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Municipio
    {
        public static ML.Result GetByIdEstado(int IdEstado)  
        {

            ML.Result result = new ML.Result();
            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var query = context.MunicipioGetByIdEstado(IdEstado).ToList();
                    


                    if (query.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (var item in query)
                        {

                            ML.Municipio municipio = new ML.Municipio();

                            municipio.IdMunicipio = item.IdMunicipio;
                            municipio.Nombre = item.Nombre;
                            //municipio.IdEstado = Convert.ToInt16( item.IdEstado);

                            result.Objects.Add(municipio);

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
