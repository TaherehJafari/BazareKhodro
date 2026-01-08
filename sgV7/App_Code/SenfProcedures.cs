using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SenfProcedures
/// </summary>
public class SenfProcedures
{
    private static object updateStatusLock = new object();

    public static DataRow ProductUpdateVisit(int Id, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Product_UpdateVisit]";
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
    public static DataTable ProductSelectRow(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Product_SelectRow]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable KeyWordSelectAll(int? IdProduct, int? IdCategory)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[KeyWord_ListMaster]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("IdProduct", IdProduct);
            cmd.Parameters.AddWithValue("IdCategory", IdCategory);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable ProductImageSelectRowProduct(int Id, int? Position)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProductImage_SelectRowProduct]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            cmd.Parameters.AddWithValue("Position", Position);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable ProductSelectIndexCompanyWithImage(int Start, int Count, int? ParentId = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Product_ListInnerWithImage]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("Count", Count);
            cmd.Parameters.AddWithValue("ParentId", ParentId);


            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable CategoryGetParentMaster(int? Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Company_Parent]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);

            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static int ProductSelectParent(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Product_GetParent]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return Convert.ToInt32(DtData.Rows[0]["Id"]);
                else
                    return 0;
            }
            else
                return 0;

            #endregion
        }
    }
    public static DataTable SelectAllParent(int? IdParent, int? Type, bool CheckAd = false, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            //Category_SelectByParent
            cmd.CommandText = "[snf].[Category_Select]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("LIdParent", IdParent);
            cmd.Parameters.AddWithValue("LType", Type);
            cmd.Parameters.AddWithValue("LCheckAd", CheckAd);
            Function.SetCommandParameters(ref cmd, Parameters);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable GetCountListCompanyTemp(int? CategotyId, int? ChaildId, int? Province, int? City, Int16? Type, bool? Download = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ProductList_CountForSearch]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategotyId ", CategotyId);
            cmd.Parameters.AddWithValue("ChaildId ", ChaildId);
            cmd.Parameters.AddWithValue("Type ", Type);
            cmd.Parameters.AddWithValue("Download ", Download);
            cmd.Parameters.AddWithValue("Province ", Province);
            cmd.Parameters.AddWithValue("City ", City);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
                return DtData;
            else
                return null;
        }
    }
    public static DataTable GetListCompany(int? CategotyId, int? ChaildId, int? Province, int? City, int? Start, Int16? Type, int? Count = null, bool? Image = null, string Keyword = null, bool? Download = null, int? KeywordId = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Product_AdvanceSearch]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategotyId", CategotyId);
            cmd.Parameters.AddWithValue("ChaildId", ChaildId);
            cmd.Parameters.AddWithValue("Province", Province);
            cmd.Parameters.AddWithValue("City", City);
            cmd.Parameters.AddWithValue("Type", Type);
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("Count", Count);
            cmd.Parameters.AddWithValue("Image", Image);
            cmd.Parameters.AddWithValue("Keyword", Keyword);
            cmd.Parameters.AddWithValue("Download", Download);
            cmd.Parameters.AddWithValue("KeywordId", KeywordId);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            return DtData;
        }
    }
    public static DataTable GetParent(int Id)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Category_ListParent]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Id", Id);
            return Function.ExecuteSP(cmd);
            #endregion
        }
    }
    public static DataTable GetListCompanyCount(int? CategotyId, int? ChaildId, int? Province, int? City, Int16? Type, bool? GetPrice = null, 
        bool? PriceWithDetail = null, string Keyword = null, bool? Download = null, int? KeywordId = null)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Product_ListAdvanceSearchCount]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("CategotyId ", CategotyId);
            cmd.Parameters.AddWithValue("ChaildId ", ChaildId);
            cmd.Parameters.AddWithValue("Province ", Province);
            cmd.Parameters.AddWithValue("City ", City);
            cmd.Parameters.AddWithValue("KeywordId ", KeywordId);
            cmd.Parameters.AddWithValue("Type ", Type);
            cmd.Parameters.AddWithValue("GetPrice ", GetPrice);
            cmd.Parameters.AddWithValue("PriceWithDetail ", PriceWithDetail);
            cmd.Parameters.AddWithValue("Keyword ", Keyword);
            cmd.Parameters.AddWithValue("Download ", Download);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                return DtData;
            }
            else
                return null;
        }
    }
    public static DataTable GetListCompanyByKeyword(int ShopCatId, int? Province, int? City, int? Start = null, int? Count = null, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Product_AdvanceSearchForKeyword]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ShopCatId ", ShopCatId);
            cmd.Parameters.AddWithValue("Province ", Province);
            cmd.Parameters.AddWithValue("City ", City);
            cmd.Parameters.AddWithValue("Start ", Start);
            cmd.Parameters.AddWithValue("Count ", Count);
            Function.SetCommandParameters(ref cmd, Parameters);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                return DtData;
            }
            else
                return null;
        }
    }
    public static DataTable GetCountCompanyByKeyword(int ShopCatId, int? Province, int? City)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[Product_CountForKeyword]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ShopCatId ", ShopCatId);
            cmd.Parameters.AddWithValue("Province ", Province);
            cmd.Parameters.AddWithValue("City ", City);
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                return DtData;
            }
            else
                return null;
        }
    }
    public static DataTable ProductOrderPrice(string Xml)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[OrderProduct_SelectPrice]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("Xml", Xml);

            #endregion
            return Function.ExecuteSP(cmd);
        }
    }
}