using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ResourceDetailInfo
/// </summary>
public class SenfResourceDetail
{
    private static object updateStatusLock = new object();
    public static DataRow Save(int ResourceId, string SiteUrl, string MainNode, string InnerLink, string InnerLinkProp, string PictureNode, string PictureProp, string PicLinkType,
         string TitleNode, string TitleProp, string TitleLinkType, string PriceNode, string PriceProp, string PriceType, string DateNode, string DateProp, string DateType, 
         string DateFormat, string PageNode, Int16? PageType, Int16? PageCount, string PageProp, string PathImage, string UrlImage, params object[] Parameters)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[snf].[ResourceDetailInfo_Save]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ResourceId", ResourceId);
            cmd.Parameters.AddWithValue("SiteUrl", SiteUrl);
            cmd.Parameters.AddWithValue("MainNode", MainNode);
            cmd.Parameters.AddWithValue("InnerLink", InnerLink);
            cmd.Parameters.AddWithValue("InnerLinkProp", InnerLinkProp);
            cmd.Parameters.AddWithValue("PictureNode", PictureNode);
            cmd.Parameters.AddWithValue("PictureProp", PictureProp);
            cmd.Parameters.AddWithValue("PicLinkType", PicLinkType);
            cmd.Parameters.AddWithValue("TitleNode", TitleNode);
            cmd.Parameters.AddWithValue("TitleProp", TitleProp);
            cmd.Parameters.AddWithValue("TitleLinkType", TitleLinkType);
            cmd.Parameters.AddWithValue("PriceNode", PriceNode);
            cmd.Parameters.AddWithValue("PriceProp", PriceProp);
            cmd.Parameters.AddWithValue("PriceType", PriceType);
            cmd.Parameters.AddWithValue("DateNode", DateNode);
            cmd.Parameters.AddWithValue("DateProp", DateProp);
            cmd.Parameters.AddWithValue("DateType", DateType);
            cmd.Parameters.AddWithValue("DateFormat", DateFormat);
            cmd.Parameters.AddWithValue("PageNode", PageNode);
            cmd.Parameters.AddWithValue("PageType", PageType);
            cmd.Parameters.AddWithValue("PageCount", PageCount);
            cmd.Parameters.AddWithValue("PageProp", PageProp);
            cmd.Parameters.AddWithValue("PathImage", PathImage);
            cmd.Parameters.AddWithValue("UrlImage", UrlImage);
            Function.SetCommandParameters(ref cmd, Parameters);

            DataTable DtData = Function.ExecuteSP(cmd);
            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return DtData.Rows[0];
                else
                    return null;
            }
            else return null;
            #endregion
        }
    }
}