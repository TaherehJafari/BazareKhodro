using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using DevExpress.Web;
using System.Text.RegularExpressions;

public partial class Admin_GeneratePage : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            Response.End();
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        BindDrp();
        if (!IsPostBack)
            BindGrid();
    }
    private void BindData()
    {
        #region بایند مشخصات یک دسته بندی محصول

        if (drpCategory.SelectedItem.Value != null)
        {
            DataTable dtSreachProperty = Portal.ProductDetail.SelectProductDetailShow(Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 ? (int?)null : Convert.ToInt32(drpCategory.SelectedItem.Value));
            if (dtSreachProperty.Rows.Count > 0)
            {
                plcSearch.Visible = true;

                repProductDetail.DataSource = dtSreachProperty;
                repProductDetail.DataBind();
            }
            else
                plcSearch.Visible = false;
        }
        else
        {
            repProductDetail.DataSource = null;
            repProductDetail.DataBind();
            plcSearch.Visible = false;
        }
        #endregion
    }
    private void BindDrp()
    {
        DataTable Dt_Category = Category.SelectFieldWithParent();
        drpCategory.DataSource = Dt_Category;
        drpCategory.TextField = "Title";
        drpCategory.ValueField = "Id";
        drpCategory.DataBind();
        drpCategory.Items.Insert(0, new ListEditItem("انتخاب کنید", null));
        drpCategory.Items.Insert(1, new ListEditItem("همه گروه ها", -1));
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        BindGrid();
    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        dvUrl.Visible = false;
        BindData();
    }
    protected void repProductDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfAttribute = (HiddenField)e.Item.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)e.Item.FindControl("hfType");
            CheckBoxList chValueList = (CheckBoxList)e.Item.FindControl("chboxValueList");
            RadioButton chSelectForDynamic = (RadioButton)e.Item.FindControl("chSelectForDynamic");
            chSelectForDynamic.Visible = false;
            CheckBox chbOneValue = (CheckBox)e.Item.FindControl("chbOneValue");

            if (hfType.Value == "3")
            {
                chValueList.Visible = true;
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(hfAttribute.Value));
                chValueList.DataSource = dt;
                chValueList.DataTextField = "ValueName";
                chValueList.DataValueField = "Id";
                chValueList.DataBind();
            }
            if (hfType.Value == "5")
            {
                chSelectForDynamic.Visible = true;
                DropDownList drpValueList = (DropDownList)e.Item.FindControl("drpValueList");
                drpValueList.Visible = true;
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(hfAttribute.Value));
                drpValueList.DataSource = dt;
                drpValueList.DataTextField = "ValueName";
                drpValueList.DataValueField = "Id";
                drpValueList.DataBind();
                drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, null));
            }
            else if (hfType.Value == "2")
            {
                chbOneValue.Visible = true;
            }
        }
    }
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        string xmlValue = "";
        string xmlValueDetail = "";
        int count = 0;
        int CountSelectFordynamic = 0;
        string DetailValueId = "";
        string DetailValueName = "";
        string ProductDetailId = "";
        
        foreach (RepeaterItem ri in repProductDetail.Items)
        {
            HiddenField hfAttribute = (HiddenField)ri.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)ri.FindControl("hfType");
            CheckBoxList chValueList = (CheckBoxList)ri.FindControl("chboxValueList");
            CheckBox chbOneValue = (CheckBox)ri.FindControl("chbOneValue");
            RadioButton chSelectForDynamic = (RadioButton)ri.FindControl("chSelectForDynamic");
            Label lblTitle = (Label)ri.FindControl("lblTitle");
            if (chSelectForDynamic.Checked)
            {
                CountSelectFordynamic++;
               // DetailValueId = hfAttribute.Value;
                //DetailValueName = lblTitle.Text.Trim();
                ProductDetailId = hfAttribute.Value;//ذخیره نوع فیلد داینامیک
                xmlValue += "cccc" + "_" + ProductDetailId + "/";
                count++;
            }

            if (chbOneValue.Visible && chbOneValue.Checked)
            {
                xmlValueDetail += Regex.Replace(lblTitle.Text, @"\s+", " ").Replace(" ", "-") + "_" + hfAttribute.Value + "/";
                count++;
            }
            if (hfType.Value == "3")
            {
                bool flag = false;
                for (int j = 0; j < chValueList.Items.Count; j++)
                {
                    if (chValueList.Items[j].Selected == true)
                    {
                        xmlValue += Regex.Replace(lblTitle.Text, @"\s+", " ").Replace(" ", "-")  + "-" + Regex.Replace(chValueList.Items[j].Text, @"\s+", " ").Replace(" ", "-") + "_" + chValueList.Items[j].Value + "/";
                        if (!flag)
                        {
                            count++;
                            flag = true;
                        }
                    }
                }
            }
            if (hfType.Value == "5")
            {
                DropDownList drpValueList = (DropDownList)ri.FindControl("drpValueList");
                if (drpValueList.SelectedIndex != 0)
                {
                    xmlValue += Regex.Replace(lblTitle.Text, @"\s+", " ").Replace(" ", "-") + "-" + Regex.Replace(drpValueList.SelectedItem.Text, @"\s+", " ").Replace(" ", "-") + "_" + drpValueList.SelectedValue + "/";
                    count++;
                }
            }
        }
        if (CountSelectFordynamic > 1)////////////////////
        {
            foreach (RepeaterItem ri in repProductDetail.Items)
            {
                RadioButton chSelectForDynamic = (RadioButton)ri.FindControl("chSelectForDynamic");
                chSelectForDynamic.Checked = false;
            }
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "امکان انتخاب بیش از یک فیلد برای پارامتر داینامیک وجود ندارد"), true);
            return;
        }
        dvUrl.Visible = true;
        string PageUrl = "";
        if (CountSelectFordynamic >=1)
            PageUrl = string.Format("/ListProducts/{0}/{1}/{2}/{3}", (Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 ? "" : drpCategory.SelectedItem.Value), (xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)).Split('_')[1] : "") , xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)).Split('_')[0] : "", count.ToString());
        else
        PageUrl ="/ListProduct/" + (Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 ? "" : drpCategory.SelectedItem.Value) + "?search=" + (xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)) : "") + (xmlValueDetail != "" ? ("&SearchProduct=" + xmlValueDetail.Substring(0, xmlValueDetail.Length - 1)) : "") + "&cn=" + count.ToString();
       // string PageUrl= string.Format("/ListProductnew/{0}/{1}/{2}", (Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 ? "" : drpCategory.SelectedItem.Value), (xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)) : "") + (xmlValueDetail != "" ? ("&SearchProduct=" + xmlValueDetail.Substring(0, xmlValueDetail.Length - 1)) : ""), count.ToString());
       // string PageUrlddd4 = Uri.UnescapeDataString(string.Format("/ListProductnew/{0}/{1}{2}", (Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 ? "" : drpCategory.SelectedItem.Value), (xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)) : "") + (xmlValueDetail != "" ? ("&SearchProduct=" + xmlValueDetail.Substring(0, xmlValueDetail.Length - 1)) : "")+"/", count.ToString()));

        //string PageUrlddd = Uri.UnescapeDataString(string.Format("/ListProductnew/{0}/{1}/{2}", (Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 ? "" : drpCategory.SelectedItem.Value), (xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)) : "") + (xmlValueDetail != "" ? ("&SearchProduct=" + xmlValueDetail.Substring(0, xmlValueDetail.Length - 1)) : ""), count.ToString()));

        
        lblUrl.Text = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') + PageUrl;

        DataRow drSave = GeneratePages.InsertRow(PageUrl, null, null, null, null, null, null, null, null, null, null, null,new object[] { "CategoryId", (Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 ? "" : drpCategory.SelectedItem.Value), "ProductDetailId",ProductDetailId, "UsedForSiteMap",chShowInSiteMap.Checked });//"DetailValueId", hfAttribute.Value, "DetailValueName", "ProductDetailId", "UsedForSiteMap"
        if (drSave != null && Convert.ToBoolean(drSave["Valid"]))
            BindGrid();
        chShowInSiteMap.Checked = false;
        foreach (RepeaterItem ri in repProductDetail.Items)
        {
            RadioButton chSelectForDynamic = (RadioButton)ri.FindControl("chSelectForDynamic");
            chSelectForDynamic.Checked = false;
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdGenerated.PageSize = e.CurrentPageSize;
        grdGenerated.PageIndex = e.CurrentPageNumber;
        BindGrid(false);
    }
    private void BindGrid(bool Paging = true)
    {
        int totalPages = GeneratePages.GetCount();
        int Start = ((grdGenerated.PageIndex == 0 ? 1 : grdGenerated.PageIndex) * grdGenerated.PageSize) - grdGenerated.PageSize;
        //int End = ((grdGenerated.PageIndex == 0 ? 1 : grdGenerated.PageIndex) * grdGenerated.PageSize);
        int Pages = totalPages % grdGenerated.PageSize == 0 ? totalPages / grdGenerated.PageSize : totalPages / grdGenerated.PageSize + 1;
        custPager.TotalPages = Pages;

        grdGenerated.DataSource = GeneratePages.SelectAll(Start, grdGenerated.PageSize);
        grdGenerated.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    private static string _Val;
    public static string Val
    {
        get { return _Val; }
        set { _Val = value; }
    }
    protected void grdGenerated_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
    }
    protected void grdGenerated_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdGenerated.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdGenerated.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    GeneratePages.DeleteRow(Convert.ToInt32(grdGenerated.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            BindGrid();
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = GeneratePages.DeleteRow(Convert.ToInt32(grdGenerated.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                {
                    BindGrid();
                }
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}','{1}')", e.CommandArgument, "GeneratePageEdit.aspx"), true);
        }
    }
    protected void grdGenerated_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hpl = (HyperLink)e.Row.FindControl("hpUrl");
            HiddenField hfUrl = (HiddenField)e.Row.FindControl("hfUrl");

            hpl.Text = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') + hfUrl.Value;
            hpl.NavigateUrl = hpl.Text;
        }
    }

    
}