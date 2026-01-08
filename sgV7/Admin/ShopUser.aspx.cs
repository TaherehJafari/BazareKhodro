using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;

public partial class Admin_ShopUserAdd : System.Web.UI.Page
{
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        if (Money.IndexOf("-") != -1)
        {
            Money = Money.Substring(Money.IndexOf("-") + 1, Money.Length - 1);
        }
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        DataTable dtPrice = TbPublic.SelectAll(null, null, new object[] { "Keyword", "Price", "Value1", "True" });
        Value += dtPrice.Rows[0]["Name"].ToString();
        return Value;

    }
    #endregion splitMoney
    public bool ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            return false;
        }
        else
            return true;
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (!ChecKUser())
            return;
        this.MasterPageFile = Session["Theme"].ToString();
    }
    public void BindIntroductionMethod()
    {
        try
        {

            DataTable IntroductionMehthod = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "IntroductionMehthod" });
            if (IntroductionMehthod.Rows.Count > 0)
            {
                drpIntroductionMehthod.DataSource = IntroductionMehthod;
                drpIntroductionMehthod.DataTextField = "Name";
                drpIntroductionMehthod.DataValueField = "Value";
                drpIntroductionMehthod.DataBind();
                drpIntroductionMehthod.Items.Insert(0, new ListItem("انتخاب کنید", ""));
            }
          

        }
        catch { }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 57))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 57);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                }
            }
            Bindgrid(false);
            BindIntroductionMethod();
        }
    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdShopUser.PageSize = e.CurrentPageSize;
        grdShopUser.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
    public void Bindgrid(bool Paging=true)
    {
        int totalPages = ShopUser.GetCount(new object[] { "Name", Function.GetNullString(txtName.Text), "LastName", Function.GetNullString(txtLastName.Text), "UserName", Function.GetNullString(txtUserName.Text), "Tell", Function.GetNullString(txtTell.Text), "Id", Function.GetNullString(Request.QueryString["Id"]), "IntroductionMethod",Function.GetIntegerValue(drpIntroductionMehthod.SelectedValue) });

        int Start = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize) - grdShopUser.PageSize;
        int End = ((grdShopUser.PageIndex == 0 ? 1 : grdShopUser.PageIndex) * grdShopUser.PageSize);
        int Pages = totalPages % grdShopUser.PageSize == 0 ? totalPages / grdShopUser.PageSize : totalPages / grdShopUser.PageSize + 1;
        custPager.TotalPages = Pages;
        grdShopUser.DataSource = ShopUser.SelectAll(Start + 1, End, new object[] { "Name", Function.GetNullString(txtName.Text), "LastName", Function.GetNullString(txtLastName.Text), "UserName", Function.GetNullString(txtUserName.Text), "Tell", Function.GetNullString(txtTell.Text), "Id", Function.GetNullString(Request.QueryString["Id"]),"IntroductionMethod",Function.GetIntegerValue(drpIntroductionMehthod.SelectedValue) });
        grdShopUser.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtName.Text = "";
        txtLastName.Text = "";
        txtUserName.Text = "";
        txtTell.Text = "";
        Bindgrid();
    }
    protected void grdShopUser_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdShopUser.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    #region Opretion
    protected void grdShopUser_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            byte TypeProject = byte.Parse(ConfigurationManager.AppSettings["Type"].ToString());
            for (int i = 0; i < grdShopUser.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdShopUser.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    ShopUser.DeleteRow(Convert.ToInt32(grdShopUser.DataKeys[i].Values[0]), new object[] { "ProjectType", TypeProject });
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "UserAdvertises")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "AdvertiseSuggestion.aspx"), true);
        }
        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ShopUserAdd.aspx"), true);
        }
        if (e.CommandName == "ShowForm")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder('{0}','{1}','{2}')", grdShopUser.DataKeys[row.RowIndex].Values[1], grdShopUser.DataKeys[row.RowIndex].Values[2], grdShopUser.DataKeys[row.RowIndex].Values[3]), true);
        }
        if (e.CommandName == "TransactionRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ShopUserTransaction.aspx"), true);
        }
        if (e.CommandName == "Reagents")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ShopUserReagents.aspx"), true);
        }
        if (e.CommandName == "sendTicket")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "TicketAdd.aspx"), true);
        }
        if (e.CommandName == "loginUserPanel")
        {
            Session["UserId"] = e.CommandArgument;
            string Url = HttpContext.Current.Request.Url.ToString();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPage('{0}')", Url.Replace("Admin/ShopUser.aspx", "Default.aspx")), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            byte TypeProject =byte.Parse(ConfigurationManager.AppSettings["Type"].ToString());
            DataRow Dr_Delete = ShopUser.DeleteRow(Convert.ToInt32(grdShopUser.DataKeys[row.RowIndex].Values[0]),new object[] {"ProjectType",TypeProject });
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = Dr_Delete[1].ToString();
                else
                    Bindgrid();
            }
            else
                Message =  Dr_Delete[1].ToString();

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
}