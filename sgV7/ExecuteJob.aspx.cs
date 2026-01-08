using ConnLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExecuteJob : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        DBConnectionManager connManager = new DBConnectionManager();
        string connString = System.Configuration.ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;



        using (SqlConnection sqlConnection1 = new SqlConnection(connString))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                Int32 rowsAffected;

                cmd.CommandText = "concert.Execute_Job";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = sqlConnection1;

                sqlConnection1.Open();

                rowsAffected = cmd.ExecuteNonQuery();

            }
        }



        //using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connString))
        //{

        //    conn.Open();

        //    using (System.Data.SqlClient.SqlTransaction tran = conn.BeginTransaction())
        //    {

        //        System.Data.SqlClient.SqlCommand cmd =
        //            new System.Data.SqlClient.SqlCommand(
        //                "EXEC concert.Execute_Job", conn, tran);
        //        object retVal = "";
        //        retVal = cmd.ExecuteNonQuery();

        //        tran.Commit();
        //        conn.Close();

        //    }
        //}
    }
}