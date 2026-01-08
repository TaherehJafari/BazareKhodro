using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_ManagementConsultants : System.Web.UI.Page
{
  
    private static int pageindex = 0;
    private static DataTable dt = null;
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
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 156))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 156);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    
                }
            }
            if (Request.QueryString["HallId"] == null)
                Response.Redirect("Hallmanage.aspx");

            pnlMain.GroupingText = " مدیریت مشاورین " + Request.QueryString["Name"];
            btnAdd.OnClientClick = "OpenAddConsulting('0','" + Request.QueryString["HallId"] + "')";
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
            totalPages = HallSpecialty.GetCountConsultant(new object[] { "Name", Function.GetNullString(txtName.Text), "Family", Function.GetNullString(txtFamily.Text), "UserId", Int32.Parse(Session["Admin"].ToString()), "HallId", Function.GetNullString(Request.QueryString["HallId"]) });
        else
            totalPages = HallSpecialty.GetCountConsultant(new object[] { "Name", Function.GetNullString(txtName.Text),"Family", Function.GetNullString(txtFamily.Text), "HallId", Function.GetNullString(Request.QueryString["HallId"]) });

        int Start = ((grdConsultant.PageIndex == 0 ? 1 : grdConsultant.PageIndex) * grdConsultant.PageSize) - grdConsultant.PageSize;
        int End = grdConsultant.PageSize;
        int Pages = totalPages % grdConsultant.PageSize == 0 ? totalPages / grdConsultant.PageSize : totalPages / grdConsultant.PageSize + 1;
        custPager.TotalPages = Pages;
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            dt= HallSpecialty.SelectAllConsultant(Start, End, new object[] { "Name", Function.GetNullString(txtName.Text), "Family", Function.GetNullString(txtFamily.Text), "HallId", Function.GetNullString(Request.QueryString["HallId"]), "UserId", Int32.Parse(Session["Admin"].ToString()) });
        else
          dt = HallSpecialty.SelectAllConsultant(Start, End, new object[] { "Name", Function.GetNullString(txtName.Text), "Family", Function.GetNullString(txtFamily.Text), "HallId", Function.GetNullString(Request.QueryString["HallId"]) });

        grdConsultant.DataSource = dt;
        grdConsultant.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging2(Pages, pageindex);
        }
        UpdatePanel.Update();

    }
   
  
   protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtName.Text=txtFamily.Text = "";
        Bindgrid();
    }


     
    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdConsultant.PageSize = e.CurrentPageSize;
        grdConsultant.PageIndex = e.CurrentPageNumber;
        pageindex = e.CurrentPageNumber;
        Bindgrid(true);
    }
    protected void grdConsultant_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Message = "";

        if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddConsulting('{0}','{1}')", e.CommandArgument, Request.QueryString["HallId"]), true);

        }
        else if (e.CommandName == "DeleteRow")
        {

            DataRow Dr_Delete = HallSpecialty.DeleteRowConsultantAccss(Convert.ToInt32(e.CommandArgument.ToString()),Int32.Parse(Request.QueryString["HallId"]));

            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();
                Bindgrid();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
            }
        }
        else if (e.CommandName == "Schedule")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenHallAdd('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", Request.QueryString["HallId"],info[1],2,info[3],info[0],0,info[2]), true);
        }
        else if (e.CommandName == "showSchedule")
        {
            Response.Redirect("HallManage.aspx?ConsultingId="+e.CommandArgument.ToString() +"&HallId="+ Request.QueryString["HallId"]);
        }
        
    }
    protected void grdConsultant_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdConsultant.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void imgbtAllInfoExort_Click(object sender, EventArgs e)
    {

        ExportToExcel(dt);
    }
    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataTable dtQueryTable = null;
            DataView view = new DataView(dt);
            dtQueryTable = view.ToTable(false, new string[] { "Name","Family", "SpecialtyTitle", "CodeMelli", "DegreeTitle", "Resume", "Workhistory", "TeacherPercent", "PathPercent" });
            dtQueryTable.Columns["Name"].ColumnName = "نام";
            dtQueryTable.Columns["Family"].ColumnName = "نام خانوادگی";
            dtQueryTable.Columns["SpecialtyTitle"].ColumnName = "تخصص";
            dtQueryTable.Columns["CodeMelli"].ColumnName = "کد ملی";
            dtQueryTable.Columns["DegreeTitle"].ColumnName = "مدرک تحصیلی";
            dtQueryTable.Columns["Resume"].ColumnName = "رزومه";
            dtQueryTable.Columns["Workhistory"].ColumnName = "سوابق کاری";
            dtQueryTable.Columns["TeacherPercent"].ColumnName = "ارزش مربی";
            dtQueryTable.Columns["PathPercent"].ColumnName = "دوری مسیر";


            DataGrid dgGrid = new DataGrid();
            dgGrid.Caption = "  مشاورین " + Request.QueryString["Name"];
            dgGrid.DataSource = dtQueryTable;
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
            Response.ContentEncoding = System.Text.Encoding.UTF8;
            Response.BinaryWrite(System.Text.Encoding.UTF8.GetPreamble());
            dgGrid.GridLines = GridLines.Both;
            dgGrid.HeaderStyle.Font.Bold = true;
            dgGrid.RenderControl(htmltextwrtter);
            Response.Write("<style> TABLE { Direction:rtl;border:dotted 1px #999; } " +
                   "TD { border:dotted 1px #D5D5D5; text-align:center } </style>");

            Response.Write(strwritter.ToString());
            Response.End();

        }
    }
   
    protected void grdConsultant_DataBound(object sender, EventArgs e)
    {
        for (int i = 0; i < grdConsultant.Rows.Count; i++)
        {
            Label lblConsultingId = (Label)(grdConsultant.Rows[i].FindControl("lblConsultingId"));
            DataTable dtinfo = HallSpecialty.HallConsulting_GetSpecialty(Int32.Parse(lblConsultingId.Text),Int32.Parse(Request.QueryString["HallId"]));
            GridView grdSpecial = (GridView)(grdConsultant.Rows[i].FindControl("grdSpecial"));
            grdSpecial.DataSource = dtinfo;
            grdSpecial.DataBind();


        }
    }
}