using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Xml;
/// <summary>
/// Summary description for TempOrder
/// </summary>
public class TempOrder
{

    private static object updateStatusLock = new object();

    public static DataTable SelectAllAdmin(int? Start, int? End, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_ListAdmin";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static int GetCountAdmin(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_CountAdmin";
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

    public static DataRow DeleteRowAdmin(params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_DeleteAdmin";
            #region Command Parameters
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

    public static DataRow InsertRow(int UserId, int ProductId, int Quantity, string Data, short OrderType, int ProducerId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_Save";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("ProductId", ProductId);
            cmd.Parameters.AddWithValue("Count", Quantity);
            cmd.Parameters.AddWithValue("Data", Data);
            cmd.Parameters.AddWithValue("OrderType", OrderType);
            cmd.Parameters.AddWithValue("ProducerId", ProducerId);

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

    public static DataTable SelectRow(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", Id);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectRowCooki(string Xml, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_ListCooki";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Xml", Xml);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectUser(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_SelectUser";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable SelectPreFactor(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrderFactor_List";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static DataTable getProductsSplitById(string xml)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_ListCookies";
            #region Command Parameters
            cmd.Parameters.AddWithValue("XmlProduct", xml);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }

    public static int? GetCount(int UserId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_Count";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);

            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return Convert.ToInt32(DtData.Rows[0]["Count"]);
                else
                    return null;
            }
            else return null;
        }
    }

    public static DataRow DeleteRow(int UserId, int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_Delete";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("Id", Id);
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

    public static DataRow DeleteRowByProduct(int UserId, int ProductId)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.[TempOrder_DeleteByProduct]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("ProductId", ProductId);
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

    public static DataRow Insertcookies(int UserId, string xml, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_SaveCookies";
            #region Command Parameters
            cmd.Parameters.AddWithValue("UserId", UserId);
            cmd.Parameters.AddWithValue("orderXml", xml);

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

    public static DataRow UpdateItemCount(int Id, int Count, Int16 OrderType, params object[] Parameters)
    {
        lock(updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "Shop.TempOrder_EditCount";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Count", Count);
            cmd.Parameters.AddWithValue("OrderType", OrderType);

            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion Command Parameters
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