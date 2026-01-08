using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;
using System.Web.UI.HtmlControls;
using System.Collections;

public partial class MelkFavorites : System.Web.UI.Page
{
    //-------------------------لیست ملک هایی که مطابق با درخواست های وارد شده باشد------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                try
                {
                    int id = Convert.ToInt32(Session["UserId"]);
                    DataTable dtRequest = Portal.MelkRequest.SelectRow(id);
                    DataTable dtmelk = new DataTable();
                    DataTable dtAll = new DataTable();
                    for (int i = 0; i < dtRequest.Rows.Count; i++)
                    {
                        // dtmelk = Melk.SelectAll(null, null, new object[] { "ProvinceId_fk", Convert.ToInt32(dtRequest.Rows[i]["ProvinceId"].ToString()), "Region", Convert.ToInt32(dtRequest.Rows[i]["RegionId"].ToString()), "AssignmentTypeId_fk", dtRequest.Rows[i]["AssignmentTypeId_fk"], "MelkTypeId_fk", dtRequest.Rows[i]["MelkTypeId_fk"].ToString() == "0" ? null : dtRequest.Rows[i]["MelkTypeId_fk"].ToString(), "AgeId_fk", dtRequest.Rows[i]["AgeId_fk"].ToString() == "0" ? null : dtRequest.Rows[i]["AgeId_fk"].ToString(), "NumberBedroomId_fk", dtRequest.Rows[i]["NumberBedroomId_fk"].ToString() == "0" ? null : dtRequest.Rows[i]["NumberBedroomId_fk"].ToString(), "Meter", Convert.ToDecimal(dtRequest.Rows[i]["Meter"].ToString()), "LowPriceAll", dtRequest.Rows[i]["LowPrice"].ToString() != "" ? dtRequest.Rows[i]["LowPrice"].ToString() : null, "highPriceAll", dtRequest.Rows[i]["HighPrice"].ToString() != "" ? dtRequest.Rows[i]["HighPrice"].ToString() : null, "LowPricemortgage", dtRequest.Rows[i]["LowPriceMortgage"].ToString() != "" ? dtRequest.Rows[i]["LowPriceMortgage"].ToString() : null, "highPricemortgage", dtRequest.Rows[i]["HighPriceMortgage"].ToString() != "" ? dtRequest.Rows[i]["HighPriceMortgage"].ToString() : null, "LowPriceRent", dtRequest.Rows[i]["LowPriceRent"].ToString() != "" ? dtRequest.Rows[i]["LowPriceRent"].ToString() : null, "highPriceRent", dtRequest.Rows[i]["HighPriceRent"].ToString() != "" ? dtRequest.Rows[i]["HighPriceRent"].ToString() : null, "UnitPriceAll", Convert.ToInt32(dtRequest.Rows[i]["UnitLowPrice"].ToString()), "UnitPricemortgage", Convert.ToInt32(dtRequest.Rows[i]["UnitLowPriceMortgage"].ToString()), "UnitPriceRent", Convert.ToInt32(dtRequest.Rows[i]["UnitLowPriceRent"].ToString()), "Show", "1" });
                        dtmelk = Melk.SelectAllRequest(null, null, new object[] { "ProvinceId_fk", Convert.ToInt32(dtRequest.Rows[i]["ProvinceId"].ToString()), "Region", dtRequest.Rows[i]["RegionId"].ToString() == "" ? null : dtRequest.Rows[i]["RegionId"].ToString(), "AssignmentTypeId_fk", dtRequest.Rows[i]["AssignmentTypeId_fk"].ToString() == "" ? null : dtRequest.Rows[i]["AssignmentTypeId_fk"].ToString(), "MelkTypeId_fk", dtRequest.Rows[i]["MelkTypeId_fk"].ToString() == "0" ? null : dtRequest.Rows[i]["MelkTypeId_fk"].ToString(), "AgeId_fk", dtRequest.Rows[i]["AgeId_fk"].ToString() == "0" ? null : dtRequest.Rows[i]["AgeId_fk"].ToString(), "NumberBedroomId_fk", dtRequest.Rows[i]["NumberBedroomId_fk"].ToString() == "0" ? null : dtRequest.Rows[i]["NumberBedroomId_fk"].ToString(), "Meter", dtRequest.Rows[i]["Meter"].ToString() == "0" ? null : dtRequest.Rows[i]["Meter"].ToString(), "LowPriceAll", dtRequest.Rows[i]["LowPrice"].ToString() != "" ? dtRequest.Rows[i]["LowPrice"].ToString() : null, "highPriceAll", dtRequest.Rows[i]["HighPrice"].ToString() != "" ? dtRequest.Rows[i]["HighPrice"].ToString() : null, "LowPricemortgage", dtRequest.Rows[i]["LowPriceMortgage"].ToString() != "" ? dtRequest.Rows[i]["LowPriceMortgage"].ToString() : null, "highPricemortgage", dtRequest.Rows[i]["HighPriceMortgage"].ToString() != "" ? dtRequest.Rows[i]["HighPriceMortgage"].ToString() : null, "LowPriceRent", dtRequest.Rows[i]["LowPriceRent"].ToString() != "" ? dtRequest.Rows[i]["LowPriceRent"].ToString() : null, "highPriceRent", dtRequest.Rows[i]["HighPriceRent"].ToString() != "" ? dtRequest.Rows[i]["HighPriceRent"].ToString() : null, "UnitPriceAll", dtRequest.Rows[i]["UnitLowPrice"].ToString() == "" ? null : dtRequest.Rows[i]["UnitLowPrice"].ToString(), "UnitPricemortgage", dtRequest.Rows[i]["UnitLowPriceMortgage"].ToString() == "" ? null : dtRequest.Rows[i]["UnitLowPriceMortgage"].ToString(), "UnitPriceRent", dtRequest.Rows[i]["UnitLowPriceRent"].ToString() == "" ? null : dtRequest.Rows[i]["UnitLowPriceRent"].ToString(), "Show", "1" });
                        if (dtmelk != null)
                            dtAll.Merge(dtmelk);
                    }
                    string[] DistincId = { "Id", "ProvinceName", "RegionId_fk", "AssignmentTypeName", "Pricemortgage", "UnitPricemortgageName", "PriceRent", "UnitPriceRentName", "PriceAll", "UnitPriceAllName", "Visible" };
                    DataTable distinctTable = dtAll.DefaultView.ToTable(true,DistincId);
                   // ArrayList myArrayList = new ArrayList();
                   // myArrayList.Add(dtAll);
                   // ArrayList resultItem = myArrayList.Distinct().ToArray();
                     // DataRow[] resultItem = dtAll.Select().Distinct("ID='" + Request["IDItem"] + "'");
                    // DataView view = new DataView(dtAll);
                    //dtAll = dtAll.DefaultView.ToTable(true,"Id");
                    if (distinctTable.Rows.Count != 0)
                    {
                        divmassage.Visible = false;
                        repFavoriteMelk.DataSource = distinctTable;
                        repFavoriteMelk.DataBind();
                    }
                    else
                    {
                        divFavorite.Visible = false;
                    }
                }
                catch (Exception ex)
                { }
            }
            else
            {
                Response.Redirect("~/Login.aspx");
            }
        }
    }
    //public void Bindgrid(bool Paging = true)
    //{
    //    int totalPages = Melk.GetCount(new object[] { "ProvinceId_fk", drpProvince.SelectedValue != "" ? Function.GetIntegerValue(drpProvince.SelectedValue) : null, "RegionId_fk", Function.GetIntegerValue(drpregion.SelectedValue), "MelkTypeId_fk", Function.GetIntegerValue(txtMelkType.Text), "MelkUseId_fk", Function.GetIntegerValue(txtMelkUse.Text) });

    //    int Start = ((grdMelk.PageIndex == 0 ? 1 : grdMelk.PageIndex) * grdMelk.PageSize) - grdMelk.PageSize;
    //    int End = ((grdMelk.PageIndex == 0 ? 1 : grdMelk.PageIndex) * grdMelk.PageSize);
    //    int Pages = totalPages % grdMelk.PageSize == 0 ? totalPages / grdMelk.PageSize : totalPages / grdMelk.PageSize + 1;
    //    custPager.TotalPages = Pages;
    //    grdMelk.DataSource = Melk.SelectAll(Start + 1, End, new object[] { "ProvinceId_fk", drpProvince.SelectedValue != "" ? Function.GetIntegerValue(drpProvince.SelectedValue) : null, "RegionId_fk", Function.GetIntegerValue(drpregion.SelectedValue), "MelkTypeId_fk", Function.GetIntegerValue(txtMelkType.Text), "MelkUseId_fk", Function.GetIntegerValue(txtMelkUse.Text) });
    //    grdMelk.DataBind();
    //    if (Paging)
    //    {
    //        Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
    //    }

    //    UpdatePanel.Update();
    //}
    protected void repFavoriteMelk_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
      //  foreach (RepeaterItem repeateitem in repFavoriteMelk.Items)
        {
            //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                try
                {
                   if (e.Item.FindControl("hdvisible") != null)
                    {
                        HiddenField hdvisible = (HiddenField)e.Item.FindControl("hdvisible");
                        Label lbl = (Label)e.Item.FindControl("Label2");
                       if (hdvisible.Value != "True")
                        {
                            HtmlTableRow row = (e.Item.FindControl("row") as HtmlTableRow);
                            row.Attributes["style"] = "background:url(Themes/Admin/Image/grid_alternate.png)  repeat-x top";
                            //HtmlGenericControl divfav = repFavoriteMelk.FindControl("divfavorit") as HtmlGenericControl;
                            //((Panel)(repeateitem.FindControl("divfavorit"))).Attributes.Add("style", "background-color:#ffcc00;");
                           // divfav.Attributes.Add("style", "font-weight:200");
                        }
                    }
                }
                catch(Exception ex)
                {
                }
            }
        }
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        int totalCount = 0;
        Button btn = (Button)sender;
        string ListId = btn.CommandArgument;
        if (Session["UserId"] != null)
        {
            totalCount = Portal.MelkFavorite.GetCount(new object[] { "UserId", Convert.ToInt32(Session["UserId"].ToString()), "MelkId", Convert.ToInt32(btn.CommandArgument) });
            if (totalCount == 0)
            {
                DataRow Dr_Save = Portal.MelkFavorite.InsertRow(Convert.ToInt32(Session["UserId"]), Convert.ToInt32(btn.CommandArgument), true, new object[] { });
             
            }  
            Response.Redirect("~/MelkDetail.aspx?mi=" + btn.CommandArgument);
        }
        else
            Response.Redirect("~/Login.aspx");

       

    }
}