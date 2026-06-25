
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Colonia
    {

        public static ML.Result ColoniaGetByIdMunicipio(int IdMunicipio)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var query = context.ColoniaGetByIdMunicipio(IdMunicipio).ToList();

                    if (query.Count > 0)
                    {

                        result.Objects = new List<object>();
                        foreach(var coloniaId in query)
                        {

                            ML.Colonia colonia = new ML.Colonia();

                            colonia.IdColonia = coloniaId.idColonia;
                            colonia.Nombre = coloniaId.Nombre;

                            result.Objects.Add(colonia);  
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
