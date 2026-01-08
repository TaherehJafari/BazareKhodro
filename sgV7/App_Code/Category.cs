using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Category
    {
         private static object updateStatusLock = new object();
		public static DataTable ByShowCity(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[Category_ByShowCity]";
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
                cmd.CommandText = "Shop.Category_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            } 
        }
        public static DataTable SelectLastChilds(int? Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Category_SelectLastChilds";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllClient(int? IdParent,int? Start=null,int? End=null,string Param=null,int? Id=null )
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Category_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IdParent", IdParent);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("Param", Param);
                cmd.Parameters.AddWithValue("Id", Id);



                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectListChildParent(int? IdParent, int? Start = null, int? End = null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Category_ListChildParent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IdParent", IdParent);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable selectProperties( params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.category_selectProperties";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllCategoryOfProduct(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.CategoryOfProduct_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectField(int? Id=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Category_SelectByField";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectFieldWithParent(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Category_SelectAllWithParent";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataSet Search(string title)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.CategoryProduct_Search";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", title);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataTable GetParent(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.category_ListParent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        
		public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Category_Count";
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

        public static bool GetCompareStatus(int CategoryId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Category_GetCompareStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToBoolean(DtData.Rows[0]["ShowCompareForProducts"]);
                    else
                        return false;
                }
                else
                    return false;
            }
        }


        public static int GetCountParentCategory(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Category_CountParent";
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
                cmd.CommandText = "Shop.Category_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        //public static DataTable SelectSearch(string textsearch)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Category_SelectSearch";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("search", textsearch);
        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}

       
 public static DataRow InsertRow(int IdParent,string Title,string Keyword,string Image,string Description,DateTime CreatDate,int CreatBy
         , bool ShowSubCategories, bool FavoritProduct, short? FavoritProductOrder, short? FavoritProductCnt, bool MaxSeller, short? MaxSellerOrder, short? MaxSellerCnt
         , bool Newer, short? NewerOrder, short? NewerCnt,bool ShowCompareForProducts, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();



                cmd.CommandText = "Shop.Category_Save";
                #region Command Parameters

					cmd.Parameters.AddWithValue("IdParent",IdParent);
					cmd.Parameters.AddWithValue("Title",Title);
                    cmd.Parameters.AddWithValue("keyword", Keyword);
					cmd.Parameters.AddWithValue("Image",Image);
					cmd.Parameters.AddWithValue("Description",Description);
					cmd.Parameters.AddWithValue("CreatDate",CreatDate);
					cmd.Parameters.AddWithValue("CreatBy",CreatBy);
                    cmd.Parameters.AddWithValue("ShowSubCategories", ShowSubCategories);
                    cmd.Parameters.AddWithValue("FavoritProduct", FavoritProduct);
                    cmd.Parameters.AddWithValue("FavoritProductCnt", FavoritProductCnt);
                    cmd.Parameters.AddWithValue("FavoritProductOrder", FavoritProductOrder);
                    cmd.Parameters.AddWithValue("MaxSeller", MaxSeller);
                    cmd.Parameters.AddWithValue("MaxSellerCnt", MaxSellerCnt);
                    cmd.Parameters.AddWithValue("MaxSellerOrder", MaxSellerOrder);
                    cmd.Parameters.AddWithValue("Newer", Newer);
                    cmd.Parameters.AddWithValue("NewerCnt", NewerCnt);
                    cmd.Parameters.AddWithValue("NewerOrder", NewerOrder);
                    cmd.Parameters.AddWithValue("ShowCompareForProducts", ShowCompareForProducts);
                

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
                cmd.CommandText = "Shop.Category_Delete";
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

        //------------------
           public static DataTable LastLevelCategory()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.CategoryWithProduct_SelectList";
                #region Command Parameters
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        
    }
}