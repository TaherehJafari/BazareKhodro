using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_ProductOrder : System.Web.UI.Page
{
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

    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;

    }
    #endregion splitMoney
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 44))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 44);
                    ViewState.Add("Permission", dtpermisson);
                }
            }
            #region Bind Payment

            DataTable dt = Portal.TbPublic.SelectAll(null,null,null,null,"TypePaymentorder",true);
            drpStatus.DataSource = dt;
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";
            drpStatus.DataBind();
            drpStatus.Items.Insert(0, new ListItem("لیست تمام وضعیت ها", ""));
            //drpStatus.SelectedValue = "0";
            #endregion Bind Payment
            
            Bindgrid(false);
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
        grdProductOrder.PageSize = e.CurrentPageSize;
        grdProductOrder.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public static string ConvertToMiladi(string date)
    {
        if (date != "")
        {
            PersianCalendar _Per = new PersianCalendar();
            string[] sp_date = date.Split('/');
            //string[] sp_time = time.Split(':');
            DateTime DtSched = _Per.ToDateTime(Convert.ToInt32(sp_date[0]), Convert.ToInt32(sp_date[1])
                , Convert.ToInt32(sp_date[2]), 0, 0, 0, 0);
            if (date.Equals(null) == true)
                return null;
            else
                return DtSched.Date.ToShortDateString();
        }
        else
            return null;
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = ProductOrder.GetCount(PublicMethod.ConvertToMiladi(txtSendDate.Text), Function.GetNullString(txtTrackingCode.Text), Function.GetNullString(txtUserName.Text), Function.GetInteger16Value(drpStatus.SelectedValue));

        int Start = ((grdProductOrder.PageIndex == 0 ? 1 : grdProductOrder.PageIndex) * grdProductOrder.PageSize) - grdProductOrder.PageSize;
        int End = ((grdProductOrder.PageIndex == 0 ? 1 : grdProductOrder.PageIndex) * grdProductOrder.PageSize);
        int Pages = totalPages % grdProductOrder.PageSize == 0 ? totalPages / grdProductOrder.PageSize : totalPages / grdProductOrder.PageSize + 1;
        custPager.TotalPages = Pages;
        grdProductOrder.DataSource = ProductOrder.SelectAll(Start , End,PublicMethod.ConvertToMiladi(txtSendDate.Text),Function.GetNullString(txtTrackingCode.Text),Function.GetNullString(txtUserName.Text),Function.GetInteger16Value(drpStatus.SelectedValue));
        grdProductOrder.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");          
            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtSendDate.Text = "";
        Bindgrid();
    }
    protected void grdProductOrder_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdProductOrder.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    #region Opretion
    protected void grdProductOrder_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdProductOrder.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdProductOrder.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    ProductOrder.DeleteRow(Convert.ToInt32(grdProductOrder.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "Factor")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenFactor('{0}')", e.CommandArgument), true);
        }
        if (e.CommandName == "Order")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder('{0}')", e.CommandArgument), true);
        }
        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ProductOrderAdd.aspx"), true);
        }

        if (e.CommandName == "OrdeLine")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder('{0}')", e.CommandArgument), true);
        }
        if (e.CommandName == "Customer")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenCustomer('{0}')", e.CommandArgument), true);
        }

        if (e.CommandName == "PaymentOrder")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPayment('{0}')", e.CommandArgument), true);
        }
        if (e.CommandName == "Factor")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenFactor('{0}')", e.CommandArgument), true);
        }

        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = ProductOrder.DeleteRow(Convert.ToInt32(grdProductOrder.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                    Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdProductOrder_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (Convert.ToBoolean(grdProductOrder.DataKeys[e.Row.RowIndex][1]) == false)
            {
                e.Row.Style.Add("background-color", "#E9BACD");
            }
        }
    }
}