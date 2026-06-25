using DL;
using DL_EF;
using ML;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace BL
{
    public class Usuario
    {


        public static ML.Result Add(ML.Usuario Usuario)

        {
            ML.Result result = new ML.Result();


            try
            {


                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {
                    context.Open();

                    //string query = "INSERT INTO Usuario  (UserName,Nombre,ApellidoPaterno,ApellidoMaterno,Email,Password,Sexo,Telefono, Celular,FechaNacimiento,CURP,IdRol) VALUES (@UserName,@Nombre,@ApellidoPaterno,@ApellidoMaterno,@Email,@Password,@Sexo,@Telefono,@Celular,@FechaNacimiento,@CURP,@IdRol)";

                    SqlCommand sqlCommand = new SqlCommand("UsuarioAdd", context);
                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                    sqlCommand.Parameters.AddWithValue("@UserName", Usuario.UserName);
                    sqlCommand.Parameters.AddWithValue("@Nombre", Usuario.Nombre);
                    sqlCommand.Parameters.AddWithValue("@ApellidoPaterno", Usuario.ApellidoPaterno);
                    sqlCommand.Parameters.AddWithValue("@ApellidoMaterno", Usuario.ApellidoMaterno);
                    sqlCommand.Parameters.AddWithValue("@Email", Usuario.Email);
                    sqlCommand.Parameters.AddWithValue("Password", Usuario.Password);
                    sqlCommand.Parameters.AddWithValue("@Sexo", Usuario.Sexo);
                    sqlCommand.Parameters.AddWithValue("@Telefono", Usuario.Telefono);
                    sqlCommand.Parameters.AddWithValue("@Celular", Usuario.Celular);
                    sqlCommand.Parameters.AddWithValue("@FechaUsuarioNacimiento", Usuario.FechaNacimiento);
                    sqlCommand.Parameters.AddWithValue("@CURP", Usuario.CURP);
                    sqlCommand.Parameters.AddWithValue("@IdRol", Usuario.Rol.IdRol);


                    int filasAfectadas = sqlCommand.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrios un error";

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
        public static ML.Result Delete(int IdUsuario)
        {
            ML.Result result = new ML.Result();
            try
            {

                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {
                    context.Open();

                    //string query = "DELETE  FROM Usuario WHERE IdUsuario = @IdUsuario ";

                    SqlCommand sqlCommand = new SqlCommand("UsuarioDelete", context);

                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    sqlCommand.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    int filasafectadas = sqlCommand.ExecuteNonQuery();


                    if (filasafectadas > 0)
                    {
                        result.Correct = true;

                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error";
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
        public static ML.Result Update(ML.Usuario Usuario)
        {

            ML.Result result = new ML.Result();
            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {
                    context.Open();
                    //string query = "UPDATE Usuario SET  UserName = @UserName,Nombre = @Nombre, ApellidoPaterno = @ApellidoPaterno,ApellidoMaterno = @ApellidoMaterno, Email = @Email, Password = @Password, Sexo = @Sexo, Telefono = @Telefono, Celular = @Celular, FechaNacimiento = @FechaNacimiento, CURP = @CURP, IdRol = @IdRol WHERE IdUsuario = @IdUsuario";

                    SqlCommand sqlCommand = new SqlCommand("UsuarioUpdate", context);

                    sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                    sqlCommand.Parameters.AddWithValue("@IdUsuario", Usuario.IdUsuario);
                    sqlCommand.Parameters.AddWithValue("@UserName", Usuario.UserName);
                    sqlCommand.Parameters.AddWithValue("@Nombre", Usuario.Nombre);
                    sqlCommand.Parameters.AddWithValue("@ApellidoPaterno", Usuario.ApellidoPaterno);
                    sqlCommand.Parameters.AddWithValue("@ApellidoMaterno", Usuario.ApellidoMaterno);
                    sqlCommand.Parameters.AddWithValue("@Email", Usuario.Email);
                    sqlCommand.Parameters.AddWithValue("Password", Usuario.Password);
                    sqlCommand.Parameters.AddWithValue("@Sexo", Usuario.Sexo);
                    sqlCommand.Parameters.AddWithValue("@Telefono", Usuario.Telefono);
                    sqlCommand.Parameters.AddWithValue("@Celular", Usuario.Celular);
                    sqlCommand.Parameters.AddWithValue("@FechaNacimiento", Usuario.FechaNacimiento);
                    sqlCommand.Parameters.AddWithValue("@CURP", Usuario.CURP);
                    sqlCommand.Parameters.AddWithValue("@IdRol", Usuario.Rol.IdRol);

                    int filasAfectadas = sqlCommand.ExecuteNonQuery();

                    result.Correct = filasAfectadas > 0;

                    if (result.Correct)
                    {
                        result.Correct = true;
                        Console.WriteLine("Se agrego correctamente");
                    }
                    else
                    {
                        result.ErrorMessage = "Ocurrio un error";
                    }

                }


            }
            catch (Exception ex)
            {
                {
                    result.Correct = false;
                    result.ErrorMessage = ex.Message;
                    result.Ex = ex;
                }
            }

            return result;
        }
        public static ML.Result GetAll()
        {
            ML.Result result = new ML.Result();

            try
            {

                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))

                {
                    //string query = "SELECT IdUsuario ,UserName, Nombre, ApellidoPaterno, ApellidoMaterno, Email, Password, Sexo, Telefono, Celular, FechaNacimiento,  CURP, IdRol FROM Usuario";

                    SqlCommand command = new SqlCommand("UsuarioGetAll", context);

                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count > 0)
                    {

                        result.Objects = new List<object>();

                        foreach (DataRow row in table.Rows)
                        {

                            ML.Usuario usuario = new ML.Usuario();

                            usuario.IdUsuario = Convert.ToInt32(row["IdUsuario"]);
                            usuario.UserName = row["UserName"].ToString();
                            usuario.Nombre = row["Nombre"].ToString();
                            usuario.ApellidoPaterno = row["ApellidoPaterno"].ToString();
                            usuario.ApellidoMaterno = row["ApellidoMaterno"].ToString();
                            usuario.Email = row["Email"].ToString();
                            usuario.Password = row["Password"].ToString();
                            usuario.Sexo = row["Sexo"].ToString();
                            usuario.Telefono = row["Telefono"].ToString();
                            usuario.Celular = row["Celular"].ToString();
                            //usuario.FechaNacimiento = Convert.ToDateTime(row["FechaNacimiento"].ToString());
                            usuario.CURP = row["CURP"].ToString();
                            usuario.Rol.IdRol = (int)row["IdRol"];

                            result.Objects.Add(usuario);
                        }
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error con el SELECT";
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

        }//  PUBLIC STATIC GETALL
        public static ML.Result GetById(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (SqlConnection context = new SqlConnection(DL.Connection.GetConnection()))
                {

                    context.Open();

                    //string query = "SELECT IdUsuario,UserName, Nombre, ApellidoPaterno, ApellidoMaterno, Email, Password, Sexo, Telefono, Celular, FechaNacimiento,  CURP, IdRol FROM Usuario WHERE IdUsuario = @IdUsuario";*/
                    SqlCommand command = new SqlCommand("UsuarioGetById", context);

                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable table = new DataTable();

                    adapter.Fill(table);


                    if (table.Rows.Count > 0)
                    {

                        DataRow row = table.Rows[0];

                        ML.Usuario usuario = new ML.Usuario();



                        usuario.IdUsuario = Convert.ToInt32(row["IdUsuario"]);

                        usuario.UserName = row["UserName"].ToString();
                        usuario.Nombre = row["Nombre"].ToString();
                        usuario.ApellidoPaterno = row["ApellidoPaterno"].ToString();
                        usuario.ApellidoMaterno = row["ApellidoMaterno"].ToString();
                        usuario.Email = row["Email"].ToString();
                        usuario.Password = row["Password"].ToString();
                        usuario.Sexo = row["Sexo"].ToString();
                        usuario.Telefono = row["Telefono"].ToString();
                        usuario.Celular = row["Celular"].ToString();
                        //usuario.FechaNacimiento = Convert.ToDateTime(row["FechaNacimiento"].ToString());
                        usuario.CURP = row["CURP"].ToString();
                        usuario.Rol.IdRol = (int)row["IdRol"];

                        result.Object = usuario; // objetos  a guardar en Object

                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error con el SELECT";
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

        }// FIN CLASE GETBYID





        // METODOS CON ENTITY FRAMEWORK LINQ

        public static ML.Result AddEFLINQ(ML.Usuario Usuario)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    DL_EF.Usuario usuario = new DL_EF.Usuario();

                    //var query = ( from user in context.Usuarios



                    //    );



                    //INSERT INTO EN CODIGO C# PERO  CON ENTITY
                    usuario.IdUsuario = usuario.IdUsuario;
                    usuario.UserName = usuario.UserName;
                    usuario.Nombre = usuario.Nombre;
                    usuario.ApellidoPaterno = usuario.ApellidoPaterno;
                    usuario.ApellidoMaterno = usuario.ApellidoMaterno;
                    usuario.Email = usuario.Email;
                    usuario.Password = usuario.Password;
                    usuario.Sexo = usuario.Sexo;
                    usuario.Telefono = usuario.Telefono;
                    usuario.Celular = usuario.Celular;
                    usuario.FechaNacimiento = usuario.FechaNacimiento;
                    usuario.CURP = usuario.CURP;
                    // FIN DEL INSERT INTO EN EF

                    //context.Usuarios.Add(usuario);

                    int filasAfectadas = context.SaveChanges();

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se logro insertar el registro";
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

        }//METODOS ENTITY //edit----

        public static ML.Result UpdateLINQ(ML.Usuario Usuario)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var usuarioUpdate = (from Usuarios in context.Usuarios
                                         where Usuarios.IdUsuario == Usuario.IdUsuario
                                         select Usuarios).FirstOrDefault();
                    if (usuarioUpdate != null)
                    {
                        usuarioUpdate.UserName = Usuario.UserName;
                        usuarioUpdate.Nombre = Usuario.Nombre;
                        usuarioUpdate.ApellidoPaterno = Usuario.ApellidoPaterno;
                        usuarioUpdate.ApellidoMaterno = Usuario.ApellidoMaterno;
                        usuarioUpdate.Email = Usuario.Email;
                        usuarioUpdate.Password = Usuario.Password;
                        usuarioUpdate.Sexo = Usuario.Sexo;
                        usuarioUpdate.Telefono = Usuario.Telefono;
                        usuarioUpdate.Celular = Usuario.Celular;
                        //usuarioUpdate.FechaNacimiento = Usuario.FechaNacimiento;
                        usuarioUpdate.CURP = Usuario.CURP;
                        usuarioUpdate.IdRol = Usuario.Rol.IdRol;

                        context.SaveChanges();
                        result.Correct = true;
                        result.ErrorMessage = "Usuario Actualizado Correctamente";

                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Usuario no encontrado";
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
        public static ML.Result DeleteLINQ(int IdUsuario)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {

                    var query = (from Usuario in context.Usuarios
                                 where Usuario.IdUsuario == IdUsuario
                                 select Usuario).SingleOrDefault();

                    if (query != null)
                    {
                        context.Usuarios.Remove(query);
                        context.SaveChanges();
                        result.Correct = true;
                    }
                    else
                    {
                        result.ErrorMessage = "No se logro eliminar el registro con ese ID";
                        result.Correct = false;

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
        public static ML.Result GetAllLINQ()
        {
            ML.Result result = new ML.Result();

            try
            {

                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var query = (
                            from Usuario in context.Usuarios
                            select new
                            {
                                idUsuario = Usuario.IdUsuario,
                                UserName = Usuario.UserName,
                                Nombre = Usuario.Nombre,
                                ApellidoPaterno = Usuario.ApellidoPaterno,
                                ApellidoMaterno = Usuario.ApellidoMaterno,
                                Email = Usuario.Email,
                                Password = Usuario.Password,
                                Sexo = Usuario.Sexo,
                                Telefono = Usuario.Telefono,
                                Celular = Usuario.Celular,
                                FechaNacimiento = Usuario.FechaNacimiento,
                                CURP = Usuario.CURP,
                                IdRol = Usuario.IdRol,
                            }
                            ).ToList();

                    if (query.Count > 0)
                    {
                        result.Objects = new List<object>();
                        foreach (var item in query)
                        {
                            ML.Usuario usuario = new ML.Usuario();

                            usuario.IdUsuario = item.idUsuario;
                            usuario.UserName = item.UserName;
                            usuario.Nombre = item.Nombre;
                            usuario.ApellidoPaterno = item.ApellidoPaterno;
                            usuario.ApellidoMaterno = item.ApellidoMaterno;
                            usuario.Email = item.Email;
                            usuario.Password = item.Password;
                            usuario.Sexo = item.Sexo;
                            usuario.Telefono = item.Telefono;
                            usuario.Celular = item.Celular;
                            //usuario.FechaNacimiento = Convert.ToDateTime(item.FechaNacimiento);
                            usuario.CURP = usuario.CURP;
                            usuario.Rol.IdRol = usuario.Rol.IdRol;

                            result.Objects.Add(usuario);
                        }
                        result.Correct = true;

                    }
                    else
                    {
                        result.ErrorMessage = "Ocurrio un error";
                        result.Correct = false;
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

        public static ML.Result GetByIDLINQ(int idUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var getID = (from user in context.Usuarios
                                 where user.IdUsuario == user.IdUsuario
                                 select user).FirstOrDefault();

                    if (getID != null)
                    {
                        ML.Usuario usuario = new ML.Usuario();

                        usuario.IdUsuario = getID.IdUsuario;
                        usuario.UserName = getID.UserName;
                        usuario.Nombre = getID.Nombre;
                        usuario.ApellidoPaterno = getID.ApellidoPaterno;
                        usuario.ApellidoMaterno = getID.ApellidoMaterno;
                        usuario.Email = getID.Email;
                        usuario.Password = getID.Password;
                        usuario.Sexo = getID.Sexo;
                        usuario.Telefono = getID.Telefono;
                        usuario.Celular = getID.Celular;
                        //usuario.FechaNacimiento = getID.FechaNacimiento;
                        usuario.CURP = getID.CURP;
                        usuario.Rol.IdRol = Convert.ToInt32(getID.IdRol);

                        result.Object = usuario;

                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error";
                    }
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = "Ocurrio un error";
                result.Correct = false;
                result.Ex = ex;
            }



            return result;
        }



        //CRUD CON ENTITY FRAMEWORK JUNTO CON STORAGE PROCEDURE
        //ADD CON EF

        public static ML.Result GetAllEFSP(ML.Usuario Usuario)
        {


            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var query = context.UsuarioGetAll(Usuario.Nombre, Usuario.ApellidoPaterno, Usuario.ApellidoMaterno, Usuario.Rol.IdRol).ToList();


                    if (query.Count > 0)
                    {
                        result.Objects = new List<object>();
                        foreach (var itemUsuarios in query)
                        {
                            ML.Usuario usuario = new ML.Usuario();

                            usuario.Rol = new ML.Rol();

                            usuario.Direccion = new ML.Direccion();
                            usuario.Direccion.Colonia = new ML.Colonia();
                            usuario.Direccion.Colonia.Municipio = new ML.Municipio();
                            usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();


                            usuario.IdUsuario = itemUsuarios.IdUsuario;
                            usuario.UserName = itemUsuarios.UserName;
                            usuario.Nombre = itemUsuarios.Nombre;
                            usuario.ApellidoPaterno = itemUsuarios.ApellidoPaterno;
                            usuario.ApellidoMaterno = itemUsuarios.ApellidoMaterno;
                            usuario.Email = itemUsuarios.Email;
                            usuario.Password = itemUsuarios.Password;
                            usuario.Sexo = itemUsuarios.Sexo;
                            usuario.Telefono = itemUsuarios.Telefono;
                            usuario.Celular = itemUsuarios.Celular;
                            usuario.FechaNacimiento = itemUsuarios.FechaNacimiento;
                            usuario.CURP = itemUsuarios.CURP;
                            usuario.Rol.IdRol = Convert.ToInt16(itemUsuarios.IdRol);
                            usuario.Rol.Nombre = itemUsuarios.NombreRol;
                            usuario.Imagen = itemUsuarios.Imagen;



                            usuario.Direccion.IdDireccion = itemUsuarios.IdDireccion ?? 0;
                            usuario.Direccion.Calle = itemUsuarios.Calle ?? "";
                            usuario.Direccion.NumeroInterior = itemUsuarios.NumeroInterior ?? "";
                            usuario.Direccion.NumeroExterior = itemUsuarios.NumeroExterior ?? "";

                            usuario.Direccion.Colonia.IdColonia = itemUsuarios.IdColonia ?? 0;
                            usuario.Direccion.Colonia.Nombre = itemUsuarios.NombreColonia ?? "";

                            usuario.Direccion.Colonia.Municipio.IdMunicipio = itemUsuarios.IdMunicipio ?? 0;
                            usuario.Direccion.Colonia.Municipio.Nombre = itemUsuarios.NombreMunicipio ?? "";

                            usuario.Direccion.Colonia.Municipio.Estado.IdEstado = itemUsuarios.IdEstado ?? 0;
                            usuario.Direccion.Colonia.Municipio.Estado.Nombre = itemUsuarios.NombreEstado ?? "";



                            result.Objects.Add(usuario);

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

        //public static ML.Result GetAllAPIREST()
        //{
        //    ML.Result result = new ML.Result();

        //    try
        //    {
        //        using (var cliente = new HttpClient())
        //        {
        //            cliente.BaseAddress = new Uri("http://localhost:61583/api/Usuario/");

        //            var responseTask = cliente.GetAsync("GetAll");


        //            responseTask.Wait();


        //            var resultServicio = responseTask.Result;



        //            if (resultServicio.IsSuccessStatusCode)
        //            {
        //                var readTask = resultServicio.Content.ReadAsAsync<ML.Result>();
        //                readTask.Wait();


        //                foreach (var resultItem in readTask.Result)
        //                {

        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Correct = false;
        //        result.ErrorMessage = ex.Message;
        //        result.Ex = ex;
        //    }

        //    return result;
        //}
        public static ML.Result AddEFSP(ML.Usuario Usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    int filasAfectadas = context.UsuarioAdd(Usuario.UserName, Usuario.Nombre, Usuario.ApellidoPaterno, Usuario.ApellidoMaterno, Usuario.Email, Usuario.Password, Usuario.Sexo, Usuario.Telefono, Usuario.Celular, Usuario.FechaNacimiento, Usuario.CURP, Usuario.Rol.IdRol, Usuario.Imagen, Usuario.Direccion.Calle, Usuario.Direccion.NumeroInterior, Usuario.Direccion.NumeroExterior, Usuario.Direccion.Colonia.IdColonia);

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                        result.ErrorMessage = "Se agrego correctamente";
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
        public static ML.Result DeleteEFSP(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    int filasAfectadas = context.UsuarioDelete(IdUsuario);

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                        result.ErrorMessage = "Se elimino correctamente";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error";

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
        }// DELETE WITH EF AND SP


        public static ML.Result UpdateEFSP(ML.Usuario Usuario)
        {
            ML.Result result = new ML.Result();


            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {

                    int filasAfectadas = context.UsuarioUpdate(Usuario.IdUsuario, Usuario.UserName, Usuario.Nombre, Usuario.ApellidoPaterno, Usuario.ApellidoMaterno, Usuario.Email, Usuario.Password, Usuario.Sexo, Usuario.Telefono, Usuario.Celular, Usuario.FechaNacimiento, Usuario.CURP, Usuario.Rol.IdRol, Usuario.Imagen, Usuario.Direccion.Calle, Usuario.Direccion.NumeroInterior, Usuario.Direccion.NumeroExterior, Usuario.Direccion.Colonia.IdColonia);

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                        result.ErrorMessage = "Se Actualizo correctamente";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error al actualizar";
                    }
                }

            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                result.Correct = false;
                result.Ex = ex;
            }

            return result;
        } //UPDATE WITH EF AND SP

        public static ML.Result UpdateEFSPOnlyUser(ML.Usuario Usuario)  //INTERCALAR ENTRE UPDATEEFSP O  UpdateEFSPOnlyUser
        {
            ML.Result result = new ML.Result();


            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {

                    int filasAfectadas = context.UpdateOnlyUser(Usuario.IdUsuario, Usuario.UserName, Usuario.Nombre, Usuario.ApellidoPaterno, Usuario.ApellidoMaterno, Usuario.Email, Usuario.Password, Usuario.Sexo, Usuario.Telefono, Usuario.Celular, Usuario.FechaNacimiento, Usuario.CURP, Usuario.Rol.IdRol);

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                        result.ErrorMessage = "Se Actualizo correctamente";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Ocurrio un error al actualizar";
                    }
                }

            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                result.Correct = false;
                result.Ex = ex;
            }

            return result;
        } //UPDATE WITH EF AND SP


        public static ML.Result GetByIdEFSP(int IdUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {

                    var query = context.UsuarioGetById(IdUsuario).FirstOrDefault();

                    if (query != null)
                    {
                        ML.Usuario usuario = new ML.Usuario();

                        usuario.Rol = new ML.Rol();

                        usuario.Direccion = new ML.Direccion();
                        usuario.Direccion.Colonia = new ML.Colonia();
                        usuario.Direccion.Colonia.Municipio = new ML.Municipio();
                        usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();

                        usuario.IdUsuario = query.IdUsuario;
                        usuario.UserName = query.UserName;
                        usuario.Nombre = query.Nombre;
                        usuario.ApellidoPaterno = query.ApellidoPaterno;
                        usuario.ApellidoMaterno = query.ApellidoMaterno;
                        usuario.Email = query.Email;
                        usuario.Password = query.Password;
                        usuario.Sexo = query.Sexo;
                        usuario.Telefono = query.Telefono;
                        usuario.Celular = query.Celular;
                        usuario.FechaNacimiento = query.Fecha;
                        usuario.CURP = query.CURP;
                        usuario.Rol.IdRol = Convert.ToInt16(query.IdRol);
                        usuario.Rol.Nombre = query.NombreRol;
                        usuario.Imagen = query.Imagen;

                        //MAPEO DE PROPIEDADES DE  TABLAS
                        usuario.Direccion.IdDireccion = query.IdDireccion ?? 0;
                        usuario.Direccion.Calle = query.Calle ?? "";
                        usuario.Direccion.NumeroInterior = query.NumeroInterior ?? "";
                        usuario.Direccion.NumeroExterior = query.NumeroExterior ?? "";

                        usuario.Direccion.Colonia.IdColonia = query.IdColonia ?? 0;
                        usuario.Direccion.Colonia.Nombre = query.NombreColonia ?? "";

                        usuario.Direccion.Colonia.Municipio.IdMunicipio = query.IdMunicipio ?? 0;
                        usuario.Direccion.Colonia.Municipio.Nombre = query.NombreMunicipio ?? "";

                        usuario.Direccion.Colonia.Municipio.Estado.IdEstado = query.IdEstado ?? 0;
                        usuario.Direccion.Colonia.Municipio.Estado.Nombre = query.NombreEstado ?? "";

                        result.Object = usuario;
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
        }// GetById with EF AND SP




        public static ML.Result UsuarioStatus(int IdUsuario, bool Status)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    var query = context.UsuarioStatus(IdUsuario, Status);

                    if (query > 0)
                    {
                        result.ErrorMessage = "El Estado Cambio Correctamente";
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                    }
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                result.Correct = false;
                result.Ex = ex;
            }



            return result;

        }




        //METODO CONSUMIENDO LA VISTA

        public static ML.Result GetAllUsuarioVista(ML.Usuario Usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    result.Objects = new List<object>();

                    var view = context.UsuarioGetAllvws.ToList();

                    if (view != null)
                    {
                        foreach (var itemVista in view)
                        {
                            ML.Usuario usuario = new ML.Usuario();
                            usuario.Rol = new ML.Rol();

                            usuario.Direccion = new ML.Direccion();
                            usuario.Direccion.Colonia = new ML.Colonia();
                            usuario.Direccion.Colonia.Municipio = new ML.Municipio();
                            usuario.Direccion.Colonia.Municipio.Estado = new ML.Estado();


                            usuario.IdUsuario = itemVista.IdUsuario;
                            usuario.UserName = itemVista.UserName;
                            usuario.Nombre = itemVista.Nombre;
                            usuario.ApellidoPaterno = itemVista.ApellidoPaterno;
                            usuario.ApellidoMaterno = itemVista.ApellidoMaterno;
                            usuario.Email = itemVista.Email;
                            usuario.Password = itemVista.Password;
                            usuario.Sexo = itemVista.Sexo;
                            usuario.Telefono = itemVista.Telefono;
                            usuario.Celular = itemVista.Celular;
                            //usuario.FechaNacimiento = itemVista.FechaNacimiento;
                            usuario.CURP = itemVista.CURP;
                            usuario.Status = Convert.ToBoolean(itemVista.Status);

                            usuario.Rol.IdRol = itemVista.IdRol;
                            usuario.Rol.Nombre = itemVista.NombreRol;
                            usuario.Imagen = itemVista.Imagen;

                            usuario.Direccion.IdDireccion = itemVista.IdDireccion;
                            usuario.Direccion.Calle = itemVista.Calle;
                            usuario.Direccion.NumeroInterior = itemVista.NumeroInterior;
                            usuario.Direccion.NumeroExterior = itemVista.NumeroExterior;

                            usuario.Direccion.Colonia.IdColonia = itemVista.IdColonia;
                            usuario.Direccion.Colonia.Nombre = itemVista.NombreColonia;

                            usuario.Direccion.Colonia.Municipio.IdMunicipio = itemVista.IdMunicipio;
                            usuario.Direccion.Colonia.Municipio.Nombre = itemVista.NombreMunicipio;

                            usuario.Direccion.Colonia.Municipio.Estado.IdEstado = itemVista.IdEstado;
                            usuario.Direccion.Colonia.Municipio.Estado.Nombre = itemVista.NombreEstado;

                            result.Objects.Add(usuario);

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


        //METODOS PARA VALIDAR 

        public static void Validacion(string[] valores, int linea, List<string> Errores, List<string> Correctos)
        {
            List<string> erroresUsuario = new List<string>();

            if (string.IsNullOrEmpty(valores[0]) || !Regex.IsMatch(valores[0], @"[a-zA-Z0-9]{1,50}$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[0]} no es un valor válido (UserName)");
            }

            if (string.IsNullOrEmpty(valores[1]) || !Regex.IsMatch(valores[1], @"^[a-zA-Z]{1,20}$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[1]} no es un valor válido (Nombre)");
            }

            if (string.IsNullOrEmpty(valores[2]) || !Regex.IsMatch(valores[2], @"^[a-zA-Z]{1,20}$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[2]} no es un valor válido (Apellido Paterno)");
            }

            if (string.IsNullOrEmpty(valores[3]) || !Regex.IsMatch(valores[3], @"^[a-zA-Z]{1,50}$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[3]} no es un valor válido (Apellido Materno)");
            }

            if (!Regex.IsMatch(valores[4], @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[4]} no es un Email válido");
            }

            if (!Regex.IsMatch(valores[5], @"^[a-zA-Z0-9]+$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[5]} no es un Password válido");
            }

            if (!Regex.IsMatch(valores[6], @"^[mMfF]$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[6]} no es un sexo válido");
            }

            if (!Regex.IsMatch(valores[7], @"^\d{10}$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[7]} no es un teléfono válido");
            }

            if (!Regex.IsMatch(valores[8], @"^\d{10}$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[8]} no es un celular válido");
            }

            if (!DateTime.TryParse(valores[9], out DateTime FechaNacimiento))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[9]} no es un celular válido");

            }

            if (!Regex.IsMatch(valores[10], @"^([A-Z][AEIOUX][A-Z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d])(\d)$"))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[10]} no es un CURP válido");
            }

            if (!int.TryParse(valores[11], out int IdRol))
            {
                erroresUsuario.Add($"[Línea {linea}] {valores[11]} no es un Rol válido");
            }


            if (erroresUsuario.Count > 0)
            {
                Errores.AddRange(erroresUsuario);
            }
            else
            {
                Correctos.Add($"El registro de {valores[0]} {valores[1]} {valores[2]} {valores[3]}  es correcto.");
            }
        }


        public static ML.Result GuardarUsuario(ML.Usuario Usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL_EF.FBatallaProgramacionNCapasEntities context = new DL_EF.FBatallaProgramacionNCapasEntities())
                {
                    int query = context.AddUserTxt(Usuario.UserName, Usuario.Nombre, Usuario.ApellidoPaterno, Usuario.ApellidoMaterno, Usuario.Email, Usuario.Password, Usuario.Sexo, Usuario.Telefono, Usuario.Celular, Usuario.FechaNacimiento, Usuario.CURP, Usuario.Rol.IdRol);

                    if (query > 0)
                    {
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



        public static ML.Result LeerArchivo(string connectionString)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (OleDbConnection context = new OleDbConnection(connectionString))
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


                            result.Objects.Add(usuario);
                        }//foreach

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
        }//fin leerArchivo

    }//CLASS USUARIO
}// NAMESPACE