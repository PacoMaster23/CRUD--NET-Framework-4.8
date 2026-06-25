using ML;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Text.RegularExpressions;
using System.ComponentModel;

namespace PL
{
    public class Program
    {
        static void Main(string[] args)
        {
            bool salir = true;

            while (salir)
            {
                Console.WriteLine("---MENU CRUD---");
                Console.WriteLine("Selecciona una de las 4 opciones");
                Console.WriteLine("1.Agregar Usuario");
                Console.WriteLine("2.Selecion por IdUsuario");
                Console.WriteLine("3.Selecionar todos los registros (SELECT * FROM)");
                Console.WriteLine("4.Eliminar Usuario");
                Console.WriteLine("5.Actualizar Usuario");
                Console.WriteLine("6. Salir");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        //agregarUsuario();
                        AddLINQ();
                        //AddEFSP();
                        break;
                    case "2":
                        //getById();
                        GetByIDEFSP();
                        break;
                    case "3":
                        //GetAllLINQ();
                        //GetAllEFSP();
                        LeerTxt();
                        break;
                    case "4":

                        Console.WriteLine("Introduce ID a eliminar");
                        int Id = Convert.ToInt32(Console.ReadLine());
                        DeleteEFSP(Id);

                        break;
                    case "5":
                        UpdateEFSP();
                        //actualizarUsuario();
                        break;
                    case "6":
                        salir = false;
                        break;
                    default:
                        Console.WriteLine("Opcion Invalida. Presione Enter para continuar");
                        Console.ReadLine();
                        break;
                }

            }
        }




        //PRMEROS CRUDS

        //public static void agregarUsuario()
        //{
        //    ML.Usuario Usuario = new ML.Usuario();

        //    Console.WriteLine("Dame un UserName");
        //    Usuario.UserName = Console.ReadLine();

        //    Console.WriteLine("Dame Tu Nombre ");
        //    Usuario.Nombre = Console.ReadLine();

        //    Console.WriteLine("Ahora dame tu  primer apellido");
        //    Usuario.ApellidoPaterno = Console.ReadLine();

        //    Console.WriteLine("Ahora dame tu segundo apellido");
        //    Usuario.ApellidoMaterno = Console.ReadLine();

        //    Console.WriteLine("Escribe tu email");
        //    Usuario.Email = Console.ReadLine();

        //    Console.WriteLine("Escribe una Contraseña");
        //    Usuario.Password = Console.ReadLine();

        //    Console.WriteLine("Define tu sexo (F/M)");
        //    Usuario.Sexo = Console.ReadLine();

        //    Console.WriteLine("Escribe tu numero Telefonico");
        //    Usuario.Telefono = Console.ReadLine();

        //    Console.WriteLine("Escribe tu numero Celular");
        //    Usuario.Celular = Console.ReadLine();

        //    Console.WriteLine("Escribe tu fecha de nacimiento (YYYY-MM-DD)");
        //    Usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());

        //    Console.WriteLine("Escribe tu CRUP");
        //    Usuario.CURP = Console.ReadLine();

        //    Console.WriteLine("Escribe tu IdRol");
        //    Usuario.IdRol = Convert.ToInt32(Console.ReadLine());


        //    //Instancia de agregar

        //    ML.Result registroexitoso = BL.Usuario.Add(Usuario);

        //    if (registroexitoso.Correct)
        //    {
        //        registroexitoso.Correct = true;
        //        registroexitoso.ErrorMessage = "Ejecucion exitosa";
        //    }
        //    else
        //    {
        //        registroexitoso.Correct = false;
        //        registroexitoso.ErrorMessage = "Ocurrio un error";
        //    }
        //}


        //delete
        //static void eliminarUsuario()

        //{
        //    ML.Usuario usuario = new ML.Usuario();

        //    Console.WriteLine("Escribe el numero de IdUsuario a Eliminar");

        //    usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

        //    ML.Result deleteExitoso = BL.Usuario.Delete(usuario.IdUsuario);

        //    if (deleteExitoso.Correct)
        //    {
        //        deleteExitoso.Correct = true;
        //        Console.WriteLine("Se elimino correctamente");
        //    }
        //    else
        //    {
        //        deleteExitoso.Correct = false;
        //        deleteExitoso.ErrorMessage = "Ocurrio un erro al ser eliminado";

        //    }

        //}


        ////Update 

        //static void actualizarUsuario()
        //{
        //    ML.Usuario Usuario = new ML.Usuario();

        //    Console.WriteLine("Dame el IdUsuario a modificar");
        //    Usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

