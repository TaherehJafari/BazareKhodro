using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Product
    {
        private static object updateStatusLock = new object();
        public static int GetMinOrder(int ProductId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_GetMinOrder";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["MinOrder"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }
        public static int GetCountProduct(int ProductId, int ProducerId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_GetCount";
                #region Command Parameters
                //cmd.Parameters.AddWithValue("XmlData", Xml);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("ProducerId", ProducerId);
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["ProductCount"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }
        public static DataTable GetUserAccess(int? UserId, int ProductId, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_GetUserAccess";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable GetProductForModification(int CategoryId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.GetListProductForModification";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
              
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataSet GetProductForCompare(string xml)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_GetForCompare";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Data", xml);
               
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataTable SelectAll(int UserId, int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("UserId", UserId);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllWithCategories(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[ProductsAndCategories_SelectAll]";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable Product_DetailValue(string Data)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "shop.GetProductDetailValue";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Data", Data);
               
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable GetListProductByCategoryId(int CategoryId,string Product,int? UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.GetListProductByCategoryId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("String", Product);
                cmd.Parameters.AddWithValue("UserId", UserId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        
        public static DataTable SelectAllProductWithCat()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductWithCategory";
                #region Command Parameters
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllClient(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        
        public static int GetSortTypeCount(int? CategoryId, Int16? SortType, Boolean showALL, string SearchProperty, int? Count, int? ProducerId,int? UserID, Int16 Status,int ? ProductDetailIddy=null,int? DetailValueIddy=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_CountSortCategory";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("SortType", SortType);
                cmd.Parameters.AddWithValue("showALL", showALL);
                cmd.Parameters.AddWithValue("SearchProperty", SearchProperty);
                cmd.Parameters.AddWithValue("Count", Count);
                cmd.Parameters.AddWithValue("ProducerId", ProducerId);
                cmd.Parameters.AddWithValue("UserID", UserID);
                cmd.Parameters.AddWithValue("Status", Status);
                cmd.Parameters.AddWithValue("ProductDetailIddy", ProductDetailIddy);
                cmd.Parameters.AddWithValue("DetailValueIddy", DetailValueIddy);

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

        public static DataTable SelectListSortType(int? UserID, int? CategoryId, int From, Int16? SortType, Int16 Sort, Boolean showALL, 
            string SearchProperty, int? Count, int? ProducerId, Int16 Status, int? End = 24, string Param = null, int? RelatedProductId = null,int? ProductDetailIddy=null,
            int? DetailValueIddy=null, params object[] Parameters)//مقدار 24 برای پیش فرض صفحه لیست محصولات
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[shop].[ProductSortByCategory_List]";//"Shop.Product_ListSortCategory";

                #region Command Parameters

                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("From", From);
                cmd.Parameters.AddWithValue("SortType", SortType);
                cmd.Parameters.AddWithValue("Sort", Sort);
                cmd.Parameters.AddWithValue("showALL", showALL);
                cmd.Parameters.AddWithValue("SearchProperty", SearchProperty);
                cmd.Parameters.AddWithValue("End", End);
                cmd.Parameters.AddWithValue("Count", Count);
                cmd.Parameters.AddWithValue("Param", Param);
                cmd.Parameters.AddWithValue("RelatedProductId", RelatedProductId);
                cmd.Parameters.AddWithValue("UserID", UserID);
                cmd.Parameters.AddWithValue("ProducerId", ProducerId);
                cmd.Parameters.AddWithValue("Status", Status);
                cmd.Parameters.AddWithValue("ProductDetailIddy", ProductDetailIddy);
                cmd.Parameters.AddWithValue("DetailValueIddy", DetailValueIddy);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        //public static DataTable CheckProduct(string Data, int Count)
        //{
        //    lock (updateStatusLock)
        //    {
        //        SqlCommand cmd = new SqlCommand();
        //        cmd.CommandText = "Shop.Product_ListClient";
        //        #region Command Parameters
        //        cmd.Parameters.AddWithValue("Data", Data);
        //        cmd.Parameters.AddWithValue("Count", Count);
        //        return Function.ExecuteSP(cmd);
        //        #endregion
        //    }
        //}
        
        public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_Count";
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

      


        public static DataRow ProductModification_Delete()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductModification_Delete";
                #region Command Parameters
                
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

        public static DataTable Product_SelectOne(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_SelectOne";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable ProductDetail_Select(int CategoryId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "shop.GetProductDetailByCategory";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectAllProducers(int ProductId, int Count, string Data, int ShowedProducer)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "[Shop].[Product_AllProducers_Select]";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("Count", Count);
                cmd.Parameters.AddWithValue("Data", Data);
                cmd.Parameters.AddWithValue("ShowedProducer", ShowedProducer);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
       
        public static DataTable ProductCheck(string Data, int? Count, int? ProductId, int? UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_CheckPrice";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Data", Data);
                cmd.Parameters.AddWithValue("Count", Count);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("UserId", UserId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        
        public static DataTable Product_SelectByfield(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_SelectByfield";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable Product_ImpactBuy(int CategoryId, int ProductId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductDetailResultImpactBuy_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("CategoryId", @CategoryId);
                cmd.Parameters.AddWithValue("ProductId", @ProductId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        
        public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow CategoryEdit(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_CategoryEdit";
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

        public static DataRow InsertRow(bool OnlyLoginUser, Boolean IsActiveBuy, string Title, int CategoryId, string Summery, string keyword, long Price, bool IsActive,
            short ComentId, int CreatBy, DateTime CreatDate, int? ProductCount, Boolean IsSpecial, Boolean Isgild, Boolean IsServices, string Descriptin, string DetailResualt,
            Boolean OrderIsActive, short? prepareTime, Boolean ComingSoon, string LevelIds, int? UnitOfProductId = null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("OnlyLoginUser", OnlyLoginUser);
                cmd.Parameters.AddWithValue("IsActiveBuy", IsActiveBuy);
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("Summery", Summery);
                cmd.Parameters.AddWithValue("Keyword", keyword);
                cmd.Parameters.AddWithValue("Price", Price);
                cmd.Parameters.AddWithValue("IsActive", IsActive);
                cmd.Parameters.AddWithValue("ComentId", ComentId);
                cmd.Parameters.AddWithValue("ProductCount", ProductCount);
                cmd.Parameters.AddWithValue("IsSpecial", IsSpecial);
                cmd.Parameters.AddWithValue("Isgild", Isgild);
                cmd.Parameters.AddWithValue("IsServices", IsServices);
                cmd.Parameters.AddWithValue("Descriptin", Descriptin);
                cmd.Parameters.AddWithValue("DetailResualt", DetailResualt);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("CreatDate", CreatDate);
                cmd.Parameters.AddWithValue("OrderIsActive", OrderIsActive);
                cmd.Parameters.AddWithValue("prepareTime", prepareTime);
                cmd.Parameters.AddWithValue("ComingSoon", ComingSoon);
                cmd.Parameters.AddWithValue("LevelIds", LevelIds);
                cmd.Parameters.AddWithValue("UnitOfProductId", UnitOfProductId);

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

        public static DataRow ChangeApplyForProduct()
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_ApplyChange";
                #region Command Parameters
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

        public static DataRow InsertProductAvailableInfo(int ProductId, int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductAvailableInfo_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("UserId", UserId);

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
                cmd.CommandText = "Shop.Product_Delete";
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

        public static DataRow UpdateVisit(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_UpdateVisit";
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

        public static DataRow UpdateStatus(int Id, Boolean Checked, int type, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_UpdateStatus";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Checked", Checked);
                cmd.Parameters.AddWithValue("type", type);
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

        public static DataRow UpdateCount(int Id, int count, int type, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_UpdateCount";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("count", count);
                cmd.Parameters.AddWithValue("type", type);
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
        
        public static DataRow UpdateCategory(int Id, int CategoryId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_CategoryUpdate";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("CategoryId", CategoryId);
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

        public static DataRow UpdateRow(int Id, Int16 Type)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.Product_UpdateRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Type", Type);
                // cmd.Parameters.AddWithValue("PositionId", PositionId);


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

        public static DataTable GetBasketItemForCookie(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.GetBasketItem";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

    }
}