using Portal;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FAQDetail : System.Web.UI.Page
{
    //--------------------------------صفحه مشاهده جزییات تیکت های هر شخص و پاسخ به تیکت و ارسال تیکت----------------------------------
    public string fileuploadId = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request["Tic"] != "")
        {
            ucTicketAdd.ParentId = Convert.ToInt32(Request["Tic"]);
            ucTicketAdd.HideControls();
        }
        if (!IsPostBack)
        {
            if (Request["Tic"] != "")
            {
                Portal.Ticket.UpdateVisit(Convert.ToInt32(Request["Tic"]));
                DataTable dtMain = Portal.Ticket.SelectAllDetail(null, null, new object[] { "Id", Request["Tic"] });
                //-----------------------
                ViewState["Priority"] = dtMain.Rows[0]["PriorityId"].ToString();
                ViewState["Section"] = dtMain.Rows[0]["TitleId"].ToString();
                lblDate.Text = dtMain.Rows[0]["CreateDate"].ToString();
                lblSubject.Text = dtMain.Rows[0]["Subject"].ToString();
                lblSection.Text = dtMain.Rows[0]["TitleName"].ToString();
                lblPriority.Text = dtMain.Rows[0]["PriorityName"].ToString();

                Page.Title =  dtMain.Rows[0]["Title"].ToString();
                Page.MetaKeywords = dtMain.Rows[0]["MetaTag"].ToString();

                if (dtMain.Rows[0]["TickStatus"].ToString() == "0")
                {
                    lblstatus.Text = Resources.Resource.Unread;
                }
                else
                if (dtMain.Rows[0]["TickStatus"].ToString() == "1")
                {
                    lblstatus.Text = Resources.Resource.Read;
                }

                repTicketDetail.DataSource = BindData();
                repTicketDetail.DataBind();

            }
        }
    }

    private DataTable BindData()
    {
        bool? IsFrequently = null;
        if (Request["fr"] != null && Request["fr"] == "1")
            IsFrequently = true;

        string UserId = "";
        if (Session["UserId"] != null)
        {
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "4")//کنسرت
            {
                string[] info = Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
                UserId = info[0];
            }
            else
                UserId = Session["UserId"].ToString();
        }
        return  Portal.Ticket.SelectParentChild(Convert.ToInt32(Request["Tic"]), Function.GetIntegerValue(UserId), false, true, IsFrequently, new object[] { "OnlyChild", false } );
    }
    protected void btnsendTicket_Click(object sender, EventArgs e)
    {
        ucTicketAdd.ParentId = Convert.ToInt32(Request["Tic"]);
        ucTicketAdd.HideControls();
        divTicketAdd.Visible = true;
    }
    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            string strURL = btn.CommandArgument;
            string _exeption = Path.GetExtension(strURL);
            string fileName = btn.CommandName;
            Response.ContentType = "application/octet-stream";
            byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\FileUpload\Ticket\\" + strURL));
            Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(strURL, System.Text.Encoding.UTF8));
            Response.BufferOutput = true; ;
            Response.OutputStream.Write(Content, 0, Content.Length);
            Response.End();
        }
        catch (Exception ex)
        {
        }
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        ExporttoExcel(BindData());
    }

    private void ExporttoExcel(DataTable table)
    {
        if (table.Rows.Count > 0)
        {
            string attachment = "attachment; filename=Report.xls";
            Response.ClearContent();
            Response.AddHeader("content-disposition", attachment);
            Response.ContentEncoding = System.Text.Encoding.Unicode;
            Response.ContentType = "application/vnd.ms-excel";
            Response.BinaryWrite(System.Text.Encoding.Unicode.GetPreamble());

            StringBuilder excel = new StringBuilder();
            table.Columns.Add("Type");

            for (int j = 0; j < table.Rows.Count; j++)
            {
                if (table.Rows[j]["ParentId"].ToString() == "0")
                    table.Rows[j]["Type"] = Resources.Resource.MainQuestion;
                else
                    table.Rows[j]["Type"] = "-";
            }
            DataView view = new DataView(table);
            table = view.ToTable("Selected", false, "Type","TitleName", "Tname", "TickContent", "CreateDate");

            table.Columns["Type"].ColumnName = Resources.Resource.MainQuestion;
            table.Columns["TitleName"].ColumnName = Resources.Resource.Subject;
            table.Columns["Tname"].ColumnName = Resources.Resource.Creator;
            table.Columns["TickContent"].ColumnName = Resources.Resource.Text;
            table.Columns["CreateDate"].ColumnName = Resources.Resource.CreateDate;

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
                    excel.Append(tab + dr[i].ToString());
                    tab = "\t";
                }
                excel.Append("\n");
            }

            this.EnableViewState = false;
            Response.Write(excel.ToString());
            Response.End();
        }
    }

    protected void repTicketDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if(e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfId = e.Item.FindControl("hfId") as HiddenField;
            PlaceHolder plcLike = (PlaceHolder)e.Item.FindControl("plcLike");
            Module_Like like = (Module_Like)Page.LoadControl("~/Module/Like.ascx");
            Label tb = (Label)like.FindControl("lblDown");
            like.TableId = Int32.Parse(hfId.Value);
            like.TableType = (Int16)Portal.EnumHelper.EnumTableType.Ticket;
            if (e.Item.ItemIndex == 0)
                like.CheckAddscript = true;
            else
                like.CheckAddscript = false;
            like.DataBind();
            plcLike.Controls.Add(like);
        }
    }
}