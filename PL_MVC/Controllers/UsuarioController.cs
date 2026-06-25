using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using ML;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration.Provider;
using System.Data;
using System.Data.Entity.Migrations.Model;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;

namespace PL_MVC.Controllers
{
    public class UsuarioController : Controller
    {
        // GET: Usuario
        [HttpGet]
        public ActionResult GetAll()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();
            usuario.Nombre = "";
            usuario.ApellidoPaterno = "";
            usuario.ApellidoMaterno = "";
            usuario.Rol.IdRol = 0;

            //ML.Result result = BL.Usuario.GetAllEFSP(usuario);
            //ML.Result result = GetAllSOAP(usuario);
            ML.Result result = GetAllREST();
            usuario.Usuarios = result.Objects;

            ML.Result resultRol = BL.Rol.GetAll();
            if (resultRol.Correct)
            {
                usuario.Rol.Roles = resultRol.Objects;
            }



            //UsuarioReference.UsuarioClient usuarioSOAP = new UsuarioReference.UsuarioClient();

            //var respuestaSOAP = usuarioSOAP.GetAll(usuario);




            //if (respuestaSOAP.Correct)
            //{


            //    usuario.Usuarios = respuestaSOAP.Objects.ToList();
            //}


            //Obtener la respuesta



            // Deserializar el XML 

            //var usuarios = GetAllUsuarios(result); // Captura el objeto completo 

            // return View(usuarios); // Asegúrate de que tu vista esté lista para recibir este objeto 

            // //ESTO SE OCUPA PARA VER LA VISTA Y SE PASA ESTO EN VEZ DE LO DE ARRIBA



            return View(usuario); //VISTA

        }


        [HttpPost]
        public ActionResult GetAll(ML.Usuario Usuario, HttpPostedFileBase inputFile, string radioDefault)
        {

            //ML.Usuario usuario = new ML.Usuario();
            Usuario.Rol = new ML.Rol();
            ML.CargaMasiva carga = new ML.CargaMasiva();
            carga.Errores = new List<string>();
            carga.Correctos = new List<string>();


            Usuario.Nombre = Usuario.Nombre ?? "";
            Usuario.ApellidoPaterno = Usuario.ApellidoPaterno ?? "";
            Usuario.ApellidoMaterno = Usuario.ApellidoMaterno ?? "";


            ML.Result resultGetAll = BL.Usuario.GetAllEFSP(Usuario);

            // USAMMOS EL EL WEB API PARA COMUNICARNOS CON SOAP Y TRAER EL METODO
            //UsuarioReference.UsuarioClient usuarioSOAP = new UsuarioReference.UsuarioClient();
            //var respuestaSOAP = usuarioSOAP.GetAll(Usuario);


            //AQUI PASAMOS EL OBJECTS DE RESULT AL USUARIOS DEL ML.USUARIO
            if (resultGetAll.Correct)
            {
                Usuario.Usuarios = resultGetAll.Objects;
            }
            // FIN DE AQUI PASAMOS EL OBJECTS DE RESULT AL USUARIOS DEL ML.USUARIO


            ML.Result resultRol = BL.Rol.GetAll();
            if (resultRol.Correct)
            {
                Usuario.Rol.Roles = resultRol.Objects;
            }

            //AQUI PASAMOS LA RESPUESTA DE ESA PETICION TIPO SOAP
            //if (respuestaSOAP.Correct)
            //{

            //    Usuario.Usuarios = respuestaSOAP.Objects.ToList();
            //}



            //
            if (radioDefault == "txt")
            {
                if (inputFile != null && inputFile.ContentLength > 0)
                {
                    using (StreamReader reader = new StreamReader(inputFile.InputStream))
                    {
                        int lineIndex = 0;
                        string linea;

                        while ((linea = reader.ReadLine()) != null)
                        {

                            linea = linea.Trim();
                            if (lineIndex == 0 || string.IsNullOrWhiteSpace(linea))
                            {
                                lineIndex++;
                                continue;
                            }
                            string[] valores = linea.Split('|');


                            ML.Usuario usuarioTemp = new ML.Usuario();
                            usuarioTemp.Rol = new ML.Rol();

                            usuarioTemp.UserName = valores[0];
                            usuarioTemp.Nombre = valores[1];
                            usuarioTemp.ApellidoPaterno = valores[2];
                            usuarioTemp.ApellidoMaterno = valores[3];
                            usuarioTemp.Email = valores[4];
                            usuarioTemp.Password = valores[5];
                            usuarioTemp.Sexo = valores[6];
                            usuarioTemp.Telefono = valores[7];
                            usuarioTemp.Celular = valores[8];
                            usuarioTemp.FechaNacimiento = valores[9];
                            usuarioTemp.CURP = valores[10];
                            usuarioTemp.Rol.IdRol = Convert.ToInt32(valores[11]);

                            BL.Usuario.Validacion(valores, lineIndex, carga.Errores, carga.Correctos);

                            lineIndex++;

                        }//FIN WHILE

                        if (carga.Errores.Count > 0)
                        {
                            string pathErrores = Path.GetFileName(inputFile.FileName);
                            string folderPathErrores = Server.MapPath("~/Content/txt/Errores/") + Path.GetFileNameWithoutExtension(pathErrores) + DateTime.Now.ToString("ddMMyyhhmmss") + ".txt";


                            Session["RutaErrores"] = folderPathErrores;
                            System.IO.File.WriteAllLines(folderPathErrores, carga.Errores);

                        }
                        else
                        {

                            string path = Path.GetFileName(inputFile.FileName);
                            string folderPath = Server.MapPath("~/Content/txt/") + Path.GetFileNameWithoutExtension(path) + DateTime.Now.ToString("ddMMyyhhmmss") + ".txt";


                            Session["rutaTxt"] = folderPath;


                            if (!System.IO.File.Exists(folderPath))
                            {
                                inputFile.SaveAs(folderPath);
                            }
                        }

                        ViewBag.Errores = carga.Errores;
                        ViewBag.Correctos = carga.Correctos;

                    }//USING 

                }


            }
            else if (radioDefault == "xlsx")
            {
                //READ EXCEL 
                if (Path.GetExtension(inputFile.FileName) == ".xlsx")
                {

                    string fileName = Path.GetFileName(inputFile.FileName);
                    string filePath = Server.MapPath("~/Content/Excel/") + Path.GetFileNameWithoutExtension(fileName) + DateTime.Now.ToString("ddMMyyhhmmss") + ".xlsx";

                    if (!System.IO.File.Exists(filePath))
                    {
                        inputFile.SaveAs(filePath);

                    }

                    //Session["RutaArchivoCorrecto"] = filePath;

                    //string hoja = "Sheet1$";

                    string excelConnectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filePath};Extended Properties='Excel 12.0 Xml;HDR=YES;IMEX=1';";


                    ML.Result resultLeerExcel = BL.Usuario.LeerArchivo(excelConnectionString);


                    if (resultLeerExcel.Correct)
                    {
                        int linea = 1;

                        foreach (ML.Usuario usuario1 in resultLeerExcel.Objects)
                        {
                            string[] valores = new string[]
                                                    {
                            usuario1.UserName.ToString(),
                            usuario1.Nombre.ToString(),
                            usuario1.ApellidoPaterno.ToString(),
                            usuario1.ApellidoMaterno.ToString(),
                            usuario1.Email.ToString(),
                            usuario1.Password.ToString(),
                            usuario1.Sexo.ToString(),
                            usuario1.Telefono.ToString(),
                            usuario1.Celular.ToString(),
                            usuario1.FechaNacimiento.ToString(),
                            usuario1.CURP.ToString(),
                            usuario1.Rol.IdRol.ToString()

                        };

                            BL.Usuario.Validacion(valores, linea, carga.Errores, carga.Correctos);
                            linea++;
                        }
                        // Comprobar errores o correctos

                        if (carga.Errores.Count > 0)
                        {

                            Session["rutaTxt"] = null;
                            string pathErrores = Path.GetFileName(inputFile.FileName);
                            string folderPathErrores = Server.MapPath("~/Content/Excel/Errores/") + Path.GetFileNameWithoutExtension(pathErrores) + DateTime.Now.ToString("ddMMyyhhmmss") + ".txt";


                            Session["RutaErrores"] = folderPathErrores;
                            System.IO.File.WriteAllLines(folderPathErrores, carga.Errores);


                        }
                        else
                        {
                            Session["RutaErrores"] = null;
                            string path = Path.GetFileName(inputFile.FileName);
                            string folderPath = Server.MapPath("~/Content/Excel/") + Path.GetFileNameWithoutExtension(path) + DateTime.Now.ToString("ddMMyyhhmmss") + ".xlsx";

                            Session["rutaTxt"] = folderPath;
                            if (!System.IO.File.Exists(folderPath))
                            {
                                inputFile.SaveAs(folderPath);
                            }

                        }


                        ViewBag.Errores = carga.Errores;
                        ViewBag.Correctos = carga.Correctos;

                    }//fin result.correct

                    //Session["rutaTxt"] = null; 

                }
            }//FIN ELSE PRINCIPAL



