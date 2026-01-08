using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdvPriceList : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("Login.aspx", true);
    }
    protected void Page_PreInit(object sender, EventArgs e) 
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        ChecKUser();
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 133))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 133);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                }
            }
            ddlAdvType.DataSource = AdvType.SelectAll();
            ddlAdvType.DataTextField = "TypeName";
            ddlAdvType.DataValueField = "Id";
            ddlAdvType.DataBind();
            ddlAdvType.Items.Insert(0, new ListItem("همه موارد", "-1"));

            ddlDuration.DataSource = AdvTimeSpan.SelectAll();
            ddlDuration.DataTextField = "Title";
            ddlDuration.DataValueField = "Id";
            ddlDuration.DataBind();
            ddlDuration.Items.Insert(0, new ListItem("همه موارد", "-1"));

            Bindgrid();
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
    public void Bindgrid()
    {
        grdPriceList.DataSource = advPriceType.SelectAll(new object[] { "ATypeId", ddlAdvType.SelectedItem.Value, "TimeSpanId", ddlDuration.SelectedItem.Value });
        grdPriceList.DataBind();
        UpdatePanel.Update();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        ddlAdvType.SelectedIndex = 0;
        ddlDuration.SelectedIndex = 0;
        Bindgrid();
    }

    protected void grdPriceList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdPriceList.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdPriceList.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    advPriceType.Delete(Convert.ToInt32(grdPriceList.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}','{1}')", e.CommandArgument, "AdvPriceAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataTable Dr_Delete = advPriceType.Delete(Convert.ToInt32(grdPriceList.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete.Rows[0]["Valid"]))
                    Message = "خطا : حذف انجام نشد";
                else
                    Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }

    protected void grdPriceList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdPriceList.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
}