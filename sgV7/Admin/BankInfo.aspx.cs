using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_BankInfo : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 37))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 37);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3); ;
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
        grdBankInfo.PageSize = e.CurrentPageSize;
        grdBankInfo.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = BankInfo.GetCount(new object[] {"BankId", Function.GetNullString(txtBankId.Text) , });

        int Start = ((grdBankInfo.PageIndex == 0 ? 1 : grdBankInfo.PageIndex) * grdBankInfo.PageSize) - grdBankInfo.PageSize;
        int End = ((grdBankInfo.PageIndex == 0 ? 1 : grdBankInfo.PageIndex) * grdBankInfo.PageSize);
        int Pages = totalPages % grdBankInfo.PageSize == 0 ? totalPages / grdBankInfo.PageSize : totalPages / grdBankInfo.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdBankInfo.DataSource = BankInfo.SelectAll(Start + 1, End, new object[] {"BankId", Function.GetNullString(txtBankId.Text) ,  });
        grdBankInfo.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
   txtBankId.Text = "";
        Bindgrid();
    }
    protected void grdBankInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBankInfo.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdBankInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdBankInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdBankInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    BankInfo.DeleteRow(Convert.ToInt32(grdBankInfo.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "BankInfoAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = BankInfo.DeleteRow(Convert.ToInt32(grdBankInfo.DataKeys[row.RowIndex].Values[0]));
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
}