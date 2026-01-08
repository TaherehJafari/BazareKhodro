using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FormBuilder : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 79))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 79);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                }
            }
            Bindgrid(false);


            drpCahngeCategory.DataSource = FormBuilder.SelectAll((bool?) null, null);
            drpCahngeCategory.TextField = "Title";
            drpCahngeCategory.ValueField = "Id";
            drpCahngeCategory.DataBind();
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
        grdOrderForm.PageSize = e.CurrentPageSize;
        grdOrderForm.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = FormBuilder.GetCount(new object[] { "Title", Function.GetNullString(txtTitle.Text), });

        int Start = ((grdOrderForm.PageIndex == 0 ? 1 : grdOrderForm.PageIndex) * grdOrderForm.PageSize) - grdOrderForm.PageSize;
        int End = ((grdOrderForm.PageIndex == 0 ? 1 : grdOrderForm.PageIndex) * grdOrderForm.PageSize);
        int Pages = totalPages % grdOrderForm.PageSize == 0 ? totalPages / grdOrderForm.PageSize : totalPages / grdOrderForm.PageSize + 1;
        custPager.TotalPages = Pages;
        grdOrderForm.DataSource = FormBuilder.SelectAll(Start + 1, End, new object[] { "Title", Function.GetNullString(txtTitle.Text), });
        grdOrderForm.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }
        RegisterPostBackControl();
        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }
    protected void grdOrderForm_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdOrderForm.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdOrderForm_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdOrderForm.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdOrderForm.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    FormBuilder.DeleteRow(Convert.ToInt32(grdOrderForm.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "FormBuilderAdd.aspx"), true);
        }


        if (e.CommandName == "FormPrice")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenPrice('{0}','{1}')", e.CommandArgument, grdOrderForm.DataKeys[row.RowIndex].Values[2].ToString()), true);
        }


        if (e.CommandName == "AddFieldGroup")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "ChangeCategory()", true);
            BtnEditCategory.CommandArgument = e.CommandArgument.ToString();
        }

  


        if (e.CommandName == "Info")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Response.Redirect("~/admin/FormBuilderInfo.aspx?Form=" + e.CommandArgument + "&Type=" + grdOrderForm.DataKeys[row.RowIndex].Values[2].ToString() + "&T=" + grdOrderForm.DataKeys[row.RowIndex].Values[1].ToString());
        }

        if (e.CommandName == "FormFields")
        {
            Response.Redirect("~/admin/FormBuilderFields.aspx?Form=" + e.CommandArgument);
        }

        if (e.CommandName == "FormButton")
        {
             
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            Response.Redirect("~/admin/FormBuilderOutput.aspx?Form=" + e.CommandArgument+"&Type="+ grdOrderForm.DataKeys[row.RowIndex].Values[2].ToString());
        }

        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = FormBuilder.DeleteRow(Convert.ToInt32(grdOrderForm.DataKeys[row.RowIndex].Values[0]));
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
        if (e.CommandName == "ExportToExcel")
        {
            DataTable dt = FormBuilder.ExportToExcel(Int32.Parse(e.CommandArgument.ToString()), null, null);
            if(dt.Rows.Count>0)
            ExportToExcel(dt);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "SuccessSubmit();", true);
        }
    }
    private void RegisterPostBackControl()
    {
        foreach (GridViewRow row in grdOrderForm.Rows)
        {
            ImageButton imgExcel = row.FindControl("imgExcel") as ImageButton;
            ScriptManager.GetCurrent(this).RegisterPostBackControl(imgExcel);
        }
    }


    #endregion
    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            //DataView view = new DataView(dt);
            //DataTable dtQueryTable = view.ToTable(false, new string[] { "FullName", "Mobile" });
            //dtQueryTable.Columns["FullName"].ColumnName = "خریدار ";
            //dtQueryTable.Columns["Mobile"].ColumnName = "شماره موبایل";

            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = dt;
            dgGrid.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "Sheet" + DateTime.Now.Ticks + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            dgGrid.GridLines = GridLines.Both;
            dgGrid.HeaderStyle.Font.Bold = true;
            dgGrid.RenderControl(htmltextwrtter);
            Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
                   "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

            Response.Write(strwritter.ToString());
            Response.End();

        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void rdPostPosition_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdOrderForm_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ImageButton imgExcel = e.Row.FindControl("imgExcel") as ImageButton;
            HiddenField hfHassInfo=(HiddenField)e.Row.FindControl("hfHassInfo");
            if (hfHassInfo.Value == "0")
                imgExcel.Visible = false;
            else
                imgExcel.Visible = true;

            HyperLink hf = (HyperLink)e.Row.FindControl("hfUrl");
            
            hf.Text = (Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http") ? (Request.Url.GetLeftPart(UriPartial.Authority) + "/Form.aspx?IdParent=" + grdOrderForm.DataKeys[e.Row.RowIndex].Values[0]) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) + "/FormOrder.aspx?IdParent=" + grdOrderForm.DataKeys[e.Row.RowIndex].Values[0])).ToString().TrimEnd().TrimStart();
            hf.NavigateUrl = hf.Text;
            if (Convert.ToBoolean(grdOrderForm.DataKeys[e.Row.RowIndex].Values[3].ToString())==false )
            {
                hf.Text = "ابتدا قیمت فرم مشخص شود";
                hf.NavigateUrl = "#";
            }
        }
    }
    protected void BtnEditCategory_Click(object sender, EventArgs e)
    {
        if (drpCahngeCategory.SelectedItem != null)
        {
            FormBuilder.UpdateField(Convert.ToInt32(((Button)sender).CommandArgument), Convert.ToInt32(drpCahngeCategory.SelectedItem.Value));
 
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "CloseChange()", true);
        }

    }
}