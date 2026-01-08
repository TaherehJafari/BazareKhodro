using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_OrderFormList : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 73))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 73);
                    ViewState.Add("Permission", dtpermisson);

                }
            }
            BindDrop();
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
    private void BindDrop()
    {
        if(Request["stat"] != null)
        {
          drpForm.Visible=true;
          drpStatus.Visible=false;
          DataTable dtForm = OrderForm.SelectList(new object[] {});
          drpForm.DataSource = dtForm;
          drpForm.DataTextField = "Title";
          drpForm.DataValueField = "Id";
          drpForm.DataBind();
          drpForm.Items.Insert(0, new ListItem("انتخاب کنید", ""));

        }
        else if(Request["Id"] != null)
        {
            drpForm.Visible = false;
            drpStatus.Visible = true;
            DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "OrderFormStatus" });
            drpStatus.DataSource = dt;
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";
            drpStatus.DataBind();
            drpStatus.Items.Insert(0, new ListItem("انتخاب کنید",""));
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdOrderForm.PageSize = e.CurrentPageSize;
        grdOrderForm.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        string status = Request["stat"]!=null? Function.GetNullString(Request["stat"]): Function.GetNullString(drpStatus.SelectedValue) ;
        string FormId = Request["Id"] != null ? Function.GetNullString(Request["Id"]) : Function.GetNullString(drpForm.SelectedValue);


        int totalPages = OrderFormResualt.GetCount(new object[] { "FacNum", Function.GetNullString(txtFacNum.Text), "PayNum", Function.GetNullString(txtPayNum.Text), "Status", status, "Id", FormId });

        int Start = ((grdOrderForm.PageIndex == 0 ? 1 : grdOrderForm.PageIndex) * grdOrderForm.PageSize) - grdOrderForm.PageSize;
        int End = ((grdOrderForm.PageIndex == 0 ? 1 : grdOrderForm.PageIndex) * grdOrderForm.PageSize);
        int Pages = totalPages % grdOrderForm.PageSize == 0 ? totalPages / grdOrderForm.PageSize : totalPages / grdOrderForm.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt = OrderFormResualt.SelectAll(Start + 1, End, new object[] { "FacNum", Function.GetNullString(txtFacNum.Text), "PayNum", Function.GetNullString(txtPayNum.Text), "Status", status, "Id", FormId });
        grdOrderForm.DataSource = dt;
        grdOrderForm.DataBind();
        if (Request["Id"] != null)
        {
            dt = OrderForm.SelectRow(Convert.ToInt32(Function.GetNullString(Request["Id"])));
            Panel3.GroupingText +=  dt.Rows[0]["Title"];
        }
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtFacNum.Text = "";
        txtPayNum.Text = "";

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
                    OrderFormResualt.DeleteRow(Convert.ToInt32(grdOrderForm.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "OrderFormListEdit.aspx"), true);
        }

        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = OrderFormResualt.DeleteRow(Convert.ToInt32(grdOrderForm.DataKeys[row.RowIndex].Values[0]));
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
}