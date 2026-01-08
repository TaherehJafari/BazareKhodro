using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ProductSearchAttribute : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
        }
        BindDrp();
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
        foreach (RepeaterItem ri in repProductDetail.Items)
        {
            HiddenField hfAttribute = (HiddenField)ri.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)ri.FindControl("hfType");
            CheckBoxList chValueList = (CheckBoxList)ri.FindControl("chboxValueList");
            CheckBox chbOneValue = (CheckBox)ri.FindControl("chbOneValue");
            Label lblTitle = (Label)ri.FindControl("lblTitle");

            if (chbOneValue.Visible && chbOneValue.Checked)
            {
                xmlValueDetail += lblTitle.Text.Trim().Replace(" ", "-") + "_" + hfAttribute.Value + "/";
                count++;
            }
            if (hfType.Value == "3")
            {
                bool flag = false;
                for (int j = 0; j < chValueList.Items.Count; j++)
                {
                    if (chValueList.Items[j].Selected == true)
                    {
                        xmlValue += lblTitle.Text.Trim().Replace(" ", "-") + "-" + chValueList.Items[j].Text.Trim().Replace(" ", "-") + "_" + chValueList.Items[j].Value + "/";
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
                    xmlValue += lblTitle.Text.Trim().Replace(" ", "-") + "-" + drpValueList.SelectedItem.Text.Trim().Replace(" ", "-") + "_" + drpValueList.SelectedValue + "/";
                    count++;
                }
            }
        }
        dvUrl.Visible = true;
        lblUrl.Text = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') + "/ListProduct/" + (Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 ? "" : drpCategory.SelectedItem.Value) + "?search=" + (xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)) : "") + (xmlValueDetail != "" ? ("&SearchProduct=" + xmlValueDetail.Substring(0, xmlValueDetail.Length - 1)) : "") + "&cn=" + count.ToString();
    }
    private static string _Val;
    public static string Val
    {
        get { return _Val; }
        set { _Val = value; }
    }
}