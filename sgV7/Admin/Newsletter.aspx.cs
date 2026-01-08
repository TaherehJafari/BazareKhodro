using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_NewsletterAdd : System.Web.UI.Page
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
        ChecKUser();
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 14))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 14);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    btnExcelRep.Visible = Check(18);
                    btnSendEmail.Visible = Check(17);
                    btnSendSms.Visible = Check(16);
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
        grdNewsletter.PageSize = e.CurrentPageSize;
        grdNewsletter.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = Newsletter.GetCount(new object[] {"Email", Function.GetNullString(txtEmail.Text) , "Mobile", Function.GetNullString(txtMobile.Text) , });

        int Start = ((grdNewsletter.PageIndex == 0 ? 1 : grdNewsletter.PageIndex) * grdNewsletter.PageSize) - grdNewsletter.PageSize;
        int End = ((grdNewsletter.PageIndex == 0 ? 1 : grdNewsletter.PageIndex) * grdNewsletter.PageSize);
        int Pages = totalPages % grdNewsletter.PageSize == 0 ? totalPages / grdNewsletter.PageSize : totalPages / grdNewsletter.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdNewsletter.DataSource = Newsletter.SelectAll(Start + 1, End, new object[] {"Email", Function.GetNullString(txtEmail.Text) , "Mobile", Function.GetNullString(txtMobile.Text) ,  });
        grdNewsletter.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
   txtEmail.Text = "";
   txtMobile.Text = "";
        Bindgrid();
    }
    protected void grdNewsletter_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdNewsletter.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdNewsletter_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdNewsletter.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdNewsletter.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    Newsletter.DeleteRow(Convert.ToInt32(grdNewsletter.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "NewsletterAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Newsletter.DeleteRow(Convert.ToInt32(grdNewsletter.DataKeys[row.RowIndex].Values[0]));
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

    protected void btnExcelRep_Click(object sender, ImageClickEventArgs e)
    {
        DataTable dt = Newsletter.SelectAll(null, null, new object[] { "Email", Function.GetNullString(txtEmail.Text), "Mobile", Function.GetNullString(txtMobile.Text), });

        if (dt.Rows.Count > 0)
            ExporttoExcel(dt);

    }

    private void ExporttoExcel(DataTable table)
    {

        string attachment = "attachment; filename=Report.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);

        Response.ContentEncoding = System.Text.Encoding.Unicode;
        Response.ContentType = "application/vnd.ms-excel";
        Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());

        StringBuilder excel = new StringBuilder();

        table.Columns.Remove("Id");

        table.Columns["RowNumber"].ColumnName = "ردیف";
        table.Columns["Name"].ColumnName = "نام";
        table.Columns["Email"].ColumnName = "ایمیل";
        table.Columns["Mobile"].ColumnName = "موبایل";

        string tab = "";
        foreach (DataColumn dc in table.Columns)
        {
            excel.Append(tab + dc.ColumnName);
            tab = "\t";
        }

        excel.Append("\n");

        int i;

        foreach (DataRow dr in table.Rows)
        {
            tab = "";
            for (i = 0; i < table.Columns.Count; i++)
            {
                //  Response.Write(tab + dr[i].ToString());
                excel.Append(tab + dr[i].ToString());
                tab = "\t";
            }
            excel.Append("\n");
        }


        //Random _rnd = new Random();
        //string date = DateTime.Now.Year.ToString("0000") + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00");

        //string filenam = date + "_" + _rnd.Next(2000) + ".xls";
        //while (System.IO.File.Exists(Server.MapPath("~/Upload/") + filenam + ".xls"))
        //{
        //    filenam = date + "_" + _rnd.Next(2000) + ".xls";
        //}

        //File.WriteAllText(Server.MapPath("~/Upload/") + filenam, excel.ToString(), Encoding.Unicode);

        this.EnableViewState = false;
        Response.Write(excel.ToString());
        Response.End();

    }
}