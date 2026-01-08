using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;


public class CheckPermission
{
    public static bool Check(int ButtonId,int PageId, params object[] Parameters)
    {
       
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Permisson_GetPermision";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ButtonId", ButtonId);
            cmd.Parameters.AddWithValue("UserId", Int32.Parse(HttpContext.Current.Session["Admin"].ToString()));
            cmd.Parameters.AddWithValue("PageId", PageId);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows[0][0].ToString() !="0")
                    return true;
                else
                    return false;
            }
            else
                return false;
      
               
    }
   
}