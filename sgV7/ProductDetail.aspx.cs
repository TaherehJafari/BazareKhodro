using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Web.UI.HtmlControls;
using System.Web.Services;
using System.Text.RegularExpressions;

public partial class ProductDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["ProductId"] != null)
            {
                img1.FkId = Convert.ToInt32(RouteData.Values["ProductId"]);
                DataTable dtProduct = Portal.Product.Product_SelectOne(Convert.ToInt32(RouteData.Values["ProductId"]));
               
                if (dtProduct.Rows.Count > 0 && Function.GetBooleanValue(dtProduct.Rows[0]["FileMode"].ToString()) == true)
                {
                    Module_ProductDetail_FileMode ProductDetail_FileMode = (Module_ProductDetail_FileMode)Page.LoadControl("~/Module/ProductDetail_FileMode.ascx");
                    DivProduct.Controls.Add(ProductDetail_FileMode);
                }
                else
                {
                    DataTable dtsetting = Portal.TbPublic.SelectAll(null, null, null, null, "ProductDetailSetting", true);
                    if (dtsetting.Rows.Count > 0)
                    {
                        if (dtsetting.Select("Value = 1").Count() > 0)
                        {
                            Module_ProductDetail_Simple ProductDetail_Simple = (Module_ProductDetail_Simple)Page.LoadControl("~/Module/ProductDetail_Simple.ascx");
                            DivProduct.Controls.Add(ProductDetail_Simple);
                        }
                        else if (dtsetting.Select("Value = 2").Count() > 0)
                        {
                            Module_ProductDetail_TabMod ProductDetail_TabMod = (Module_ProductDetail_TabMod)Page.LoadControl("~/Module/ProductDetail_TabMod.ascx");
                            DivProduct.Controls.Add(ProductDetail_TabMod);
                        }
                        else if (dtsetting.Select("Value = 3").Count() > 0)
                        {
                            Module_ProductDetail_TabImage ProductDetail_TabImage = (Module_ProductDetail_TabImage)Page.LoadControl("~/Module/ProductDetail_TabImage.ascx");
                            DivProduct.Controls.Add(ProductDetail_TabImage);
                        }
                        else if (dtsetting.Select("Value = 4").Count() > 0)
                        {
                            Module_ProductDetail_FullPage ProductDetail_FullPage = (Module_ProductDetail_FullPage)Page.LoadControl("~/Module/ProductDetail_FullPage.ascx");
                            DivProduct.Controls.Add(ProductDetail_FullPage);
                        }
                        else if (dtsetting.Select("Value = 5").Count() > 0)
                        {
                            Module_ProductDetail_LeftComment ProductDetail_LeftComment = (Module_ProductDetail_LeftComment)Page.LoadControl("~/Module/ProductDetail_LeftComment.ascx");
                            DivProduct.Controls.Add(ProductDetail_LeftComment);
                        }
                        else if (dtsetting.Select("Value = 6").Count() > 0)
                        {
                            Module_ProductDetail_AllDetail ProductDetail_AllDetail = (Module_ProductDetail_AllDetail)Page.LoadControl("~/Module/ProductDetail_AllDetail.ascx");
                            DivProduct.Controls.Add(ProductDetail_AllDetail);
                        }
                        else if (dtsetting.Select("Value = 7").Count() > 0)
                        {
                            Module_ProductDetail_FileMode ProductDetail_FileMode = (Module_ProductDetail_FileMode)Page.LoadControl("~/Module/ProductDetail_FileMode.ascx");
                            DivProduct.Controls.Add(ProductDetail_FileMode);
                        }
                        else if (dtsetting.Select("Value = 8").Count() > 0)
                        {
                            Module_ProductDetail_TabImageAndDetail ProductDetail_TabImageAndDetail = (Module_ProductDetail_TabImageAndDetail)Page.LoadControl("~/Module/ProductDetail_TabImageAndDetail.ascx");
                            DivProduct.Controls.Add(ProductDetail_TabImageAndDetail);
                        }
                        else if (dtsetting.Select("Value = 9").Count() > 0)
                        {
                            Module_ProductDetail_SimpleVersion2 Module_ProductDetail_SimpleVersion2 = (Module_ProductDetail_SimpleVersion2)Page.LoadControl("~/Module/ProductDetail_SimpleVersion2.ascx");
                            DivProduct.Controls.Add(Module_ProductDetail_SimpleVersion2);
                        }
                    }
                }
            }
        }
    }

    [WebMethod(EnableSession = true)]
    public static string CheckUserAccess(int ProductId)
    {
        DataTable dtRet = Product.GetUserAccess(Function.GetIntegerValue(HttpContext.Current.Session["UserId"]), ProductId);
        return dtRet.Rows[0]["Valid"].ToString() + "-" + dtRet.Rows[0]["Msg"].ToString();
    }
}