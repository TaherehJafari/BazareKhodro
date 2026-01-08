using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class EventDayParent
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayParent_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectAllEvent(int? EventDay, int EventId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayParent_SelectEvent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("EventDay", EventDay);
                cmd.Parameters.AddWithValue("EventId", EventId);
           
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

    



        public static DataRow InsertRow(string Title, string Image, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayParent_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("Image", Image);
              
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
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
        public static DataRow InsertRow(string name, string description, Int16 type,Int32 IdParent, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.EventDayParent_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Name", name);
                cmd.Parameters.AddWithValue("Description", description);
                cmd.Parameters.AddWithValue("Type", type);
                cmd.Parameters.AddWithValue("IdParent", IdParent);
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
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
          public static DataTable SelectRow(int Id)
     {
         lock (updateStatusLock)
         {
             SqlCommand cmd = new SqlCommand();
             cmd.CommandText = "Concert.EventDayParent_SelectRow";
             #region Command Parameters
             cmd.Parameters.AddWithValue("Id", Id);
             return Function.ExecuteSP(cmd);
             #endregion
         }
     }
     public static int GetCount(params object[] Parameters)
     {
         int count = 0;
         lock (updateStatusLock)
         {
             SqlCommand cmd = new SqlCommand();
             cmd.CommandText = "Concert.EventDayParent_Count";
             #region Command Parameters

             Function.SetCommandParameters(ref cmd, Parameters);
             DataTable DtData = Function.ExecuteSP(cmd);
             #endregion

             if (DtData != null)
             {
                 if (DtData.Rows.Count > 0)
                     return count = Convert.ToInt32(DtData.Rows[0]["Count"]);
                 else
                     return 0;
             }
             else return 0;
         }
     }



     public static DataRow DeleteRow(int Id, params object[] Parameters)
     {
         lock (updateStatusLock)
         {
             SqlCommand cmd = new SqlCommand();
             cmd.CommandText = "Concert.EventDayParent_Delete";
             #region Command Parameters
             cmd.Parameters.AddWithValue("Id", Id);
             Function.SetCommandParameters(ref cmd, Parameters);
             #endregion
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
}