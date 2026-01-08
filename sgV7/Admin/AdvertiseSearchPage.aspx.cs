using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_AdvertiseSearchPage : System.Web.UI.Page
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
        if (!IsPostBack)
        {
            drpCategory.DataSource = AdvCategory.ChildsTree();
            drpCategory.DataTextField = "Childs";
            drpCategory.DataValueField = "EndId";
            drpCategory.DataBind();
            drpCategory.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-2"));
            drpCategory.Items.Insert(1, new ListItem("انتخاب همه", "-1"));

            lblRegProvince.Text = Resources.Resource.Province;
            lblRegCity.Text = Resources.Resource.City;
            BindProvince();
        }
    }
    #region BindProvince
    public void BindProvince()
    {
        try
        {
            DataTable Dt_Province = Province.SelectParent(0);
            if (Dt_Province.Rows.Count > 0)
            {
                drpProvince.DataSource = Dt_Province;
                drpProvince.DataTextField = "Name";
                drpProvince.DataValueField = "Id";
                drpProvince.DataBind();
                drpProvince.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-1"));
            }
            else
            {
            }
        }
        catch { }
    }
    #endregion BindProvince
    protected void drpCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpCity.SelectedItem.Value.ToString() != string.Empty && Convert.ToInt32(drpCity.SelectedItem.Value) > 0)
        {
            DataTable dtRegion = Province.SelectParent(Convert.ToInt32(drpCity.SelectedItem.Value));
            drpRegion.DataSource = dtRegion;
            drpRegion.DataTextField = "Name";
            drpRegion.DataValueField = "Id";
            drpRegion.DataBind();
            drpRegion.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-1"));
        }
    }
    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProvince.SelectedItem.Value.ToString() != string.Empty && Convert.ToInt32(drpProvince.SelectedItem.Value) > 0)
        {
            DataTable dtProvience = Province.SelectParent(Convert.ToInt32(drpProvince.SelectedItem.Value));
            drpCity.DataSource = dtProvience;
            drpCity.DataTextField = "Name";
            drpCity.DataValueField = "Id";
            drpCity.DataBind();
            drpCity.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-1"));
        }
    }
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        string xmlValue = "";
        string xmlValueDetail = "";
        int count = 0;

        foreach (RepeaterItem ri in repAdvertise.Items)
        {
            HiddenField hfAttribute = (HiddenField)ri.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)ri.FindControl("hfType");
            CheckBoxList chValueList = (CheckBoxList)ri.FindControl("chboxValueList");
            Label lblTitle = (Label)ri.FindControl("lblTitle");

            if (hfType.Value == "3")
            {
                bool flag = false;
                for (int j = 0; j < chValueList.Items.Count; j++)
                {
                    if (chValueList.Items[j].Selected == true)
                    {
                        xmlValue += lblTitle.Text.Trim().Replace(" ", "-") + "-" + chValueList.Items[j].Text.Trim().Replace(" ", "") + ":" + chValueList.Items[j].Value + "_" + hfAttribute.Value  + "/";
                        if (!flag)
                        {
                            count++;
                            flag = true;
                        }
                    }
                }
            }
            else if (hfType.Value == "5")
            {
                DropDownList drpValueList = (DropDownList)ri.FindControl("drpValueList");
                if (drpValueList.SelectedIndex != 0)
                {
                    xmlValue += lblTitle.Text.Trim().Replace(" ", "-") + "-" + drpValueList.SelectedItem.Text.Trim().Replace(" ", " ") + ":" + drpValueList.SelectedItem.Value + "_" + hfAttribute.Value + "/";
                    count++;
                }
            }
            else if (hfType.Value == "6" || hfType.Value == "1")
            {
                TextBox txtFrom = (TextBox)ri.FindControl("txtFrom");
                TextBox txtTo = (TextBox)ri.FindControl("txtTo");
                if (txtFrom.Text.Trim() != string.Empty || txtTo.Text.Trim() != string.Empty)
                {
                    xmlValue += lblTitle.Text.Trim().Replace(" ", " ") + "-";
                    if (txtFrom.Text.Trim() != string.Empty)
                        xmlValue += "از:" + txtFrom.Text.Trim();
                    if (txtFrom.Text.Trim() != string.Empty && txtTo.Text.Trim() != string.Empty)
                        xmlValue += ";";
                    if (txtTo.Text.Trim() != string.Empty)
                        xmlValue += "تا:" + txtTo.Text.Trim();
                    xmlValue += "_" + hfAttribute.Value + "/";
                    count++;
                }
            }
        }

        if (drpProvince.SelectedItem.Value != "-1")
        {
            xmlValueDetail += "استان-" + drpProvince.SelectedItem.Text.Trim().Replace(" ", "-") + "_" + drpProvince.SelectedItem.Value + "/";
            if (drpCity.SelectedItem.Value != "-1")
            {
                xmlValueDetail += "شهر-" + drpCity.SelectedItem.Text.Trim().Replace(" ", "-") + "_" + drpCity.SelectedItem.Value + "/";
                if (drpRegion.SelectedItem.Value != "-1")
                {
                    xmlValueDetail += "منطقه-" + drpRegion.SelectedItem.Text.Trim().Replace(" ", "-") + "_" + drpRegion.SelectedItem.Value + "/";
                }
            }
        }

        dvUrl.Visible = true;
        lblUrl.Text = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/') + "/AdvertiseList/" + 
            ((Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 || drpCategory.SelectedItem.Value == "-2")? "" : drpCategory.SelectedItem.Value) + 
            "?search=" + (xmlValue != "" ? (xmlValue.Substring(0, xmlValue.Length - 1)) : "") + 
            (xmlValueDetail != "" ? ("&SearchAdvertise=" + xmlValueDetail.Substring(0, xmlValueDetail.Length - 1)) : "") + "&cn=" + count.ToString();
    }
    
    private static string _Val;
    public static string Val
    {
        get { return _Val; }
        set { _Val = value; }
    }

    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        dvUrl.Visible = false;
        BindData();
    }

    private void BindData()
    {
        #region بایند مشخصات یک دسته بندی

        if (drpCategory.SelectedItem.Value != "-2")
        {
            DataTable dtSreachProperty = AdvSpecialField.SelectSpecialFieldShow(Convert.ToInt32(drpCategory.SelectedItem.Value) == -1 ? (int?)null : Convert.ToInt32(drpCategory.SelectedItem.Value));
            if (dtSreachProperty.Rows.Count > 0)
            {
                plcSearch.Visible = true;

                repAdvertise.DataSource = dtSreachProperty;
                repAdvertise.DataBind();
            }
            else
                plcSearch.Visible = false;
        }
        else
        {
            repAdvertise.DataSource = null;
            repAdvertise.DataBind();
            plcSearch.Visible = false;
        }
        #endregion
    }

    protected void repAdvertise_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfAttribute = (HiddenField)e.Item.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)e.Item.FindControl("hfType");
            CheckBoxList chValueList = (CheckBoxList)e.Item.FindControl("chboxValueList");

            if (hfType.Value == "3")
            {
                chValueList.Visible = true;
                DataTable dt = AdvSpecialField.SpecialValuesSelectedList(Convert.ToInt32(hfAttribute.Value));
                chValueList.DataSource = dt;
                chValueList.DataTextField = "ValueName";
                chValueList.DataValueField = "Id";
                chValueList.DataBind();
            }
            if (hfType.Value == "5")
            {
                DropDownList drpValueList = (DropDownList)e.Item.FindControl("drpValueList");
                drpValueList.Visible = true;
                DataTable dt = AdvSpecialField.SpecialValuesSelectedList(Convert.ToInt32(hfAttribute.Value));
                drpValueList.DataSource = dt;
                drpValueList.DataTextField = "ValueName";
                drpValueList.DataValueField = "Id";
                drpValueList.DataBind();
                drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, null));
            }
            else if (hfType.Value == "6" || hfType.Value == "1")
            {
                e.Item.FindControl("divBoundry").Visible = true;
            }
        }
    }
}