        //    Console.WriteLine("Dame tu nuevo UserName");
        //    Usuario.UserName = Console.ReadLine();


        //    Console.WriteLine("Dame tu nuevo Nombre ");
        //    Usuario.Nombre = Console.ReadLine();

        //    Console.WriteLine("Ahora dame tu nuevo primer apellido");
        //    Usuario.ApellidoPaterno = Console.ReadLine();

        //    Console.WriteLine("Ahora dame tu nuevo segundo apellido");
        //    Usuario.ApellidoMaterno = Console.ReadLine();

        //    Console.WriteLine("Escribe tu nuevo email");
        //    Usuario.Email = Console.ReadLine();

        //    Console.WriteLine("Escribe una nueva Contraseña");
        //    Usuario.Password = Console.ReadLine();

        //    Console.WriteLine("Define tu  nuevo sexo (F/M)");
        //    Usuario.Sexo = Console.ReadLine();


        //    Console.WriteLine("Escribe tu nuevo numero Telefonico");
        //    Usuario.Telefono = Console.ReadLine();

        //    Console.WriteLine("Escribe tu nuevo numero Celular");
        //    Usuario.Celular = Console.ReadLine();

        //    Console.WriteLine("Escribe tu nueva fecha de nacimiento (YYYY-MM-DD)");
        //    Usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());

        //    Console.WriteLine("Escribe tu  nuevo CRUP");
        //    Usuario.CURP = Console.ReadLine();

        //    Console.WriteLine("Escribe tu nuevo IdRol");
        //    Usuario.IdRol = Convert.ToInt32(Console.ReadLine());

        //    ML.Result updateExitoso = BL.Usuario.Update(Usuario);


        //    if (updateExitoso.Correct)
        //    {
        //        updateExitoso.Correct = true;
        //        Console.WriteLine("Update se realizo exitosamente");
        //    }
        //    else
        //    {
        //        updateExitoso.Correct = false;
        //        Console.WriteLine("Ocurrio un error");
        //    }
        //}


        //GET ALL PASANDOLO DESDE LISTA DE OBJETOS

        //static void getAll()
        //{
        //    ML.Result result = BL.Usuario.GetAll();
        //    if (result.Correct)
        //    {
        //        foreach (ML.Usuario cadaUsuario in result.Objects)
        //        {
        //            Console.WriteLine("IdUsuario:" + cadaUsuario.IdUsuario);
        //            Console.WriteLine("UserName:" + cadaUsuario.UserName);
        //            Console.WriteLine("Nombre:" + cadaUsuario.Nombre);
        //            Console.WriteLine("ApellidoPaterno:" + cadaUsuario.ApellidoPaterno);
        //            Console.WriteLine("ApellidoMaterno:" + cadaUsuario.ApellidoMaterno);
        //            Console.WriteLine("Email :" + cadaUsuario.Email);
        //            Console.WriteLine("Password: " + cadaUsuario.Password);
        //            Console.WriteLine("Sexo:" + cadaUsuario.Sexo);
        //            Console.WriteLine("Telefono:" + cadaUsuario.Telefono);
        //            Console.WriteLine("Celular:" + cadaUsuario.Celular);
        //            Console.WriteLine("FechaNacimiento:" + cadaUsuario.FechaNacimiento);
        //            Console.WriteLine("CURP:" + cadaUsuario.CURP);
        //            Console.WriteLine("IdRo:" + cadaUsuario.IdRol);
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine(result.ErrorMessage);
        //    }


        //}

        //static void getById()
        //{
        //    ML.Usuario Usuario = new ML.Usuario();

        //    Console.WriteLine("Escribe el IdUsuario que deseas seleccionar");
        //    Usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

        //    ML.Result selectById = BL.Usuario.GetById(Usuario.IdUsuario);

        //    if (selectById.Correct)
        //    {
        //        ML.Usuario usuarioItem = (ML.Usuario)selectById.Object;



        //        Console.WriteLine("ID: " + usuarioItem.IdUsuario);
        //        Console.WriteLine("Username: " + usuarioItem.UserName);
        //        Console.WriteLine("Nombre: " + usuarioItem.Nombre);
        //        Console.WriteLine("Apellido Paterno: " + usuarioItem.ApellidoPaterno);
        //        Console.WriteLine("Apellido Materno: " + usuarioItem.ApellidoMaterno);
        //        Console.WriteLine("Email: " + usuarioItem.Email);
        //        Console.WriteLine("Sexo: " + usuarioItem.Sexo);
        //        Console.WriteLine("Telefono: " + usuarioItem.Telefono);
        //        Console.WriteLine("Celular: " + usuarioItem.Celular);
        //        Console.WriteLine("Fecha de Nacimiento: " + usuarioItem.FechaNacimiento.ToShortDateString());
        //        Console.WriteLine("CURP: " + usuarioItem.CURP);
        //        Console.WriteLine("Rol: " + usuarioItem.IdRol);
        //        Console.WriteLine("-----------------------------------");

