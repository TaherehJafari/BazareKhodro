using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FormBuilderFields : System.Web.UI.Page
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

        //DataTable Dt_Category = Category.SelectField();
        //drpCategory.DataSource = Dt_Category;
        //drpCategory.TextField = "Title";
        //drpCategory.ValueField = "Id";
        //drpCategory.DataBind();
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
        {
            if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 82))
                Response.Redirect("NoAccess.aspx");
            else
            {
                DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 82);
                ViewState.Add("Permission", dtpermisson);
                btnAdd.Visible = Check(3);
                btnDown.Visible = Check(11);
                btnUp.Visible = Check(10);
                imgBtnDelete.Visible = Check(1);
            }
        }

        Bindgrid();
        if (Request.QueryString["Form"] != null)
        {
            btnback.PostBackUrl = "~/Admin/FormBuilder.aspx";
            btnoutput.PostBackUrl = "~/Admin/FormBuilderOutput.aspx?Form=" + Request["Form"];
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
    protected void treeList_HtmlRowPrepared(object sender, TreeListHtmlRowEventArgs e)
    {
        if (e.Level == 2)
        {
            e.Row.Cells[e.Row.Cells.Count - 7].Style.Add("color", "red");
        }
    }

    public void Bindgrid()
    {
        //int? category = null;
        //if (drpCategory.SelectedItem != null)
        //    category = Convert.ToInt32(drpCategory.SelectedItem.Value);
        int? FormId = null;
        if (Request.QueryString["Form"] != null)
            FormId = Convert.ToInt32(Request.QueryString["Form"]);

        treeList.DataSource = FormBuilderFields.SelectAll(Function.GetNullString(txtTitle.Text), FormId);
        treeList.DataBind();

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    //#region Opretion
    //protected void grdProductDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    if (e.CommandName == "DeleteAllRow")
    //    {
    //        for (int i = 0; i < grdProductDetail.Rows.Count; i++)
    //        {
    //            CheckBox ch = (CheckBox)grdProductDetail.Rows[i].FindControl("chbDelete");
    //            if (ch.Checked)
    //            {
    //                ProductDetail.DeleteRow(Convert.ToInt32(grdProductDetail.DataKeys[i].Values[0]));
    //            }
    //        }

    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
    //        Bindgrid();
    //    }

    //    if (e.CommandName == "EditRow")
    //    {
    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ProductDetailAdd.aspx"), true);
    //    }
    //    if (e.CommandName == "ShowRow")
    //    {
    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ProductDetailShow.aspx"), true);
    //    }

    //    if (e.CommandName == "DeleteRow")
    //    {
    //        GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

    //        DataRow Dr_Delete = ProductDetail.DeleteRow(Convert.ToInt32(grdProductDetail.DataKeys[row.RowIndex].Values[0]));
    //        string Message = "عملیات با موفقیت انجام شد";
    //        if (Dr_Delete != null)
    //        {
    //            if (!Convert.ToBoolean(Dr_Delete[0]))
    //                Message = "خطا : حذف انجام نشد";
    //            else
    //                Bindgrid();
    //        }
    //        else
    //            Message = "خطا : حذف انجام نشد";

    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
    //    }
    //}
    //#endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdProduct_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenValue('{0}')", e.CommandArgument), true);

    }

    protected void btnChangeNumber_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {
                int Id = Convert.ToInt32(hfId.Value);
                FormBuilderFields.UpdateNumber(Id, Convert.ToInt16(((System.Web.UI.WebControls.ImageButton)(sender)).CommandName), Convert.ToInt32(Request.QueryString["Form"]));
                Bindgrid();
            }
        }
        catch
        {

        }
    }

    protected void imgBtnDelete_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {
                int Id = Convert.ToInt32(hfId.Value);
                FormBuilderFields.DeleteRow(Id, Convert.ToInt32(Request.QueryString["Form"]));
                Bindgrid();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);

        }
        catch
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);
        }
    }
    protected void btnChangeOrder_Click(object sender, EventArgs e)
    {

        bool repeat = false;
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in treeList.Nodes)
        {
            if (item.Selected)
            {
                repeat = true;

            }
        }

        if (!repeat)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", "هیچ آیتمی برای تغییر ترتیب نمایش انتخاب نشده."), true);
            return;
        }
        else
        {
            repeat = false;
            foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in treeList.Nodes)
            {

                TextBox txtorder = treeList.FindDataCellTemplateControl(item.Key, treeList.Columns["Number"] as TreeListDataColumn, "txtNumber") as TextBox;
                if (item.Selected)
                {
                    foreach (DevExpress.Web.ASPxTreeList.TreeListNode itemchild in treeList.Nodes)
                    {
                        TextBox txtorderchild = treeList.FindDataCellTemplateControl(itemchild.Key, treeList.Columns["Number"] as TreeListDataColumn, "txtNumber") as TextBox;
                        if ((txtorder.Text == txtorderchild.Text) && (item.Key != itemchild.Key))
                        {
                            repeat = true;
                            break;
                        }

                    }
                    if (repeat)
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", "ترتیب نمایش تکراری وارد شده است."), true);
                    }
                    else
                        FormBuilderFields.EditNumber(Int32.Parse(item.Key), Int32.Parse(txtorder.Text));

                }
            }
            //Bindgrid();
            if (!repeat)
                Page.Response.Redirect(Page.Request.Url.ToString(), true);
        }
        //    try
        //    {
        //        if (hfId.Value != "")
        //        {
        //            int Id = Convert.ToInt32(hfId.Value);
        //            FormBuilderFields.ChangeNumber(Id, Convert.ToInt32(Request.QueryString["Form"]));
        //            Bindgrid();
        //            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
        //        }
        //        else
        //            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);

        //    }
        //    catch
        //    {
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);
        //    }
    }




   
}