            return View(Usuario);
        }

        [HttpGet]
        public ActionResult GuardarUsuario()
        {
            string ruta = Session["rutaTxt"] as string;


            if (Path.GetExtension(ruta) == ".txt")
            {
                using (StreamReader read = new StreamReader(ruta))
                {
                    string line;
                    int lineIndex = 0;


                    while ((line = read.ReadLine()) != null)
                    {
                        line = line.Trim();
                        if (lineIndex == 0 || string.IsNullOrWhiteSpace(line))
                        {
                            lineIndex++;
                            continue;
                        }
                        string[] valores = line.Split('|');


                        ML.Usuario usuario = new ML.Usuario();
                        usuario.Rol = new ML.Rol();



                        usuario.UserName = valores[0];
                        usuario.Nombre = valores[1];
                        usuario.ApellidoPaterno = valores[2];
                        usuario.ApellidoMaterno = valores[3];
                        usuario.Email = valores[4];
                        usuario.Password = valores[5];
                        usuario.Sexo = valores[6];
                        usuario.Telefono = valores[7];
                        usuario.Celular = valores[8];
                        usuario.FechaNacimiento = valores[9];
                        usuario.CURP = valores[10];
                        usuario.Rol.IdRol = Convert.ToInt32(valores[11]);

                        ML.Result resultGuardar = BL.Usuario.GuardarUsuario(usuario);

                        resultGuardar.Objects = new List<object>();

                        if (resultGuardar.Correct)
                        {
                            resultGuardar.Objects.Add(usuario);

                        }

                        Session["rutaTxt"] = null;
                    }//WHILE
                }

            }
            else if (Path.GetExtension(ruta) == ".xlsx")
            {
                ML.Result result = new ML.Result();

                string excelConnectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={ruta};Extended Properties='Excel 12.0 Xml;HDR=YES;IMEX=1';";

                using (OleDbConnection context = new OleDbConnection(excelConnectionString))
                {
                    context.Open();

                    string query = "SELECT * FROM [Sheet1$]";

                    OleDbCommand command = new OleDbCommand();

                    command.CommandText = query;
                    command.Connection = context;

                    OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(command);

                    DataTable dataTable = new DataTable();
                    oleDbDataAdapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (DataRow row in dataTable.Rows)
                        {

                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();

                            usuario.UserName = row[0].ToString();
                            usuario.Nombre = row[1].ToString();
                            usuario.ApellidoPaterno = row[2].ToString();
                            usuario.ApellidoMaterno = row[3].ToString();
                            usuario.Email = row[4].ToString();
                            usuario.Password = row[5].ToString();
                            usuario.Sexo = row[6].ToString();
                            usuario.Telefono = row[7].ToString();
                            usuario.Celular = row[8].ToString();

                            DateTime fechaNacimiento;
                            if (DateTime.TryParse(row[9].ToString(), out fechaNacimiento))
                            {
                                usuario.FechaNacimiento = fechaNacimiento.ToString("yyyy-MM-dd");
                            }

                            usuario.CURP = row[10].ToString();
                            usuario.Rol.IdRol = Convert.ToInt32(row[11].ToString());




                            ML.Result resultGuardar = BL.Usuario.GuardarUsuario(usuario);
                            resultGuardar.Objects = new List<object>();

                            if (resultGuardar.Correct)
                            {
                                resultGuardar.Objects.Add(usuario);

                            }
                        }//foreach
                    }

                    Session["rutaTxt"] = null;
                }//context


            }//validacion if


            return RedirectToAction("GetAll");

        }

        [HttpGet]
        public ActionResult DescargarArchivo()
        {
            string ruta = Session["RutaErrores"] as string;

            if (!System.IO.File.Exists(ruta))
            {
                return null;
            }

            Session["RutaErrores"] = null;
            //Session.Abandon(); NO FUNCIONAN SI SOLO LAS PONGO AQUI, TIENEN QUE ESTAR EN LA VISTA

            string nombreArchivo = Path.GetFileName(ruta);
            return File(ruta, "text/plain", nombreArchivo);

        }


        // METODO GET : USUARIO
        [HttpGet]
        public ActionResult Form(int? IdUsuario)
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();
            usuario.Direccion = new ML.Direccion();
            usuario.Direccion.Colonia = new ML.Colonia();
            usuario.Direccion.Colonia.Municipio = new ML.Municipio();
            usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();


            //MOSTRAR ROLES EN DDL
            ML.Result resultRol = BL.Rol.GetAll();
            if (resultRol.Correct)
            {
                usuario.Rol.Roles = resultRol.Objects;
            }
            //

            //MOSTRAR ESTADOS EN DDL
            ML.Result resultEstado = BL.Estado.GetAll();
            if (resultEstado.Correct)
            {
                usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstado.Objects;
            }
            //


            //MOSTRAR ROLES, ESTADOS , MUNICIPOS, COLONIAS CUANDO SE HACE CON UN GETBYID
            if (IdUsuario > 0)
            {
                //ML.Result result = BL.Usuario.GetByIdEFSP(IdUsuario.Value);

                //UsuarioReference.UsuarioClient UsuarioByIdSOAP = new UsuarioReference.UsuarioClient();
                //var respuestaSOAP = UsuarioByIdSOAP.GetById(IdUsuario.Value);




                //usuario = GetById(IdUsuario.Value);//SOAP
                //usuario = (ML.Usuario)respuestaSOAP.Object;

                ML.Result resultId = GetByIdREST(IdUsuario.Value);

                //usuario.ImagenBase64 = Convert.ToBase64String(usuario.Imagen);


                usuario = (ML.Usuario)resultId.Object;



                usuario.Rol.Roles = resultRol.Objects;

                usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstado.Objects;

                //MUNICIPIOS
                if (usuario.Direccion.Colonia.Municipio.Estado.IdEstado > 0)
                {
                    ML.Result resultMunicipio = BL.Municipio.GetByIdEstado(usuario.Direccion.Colonia.Municipio.Estado.IdEstado);
                    if (resultMunicipio.Correct)
                    {
                        usuario.Direccion.Colonia.Municipio.Municipios = resultMunicipio.Objects;
                    }
                }

                //COLONIAS

                if (usuario.Direccion.Colonia.Municipio.IdMunicipio > 0)
                {
                    ML.Result resultColonia = BL.Colonia.ColoniaGetByIdMunicipio(usuario.Direccion.Colonia.Municipio.IdMunicipio);
                    if (resultColonia.Correct)
                    {
                        usuario.Direccion.Colonia.Colonias = resultColonia.Objects;
                    }
                }


            }
            //

            return View(usuario);


        }

        //METODO POST : USUARIO
        [HttpPost]
        public ActionResult Form(ML.Usuario usuario)
        {
            //CODE PARA RECUPERAR IMG DE LA BASE Y AL ACTUALIZAR QUE NO SE BORRE

            //
            if (ModelState.IsValid)
            {
                HttpPostedFileBase ImgInputFile = Request.Files["ImgInputFile"];

                if (ImgInputFile.ContentLength > 0 && ImgInputFile != null)
                {
                    using (Stream inputStream = ImgInputFile.InputStream)
                    {
                        MemoryStream memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }
                        usuario.Imagen = memoryStream.ToArray();
                        usuario.ImagenBase64 = Convert.ToBase64String(usuario.Imagen);
                    }

                }
                else
                {
                    // Mantener la imagen anterior
                    usuario.Imagen = !string.IsNullOrEmpty(usuario.ImagenBase64)
                        ? Convert.FromBase64String(usuario.ImagenBase64)
                        : new byte[0];
                }



                ML.Result resultRoles = BL.Rol.GetAll();
                if (resultRoles.Correct)
                {
                    usuario.Rol.Roles = resultRoles.Objects;
                }

                ML.Result resultEstado = BL.Estado.GetAll();

                if (resultEstado.Correct)
                {
                    usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstado.Objects;
                }


                //CODE PARA ACTUALIZAR
                if (usuario.IdUsuario > 0)
                {

                    //UsuarioReference.UsuarioClient usuarioUpdateSOAP = new UsuarioReference.UsuarioClient();
                    //usuarioUpdateSOAP.ActualizarUsuario(usuario);


                    UpdateREST(usuario);

                    //AgregarActualiarUsuarioSOAP(usuario);


                    //ML.Result result = BL.Usuario./*UpdateEFSP*/(usuario);

                }
                else
                {

                    //UsuarioReference.UsuarioClient usuarioAdd = new UsuarioReference.UsuarioClient();
                    //usuarioAdd.AgregarUsuario(usuario);

                    //ML.Result resultadd = AgregarActualiarUsuarioSOAP(usuario);
                    AddREST(usuario);
                    //BL.Usuario.AddEFSP(usuario);

                    return RedirectToAction("GetAll");
                }

            }//IF MODELSTATE
            else
            {

                ML.Result resultRoles = BL.Rol.GetAll();
                if (resultRoles.Correct)
                {
                    usuario.Rol.Roles = resultRoles.Objects;
                }

                ML.Result resultEstado = BL.Estado.GetAll();

                if (resultEstado.Correct)
                {
                    usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstado.Objects;
                }

                return RedirectToAction("GetAll");

            }

            ML.Result resultRolesmal = BL.Rol.GetAll();
            if (resultRolesmal.Correct)
            {
                usuario.Rol.Roles = resultRolesmal.Objects;
            }

            ML.Result resultEstadoMal = BL.Estado.GetAll();

            if (resultEstadoMal.Correct)
            {
                usuario.Direccion.Colonia.Municipio.Estado.Estados = resultEstadoMal.Objects;
            }






            return View(usuario);

        }

        //DELETE USUARIO
        [HttpGet]
        public ActionResult Delete(int IdUsuario)
        {

            //UsuarioReference.UsuarioClient usuarioDelete = new UsuarioReference.UsuarioClient();
            //var respuestaSOAP = usuarioDelete.EliminarUsuario(IdUsuario);

            //ML.Result resultDelete = BL.Usuario./*DeleteEFSP*/(IdUsuario);

            //if (respuestaSOAP.Correct)
            //{

            //}


            //ML.Result resultdelete = EliminarSOAP(IdUsuario);
            DeleteREST(IdUsuario);

            return RedirectToAction("GetAll");
        }



        public JsonResult GetRolByIdRol(int IdRol)
        {
            ML.Result resultRol = BL.Rol.GetById(IdRol);



            return Json(resultRol, JsonRequestBehavior.AllowGet);
        }


        public JsonResult MunicipioGetByIdEstado(int IdEstado)
        {
            ML.Result resultMunicipio = BL.Municipio.GetByIdEstado(IdEstado);

            return Json(resultMunicipio, JsonRequestBehavior.AllowGet);
        }


        public JsonResult ColoniaGetByIdMunicipio(int IdMunicipio)
        {
            ML.Result resultColonia = BL.Colonia.ColoniaGetByIdMunicipio(IdMunicipio);

            return Json(resultColonia, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SwitchChange(int IdUsuario, bool Status)
        {

            ML.Result resultSwitch = BL.Usuario.UsuarioStatus(IdUsuario, Status);
            return Json(resultSwitch, JsonRequestBehavior.AllowGet);

        }


        public ActionResult MostrarImagen(int IdUsuario)
        {
            ML.Result resultImagen = BL.Usuario.GetByIdEFSP(IdUsuario);


            return RedirectToAction("GetAll");
        }





        /////////////////////////////////////////////////// METODOS CONSUMIENDO API SOAP////////////////////////////////////////////////////
        [NonAction]
        public ML.Result GetAllSOAP(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            string action = "http://tempuri.org/IUsuario/GetAll";
            string url = "http://localhost:60019/Usuario.svc";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

            request.Headers.Add("SOAPAction", action);

            request.ContentType = "text/xml;charset=\"utf-8\"";

            request.Accept = "text/xml";

            request.Method = "POST";


            string soapEnvelope = $@"<?xml version=""1.0"" encoding=""utf-8""?> 

<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ml=""http://schemas.datacontract.org/2004/07/ML"" xmlns:arr=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:GetAll>
         <tem:Usuario>
            <ml:Nombre>{usuario.Nombre}</ml:Nombre>
            <ml:ApellidoPaterno>{usuario.ApellidoMaterno}</ml:ApellidoPaterno>
            <ml:ApellidoMaterno>{usuario.ApellidoMaterno}</ml:ApellidoMaterno>
            <ml:Rol>
               <ml:IdRol>{usuario.Rol.IdRol}</ml:IdRol>
            </ml:Rol>
         </tem:Usuario>
      </tem:GetAll>
   </soapenv:Body>
</soapenv:Envelope>";

            // Enviar la solicitud 

            using (Stream stream = request.GetRequestStream())

            {

                byte[] content = Encoding.UTF8.GetBytes(soapEnvelope);

                stream.Write(content, 0, content.Length);


                try
                {
                    using (WebResponse response = request.GetResponse())
                    {
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            string resultXML = reader.ReadToEnd();

                            ML.Usuario usuarios = GetAllUsuarios(resultXML); // Captura el objeto completo
                            result.Objects = usuarios.Usuarios;
                            result.Correct = true;

                        }
                    }
                }
                catch (WebException ex)
                {
                    result.Correct = false;
                    result.ErrorMessage = "Ocurrio un erro al consultar los datos con SOAP";
                    ViewBag.Error = ex.Message;
                }


            }
            return result;
        }


        [NonAction]
        public ML.Result Add(string xml)
        {

            var xdoc = XDocument.Parse(xml);

            var UsuarioElement = xdoc.Descendants().FirstOrDefault(e =>
            e.Name.LocalName == "AgregarUsuarioResponse" &&
            e.GetDefaultNamespace().NamespaceName == "http://tempuri.org/");

            if (UsuarioElement != null)
            {
                bool CorrectXML = Convert.ToBoolean(UsuarioElement.Descendants(XName.Get("Correct",
                    "http://schemas.datacontract.org/2004/07/SL_WCF")).FirstOrDefault().Value);

                string ErrorMessageXML = UsuarioElement.Descendants(XName.Get("ErrorMessage", "http://schemas.datacontract.org/2004/07/SL_WCF")).FirstOrDefault().Value;

                string ExXML = UsuarioElement.Descendants(XName.Get("Ex", "http://schemas.datacontract.org/2004/07/SL_WCF")).FirstOrDefault().Value;


                Exception exep = new Exception(ExXML);

                return new ML.Result
                {
                    Correct = CorrectXML,
                    ErrorMessage = ErrorMessageXML,
                    Ex = string.IsNullOrEmpty(ExXML) ? null : new Exception(ExXML)
                };


            }
            return new ML.Result
            {
                Correct = false,
                ErrorMessage = "Ocurrio un error.",
                Ex = null
            };



        }

        [NonAction]
        public ML.Result AgregarActualiarUsuarioSOAP(ML.Usuario Usuario)
        {
            ML.Result resultado = new ML.Result();

            string url = "http://localhost:60019/Usuario.svc"; // URL del servicio
            string soapEnvelope;
            string action; // Declarar la variable action aquí

            // Verificar si IdUsuario es null o 0 (o algún valor que determines como "nuevo")
            if (Usuario.IdUsuario == 0)
            {
                // Crear el sobre SOAP para agregar un nuevo usuario
                action = "http://tempuri.org/IUsuario/AgregarUsuario";
                soapEnvelope = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ml=""http://schemas.datacontract.org/2004/07/ML"" xmlns:arr=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:AgregarUsuario>
         <tem:Usuario>
            <ml:ApellidoMaterno>{Usuario.ApellidoMaterno}</ml:ApellidoMaterno>
            <ml:ApellidoPaterno>{Usuario.ApellidoPaterno}</ml:ApellidoPaterno>
            <ml:CURP>{Usuario.CURP}</ml:CURP>
            <ml:Celular>{Usuario.Celular}</ml:Celular>
            <ml:Direccion>
               <ml:Calle>{Usuario.Direccion.Calle}</ml:Calle>
               <ml:Colonia>
                  <ml:IdColonia>{Usuario.Direccion.Colonia.IdColonia}</ml:IdColonia>
               </ml:Colonia>
               <ml:NumeroExterior>{Usuario.Direccion.NumeroExterior}</ml:NumeroExterior>
               <ml:NumeroInterior>{Usuario.Direccion.NumeroInterior}</ml:NumeroInterior>
            </ml:Direccion>
            <ml:Email>{Usuario.Email}@gmail.com</ml:Email>
            <ml:FechaNacimiento>{Usuario.FechaNacimiento}</ml:FechaNacimiento>
            <ml:Nombre>{Usuario.Nombre}</ml:Nombre>
            <ml:Password>{Usuario.Password}</ml:Password>
            <ml:Rol>
               <ml:IdRol>{Usuario.Rol.IdRol}</ml:IdRol>
            </ml:Rol>
            <ml:Sexo>{Usuario.Sexo}</ml:Sexo>
            <ml:Telefono>{Usuario.Telefono}</ml:Telefono>
            <ml:UserName>{Usuario.UserName}</ml:UserName>
         </tem:Usuario>
      </tem:AgregarUsuario>
   </soapenv:Body>
</soapenv:Envelope>";
            }
            else
            {
                // Crear el sobre SOAP para actualizar un usuario existente
                action = "http://tempuri.org/IUsuario/ActualizarUsuario";
                soapEnvelope = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ml=""http://schemas.datacontract.org/2004/07/ML"" xmlns:arr=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:ActualizarUsuario>
         <tem:Usuario>
            <ml:ApellidoMaterno>{Usuario.ApellidoMaterno}</ml:ApellidoMaterno>
            <ml:ApellidoPaterno>{Usuario.ApellidoPaterno}</ml:ApellidoPaterno>
            <ml:CURP>{Usuario.CURP}</ml:CURP>
            <ml:Celular>{Usuario.Celular}</ml:Celular>
            <ml:Direccion>
               <ml:Calle>{Usuario.Direccion.Calle}</ml:Calle>
               <ml:Colonia>
                  <ml:IdColonia>{Usuario.Direccion.Colonia.IdColonia}</ml:IdColonia>
               </ml:Colonia>
               <ml:NumeroExterior>{Usuario.Direccion.NumeroExterior}</ml:NumeroExterior>
               <ml:NumeroInterior>{Usuario.Direccion.NumeroInterior}</ml:NumeroInterior>
            </ml:Direccion>
            <ml:Email>{Usuario.Email}</ml:Email>
            <ml:FechaNacimiento>{Usuario.FechaNacimiento}</ml:FechaNacimiento>
            <ml:IdUsuario>{Usuario.IdUsuario}</ml:IdUsuario>
            <ml:Nombre>{Usuario.Nombre}</ml:Nombre>
            <ml:Password>{Usuario.Password}</ml:Password>
            <ml:Rol>
               <ml:IdRol>{Usuario.Rol.IdRol}</ml:IdRol>
             </ml:Rol>
            <ml:Sexo>{Usuario.Sexo}</ml:Sexo>
            <ml:Telefono>{Usuario.Telefono}</ml:Telefono>
            <ml:UserName>{Usuario.UserName}</ml:UserName>
         </tem:Usuario>
      </tem:ActualizarUsuario>
   </soapenv:Body>
</soapenv:Envelope>";
            }

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Headers.Add("SOAPAction", action); // Aquí ya existe la variable action
            request.ContentType = "text/xml;charset=\"utf-8\"";
            request.Accept = "text/xml";
            request.Method = "POST";

            // Enviar la solicitud
            using (Stream stream = request.GetRequestStream())
            {
                byte[] content = Encoding.UTF8.GetBytes(soapEnvelope);
                stream.Write(content, 0, content.Length);
            }

            // Obtener la respuesta
            try
            {
                using (WebResponse response = request.GetResponse())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string result = reader.ReadToEnd();
                        Console.WriteLine("Respuesta SOAP:");
                        Console.WriteLine(result);
                        // Aquí puedes manejar la respuesta según sea necesario
                        resultado = Add(result);


                    }
                }
            }
            catch (WebException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                ViewBag.Error = ex.Message; // Para mostrar en la vista si es necesario
            }


            return resultado; // Redirigir a la lista de usuarios después de agregar o actualizar
                              //duda de que si se retorna solo el result

        }



        [NonAction]
        public ML.Result EliminarSOAP(int? IdUsuario)
        {
            ML.Result resultado = new ML.Result();

            if (IdUsuario.HasValue)
            {
                // Obtener el usuario por ID
                string action = "http://tempuri.org/IUsuario/EliminarUsuario";
                string url = "http://localhost:60019/Usuario.svc";

                // Crear el sobre SOAP para obtener un usuario por su ID
                string soapEnvelope = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:EliminarUsuario>
         <tem:IdUsuario>{IdUsuario}</tem:IdUsuario>
      </tem:EliminarUsuario>
   </soapenv:Body>
</soapenv:Envelope>";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Headers.Add("SOAPAction", action);
                request.ContentType = "text/xml;charset=\"utf-8\"";
                request.Accept = "text/xml";
                request.Method = "POST";

                // Enviar la solicitud
                using (Stream stream = request.GetRequestStream())
                {
                    byte[] content = Encoding.UTF8.GetBytes(soapEnvelope);
                    stream.Write(content, 0, content.Length);
                }

                // Obtener la respuesta
                try
                {
                    using (WebResponse response = request.GetResponse())
                    {
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            string result = reader.ReadToEnd();
                            Console.WriteLine("Respuesta SOAP:");
                            Console.WriteLine(result);

                            // Deserializar el usuario
                            resultado = Eliminar(result);

                        }
                    }
                }
                catch (WebException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    ViewBag.Error = ex.Message; // Para mostrar en la vista si es necesario
                }
            }
            return resultado; // Devuelve la vista con el usuario si existe

        }


        [NonAction]
        public ML.Result Eliminar(string xml)
        {

            var xdoc = XDocument.Parse(xml);

            var UsuarioElement = xdoc.Descendants().FirstOrDefault(e =>
            e.Name.LocalName == "EliminarUsuarioResponse" &&
            e.GetDefaultNamespace().NamespaceName == "http://tempuri.org/");

            if (UsuarioElement != null)
            {
                bool CorrectXML = Convert.ToBoolean(UsuarioElement.Descendants(XName.Get("Correct",
                    "http://schemas.datacontract.org/2004/07/SL_WCF")).FirstOrDefault().Value);

                string ErrorMessageXML = UsuarioElement.Descendants(XName.Get("ErrorMessage", "http://schemas.datacontract.org/2004/07/SL_WCF")).FirstOrDefault().Value;

                string ExXML = UsuarioElement.Descendants(XName.Get("Ex", "http://schemas.datacontract.org/2004/07/SL_WCF")).FirstOrDefault().Value;


                Exception exep = new Exception(ExXML);

                return new ML.Result
                {
                    Correct = CorrectXML,
                    ErrorMessage = ErrorMessageXML,
                    Ex = string.IsNullOrEmpty(ExXML) ? null : new Exception(ExXML)
                };


            }
            return new ML.Result
            {
                Correct = false,
                ErrorMessage = "Ocurrio un error.",
                Ex = null
            };



        }

        [NonAction]
        public ML.Usuario GetById(int? IdUsuario)
        {
            ML.Usuario usuario = null;

            if (IdUsuario.HasValue)
            {
                // Obtener el usuario por ID
                string action = "http://tempuri.org/IUsuario/GetById";
                string url = "http://localhost:60019/Usuario.svc";

                // Crear el sobre SOAP para obtener un usuario por su ID
                string soapEnvelope = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:GetById>
         <tem:IdUsuario>{IdUsuario}</tem:IdUsuario>
      </tem:GetById>
   </soapenv:Body>
</soapenv:Envelope>";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Headers.Add("SOAPAction", action);
                request.ContentType = "text/xml;charset=\"utf-8\"";
                request.Accept = "text/xml";
                request.Method = "POST";

                // Enviar la solicitud
                using (Stream stream = request.GetRequestStream())
                {
                    byte[] content = Encoding.UTF8.GetBytes(soapEnvelope);
                    stream.Write(content, 0, content.Length);
                }

                // Obtener la respuesta
                try
                {
                    using (WebResponse response = request.GetResponse())
                    {
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            string result = reader.ReadToEnd();
                            Console.WriteLine("Respuesta SOAP:");
                            Console.WriteLine(result);

                            // Deserializar el usuario
                            ML.Usuario usuarioresult = GetUsuarioById(result);
                            usuario = usuarioresult;
                        }
                    }
                }
                catch (WebException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    ViewBag.Error = ex.Message; // Para mostrar en la vista si es necesario
                }
            }
            return usuario; // Devuelve la vista con el usuario si existe
        }



        [NonAction]
        private ML.Usuario GetUsuarioById(string xml)
        {
            var xdoc = XDocument.Parse(xml);
            // Acceder a GetUsuarioByIdResult usando el namespace correcto
            var usuarioElement = xdoc.Descendants().FirstOrDefault(e =>
                e.Name.LocalName == "Object" &&
                e.GetDefaultNamespace().NamespaceName == "http://tempuri.org/");

            ML.Usuario usuario = new ML.Usuario();

            XNamespace ns = "http://schemas.datacontract.org/2004/07/ML";

            if (usuarioElement != null)
            {
                int idUsuario;
                int.TryParse(usuarioElement.Element("{http://schemas.datacontract.org/2004/07/ML}IdUsuario")?.Value, out idUsuario); //0

                usuario.IdUsuario = idUsuario;

                usuario.UserName = (string)(usuarioElement.Element(ns + "UserName")?.Value ?? "");

                usuario.Nombre = (string)(usuarioElement.Element(ns + "Nombre")?.Value ?? string.Empty);

                usuario.ApellidoPaterno = (string)(usuarioElement.Element(ns + "ApellidoPaterno")?.Value ?? string.Empty);

                usuario.ApellidoMaterno = (string)(usuarioElement.Element(ns + "ApellidoMaterno")?.Value ?? string.Empty);

                usuario.Email = (string)(usuarioElement.Element(ns + "Email")?.Value ?? string.Empty);

                usuario.Password = (string)(usuarioElement.Element(ns + "Password")?.Value ?? string.Empty);

                usuario.Sexo = (string)(usuarioElement.Element(ns + "Sexo")?.Value ?? string.Empty);

                usuario.Telefono = (string)(usuarioElement.Element(ns + "Telefono")?.Value ?? string.Empty);

                usuario.Celular = (string)(usuarioElement.Element(ns + "Celular")?.Value ?? string.Empty);

                usuario.FechaNacimiento = (string)(usuarioElement.Element(ns + "FechaNacimiento")?.Value ?? "");

                usuario.CURP = (string)(usuarioElement.Element(ns + "CURP")?.Value ?? string.Empty);

                var rolElement = usuarioElement.Element(ns + "Rol");

                if (rolElement != null)
                {
                    usuario.Rol = new ML.Rol();

                    usuario.Rol.IdRol = int.Parse(rolElement.Element(ns + "IdRol")?.Value ?? "0");
                    usuario.Rol.Nombre = rolElement.Element(ns + "Nombre")?.Value ?? "";

                }


                var DireccionElement = usuarioElement.Element(ns + "Direccion");

                if (DireccionElement != null)
                {
                    usuario.Direccion = new ML.Direccion();

                    usuario.Direccion.IdDireccion = int.Parse(DireccionElement.Element(ns + "IdDireccion")?.Value ?? "0");
                    usuario.Direccion.Calle = DireccionElement.Element(ns + "Calle")?.Value ?? string.Empty;
                    usuario.Direccion.NumeroInterior = DireccionElement.Element(ns + "NumeroInterior")?.Value ?? string.Empty;
                    usuario.Direccion.NumeroExterior = DireccionElement.Element(ns + "NumeroExterior")?.Value ?? string.Empty;


                    var ColoniaElement = DireccionElement.Element(ns + "Colonia");

                    if (ColoniaElement != null)
                    {

                        usuario.Direccion.Colonia = new ML.Colonia();
                        usuario.Direccion.Colonia.IdColonia = int.Parse(ColoniaElement.Element(ns + "IdColonia")?.Value ?? string.Empty);
                        usuario.Direccion.Colonia.Nombre = ColoniaElement.Element(ns + "Nombre")?.Value ?? "";
                        usuario.Direccion.Colonia.CodigoPostal = ColoniaElement.Element(ns + "CodigoPostal")?.Value ?? "";




                        var MunicipioElement = ColoniaElement.Element(ns + "Municipio");

                        if (MunicipioElement != null)
                        {
                            usuario.Direccion.Colonia.Municipio = new ML.Municipio();

                            usuario.Direccion.Colonia.Municipio.IdMunicipio = int.Parse(MunicipioElement.Element(ns + "IdMunicipio")?.Value ?? "0");
                            usuario.Direccion.Colonia.Municipio.Nombre = MunicipioElement.Element(ns + "Nombre")?.Value ?? "";

                            var EstadoElement = MunicipioElement.Element(ns + "Estado");

                            if (EstadoElement != null)
                            {
                                usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();
                                usuario.Direccion.Colonia.Municipio.Estado.IdEstado = int.Parse(EstadoElement.Element(ns + "IdEstado")?.Value ?? "0");
                                usuario.Direccion.Colonia.Municipio.Estado.Nombre = EstadoElement.Element(ns + "Nombre")?.Value ?? "";
                            }



                        }
                    }

                }

            }

            return usuario; // O lanzar una excepción si no se encontró el usuario
        }



        [NonAction]
        private ML.Usuario GetAllUsuarios(string xml)

        {

            ML.Usuario usuario1 = new ML.Usuario();
            usuario1.Usuarios = new List<object>();

            //ML.Result result = new ML.Result();

            //result.Objects = new List<object>();

            var xdoc = XDocument.Parse(xml);

            var objects = xdoc.Descendants("{http://schemas.microsoft.com/2003/10/Serialization/Arrays}anyType");

            foreach (var elem in objects)

            {
                var usuario = new ML.Usuario();
                usuario.Rol = new ML.Rol();

                XNamespace ns = "http://schemas.datacontract.org/2004/07/ML";

                int IdUsuario;


                if (elem.Element("{http://schemas.datacontract.org/2004/07/ML}IdUsuario")?.Value != null)
                {

                    IdUsuario = int.Parse(elem.Element("{http://schemas.datacontract.org/2004/07/ML}IdUsuario")?.Value);
                }
                else
                {
                    IdUsuario = 0;
                }
                usuario.IdUsuario = IdUsuario;

                //**OTRA MANERA DE PARSEARLO**//

                //int.TryParse(elem.Element("{http://schemas.datacontract.org/2004/07/ML}IdUsuario")?.Value, out idUsuario); //0 

                //**OTRA MANERA DE PARSEARLO**//


                // Acceso a otros campos 

                usuario.UserName = (string)(elem.Element(ns + "UserName")?.Value ?? "");
                usuario.Nombre = (string)(elem.Element(ns + "Nombre")?.Value ?? string.Empty);

                usuario.ApellidoPaterno = (string)(elem.Element(ns + "ApellidoPaterno")?.Value ?? string.Empty);

                usuario.ApellidoMaterno = (string)(elem.Element(ns + "ApellidoMaterno")?.Value ?? string.Empty);

                usuario.Email = (string)(elem.Element(ns + "Email")?.Value ?? string.Empty);

                usuario.Password = (string)(elem.Element(ns + "Password")?.Value ?? string.Empty);

                usuario.Sexo = (string)(elem.Element(ns + "Sexo")?.Value ?? string.Empty);

                usuario.Telefono = (string)(elem.Element(ns + "Telefono")?.Value ?? string.Empty);

                usuario.Celular = (string)(elem.Element(ns + "Celular")?.Value ?? string.Empty);

                usuario.FechaNacimiento = (string)(elem.Element(ns + "FechaNacimiento")?.Value ?? "");

                usuario.CURP = (string)(elem.Element(ns + "CURP")?.Value ?? string.Empty);



                var rolElement = elem.Element(ns + "Rol");

                if (rolElement != null)
                {
                    usuario.Rol = new ML.Rol();

                    usuario.Rol.IdRol = int.Parse(rolElement.Element(ns + "IdRol")?.Value ?? "0");
                    usuario.Rol.Nombre = rolElement.Element(ns + "Nombre")?.Value ?? "";

                }


                var DireccionElement = elem.Element(ns + "Direccion");

                if (DireccionElement != null)
                {
                    usuario.Direccion = new ML.Direccion();

                    usuario.Direccion.IdDireccion = int.Parse(DireccionElement.Element(ns + "IdDireccion")?.Value ?? "0");
                    usuario.Direccion.Calle = DireccionElement.Element(ns + "Calle")?.Value ?? string.Empty;
                    usuario.Direccion.NumeroInterior = DireccionElement.Element(ns + "NumeroInterior")?.Value ?? string.Empty;
                    usuario.Direccion.NumeroExterior = DireccionElement.Element(ns + "NumeroExterior")?.Value ?? string.Empty;


                    var ColoniaElement = DireccionElement.Element(ns + "Colonia");

                    if (ColoniaElement != null)
                    {

                        usuario.Direccion.Colonia = new ML.Colonia();
                        usuario.Direccion.Colonia.IdColonia = int.Parse(ColoniaElement.Element(ns + "IdColonia")?.Value ?? string.Empty);
                        usuario.Direccion.Colonia.Nombre = ColoniaElement.Element(ns + "Nombre")?.Value ?? "";
                        usuario.Direccion.Colonia.CodigoPostal = ColoniaElement.Element(ns + "CodigoPostal")?.Value ?? "";




                        var MunicipioElement = ColoniaElement.Element(ns + "Municipio");

                        if (MunicipioElement != null)
                        {
                            usuario.Direccion.Colonia.Municipio = new ML.Municipio();

                            usuario.Direccion.Colonia.Municipio.IdMunicipio = int.Parse(MunicipioElement.Element(ns + "IdMunicipio")?.Value ?? "0");
                            usuario.Direccion.Colonia.Municipio.Nombre = MunicipioElement.Element(ns + "Nombre")?.Value ?? "";

                            var EstadoElement = MunicipioElement.Element(ns + "Estado");

                            if (EstadoElement != null)
                            {
                                usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();
                                usuario.Direccion.Colonia.Municipio.Estado.IdEstado = int.Parse(EstadoElement.Element(ns + "IdEstado")?.Value ?? "0");
                                usuario.Direccion.Colonia.Municipio.Estado.Nombre = EstadoElement.Element(ns + "Nombre")?.Value ?? "";
                            }



                        }
                    }

                }

                //result.Objects.Add(usuario);
                usuario1.Usuarios.Add(usuario);
                //usuario1 = usuario;
            }
            return usuario1; // Devuelve el objeto completo 
        }


        ////////////////////////////////////////////////////FIN METODOS CONSUMIENDO API SOAP//////////////////////////////////////////////////
        /////////////////////////////////////////////////////INICIO DE METODOS CONSUMIENDO API TIPO REST///////////////////////////////////////////////////

        [NonAction]
        public ActionResult AddREST(ML.Usuario Usuario)
        {

            if (Usuario.Imagen != null)
            {
                Usuario.ImagenBase64 = Convert.ToBase64String(Usuario.Imagen);
            }
            else
            {
                Usuario.ImagenBase64 = "";
            }

            ML.Result result = new ML.Result();

            try
            {
                using (var client = new HttpClient())
                {
                    string endpoint = System.Configuration.ConfigurationManager.AppSettings["UsuarioEndPoint"];
                    client.BaseAddress = new Uri(endpoint);

                    var postTask = client.PostAsJsonAsync<ML.Usuario>("AgregarUsuario", Usuario);

                    postTask.Wait();

                    var resultado = postTask.Result;

                    if (resultado.IsSuccessStatusCode)
                    {
                        return RedirectToAction("GetAll");
                    }
                }
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return View("GetAll");
        }


        [NonAction]
        public ActionResult UpdateREST(ML.Usuario Usuario)
        {

            if (Usuario.Imagen != null)
            {
                Usuario.ImagenBase64 = Convert.ToBase64String(Usuario.Imagen);
            }
            else
            {
                Usuario.ImagenBase64 = "";
            }

            ML.Result result = new ML.Result();

            try
            {
                using (var cliente = new HttpClient())
                {
                    var endpoint = System.Configuration.ConfigurationManager.AppSettings["UsuarioEndPoint"];

                    cliente.BaseAddress = new Uri(endpoint);


                    var postTask = cliente.PutAsJsonAsync<ML.Usuario>("ActualizarUsuario/{IdUsuario}?IdUsuario=" + Usuario.IdUsuario, Usuario);
                    postTask.Wait();


                    var resultado = postTask.Result;

                    if (resultado.IsSuccessStatusCode)
                    {
                        return RedirectToAction("GetAll");
                    }
                }
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }



            return View("GetAll");
        } //FUNCIONANDO


        [NonAction]
        public ActionResult DeleteREST(int IdUsuario)
        {
            ML.Usuario usuario = new ML.Usuario();
            ML.Result result = new ML.Result();

            usuario.IdUsuario = IdUsuario;

            try
            {

                string endpoint = System.Configuration.ConfigurationManager.AppSettings["UsuarioEndPoint"];

                using (var client = new HttpClient())
                {

                    client.BaseAddress = new Uri(endpoint);


                    var postTask = client.DeleteAsync("EliminarUsuario/" + IdUsuario);

                    postTask.Wait();


                    var resultado = postTask.Result;

                    if (resultado.IsSuccessStatusCode)
                    {
                        result = BL.Usuario.DeleteEFSP(IdUsuario);
                        return RedirectToAction("GetAll");


                    }
                }
            }
            catch (Exception Ex)
            {
                result.Correct = false;
                result.Ex = Ex;
                result.ErrorMessage = Ex.Message;
            }




            return View("GetAll");
        }//FUNCIONANDO



        [NonAction]
        public ML.Result GetAllREST()
        {
            ML.Result result = new ML.Result();
            result.Objects = new List<Object>();
            try
            {
                string endpoint = System.Configuration.ConfigurationManager.AppSettings["UsuarioEndPoint"];

                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(endpoint);

                    var responseTask = client.PostAsJsonAsync("GetAll", new object());

                    responseTask.Wait();

                    var taskResult = responseTask.Result;

                    if (taskResult.IsSuccessStatusCode)
                    {
                        var readTask = taskResult.Content.ReadAsAsync<ML.Result>();

                        readTask.Wait();

                        foreach (var resultItem in readTask.Result.Objects)
                        {
                            ML.Usuario usuario = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Usuario>(resultItem.ToString());
                            result.Objects.Add(usuario);
                        }
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        var readTask = taskResult.Content.ReadAsAsync<ML.Result>();
                        readTask.Wait();

                        result.ErrorMessage = readTask.Result.ErrorMessage;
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
        }//FUNCIONANDO


        [NonAction]
        public ML.Result GetByIdREST(int IdUsuario)
        {
            ML.Result result = new ML.Result();


            try
            {
                string urlAPI = System.Configuration.ConfigurationManager.AppSettings["UsuarioEndPoint"];

                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(urlAPI);

                    var responseTask = client.GetAsync("UsuarioGetById/" + IdUsuario);

                    responseTask.Wait();

                    var resultAPI = responseTask.Result;

                    if (resultAPI.IsSuccessStatusCode)
                    {
                        var readTask = resultAPI.Content.ReadAsAsync<ML.Result>();

                        readTask.Wait();

                        ML.Usuario usuario = new ML.Usuario();



                        usuario = Newtonsoft.Json.JsonConvert.DeserializeObject<ML.Usuario>(readTask.Result.Object.ToString());

                        if (usuario.Imagen != null && usuario.Imagen.Length > 0)
                        {
                            usuario.ImagenBase64 = Convert.ToBase64String(usuario.Imagen);
                        }
                        else
                        {
                            usuario.ImagenBase64 = "";
                        }
                        result.Object = usuario;

                        result.Correct = true;
                    }


                }
            }

            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;

            }

            return result;
        }//FUNCIONANDO


        ////////////////////////////////////////////////////FIN METODOS CON API REST///////////////////////////////////////////////////
    }

}




