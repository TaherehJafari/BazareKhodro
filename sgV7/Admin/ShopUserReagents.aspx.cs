using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_ShopUserReagents : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
                ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            return;
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 57))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 57);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(57))
                        Response.Redirect("NoAccess.aspx");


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
        grdReagents.PageSize = e.CurrentPageSize;
        grdReagents.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Reagent.GetReagentCount(new object[] { "Id", Function.GetNullString(Request.QueryString["Id"]) });

        int Start = ((grdReagents.PageIndex == 0 ? 1 : grdReagents.PageIndex) * grdReagents.PageSize) - grdReagents.PageSize;
        int End = ((grdReagents.PageIndex == 0 ? 1 : grdReagents.PageIndex) * grdReagents.PageSize);
        int Pages = totalPages % grdReagents.PageSize == 0 ? totalPages / grdReagents.PageSize : totalPages / grdReagents.PageSize + 1;
        custPager.TotalPages = Pages;
        grdReagents.DataSource = Reagent.SelectReagentList(Start + 1, End, new object[] { "Id", Function.GetNullString(Request.QueryString["Id"]) });
        grdReagents.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
    }

    
    protected void grdReagents_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdReagents.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdReagents_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Active")
        {
            Reagent.UpdateActive(Convert.ToInt32(e.CommandArgument), true);
            Bindgrid();
        }
        else if (e.CommandName == "Deactive")
        {
            Reagent.UpdateActive(Convert.ToInt32(e.CommandArgument), false);
            Bindgrid();
        }
    }
    #endregion

   

}