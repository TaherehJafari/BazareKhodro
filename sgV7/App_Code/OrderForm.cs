using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

/// <summary>
/// Summary description for OrderForm
/// </summary>

namespace Portal
{
    public class OrderForm
    {
         private static object updateStatusLock = new object();
         public static DataTable SelectList(params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Shop.OrderForm_SelectAll";
                 #region Command Parameters
                 Function.SetCommandParameters(ref cmd, Parameters);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }
		public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderForm_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
		public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderForm_Count";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
               DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["Count"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }
               
		public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderForm_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataRow InsertRow(string Title, bool IsShowIndex, bool IsShow, bool IsAccess, short OrderType, int CreatBy, DateTime CreatDate,  params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.OrderForm_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("Title",Title);
                    cmd.Parameters.AddWithValue("IsShowIndex", IsShowIndex);
					cmd.Parameters.AddWithValue("IsShow",IsShow);
                    cmd.Parameters.AddWithValue("IsAccess", IsAccess);
                    cmd.Parameters.AddWithValue("OrderType", OrderType);
					cmd.Parameters.AddWithValue("CreatBy",CreatBy);
					cmd.Parameters.AddWithValue("CreatDate",CreatDate);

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

        public static DataRow DeleteRow(int Id, params object[] Parameters)
            {
                lock (updateStatusLock)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "Shop.OrderForm_Delete";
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