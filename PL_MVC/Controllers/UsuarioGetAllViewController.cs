using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace PL_MVC.Controllers
{
    public class UsuarioGetAllViewController : Controller
    {
        // GET: UsuarioGetAllView
        [HttpGet]
        public ActionResult GetAllView()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

           

            ML.Result resultGetAllView = BL.Usuario.GetAllUsuarioVista( usuario); //EN ESPERA DE CONSUMR VISTA
            if (resultGetAllView.Correct)
            {
                
                usuario.Usuarios = resultGetAllView.Objects;
            }


            ML.Result resultRoles = BL.Rol.GetAll();
            if (resultRoles.Correct)
            {
                usuario.Rol.Roles = resultRoles.Objects;
            }

            return View(usuario);
        }
    }
}