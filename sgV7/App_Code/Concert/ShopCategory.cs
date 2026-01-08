using System;
using System.Data;
using System.Data.SqlClient;

namespace Portal
{

    public class ShopCategory
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopCategory_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow InsertRow(int IdParent, string Title, string Description, int CreatBy,  bool IsActive, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopCategory_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IdParent", IdParent);
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("Description", Description);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("IsActive", IsActive);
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
                cmd.CommandText = "Concert.ShopCategory_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopCategory_Delete";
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

        public static DataTable SelectField(int? Id = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopCategory_SelectByField";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllCategoryOfProduct(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopCategoryOfProduct_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow SetShopCategoryToReservation(int CategoryId,string ReservationList, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopCategoryReservation_save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ReservationList", ReservationList);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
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

        public static int GetShopCategoryForAssign_Count(params object[] Parameters)
        {
            int count = 0;
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopCategoryListForAssign_Count";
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

        public static DataTable GetShopCategoryForAssign(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopCategoryListForAssign";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable GetHallParentChild(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopProduct_GetParentChildHall";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }
        public static DataTable GetReservationListForShopCategory(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Concert.ShopCategoryReservation_Select";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }

        }

      

    }

}