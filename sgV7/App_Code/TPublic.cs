using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class TbPublic
    {
        private static object updateStatusLock = new object();

        public static DataSet SelectList()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Amlak].MelPublic_List";
                #region Command Parameters

                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllValue(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_ListValue";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllValueMultiLanguage(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_ListValueMiltiLanguge";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectAllValue(string ParamSelect,string ParamKeyword)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_SelectByField";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ParamSelect", ParamSelect);
                cmd.Parameters.AddWithValue("ParamKeyword", ParamKeyword);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectAll(string Name ,int? Value  ,string Value1 ,string Value2, string Keyword ,Boolean? Active, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_SelectByKeyWord";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("Value", Value);
                cmd.Parameters.AddWithValue("Value1", Value1);
                cmd.Parameters.AddWithValue("Value2", Value2);
                cmd.Parameters.AddWithValue("Keyword", Keyword);
                cmd.Parameters.AddWithValue("Active", Active);
                Function.SetCommandParameters(ref cmd, Parameters);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetPrintWay(string Keyword, int? AdminId,int? TicketId,string TrackingCode,bool? Active=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_SelectDownloadWay";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Keyword", Keyword);
                cmd.Parameters.AddWithValue("AdminId", AdminId);
                cmd.Parameters.AddWithValue("TicketId", TicketId);
                cmd.Parameters.AddWithValue("TrackingCode", Function.GetNullString(TrackingCode));
                cmd.Parameters.AddWithValue("Active", Active);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll(int Value, string Keyword)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Value", Value);
                cmd.Parameters.AddWithValue("Keyword", Keyword);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable Update(string Description, string Keyword)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_UpdateDescription";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("Keyword", Keyword);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable Update_Value(string Value)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.Public_SaveValue";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Value", Value);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable UpdateActive(string Data)//, string payment)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_UpdateActive";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Data", Data);
                //cmd.Parameters.AddWithValue("payment", payment);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow InsertRow(string Name, string Value, string Value1, string Value2, string Keyword, string Description, bool? Active, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Name", Name);
                cmd.Parameters.AddWithValue("Value", Value);
                cmd.Parameters.AddWithValue("Value1", Value1);
                cmd.Parameters.AddWithValue("Value2", Value2);
                cmd.Parameters.AddWithValue("Keyword", Keyword);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("Active", Active);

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

        public static DataRow InsertAttribute(string cheack, string Value2, string Keyword, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "PublicAttribute_Save";
                #region Command Parameters
                //cmd.Parameters.AddWithValue("Name", Name);
               // cmd.Parameters.AddWithValue("Value", Value);
                cmd.Parameters.AddWithValue("cheack", cheack);
                cmd.Parameters.AddWithValue("Value2", Value2);
                cmd.Parameters.AddWithValue("Keyword", Keyword);
               //cmd.Parameters.AddWithValue("Description", Description);
              //cmd.Parameters.AddWithValue("Active", Active);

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


        //---------------------------for order
        public static DataTable SelectActivePrice()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Public_SelectPrice";
                #region Command Parameters

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        //---------------------------for order end

    }
}

