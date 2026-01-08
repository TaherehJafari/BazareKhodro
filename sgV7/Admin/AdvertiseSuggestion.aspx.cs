using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdvertiseSuggestion : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        { 
            Response.Redirect("Login.aspx", false);
            Response.End();
        }
    }
    protected void Page_Init(object sender, EventArgs e)
    {
        mdAdvSearchParam.SetSearchParams += new Module_AdvertiseSearchParam.ParentLoadEvent(ReloadList);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ChecKUser();
        if (!IsPostBack)
        {
            drpCategory.DataSource = AdvCategory.ChildsTree();
            drpCategory.DataTextField = "Childs";
            drpCategory.DataValueField = "EndId";
            drpCategory.DataBind();
            drpCategory.Items.Insert(0, new ListItem(Resources.Resource.Selectone, "-1"));

            drpCategory_SelectedIndexChanged(null, null);
            lblRegProvince.Text = Resources.Resource.Province;
            lblRegCity.Text = Resources.Resource.City;
            BindProvince();
            BindDrp();
        }
        BindRepeater(false, false, true);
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
    private void BindDrp()
    {
        DataTable dt = Portal.TbPublic.SelectAllValueMultiLanguage(null, null, new object[] { "Keyword", "ProductSort", "AllValue1", 20 });
        drpSortType.DataSource = dt;
        drpSortType.DataTextField = "PName";
        drpSortType.DataValueField = "Value";
        drpSortType.DataBind();

        ListItem lstRemove = drpSortType.Items.FindByValue("6");
        drpSortType.Items.Remove(lstRemove);
        drpSortType.SelectedValue = "4";
    }
    protected void ReloadList()
    {
        ViewState["Search"] = mdAdvSearchParam.SearchParams;
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
    }
    protected override bool OnBubbleEvent(object source, EventArgs args)
    {
        CommandEventArgs e = (CommandEventArgs)args;

        if (e != null)
        {
            //Go to Next Page
            if (string.Equals(e.CommandName, "MoveNext", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
            //Go to Previous Page
            else if (string.Equals(e.CommandName, "MovePrev", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
            //Go to First Page
            else if (string.Equals(e.CommandName, "MoveFirst", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
            //Go to Last Page
            else if (string.Equals(e.CommandName, "MoveLast", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
            //Go to Page Number ...
            else if (string.Equals(e.CommandName, "GoToPage", StringComparison.OrdinalIgnoreCase))
            {
                BindRepeater();
            }
        }
        return base.OnBubbleEvent(source, e);
    }
    private void BindRepeater(Boolean Urgent = false, Boolean HasImage = false, Boolean IsPostBack = false)
    {
        Plc_Advertise.Controls.Clear();
        int? Id = null;
        if (drpCategory.SelectedItem != null && drpCategory.SelectedItem.Value != "-1")
        {
            Id = Convert.ToInt32(drpCategory.SelectedItem.Value);
            mdAdvSearchParam.Visible = true;
            mdAdvSearchParam.CategoryId = Convert.ToInt32(Id);
        }
        else
        {
            mdAdvSearchParam.Visible = false;
        }

        int totalPages = 0;
        DataTable dt = new DataTable();
        int? UserID = Function.GetNotNullIntegerValue(Request["Id"]);
        totalPages = Advertisment.GetSortTypeCount(Id, Convert.ToInt16(drpSortType.SelectedValue), Function.GetNullString(ViewState["Search"]),
            Function.GetIntegerValue(ViewState["Count"]), UserID, Urgent, HasImage, Convert.ToInt32(drpProvince.SelectedItem.Value),
            Convert.ToInt32(drpCity.SelectedItem.Value), Convert.ToInt32(drpRegion.SelectedItem.Value), null);
        if (totalPages != 0)
        {
            Module_Advertise mdAdv = (Module_Advertise)Page.LoadControl("~/Module/Advertise.ascx");
            mdAdv.CategoryId = Id;
            mdAdv.Start = ((PagingControl1.CurrentPage * PagingControl1.PageSize) - PagingControl1.PageSize);
            mdAdv.Type = Convert.ToInt16(drpSortType.SelectedValue);
            mdAdv.Sort = Convert.ToInt16(drpSort.SelectedValue);
            mdAdv.Urgent = Urgent;
            mdAdv.HasImage = HasImage;
            mdAdv.Search = Function.GetNullString(ViewState["Search"]);
            mdAdv.CountSearch = Function.GetIntegerValue(ViewState["Count"]);
            mdAdv.count = PagingControl1.PageSize;
            mdAdv.ShowCompare = true;
            mdAdv.sUserId = UserID;
            mdAdv.AdminMode = true;
            mdAdv.ProvinceId = Convert.ToInt32(drpProvince.SelectedItem.Value);
            mdAdv.CityId = Convert.ToInt32(drpCity.SelectedItem.Value);
            mdAdv.RegionId = Convert.ToInt32(drpRegion.SelectedItem.Value);
            mdAdv.DataBind();

            Plc_Advertise.Controls.Add(mdAdv);

            lblmsg.Visible = false;
            PagingControl1.TotalRecordsCount = totalPages;
            PagingControl1.BuildPages();
        }
        else
        {
            lblmsg.Visible = true;
            lblmsg.Text = Resources.Resource.NotFindAdvertise;
            PagingControl1.Visible = false;
        }

        UpdatePanel.Update();
    }
    protected void btnUrgent_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        if (btn.CommandArgument == "Checked")
        {
            ViewState["Urgent"] = false;
            btn.CommandArgument = "UnChecked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "UnChecked");
            BindRepeater(false, (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
        }
        else
        {
            ViewState["Urgent"] = true;
            btn.CommandArgument = "Checked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "Checked");
            BindRepeater(true, (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
        }
    }
    protected void HasImage_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        if (btn.CommandArgument == "Checked")
        {
            ViewState["HasImage"] = false;
            BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), false);
            btn.CommandArgument = "UnChecked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "UnChecked");
        }
        else
        {
            ViewState["HasImage"] = true;
            BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), true);
            btn.CommandArgument = "Checked";
            btn.Attributes.Remove("Class");
            btn.Attributes.Add("Class", "Checked");
        }
    }
    protected void drp_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
    }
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
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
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
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
    }
    protected void drpRegion_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindRepeater((ViewState["Urgent"] == null ? false : Convert.ToBoolean(ViewState["Urgent"])), (ViewState["HasImage"] == null ? false : Convert.ToBoolean(ViewState["HasImage"])));
    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpCategory.SelectedItem.Value != "-1")
        {
            mdAdvSearchParam.Visible = true;
            mdAdvSearchParam.CategoryId = Convert.ToInt32(drpCategory.SelectedItem.Value);
        }
        else
        {
            mdAdvSearchParam.Visible = false;
        }
    }
}