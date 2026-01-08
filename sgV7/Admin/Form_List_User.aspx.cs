using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Web;
using System.Configuration;

public partial class Form_List_User : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 80))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 80);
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

      
            drpStatus.DataSource = TbPublic.SelectAll(null, null, null, null, "TypePaymentorder", true);
            drpStatus.DataTextField = "Name";
            drpStatus.DataValueField = "Value";
            drpStatus.DataBind();
            drpStatus.Items.Insert(0, new ListItem("انتخاب کنید", null));



        drpuser.DataSource = ShopUser.SelectAll(null, null, null);
        //drpuser.DataTextField = "username";
        // drpuser.DataValueField = "Id";
        drpuser.TextField = "UserName";
        drpuser.ValueField = "Id";
        drpuser.DataBind();
        drpuser.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

        drpMobile.DataSource = Form_TypeSend.GetMobileForSearch();
        drpMobile.TextField = "TextValue";
        drpMobile.ValueField = "TextValue";
        drpMobile.DataBind();
        drpMobile.Items.Insert(0, new ListEditItem("انتخاب کنید", null));

       


        drpTypeSend.DataSource = Form_TypeSend.SelectAll(null,null,null);
        drpTypeSend.DataTextField = "Title";
        drpTypeSend.DataValueField = "Id";


        drpTypeSend.DataBind();
        drpTypeSend.Items.Insert(0, new ListItem("انتخاب کنید", null));
    }


    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdListInfo.PageSize = e.CurrentPageSize;
        grdListInfo.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = FormBuilderInfo.GetCount(Function.GetIntegerValue(drpForm.SelectedValue), null, Function.GetIntegerValue(drpStatus.SelectedValue), Function.GetIntegerValue(drpuser.Value), null, Function.GetIntegerValue(drpTypeSend.SelectedValue), drpMobile.Value==null?null: drpMobile.Value.ToString());

        int Start = ((grdListInfo.PageIndex == 0 ? 1 : grdListInfo.PageIndex) * grdListInfo.PageSize) - grdListInfo.PageSize;
        int End = ((grdListInfo.PageIndex == 0 ? 1 : grdListInfo.PageIndex) * grdListInfo.PageSize);
        int Pages = totalPages % grdListInfo.PageSize == 0 ? totalPages / grdListInfo.PageSize : totalPages / grdListInfo.PageSize + 1;
        custPager.TotalPages = Pages;
        DataTable dt= FormBuilderInfo.SelectUserInfo(Function.GetIntegerValue(drpForm.SelectedValue), Start, End, Function.GetIntegerValue(drpStatus.SelectedValue), Function.GetIntegerValue(drpuser.Value), Function.GetIntegerValue(drpTypeSend.SelectedValue), drpMobile.Value == null ? null : drpMobile.Value.ToString());
        grdListInfo.DataSource = dt;
        grdListInfo.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
      
        drpForm.SelectedValue = null;
        drpuser.Value = null;
        drpMobile.Value = null;
        drpTypeSend.SelectedValue = null;
        drpStatus.SelectedValue = null;
        Bindgrid();
    }
    protected void grdFormBuilderInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdListInfo.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    #region Opretion
    protected void grdFormBuilderInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            byte TypeProject = byte.Parse(ConfigurationManager.AppSettings["Type"].ToString());
            for (int i = 0; i < grdListInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdListInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    FormBuilderInfo.DeleteRow(Convert.ToInt32(grdListInfo.DataKeys[i].Values[0]), new object[] { "ProjectType", TypeProject });
                }
            }
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
       else if (e.CommandName == "FormPrice")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPrice('{0}','{1}','{2}')", grdListInfo.DataKeys[row.RowIndex].Values[2], grdListInfo.DataKeys[row.RowIndex].Values[0], grdListInfo.DataKeys[row.RowIndex].Values[1]), true);
        }
       else if (e.CommandName == "EditRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenOrder('{0}','{1}','{2}')", e.CommandArgument, grdListInfo.DataKeys[row.RowIndex].Values[1], grdListInfo.DataKeys[row.RowIndex].Values[2]), true);
        }
        else if (e.CommandName == "QuestionInfo")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenQuestion('{0}','{1}')", e.CommandArgument.ToString(), grdListInfo.DataKeys[row.RowIndex].Values[2]), true);

        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            byte TypeProject = byte.Parse(ConfigurationManager.AppSettings["Type"].ToString());
            DataRow Dr_Delete = FormBuilderInfo.DeleteRow(Convert.ToInt32(grdListInfo.DataKeys[row.RowIndex].Values[0]), new object[] { "ProjectType", TypeProject });
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = Dr_Delete[1].ToString();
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