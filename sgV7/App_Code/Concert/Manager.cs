using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class Manager
    {
       
      private static object updateStatusLock = new object();
      public static DataRow InsertRow(int? eventId,int? HallId, int userId, params object[] Parameters)
      {
          lock (updateStatusLock)
          {
              SqlCommand cmd = new SqlCommand();
              cmd.CommandText = "Concert.Manager_save";
              #region Command Parameters
              cmd.Parameters.AddWithValue("EventId", eventId);
              cmd.Parameters.AddWithValue("UserId", userId);
              cmd.Parameters.AddWithValue("HallId", HallId);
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
      public static DataRow DeleteRow(int? EventId,int? HallId, params object[] Parameters)
      {
          lock (updateStatusLock)
          {
              SqlCommand cmd = new SqlCommand();
              cmd.CommandText = "Concert.Event_Manager_Delete";
              #region Command Parameters
              cmd.Parameters.AddWithValue("EventId", EventId);
                cmd.Parameters.AddWithValue("HallId", HallId);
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
      public static DataTable SelectAll(int? EventId,int? HallId=null, params object[] Parameters)
      {
          lock (updateStatusLock)
          {
              SqlCommand cmd = new SqlCommand();
              cmd.CommandText = "Concert.Manager_List";
              #region Command Parameters
              cmd.Parameters.AddWithValue("EventId", EventId);
              cmd.Parameters.AddWithValue("HallId", HallId);
                Function.SetCommandParameters(ref cmd, Parameters);
              return Function.ExecuteSP(cmd);
              #endregion
          }
      }
      public static DataTable GetAdmines(int? EventId)
      {
          lock (updateStatusLock)
          {
              SqlCommand cmd = new SqlCommand();
              cmd.CommandText = "Concert.Manager_GetManagerList";
              #region Command Parameters
              cmd.Parameters.AddWithValue("EventId", EventId);
              return Function.ExecuteSP(cmd);
              #endregion
          }
      }
    }
}