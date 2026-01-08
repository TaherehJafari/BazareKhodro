using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Portal
{
    public class RelatedProduct
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectRelatedProduct(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.RelatedProductsCustom_Select";

                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion

            }
        }

        public static DataTable SelectProductDetailResult(Int32? ProductId, int? CategoryId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResult_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductDetailId", ProductId);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }



        public static DataTable SelectListProduct()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.RelatedProduct_Select";
                #region Command Parameters
              //  cmd.Parameters.AddWithValue("ProductDetailId", ProductDetailId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_Count";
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

           public static DataTable SelectOnProduct(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.RelatedProduct_SelectOnProduct";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProId", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


           public static DataRow InsertRow(int ProductId, int CreatBy, string Related, int? cn, string SearchAdress, Int16 Type, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.RelatedProducts_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("CategoryXml", Related);
                cmd.Parameters.AddWithValue("cn", cn);
                cmd.Parameters.AddWithValue("SearchAdress", SearchAdress);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
               // cmd.Parameters.AddWithValue("CreatDate", CreatDate);
            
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
                cmd.CommandText = "Shop.ProductDetail_Delete";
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
        //---------------------------------------------------------------------------------------------

      
    }
}