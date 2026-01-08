using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;

public partial class Admin_MelkAttributes : System.Web.UI.Page
{
    //-------------------------صفحه خصوصیات ملک ها-----------------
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
            Bindgrid(false);
        }
    }

    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdMelkAttributes.PageSize = e.CurrentPageSize;
        grdMelkAttributes.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = MelkAttributes.GetCount(new object[] {"AssignmentTypeId_fk", Function.GetIntegerValue(txtAssignmentTypeId_fk.Text) , "Area", Function.GetNullString(txtArea.Text) , "NumberBedroomId_fk", Function.GetIntegerValue(txtNumberBedroomId_fk.Text) , "PriceOnemeter", Function.GetNullString(txtPriceOnemeter.Text) , "Pricemortgage", Function.GetNullString(txtPricemortgage.Text) , "PriceRent", Function.GetNullString(txtPriceRent.Text) , });

        int Start = ((grdMelkAttributes.PageIndex == 0 ? 1 : grdMelkAttributes.PageIndex) * grdMelkAttributes.PageSize) - grdMelkAttributes.PageSize;
        int End = ((grdMelkAttributes.PageIndex == 0 ? 1 : grdMelkAttributes.PageIndex) * grdMelkAttributes.PageSize);
        int Pages = totalPages % grdMelkAttributes.PageSize == 0 ? totalPages / grdMelkAttributes.PageSize : totalPages / grdMelkAttributes.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdMelkAttributes.DataSource = MelkAttributes.SelectAll(Start + 1, End, new object[] {"AssignmentTypeId_fk", Function.GetIntegerValue(txtAssignmentTypeId_fk.Text) , "Area", Function.GetNullString(txtArea.Text) , "NumberBedroomId_fk", Function.GetIntegerValue(txtNumberBedroomId_fk.Text) , "PriceOnemeter", Function.GetNullString(txtPriceOnemeter.Text) , "Pricemortgage", Function.GetNullString(txtPricemortgage.Text) , "PriceRent", Function.GetNullString(txtPriceRent.Text) ,  });
        grdMelkAttributes.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
   txtAssignmentTypeId_fk.Text = "";
   txtArea.Text = "";
   txtNumberBedroomId_fk.Text = "";
   txtPriceOnemeter.Text = "";
   txtPricemortgage.Text = "";
   txtPriceRent.Text = "";
        Bindgrid();
    }
    protected void grdMelkAttributes_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdMelkAttributes.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdMelkAttributes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdMelkAttributes.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdMelkAttributes.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    MelkAttributes.DeleteRow(Convert.ToInt32(grdMelkAttributes.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "MelkAttributesAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = MelkAttributes.DeleteRow(Convert.ToInt32(grdMelkAttributes.DataKeys[row.RowIndex].Values[0]));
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