using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class ListMelkRequest : System.Web.UI.Page
{
    //----------------------------لیست ملک هایی که شخص درخواست داده تا در سایت پیدا کند----------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"]!= null)
            {
                BindGrid();
            }
        }
    }
    public void BindGrid()
    {
        
        int totalPages =Portal.MelkRequest.GetCount(new object[] { "UserId",Convert.ToInt32(Session["UserId"].ToString()) });


        grdMelk.DataSource =Portal.MelkRequest.SelectAll(null, null, new object[] { "UserId", Convert.ToInt32(Session["UserId"].ToString()) });
        grdMelk.DataBind();
      
    }
    protected void grdMelk_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdMelk.PageIndex = e.NewPageIndex;
        BindGrid();
    }


    #region Opretion
    protected void grdMelk_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdMelk.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdMelk.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                   Portal.MelkRequest.DeleteRow(Convert.ToInt32(grdMelk.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            BindGrid();
        }


        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Portal.MelkRequest.DeleteRow(Convert.ToInt32(grdMelk.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                    BindGrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
        if (e.CommandName == "EditStatus")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("openStatus('{0}')", e.CommandArgument), true);
        }
    }
    #endregion
}