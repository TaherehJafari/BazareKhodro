using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_ContactUsAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 26))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 26);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    btnExcelRep.Visible = Check(18);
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
        grdContactUs.PageSize = e.CurrentPageSize;
        grdContactUs.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging=true)
    {
        int totalPages = ContactUs.GetCount(new object[] {});

        int Start = ((grdContactUs.PageIndex == 0 ? 1 : grdContactUs.PageIndex) * grdContactUs.PageSize) - grdContactUs.PageSize;
        int End = ((grdContactUs.PageIndex == 0 ? 1 : grdContactUs.PageIndex) * grdContactUs.PageSize);
        int Pages = totalPages % grdContactUs.PageSize == 0 ? totalPages / grdContactUs.PageSize : totalPages / grdContactUs.PageSize + 1;
        custPager.TotalPages = Pages; 
        grdContactUs.DataSource = ContactUs.SelectAll(Start + 1, End, new object[] { });
        grdContactUs.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");            p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        Bindgrid();
    }
    protected void grdContactUs_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdContactUs.PageIndex = e.NewPageIndex;
        Bindgrid();
    }


    #region Opretion
    protected void grdContactUs_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdContactUs.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdContactUs.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    ContactUs.DeleteRow(Convert.ToInt32(grdContactUs.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "ContactUsAdd.aspx"), true);
        }
        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = ContactUs.DeleteRow(Convert.ToInt32(grdContactUs.DataKeys[row.RowIndex].Values[0]));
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

    protected void btnExcelRep_Click(object sender, ImageClickEventArgs e)
    {
        DataTable dt = ContactUs.SelectAll(null, null, new object[] { });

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
        table.Columns["LastName"].ColumnName = "نام خانوادگی";
        table.Columns["Title"].ColumnName = "عنوان";
        table.Columns["Email"].ColumnName = "ایمیل";
        table.Columns["Mobile"].ColumnName = "موبایل";
        table.Columns["CreateDate"].ColumnName = "تاریخ ایجاد";
        table.Columns["Description"].ColumnName = "توضیحات";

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