using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace DL
{
    public class Connection
    {
         public static  string GetConnection()
        {
            //string Conexion = "Data Source=.;Initial Catalog=FBatallaProgramacionNCapas;User ID=sa;Password=pass@word1;TrustServerCertificate=True";


            string conexion = ConfigurationManager.ConnectionStrings["FBatallaProgramacionNCapas"].ToString();

            return conexion;
        }
     
        

        

        
    }


}
