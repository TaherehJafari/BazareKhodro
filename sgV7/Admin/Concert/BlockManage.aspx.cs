using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_BlockManage : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../" + Session["Theme"].ToString();
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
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
       
        btnAdd.OnClientClick = "OpenAddBlockwithHallType('AddBlock.aspx','" + Request.QueryString["typ"] + "');";
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 86))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 86);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);


                }
            }
            if (Request.QueryString["HallId"] == null)
                Response.Redirect("HallManage.aspx");
          
            if (Request.QueryString["Name"] != null)
                Panel1.GroupingText = "مدیریت بلوک های  " + Request.QueryString["Name"];

            btnBack.PostBackUrl = "~/Admin/Concert/HallManage.aspx?PageIndex=" + Request.QueryString["PageIndex"];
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
        grdBlock.PageSize = e.CurrentPageSize;
        grdBlock.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Block.GetCount(new object[] { "BlockName", Function.GetNullString(txtTitle.Text), "HallId", Function.GetIntegerValue(Request.QueryString["HallId"]) });

        int Start = ((grdBlock.PageIndex == 0 ? 1 : grdBlock.PageIndex) * grdBlock.PageSize) - grdBlock.PageSize;
        int End = ((grdBlock.PageIndex == 0 ? 1 : grdBlock.PageIndex) * grdBlock.PageSize);
        int Pages = totalPages % grdBlock.PageSize == 0 ? totalPages / grdBlock.PageSize : totalPages / grdBlock.PageSize + 1;
        custPager.TotalPages = Pages;
        grdBlock.DataSource = Block.SelectAll(Start + 1, End, new object[] { "BlockName", Function.GetNullString(txtTitle.Text), "HallId", Function.GetIntegerValue(Request.QueryString["HallId"]) });
        grdBlock.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

      // UpdatePanel.Update();
    }


    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    #region Opretion
    protected void grdBlock_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdBlock.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdBlock.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    DataRow Dr_Delete = Block.DeleteRow(Convert.ToInt32(grdBlock.DataKeys[i].Values[0]));
                    string Message = "";
                    if (Dr_Delete != null)
                    {
                        Message = Dr_Delete[1].ToString();

                    }
                    else
                        Message = "خطا : حذف انجام نشد";


                }
            }
            Bindgrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);

        }
        else if (e.CommandName == "EditRow")
        {
            if (Block.CheckForEditOrDel(new object[] { "BlockId", Function.GetNullString(e.CommandArgument) }) == 1)
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddHalltype('{0}','{1}','{2}')", e.CommandArgument, "AddBlock.aspx", Request.QueryString["typ"]), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", "امکان ویرایش اطلاعات جایگاه ، به دلیل فروش بلیت از این جایگاه امکان پذیر نمی باشد"), true);
        }
        else if (e.CommandName == "ChairOrder")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            DataTable dt = ChairHall.SelectRow(Int32.Parse(info[0]));
            if (dt.Rows.Count > 0)
            {


                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddtwo('{0}','{1}','{2}','{3}')", info[0], info[1], info[2], "ShowChairHall.aspx"), true);
            }
            else

                Response.Redirect("ChairHallAdd.aspx?Id=" + info[0] + "&Direction=" + info[1] + "&PageIndex=" + Request.QueryString["PageIndex"].ToString() + "&BlockName=" + info[2]);
        }
        else if (e.CommandName == "ChangeChairOrder")
        {
            string[] info = e.CommandArgument.ToString().Split('~');
            int allow = Hall.CheckForChangeHall(new object[] { "BlockId ", Function.GetIntegerValue(info[0]) });
            if (allow > 0)
            {

                DataTable dt = ChairHall.SelectRow(Int32.Parse(info[0]));
                if (dt.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAddForChangeOrder('{0}','{1}','{2}','{3}');", info[0], info[1], info[2], "ShowChairHall.aspx"), true);
                }
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("fail('{0}')", "امکان تغییر چیدمان جایگاه ، به دلیل فروش بلیت از این جایگاه امکان پذیر نمی باشد"), true);
        }
        else if (e.CommandName == "DeleteRow")
        {

            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = Block.DeleteRow(Convert.ToInt32(grdBlock.DataKeys[row.RowIndex].Values[0]));
            string Message = "";
            if (Dr_Delete != null)
            {
                Message = Dr_Delete[1].ToString();
                Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);



        }
       
    }
    #endregion
    public void ExportToExcel(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            DataTable dtQueryTable = null;
            DataView view = new DataView(dt);
            dtQueryTable = view.ToTable(false, new string[] { "QRCode","Radif", "ChairInRadif", "BlockName" });
            dtQueryTable.Columns["QRCode"].ColumnName = "کد QRCode";
            dtQueryTable.Columns["Radif"].ColumnName = "ردیف";
            dtQueryTable.Columns["ChairInRadif"].ColumnName = "شماره صندلی";
            dtQueryTable.Columns["BlockName"].ColumnName = "عنوان جایگاه";

            DataGrid dgGrid = new DataGrid();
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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdBlock_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBlock.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void grdBlock_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (Request.QueryString["typ"] == "1")//سالن بدون انتخاب صندلی
            {
                e.Row.Cells[9].Visible = false;
                ImageButton imgbtnChair = (ImageButton)e.Row.FindControl("imgbtnChair");
                ImageButton imgbtnChangeOrder = (ImageButton)e.Row.FindControl("imgbtnChangeOrder");
                imgbtnChangeOrder.Visible = false;
                imgbtnChair.Visible = false;
            }
           
        }
    }
         
  
    protected void btnDownloadQR_Click(object sender, ImageClickEventArgs e)
    {
        string domain = "CheckReserveByQRCode.aspx";
        string callbackPage = "";
        DataTable dt = Block.GetQRcode(new object[] { "HallId", Request.QueryString["HallId"] });
        DataTable dtQRCode = new DataTable();
        dtQRCode.Clear();
        dtQRCode.Columns.Add("QRCode");
        dtQRCode.Columns.Add("Radif");
        dtQRCode.Columns.Add("ChairInRadif");
        dtQRCode.Columns.Add("BlockName");
        foreach (DataRow dr in dt.Rows) 
        {
            DataRow _ravi = dtQRCode.NewRow();
            _ravi["QRCode"] = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/" + domain + "?Id=" + dr["ChairId"].ToString();
            _ravi["Radif"] = dr["Radif"].ToString();
            _ravi["ChairInRadif"] = dr["ChairInRadif"].ToString();
            _ravi["BlockName"] = dr["BlockName"].ToString();
            dtQRCode.Rows.Add(_ravi);
                   
            
        }
        
       
        ExportToExcel(dtQRCode);
    }
}