        //    }
        //    else
        //    {
        //        selectById.Correct = false;
        //        selectById.ErrorMessage = "Ocurrio un error al ejecutar el SELECT";
        //    }
        //}



        //METODOS CON LINQ




        public static void AddLINQ()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

            Console.WriteLine("UserName:");
            usuario.UserName = Console.ReadLine();

            Console.WriteLine("Nombre:");
            usuario.Nombre = Console.ReadLine();

            Console.WriteLine("Apellido Paterno:");
            usuario.ApellidoPaterno = Console.ReadLine();

            Console.WriteLine("Apellido Materno:");
            usuario.ApellidoMaterno = Console.ReadLine();

            Console.WriteLine("Email:");
            usuario.Email = Console.ReadLine();

            Console.WriteLine("Password:");
            usuario.Password = Console.ReadLine();

            Console.WriteLine("Sexo:");
            usuario.Sexo = Console.ReadLine();

            Console.WriteLine("Teléfono:");
            usuario.Telefono = Console.ReadLine();

            Console.WriteLine("Celular:");
            usuario.Celular = Console.ReadLine();

            Console.WriteLine("Fecha de Nacimiento (yyyy-MM-dd):");
            //usuario.FechaNacimiento = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("CURP:");
            usuario.CURP = Console.ReadLine();

            Console.WriteLine("IdRol :");
            usuario.Rol.IdRol = Convert.ToInt16(Console.ReadLine());

            ML.Result result = BL.Usuario.AddEFLINQ(usuario);

