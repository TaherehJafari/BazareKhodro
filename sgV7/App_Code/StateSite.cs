using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Data.SqlClient;

namespace Portal
{
    public class StateSite
    {
       // private static string ConnectionString = "Data Source=.;Initial Catalog=Example_States;User ID=sa;Password=123";
        private static string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;
        //private static bool CheckDate2()
        //{
        //    SqlConnection connect = new SqlConnection(ConnectionString);
        //    string query = "Select * From dbo.[Statistics] Where Date='" + DateTime.Now.ToShortDateString()+"'";
        //    SqlCommand com=new SqlCommand(query,connect);
        //    connect.Open();
        //    SqlDataReader dr = com.ExecuteReader();
        //    if(dr.Read())
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //    connect.Close();
        //}

        public static bool CheckDate()
        {
           
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.Statistics_CheckDate";
                #region Command Parameters
                DataTable dt= Function.ExecuteSP(cmd);
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
                #endregion
            
        }

        public static void SeeSite()
        {
            InsertRow();
            //SqlConnection connect = new SqlConnection(ConnectionString);
            //string query = "";
            //SqlCommand com = new SqlCommand();
            //com.Connection = connect;
            //if(CheckDate())
            //{
            //    Update();
            //  //query = "Update dbo.[Statistics] Set Count+=1 Where Date='" + DateTime.Now.ToShortDateString() + "'";
            //  //com.CommandText = query;
            //}
            //else
            //{
            //    query = "Insert Into dbo.[Statistics] (Count,Date) Values (@Count,@Date)";
            //    com.CommandText = query;
            //    com.Parameters.AddWithValue("@Count", 1 );
            //    com.Parameters.AddWithValue("@Date", DateTime.Now.Date.ToShortDateString());

            //}
            //connect.Open();
            //com.ExecuteNonQuery();
            //connect.Close();
        }

        public static DataSet GetState()
        {
            SqlConnection connect = new SqlConnection(ConnectionString);
            string query = "select sum(Count) as[All] ,(select Count from dbo.[Statistics] where Date='" + DateTime.Now.ToShortDateString()+"')as[Now]," +
                           "(select Count from dbo.[Statistics] where Date='" + DateTime.Now.AddDays(-1).ToShortDateString()+ "')as[Last] From dbo.[Statistics]";
            SqlDataAdapter da=new SqlDataAdapter(query,connect);
           DataSet ds=new DataSet();
            da.Fill(ds);
            return ds;
        }


        public static DataRow InsertRow()
        {
          
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "StatisticsSite_Save";
               // cmd.Parameters.AddWithValue("Type", VisitType);
                //Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);

                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return DtData.Rows[0];
                    else
                        return null;
                }
                else return null;
            
        }

        


    }
}