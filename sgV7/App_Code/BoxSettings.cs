using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class BoxSettings
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSettings_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllTable(int? Id, int PublicId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSetting_ListTable";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PublicId", PublicId);
                cmd.Parameters.AddWithValue("Id", Id);

                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectAllTableClient(int? Id, int? Start, ref Int16 PublicId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSetting_ListTableClinet";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.Add("@PublicId", SqlDbType.NVarChar, 200);
                cmd.Parameters["@PublicId"].Direction = ParameterDirection.Output;
                Function.SetCommandParameters(ref cmd, Parameters);
                DataTable DtData = Function.ExecuteSP(cmd);
                PublicId = Convert.ToInt16(cmd.Parameters["@PublicId"].Value.ToString());
                return DtData;
                #endregion
            }
        }


        public static DataTable SelectAllTableCount(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSetting_CountTableClinet";
                #region Command Parameters

                cmd.Parameters.AddWithValue("Id", Id);



                DataTable DtData = Function.ExecuteSP(cmd);


                return DtData;

                #endregion
            }
        }

        public static DataTable SelectAllForCatEvent(int? Id, int PublicId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSetting_ListCatEvent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("PublicId", PublicId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllForHall(int? Id, int PublicId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSetting_ListHall";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("PublicId", PublicId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSettings_Count";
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
                cmd.CommandText = "BoxSettings_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataRow InsertTable(int Id, string Data, Boolean Edit, int TypeModule)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxDetail_Save";
                #region Command Parameters

                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Data", Data);
                cmd.Parameters.AddWithValue("Edit", Edit);
                cmd.Parameters.AddWithValue("TypeModule", TypeModule);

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

        public static DataRow InsertRow(string Title, short? TypeBox, short? PlaceId, short? Number, short? TypeModule, string ImageName, short? DisplayId, short? CountModule, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSettings_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("TypeBox", TypeBox);
                cmd.Parameters.AddWithValue("PlaceId", PlaceId);
                cmd.Parameters.AddWithValue("Number", Number);
                cmd.Parameters.AddWithValue("TypeModule", TypeModule);
                cmd.Parameters.AddWithValue("ImageName", ImageName);
                cmd.Parameters.AddWithValue("DisplayId", DisplayId);
                cmd.Parameters.AddWithValue("CountModule", CountModule);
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

        public static DataRow UpdateRow(int Id, Int16 Type, Int16 PositionId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "BoxSettings_UpdateRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("PlaceId", PositionId);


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
                cmd.CommandText = "BoxSettings_Delete";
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