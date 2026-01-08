using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class ProductDetail
    {
        private static object updateStatusLock = new object();
        public static DataTable DetailValues_SelectedList(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_SelectedList";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                return Function.ExecuteSP(cmd);
            }
        }
        public static DataTable DetailValues_SelectedbyProduct(int? Id,int CategoryId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_WithExistsProduct";
                #region Command Parameters

                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);



                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable DetailValues_Dependence(string DependenceId, int ProductDetailId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValues_Dependence";
                #region Command Parameters

                cmd.Parameters.AddWithValue("DependenceId", DependenceId);
                cmd.Parameters.AddWithValue("ProductDetailId", ProductDetailId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable DetailValues_Dependence_Admin(int DependenceId, int ProductDetailId, int? ProductId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValues_Dependence_Admin";
                #region Command Parameters

                cmd.Parameters.AddWithValue("DependenceId", DependenceId);
                cmd.Parameters.AddWithValue("ProductDetailId", ProductDetailId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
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

        public static DataTable DetailValues_Dependence_Producer(int DependenceId, int ProductDetailId, int? ProductId, int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.[DetailValues_Dependence_Producer]";
                #region Command Parameters

                cmd.Parameters.AddWithValue("DependenceId", DependenceId);
                cmd.Parameters.AddWithValue("ProductDetailId", ProductDetailId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable ProductDetail_SelectDependence(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_SelectDependence";
                #region Command Parameters

                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllDetailValues(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValues_SelectOne";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAllWithType()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_SelectALL";
                #region Command Parameters

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectAll(string Title, int? CategoryId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataRow UpdateNumber(int Id, Int16 Type, int ProductDetailId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValues_UpdateNumber";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("ProductDetailId", ProductDetailId);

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


        public static DataRow UpdateNumber(int Id, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValue_DetaileNumber";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Type", Type);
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

        public static DataTable ProducerProductDetailResult(int? CategoryId, int? ParentId, int? ProductId, int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.[ProducerProductDetailResult_Select]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectProductDetailResult(int? CategoryId, int? ParentId, int? ProductId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResult_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectImageProductDetailResult(int? ProductId,string DetailValueId,int? PositionId=13)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResult_SelectImage";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("DetailValueId", DetailValueId);
                cmd.Parameters.AddWithValue("PositionId", PositionId);        
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectImageProductDetailResultWithDefault(int? ProductId, string DetailValueId, int? PositionId = 13)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResult_SelectImage";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("DetailValueId", DetailValueId);
                cmd.Parameters.AddWithValue("PositionId", PositionId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectProductDetailResultForm(int? FormId, int? ParentId, int? ProductId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResult_SelectForm";
                #region Command Parameters
                cmd.Parameters.AddWithValue("FormId", FormId);
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectProductDetailResultClient(int? CategoryId, int? ParentId, int? ProductId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResultClient_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);



                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable ShowTopPage(int? CategoryId, int? ProductId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[shop].[ProductDetail_ShowTopPage]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);



                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectProductDetailParentResult(int? CategoryId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResult_Parent_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable ProducerProductDetailParentResult(int? CategoryId, int UserId, int ProductId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_Producer_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        //public static DataTable SelectProductDetailParentResult(int? CategoryId)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Shop.ProductDetailResult_Parent_Select";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("CategoryId", CategoryId);

        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}

        public static DataTable SelectProductDetailFormResualt(int? FormId, bool? IsShowIndex)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResult_Form_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("FormId", FormId);
                cmd.Parameters.AddWithValue("IsShowIndex", IsShowIndex);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectCategoryParam(Int32? ProductDetailId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.CategoryParam_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductDetailId", ProductDetailId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectFormParam(Int32? ProductDetailId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.FormParam_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductDetailId", ProductDetailId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }



        public static DataRow InsertRow(string Title, short Type, int CreatBy, DateTime CreatDate, string category, bool ShowSearch, bool ShowTopPage,bool ShowListProduct, int ParentId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_save_SubGroup";

                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("CategoryXml", category);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("CreatDate", CreatDate);
                cmd.Parameters.AddWithValue("ShowSearch", ShowSearch);
                cmd.Parameters.AddWithValue("ShowTopPage", ShowTopPage);
                cmd.Parameters.AddWithValue("ShowListProduct", ShowListProduct);                
                cmd.Parameters.AddWithValue("ParentId", ParentId);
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

        public static DataRow InsertRow(string Title, int CreatBy, DateTime CreatDate, int? Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("CreatDate", CreatDate);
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

        public static DataRow DeleteRow(int Id,bool? ForImageDel=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetail_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("ForImageDel", ForImageDel);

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
        public static DataTable DetailValue_SelectOne(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValue_SelectOne";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataRow DetailValue_Save(string Value, int DetailId, int? Id, string DependenceId, string Image, string DetailResualt,string Link)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValue_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Value", Value);
                cmd.Parameters.AddWithValue("DetailId", DetailId);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("DependenceId", DependenceId);
                cmd.Parameters.AddWithValue("Image", Image);
                cmd.Parameters.AddWithValue("Link", Link);
                cmd.Parameters.AddWithValue("DetailResualt", Function.GetNullString(DetailResualt));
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

        //public static DataRow DetailValueDependence_Save(int? Id, string DetailResualt)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Shop.DetailValueDependence_Save";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("DetailResualt", DetailResualt);
        //        #endregion
        //        DataTable DtData = Function.ExecuteSP(cmd);

        //        if (DtData != null)
        //        {
        //            if (DtData.Rows.Count > 0)
        //                return DtData.Rows[0];
        //            else
        //                return null;
        //        }
        //        else return null;
        //    }
        //}
        public static DataRow DetailValue_delete(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValue_delete";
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

        public static int DetailValue_GetCount(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValues_Count";
                #region Command Parameters
                cmd.Parameters.AddWithValue("@Id", Id);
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

        public static DataTable DetailValues_SelectAll(int? Start, int? End, int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValues_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("Id", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable DetailValuesForm_SelectAll(int? Id, int? FormId, int? DependenceId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValuesForm_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("DependenceId", DependenceId);
                cmd.Parameters.AddWithValue("FormId", FormId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable DetailValues_SelectAllDependence(int Id, int? ProductId, int? DependenceId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValues_ListAdmin";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("DependenceId", DependenceId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable ProducerDetailValues_SelectAllDependence(int Id, int? ProductId, int? DependenceId, int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.[DetailValues_ListProducer]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("DependenceId", DependenceId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable DetailValuesClient_SelectAll(int Id, int? ProductId, int ProducerId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValuesClient_ListAdmin";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("ProducerId", ProducerId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectDetailValue(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValue_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectDetailValueDependence(int DetailValueId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.DetailValueDependence_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("DetailValueId", DetailValueId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectProductDetailShowSearch(int? Id, int show)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailShowSearch_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", Id);
                cmd.Parameters.AddWithValue("Show", show);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectProductDetailShow(int? Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailShow_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable CategoryDetailList(string CategoryIds)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[CategoryDetail_List]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryIds", CategoryIds);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static int ProductAttribute_GetCount(string Xml, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductAttribute_GetCount";
                #region Command Parameters
                //  cmd.Parameters.AddWithValue("CategoryId", CatId);
                cmd.Parameters.AddWithValue("orderXml", Xml);
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["Counts"].ToString());
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }
    }
}