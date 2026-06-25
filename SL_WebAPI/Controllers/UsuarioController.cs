using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SL_WebAPI.Controllers
{
    [RoutePrefix("api/Usuario")]
    public class UsuarioController : ApiController
    {


        [HttpPost]
        [Route("AgregarUsuario/")] //FUNCIONANDO
        public IHttpActionResult Add([FromBody] ML.Usuario Usuario)
        {
            // Fix: Convert the base64 string to a byte array before assigning it to Usuario.Imagen  
            Usuario.Imagen = Convert.FromBase64String(Usuario.ImagenBase64);
            Usuario.ImagenBase64 = "";

            ML.Result resultAdd = BL.Usuario.AddEFSP(Usuario);

            if (resultAdd.Correct)
            {
                return Content(HttpStatusCode.OK, "Usuario Agregado Correctamente");
            }
            else
            {
                return Content(HttpStatusCode.BadRequest, "Ocurrio un error");
            }
        }

        [HttpPut]
        [Route("ActualizarUsuario/{IdUsuario}")] //FUNCIONANDO
        public IHttpActionResult Editar(int IdUsuario, [FromBody] ML.Usuario Usuario)
        {
            Usuario.IdUsuario = IdUsuario;

            // Fix: Convert the base64 string to a byte array before assigning it to Usuario.Imagen  
            Usuario.Imagen = Convert.FromBase64String(Usuario.ImagenBase64);
            Usuario.ImagenBase64 = "";

            ML.Result resultActualizar = BL.Usuario.UpdateEFSP(Usuario);

            if (resultActualizar.Correct)
            {
                return Content(HttpStatusCode.OK, "Se actualizo correctamente");
            }
            else
            {
                return Content(HttpStatusCode.BadRequest, "Ocurrio un Error al Actualizar");
            }
        }

        [HttpDelete]
        [Route("EliminarUsuario/{IdUsuario}")] //FUNCIONANDO
        public IHttpActionResult Eliminar(int IdUsuario)
        {
            ML.Result resultEliminar = BL.Usuario.DeleteEFSP(IdUsuario);

            if (resultEliminar.Correct)
            {
                return Content(HttpStatusCode.OK, "Se elimino correctamente");
            }
            else
            {
                return Content(HttpStatusCode.BadRequest, "Ocurrio un error");
            }
        }


        [HttpGet]
        [Route("UsuarioGetById/{IdUsuario}")] //FUNCIONANDO
        public IHttpActionResult GetById(int IdUsuario)
        {
            ML.Result resultGetById = BL.Usuario.GetByIdEFSP(IdUsuario);
            ML.Usuario Usuario = new ML.Usuario();


            if (resultGetById.Correct)
            {

                return Content(HttpStatusCode.OK, resultGetById);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        [Route("GetAll")]

        public IHttpActionResult GetAll ([FromBody] ML.Usuario Usuario)
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

            usuario.Nombre = "";
            usuario.ApellidoPaterno = "";
            usuario.ApellidoMaterno = "";
            usuario.Rol.IdRol = 0;


            ML.Result resultGetall = BL.Usuario.GetAllEFSP(usuario);

            if (resultGetall.Correct)
            {
                return Content(HttpStatusCode.OK, resultGetall);
            }
            else
            {
                return NotFound() ;
            }


        }//FUNCIONANDO

    }
}
