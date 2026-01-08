using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Transfer : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 48))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 48);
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
        grdTransfer.PageSize = e.CurrentPageSize;
        grdTransfer.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Transfer.GetCount(new object[] {  "Title", Function.GetNullString(txtTitle.Text), });

        int Start = ((grdTransfer.PageIndex == 0 ? 1 : grdTransfer.PageIndex) * grdTransfer.PageSize) - grdTransfer.PageSize;
        int End = ((grdTransfer.PageIndex == 0 ? 1 : grdTransfer.PageIndex) * grdTransfer.PageSize);
        int Pages = totalPages % grdTransfer.PageSize == 0 ? totalPages / grdTransfer.PageSize : totalPages / grdTransfer.PageSize + 1;
        custPager.TotalPages = Pages;
        grdTransfer.DataSource = Transfer.SelectAll(Start + 1, End, new object[] {  "Title", Function.GetNullString(txtTitle.Text), });
        grdTransfer.DataBind();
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
    protected void grdTransfer_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdTransfer.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdTransfer_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdTransfer.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdTransfer.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Transfer.DeleteRow(Convert.ToInt32(grdTransfer.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "TransferAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            string Message = "";
            DataRow Dr_Delete = Transfer.DeleteRow(Convert.ToInt32(grdTransfer.DataKeys[row.RowIndex].Values[0]));
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                {
                    if (!string.IsNullOrEmpty(Dr_Delete[1].ToString()))
                        Message = Dr_Delete[1].ToString();
                    else
                       Message = "خطا : حذف انجام نشد"; 
                }
                else
                {
                    Message = "عملیات با موفقیت انجام شد";
                    Bindgrid();
                }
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