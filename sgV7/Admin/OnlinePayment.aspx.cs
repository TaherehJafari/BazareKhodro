using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_OnlinePayment : System.Web.UI.Page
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

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);

        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 41))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 41);
                    ViewState.Add("Permission", dtpermisson);
                    btnCreate.Visible = Check(51);

                }
            }
            #region Bind Payment

            DataTable dt = Portal.TbPublic.SelectAll(null, null, null, null, "TypePaymentorder", true);
            drpStatus.DataSource = dt;
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";
            drpStatus.DataBind();
            drpStatus.Items.Insert(0, new ListItem("لیست تمام وضعیت ها", ""));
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
        grdOnlinePayment.PageSize = e.CurrentPageSize;
        grdOnlinePayment.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {

        int totalPages = OnlinePayments.GetCount(Function.GetInteger16Value(drpStatus.SelectedValue), Function.GetNullString(txtUserName.Text),Function.GetNullString(txtStartSendDate.Text),Function.GetNullString(txtEndDate.Text) ,Function.GetNullString(txtTrackingCode.Text));

        int Start = ((grdOnlinePayment.PageIndex == 0 ? 1 : grdOnlinePayment.PageIndex) * grdOnlinePayment.PageSize) - grdOnlinePayment.PageSize;
        int End = ((grdOnlinePayment.PageIndex == 0 ? 1 : grdOnlinePayment.PageIndex) * grdOnlinePayment.PageSize);
        int Pages = totalPages % grdOnlinePayment.PageSize == 0 ? totalPages / grdOnlinePayment.PageSize : totalPages / grdOnlinePayment.PageSize + 1;
        custPager.TotalPages = Pages;
        grdOnlinePayment.DataSource = OnlinePayments.SelectAll(Start + 1, End, Function.GetInteger16Value(drpStatus.SelectedValue), Function.GetNullString(txtUserName.Text) ,Function.GetNullString(txtStartSendDate.Text),Function.GetNullString(txtEndDate.Text), Function.GetNullString(txtTrackingCode.Text));
        grdOnlinePayment.DataBind();

     lblSumPrice.Text= OnlinePayments.SumPrice(Function.GetInteger16Value(drpStatus.SelectedValue), Function.GetNullString(txtUserName.Text), Function.GetNullString(txtStartSendDate.Text), Function.GetNullString(txtEndDate.Text), Function.GetNullString(txtTrackingCode.Text));
     DataTable dtPrice = TbPublic.SelectAll(null, null, new object[] { "Keyword", "Price", "Value1", "True" });
     lblTypePrice.Text = dtPrice.Rows[0]["Name"].ToString();


        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdOnlinePayment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdOnlinePayment.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    #region Opretion
    protected void grdProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdOnlinePayment.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdOnlinePayment.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    OnlinePayments.DeleteRow(Convert.ToInt32(grdOnlinePayment.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "Order")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder('{0}')", e.CommandArgument), true);
        }
       
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = OnlinePayments.DeleteRow(Convert.ToInt32(grdOnlinePayment.DataKeys[row.RowIndex].Values[0]));
            string Message = "";
       Bindgrid();
         
   ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);



        }

         
        
    }
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }



    protected void btnCreate_Click(object sender, EventArgs e)
    {
        string adress = "/OnlinePayment.aspx?pr=" + txtPrice.Text + "&des=" + txtDescription.Text;

        hfLink.NavigateUrl = (Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") ? (Request.Url.GetLeftPart(UriPartial.Authority) + adress) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + adress));
        hfLink.Text = hfLink.NavigateUrl;
    }
}