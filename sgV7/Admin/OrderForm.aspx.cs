using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
public partial class Admin_OrderForm : System.Web.UI.Page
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
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (!ChecKUser())
            return;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 72))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 72);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }

            }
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
        grdOrderForm.PageSize = e.CurrentPageSize;
        grdOrderForm.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = OrderForm.GetCount(new object[] {  "Title", Function.GetNullString(txtTitle.Text), });

        int Start = ((grdOrderForm.PageIndex == 0 ? 1 : grdOrderForm.PageIndex) * grdOrderForm.PageSize) - grdOrderForm.PageSize;
        int End = ((grdOrderForm.PageIndex == 0 ? 1 : grdOrderForm.PageIndex) * grdOrderForm.PageSize);
        int Pages = totalPages % grdOrderForm.PageSize == 0 ? totalPages / grdOrderForm.PageSize : totalPages / grdOrderForm.PageSize + 1;
        custPager.TotalPages = Pages;
        grdOrderForm.DataSource = OrderForm.SelectAll(Start + 1, End, new object[] {  "Title", Function.GetNullString(txtTitle.Text), });
        grdOrderForm.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }
    protected void grdOrderForm_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdOrderForm.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdOrderForm_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdOrderForm.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdOrderForm.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    OrderForm.DeleteRow(Convert.ToInt32(grdOrderForm.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "OrderFormAdd.aspx"), true);
        }

        if (e.CommandName == "OrderList")
        {
            Response.Redirect("~/admin/OrderFormList.aspx?Id=" + e.CommandArgument);
        }

        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = OrderForm.DeleteRow(Convert.ToInt32(grdOrderForm.DataKeys[row.RowIndex].Values[0]));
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
    protected void rdPostPosition_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdOrderForm_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hf = (HyperLink)e.Row.FindControl("hfUrl");

            hf.Text = (Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http://") ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/FormOrder.aspx?IdParent=" + grdOrderForm.DataKeys[e.Row.RowIndex].Values[0]) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/FormOrder.aspx?IdParent=" + grdOrderForm.DataKeys[e.Row.RowIndex].Values[0])).ToString().TrimEnd().TrimStart();
            hf.NavigateUrl = hf.Text;
        }
    }
}