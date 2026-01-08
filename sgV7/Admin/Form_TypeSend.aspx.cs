using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_Form_TypeSend : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 81))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 81);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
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
    public void BindDrop()
    {

        drpForm.DataSource = FormBuilder.SelectAll(true,null);
        drpForm.DataTextField = "Title";
        drpForm.DataValueField = "Id";
        drpForm.DataBind();
        drpForm.Items.Insert(0, new ListItem("انتخاب کنید"));
    }


    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdForm_TypeSend.PageSize = e.CurrentPageSize;
        grdForm_TypeSend.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = Form_TypeSend.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "FormBuilderId", Function.GetIntegerValue(drpForm.SelectedValue) });

        int Start = ((grdForm_TypeSend.PageIndex == 0 ? 1 : grdForm_TypeSend.PageIndex) * grdForm_TypeSend.PageSize) - grdForm_TypeSend.PageSize;
        int End = ((grdForm_TypeSend.PageIndex == 0 ? 1 : grdForm_TypeSend.PageIndex) * grdForm_TypeSend.PageSize);
        int Pages = totalPages % grdForm_TypeSend.PageSize == 0 ? totalPages / grdForm_TypeSend.PageSize : totalPages / grdForm_TypeSend.PageSize + 1;
        custPager.TotalPages = Pages;
        grdForm_TypeSend.DataSource = Form_TypeSend.SelectAll(Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), "FormBuilderId", Function.GetIntegerValue(drpForm.SelectedValue
            
            
            ) });
        grdForm_TypeSend.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
   txtTitle.Text = "";
   drpForm.SelectedValue = null;
        Bindgrid();
    }
    protected void grdForm_TypeSend_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdForm_TypeSend.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdForm_TypeSend_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdForm_TypeSend.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdForm_TypeSend.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Form_TypeSend.DeleteRow(Convert.ToInt32(grdForm_TypeSend.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "Form_TypeSendAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Form_TypeSend.DeleteRow(Convert.ToInt32(grdForm_TypeSend.DataKeys[row.RowIndex].Values[0]));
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