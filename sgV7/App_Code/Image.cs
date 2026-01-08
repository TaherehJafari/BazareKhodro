using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Image
    {
        private static object updateStatusLock = new object();
        public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Image_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectImageProduct(int ProductId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SelectImage_Product";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable SelectAllClient(int? PositionId, int? Product, int? Top, string Param = null, bool? Isshow = null,string MasterName=null)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Image_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PositionId", PositionId);
                cmd.Parameters.AddWithValue("Product", Product);
                cmd.Parameters.AddWithValue("Top", Top);
                cmd.Parameters.AddWithValue("IsShow", Isshow);
                cmd.Parameters.AddWithValue("Param", Param);
                cmd.Parameters.AddWithValue("MasterName", MasterName);




                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectMelk(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Image_SelectMelk";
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
                cmd.CommandText = "Image_Count";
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

        public static int GetImageId(int ProductId,int DetailValueId_fk)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "dbo.ImageProductDetailResult_selectImageId";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("DetailValueId_fk", DetailValueId_fk);

                #endregion
                DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["ImageId"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }

        public static DataRow UpdateRow(int Id, Int16 Type, Int16 PositionId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Image_UpdateRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("PositionId", PositionId);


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
                cmd.CommandText = "Image_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable ProductImageSelectRow(int Id, int PositionId = 13)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ProductImage_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("PositionId", PositionId);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataRow InsertRow(string Image, int PositionId, string Adress, string Title, int CreatBy, DateTime CreatDate,  string DetailResult,DateTime? ExpireDate=null, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Image_Save";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Image", Image);
                cmd.Parameters.AddWithValue("PositionId", PositionId);
                cmd.Parameters.AddWithValue("Adress", Adress);
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                cmd.Parameters.AddWithValue("CreatDate", CreatDate);
                cmd.Parameters.AddWithValue("ExpireDate", ExpireDate);
                cmd.Parameters.AddWithValue("DetailResult", DetailResult);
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
        public static DataRow XmlSave(string ImgXML, int PositionId, int ProductId, string Title, string MasterName, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Image_XmlSave";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ImgXML", ImgXML);
                cmd.Parameters.AddWithValue("PositionId", PositionId);
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("MasterName", MasterName);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                //cmd.Parameters.AddWithValue("Adress", Adress);
                //cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                //cmd.Parameters.AddWithValue("CreatDate", CreatDate);
                //cmd.Parameters.AddWithValue("ExpireDate", ExpireDate);
                //cmd.Parameters.AddWithValue("DetailResult", DetailResult);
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
                cmd.CommandText = "Image_Delete";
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
        public static DataTable ImageDetailResultSelect(int? ParentId, int? ProductId, int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ImageDetailResult_Select";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ParentId", ParentId);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }
        public static DataTable ImageDetailResultSelectValue(int Id, int? ProductId,int? ImageId, int UserId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Shop.ImageDetailResult_SelectValue";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("ProductId", ProductId);
                cmd.Parameters.AddWithValue("ImageId", ImageId);
                cmd.Parameters.AddWithValue("UserId", UserId);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

    }
}