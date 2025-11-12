using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Configuration;
using System.Windows.Forms;

namespace NbaSystem
{
   
   public static class Connect
    {

         public static OleDbConnection ConnectToDatabase()
        {
         
            string conStr;
            conStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source="+ Application.StartupPath+ "/NBADB.accdb";
            OleDbConnection con = new OleDbConnection(conStr);
                 con.Open();
                 return con;
             
             }

         

     
    }
}