            if (result.Correct)
            {
                Console.WriteLine("Usuario agregado correctamente.");
            }
            else
            {
                Console.WriteLine("Error al agregar usuario: " + result.ErrorMessage);
            }

        }
        public static void DeleteLINQ(int idUsuario)
        {
            ML.Usuario usuario = new ML.Usuario();

            Console.WriteLine("Ingresa el ID ");
            usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Result deleteId = BL.Usuario.DeleteLINQ(usuario.IdUsuario);

            if (deleteId.Correct)
            {
                Console.WriteLine("Se eliminó correctamente");
            }
            else
            {
                Console.WriteLine("Ocurrió un error al eliminar: " + deleteId.ErrorMessage);
            }







        }//DELTELINQ
        public static void GetAllLINQ()
        {
            ML.Result GetAll = BL.Usuario.GetAllLINQ();

            if (GetAll.Correct)
            {

                foreach (ML.Usuario itemUsuario in GetAll.Objects)
                {
                    itemUsuario.Rol = new ML.Rol();
                    Console.WriteLine("id :" + itemUsuario.IdUsuario);
                    Console.WriteLine("UserName :" + itemUsuario.UserName);
                    Console.WriteLine("Nombre :" + itemUsuario.Nombre);
                    Console.WriteLine("Apellido Paterno :" + itemUsuario.ApellidoPaterno);
                    Console.WriteLine("Apellido Materno :" + itemUsuario.ApellidoMaterno);
                    Console.WriteLine("Email : " + itemUsuario.Email);
                    Console.WriteLine("Password :" + itemUsuario.Email);
                    Console.WriteLine("Sexo :" + itemUsuario.Sexo);
                    Console.WriteLine("Telefono : " + itemUsuario.Telefono);
                    Console.WriteLine("Celular :" + itemUsuario.Celular);
                    Console.WriteLine("FechaNacimiento" + itemUsuario.FechaNacimiento);
                    Console.WriteLine("CURP : " + itemUsuario.CURP);
                    Console.WriteLine("IdRol : " + itemUsuario.Rol.IdRol);

                }

            }

        }
        public static void UpdateLINQ()
        {
            ML.Usuario usuario = new ML.Usuario();

            usuario.Rol = new ML.Rol();
            Console.WriteLine("introduce ID a actualizar");
            usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Agrega un nuevo UserName");
            usuario.UserName = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Nombre");
            usuario.Nombre = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Apellido Paterno");
            usuario.ApellidoPaterno = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Apellido Materno");
            usuario.ApellidoMaterno = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Email");
            usuario.Email = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Password");
            usuario.Password = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Sexo");
            usuario.Sexo = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Telefono");
            usuario.Telefono = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Celular");
            usuario.Celular = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Fecha de Nacimiento");
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("Agrega un nuevo CURP");
            usuario.CURP = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo IdRol");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());

            ML.Result updateResult = BL.Usuario.UpdateLINQ(usuario);

            if (updateResult.Correct)
            {
                Console.WriteLine("Usuario Actualizado Correctamente");
            }
            else
            {
                Console.WriteLine("Ocurrio un error al actualizar");
            }


        }

        public static void GetByIdLINQ(int IdUsuario)
        {
            ML.Usuario usuario = new ML.Usuario();
            Console.WriteLine("Ingresa el ID");
            usuario.IdUsuario = IdUsuario;
        } //TERMINAR PL




        //CODIGOS CRUD  CON EF y SP

        public static void AddEFSP()
        {
            ML.Usuario usuario = new ML.Usuario();

            Console.WriteLine("Agrega un UserName");
            usuario.UserName = Console.ReadLine();
            Console.WriteLine("Agrega un Nombre");
            usuario.Nombre = Console.ReadLine();
            Console.WriteLine("Agrega un Apellido Paterno");
            usuario.ApellidoPaterno = Console.ReadLine();
            Console.WriteLine("Agrega un Apellido Materno");
            usuario.ApellidoMaterno = Console.ReadLine();
            Console.WriteLine("Agrega un Email");
            usuario.Email = Console.ReadLine();
            Console.WriteLine("Agrega un Password");
            usuario.Password = Console.ReadLine();
            Console.WriteLine("Agrega un Sexo");
            usuario.Sexo = Console.ReadLine();
            Console.WriteLine("Agrega un Telefono");
            usuario.Telefono = Console.ReadLine();
            Console.WriteLine("Agrega un Celular");
            usuario.Celular = Console.ReadLine();
            Console.WriteLine("Agrega una Fecha de Nacimiento");
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("Agrega un CURP");
            usuario.CURP = Console.ReadLine();
            Console.WriteLine("Agrega un IdRol");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Agrega un Nombre a tu rol");
            usuario.Rol.Nombre = Console.ReadLine();


            ML.Result addEFSP = BL.Usuario.AddEFSP(usuario);

            if (addEFSP.Correct)
            {
                Console.WriteLine("Registro exitoso");
            }
            else
            {
                Console.WriteLine("Ocurrio un error");
            }

        }//ADD WITH EF AND SP
        public static void DeleteEFSP(int IdUsuario)
        {
            ML.Usuario usuario = new ML.Usuario();

            usuario.IdUsuario = IdUsuario;

            ML.Result resultDelete = BL.Usuario.DeleteEFSP(usuario.IdUsuario);

            if (resultDelete.Correct)
            {
                Console.WriteLine("Se elimino correctamente");
            }
            else
            {
                Console.WriteLine("Ocurrio un error ");
            }

        }// DELETE WITH EF AND SP
        public static void UpdateEFSP()
        {
            ML.Usuario usuario = new ML.Usuario();
            //usuario.Rol = new ML.Rol();

            Console.WriteLine("Agrega un nuevo UserName");
            usuario.UserName = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Nombre");
            usuario.Nombre = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Apellido Paterno");
            usuario.ApellidoPaterno = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Apellido Materno");
            usuario.ApellidoMaterno = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Email");
            usuario.Email = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Password");
            usuario.Password = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Sexo");
            usuario.Sexo = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Telefono");
            usuario.Telefono = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Celular");
            usuario.Celular = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo Fecha de Nacimiento");
            //usuario.FechaNacimiento = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("Agrega un nuevo CURP");
            usuario.CURP = Console.ReadLine();
            Console.WriteLine("Agrega un nuevo IdRol");
            usuario.Rol.IdRol = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Agrega un nuevo Nombre del Rol");
            usuario.Rol.Nombre = Console.ReadLine();

            ML.Result resultUpdate = BL.Usuario.UpdateEFSP(usuario);

            if (resultUpdate.Correct)
            {
                Console.WriteLine("Se actualizo correctamente");
            }
            else
            {
                Console.WriteLine("Ocurrio un error");
            }

        }
        public static void GetByIDEFSP()
        {
            ML.Usuario usuario = new ML.Usuario();
            usuario.Rol = new ML.Rol();

            Console.WriteLine("Ingresa ID del usuario ");
            usuario.IdUsuario = Convert.ToInt32(Console.ReadLine());

            ML.Result resultGetById = BL.Usuario.GetByIdEFSP(usuario.IdUsuario);

            if (resultGetById.Correct)
            {
                ML.Usuario itemUsuario = (ML.Usuario)resultGetById.Object;

                Console.WriteLine("ID :" + itemUsuario.IdUsuario);
                Console.WriteLine("USerName :" + itemUsuario.UserName);
                Console.WriteLine("Nombre : " + itemUsuario.Nombre);
                Console.WriteLine("Apellido Paterno :" + itemUsuario.ApellidoPaterno);
                Console.WriteLine("Apellido Materno :" + itemUsuario.ApellidoMaterno);
                Console.WriteLine("Email :" + itemUsuario.Email);
                Console.WriteLine("Sexo :" + itemUsuario.Sexo);
                Console.WriteLine("Telefono :" + itemUsuario.Telefono);
                Console.WriteLine("Celular :" + itemUsuario.Celular);
                Console.WriteLine("Fecha de Nacimiento :" + itemUsuario.FechaNacimiento);
                Console.WriteLine("CURP : " + itemUsuario.CURP);
                Console.WriteLine("IdRol :" + itemUsuario.Rol.Nombre);

            }
            else
            {
                Console.WriteLine("Ocurrio un error");
            }
        }//GETBYIDEFSP
         //public static void GetAllEFSP()
         //{
         //    ML.Result result = BL.Usuario.GetAllEFSP(  );


        //    if (result.Correct)
        //    {

        //        foreach (ML.Usuario usuario in result.Objects)
        //        {
        //            //usuario.Rol = new ML.Rol();

        //            Console.WriteLine("-------------------------");
        //            Console.WriteLine("ID :" + usuario.IdUsuario);
        //            Console.WriteLine("USerName :" + usuario.UserName);
        //            Console.WriteLine("Nombre : " + usuario.Nombre);
        //            Console.WriteLine("Apellido Paterno :" + usuario.ApellidoPaterno);
        //            Console.WriteLine("Apellido Materno :" + usuario.ApellidoMaterno);
        //            Console.WriteLine("Email :" + usuario.Email);
        //            Console.WriteLine("Sexo :" + usuario.Sexo);
        //            Console.WriteLine("Telefono :" + usuario.Telefono);
        //            Console.WriteLine("Celular :" + usuario.Celular);
        //            Console.WriteLine("Fecha de Nacimiento :" + usuario.FechaNacimiento);
        //            Console.WriteLine("CURP : " + usuario.CURP);
        //            Console.WriteLine("IdRol :" + usuario.Rol.IdRol);
        //            Console.WriteLine("NombreRol :" + usuario.Rol.Nombre);
        //        }
        //    }
        //    else { Console.WriteLine("Ocurrio un error "); }
        ////}




        public static void LeerTxt()
        {
            ML.Result result = new ML.Result();
            string txtFile = "C:/Users/digis/Documents/prueba.txt";

            result.Objects = new List<object>();

            

            using (StreamReader file = new StreamReader(txtFile))
            {
                int lineIndex = 0;
                string linea;

                while ((linea = file.ReadLine()) != null)
                {
                    linea = linea.Trim();
                    if (lineIndex == 0 || string.IsNullOrWhiteSpace(linea))
                    {
                        lineIndex++;
                        continue;
                    }

                    string[] valores = linea.Split('|');




                    if (valores.Length >= 11)
                    {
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
                        usuario.CURP = valores[9];
                        usuario.Rol.IdRol = Convert.ToInt32(valores[10]);


                        Console.WriteLine($"UserName  : {usuario.UserName}");
                        Console.WriteLine($"Nombre : {usuario.Nombre}");
                        Console.WriteLine($"Apellido Paterno: {usuario.ApellidoPaterno}");
                        Console.WriteLine($"Apellido Materno: {usuario.ApellidoMaterno}");
                        Console.WriteLine($"Email : {usuario.Email}");
                        Console.WriteLine($"Password : {usuario.Password}");
                        Console.WriteLine($"Sexo : {usuario.Sexo}");
                        Console.WriteLine($"Telefono : {usuario.Telefono}");
                        Console.WriteLine($"Celular  : {usuario.Celular}");
                        Console.WriteLine($"CURP: {usuario.CURP}");
                        Console.WriteLine($"IdRol : {usuario.Rol.IdRol}");


                    //string erroresEncontrados = BL.Usuario.Validacion(usuario, lineIndex);

                    //    if (erroresEncontrados != "")
                    //    {
                    //        usuario.Errores.Add(erroresEncontrados);


                    //        Console.WriteLine(erroresEncontrados );
                    //    }

                       

                    }
                    


                    lineIndex++;
                }
            }

        }

    }//PROGRAM

}//NAMESPACE

