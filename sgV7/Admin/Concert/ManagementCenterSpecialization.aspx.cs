using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_ManagementCenterSpecialization : System.Web.UI.Page
{
   
    private static int pageindex = 0;
    protected void Page_PreInit(object sender, EventArgs e)
    {

        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
      
            Response.Redirect("~/Admin/Login.aspx");
       
    }
    protected void txtEventDes_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = false;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        if (Request.QueryString["HallId"] == null)
            Response.Redirect("HallManage.aspx");

       if (!IsPostBack)
        {
            hfId.Value ="0";
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 157))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 157);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                 

                }
            }
           
            pnlMain.GroupingText = " مدیریت تخصص های موجود در " + Request.QueryString["Name"];
            btnAdd.OnClientClick = "OpenAddSpecialty('0','" + Request.QueryString["HallId"] + "')";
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
    protected bool CheckEnable(int ButtonId,bool CheckForSysAdmin)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
        {
            if (CheckForSysAdmin)
                return true;
            else
                return false;
        }
        else
          return  true;
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = 0;
        
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            totalPages = HallSpecialty.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "UserId", Int32.Parse(Session["Admin"].ToString()), "HallId", Function.GetNullString(Request.QueryString["HallId"]) });
        else
            totalPages = HallSpecialty.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), "HallId", Function.GetNullString(Request.QueryString["HallId"]) });

        int Start = ((grdSpecialty.PageIndex == 0 ? 1 : grdSpecialty.PageIndex) * grdSpecialty.PageSize) - grdSpecialty.PageSize;
        int End = grdSpecialty.PageSize;
        int Pages = totalPages % grdSpecialty.PageSize == 0 ? totalPages / grdSpecialty.PageSize : totalPages / grdSpecialty.PageSize + 1;
        custPager.TotalPages = Pages;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            grdSpecialty.DataSource = HallSpecialty.SelectAll(Start, End, new object[] { "Title", Function.GetNullString(txtTitle.Text),"HallId", Function.GetNullString(Request.QueryString["HallId"]), "UserId", Int32.Parse(Session["Admin"].ToString()) });
        else
            grdSpecialty.DataSource = HallSpecialty.SelectAll(Start, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), "HallId", Function.GetNullString(Request.QueryString["HallId"]) });


        grdSpecialty.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }
        UpdatePanel.Update();
       
    }
    
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdSpecialty.PageSize = e.CurrentPageSize;
        grdSpecialty.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    #region Opretion
    protected void grdSpecialty_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";

        if ((e.CommandName == "EditRow") || (e.CommandName == "EditRow2"))
        {

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddSpecialty('{0}','{1}')", e.CommandArgument, Request.QueryString["HallId"]), true);

        }
        else if (e.CommandName == "DeleteRow")
        {

            DataRow Dr_Delete = HallSpecialty.DeleteRow(Convert.ToInt32(e.CommandArgument.ToString()));

            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();
                Bindgrid();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            }
        }
    }
        #endregion

   protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
   

   

  
    protected void grdSpecialty_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSpecialty.PageIndex = e.NewPageIndex;
        Bindgrid();
    }

    protected void rpSelect_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}