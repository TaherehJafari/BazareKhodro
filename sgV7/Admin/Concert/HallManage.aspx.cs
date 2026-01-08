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

public partial class Admin_Concert_HallManage : System.Web.UI.Page
{
    public static int Mypageindex = 0;
    private static DataTable dt = null;

    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the runtime error "  
        //Control 'GridView1' of type 'GridView' must be placed inside a form tag with runat=server."  
    }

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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 84))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 84);
                    ViewState.Add("Permission", dtpermisson);
                    btnAdd.Visible = Check(3);
                    imgBtnDelete.Visible = Check(1);

                }
            }
            btnSpecial.OnClientClick = "OpenAddSpecialty('0','" + Request.QueryString["HallId"] + "')";
            if (Request.QueryString["ConsultingId"] != null ||  Request.QueryString["SpecialId"] != null)
                  btnBack.Visible = true;
        }
        Bindgrid();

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

    public void Bindgrid()
    {
     
        if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            dt = Hall.SelectAll(new object[] { "Name", Function.GetNullString(txtTitle.Text),"UserId", Session["Admin"].ToString(), "HallType" ,Int16.Parse(rblselectTypeHall.SelectedValue)==-1?null: rblselectTypeHall.SelectedValue });
         else
            dt = Hall.SelectAll(new object[] { "Name", Function.GetNullString(txtTitle.Text), "HallType", Int16.Parse(rblselectTypeHall.SelectedValue) == -1 ? null : rblselectTypeHall.SelectedValue });

        treeList.DataSource = dt;
        treeList.DataBind();
      //  Function.GetBooleanValue()


        if ((Request.QueryString["PageIndex"] != null)&&(Mypageindex==0))
            treeList.PageIndex = Int32.Parse(Request.QueryString["PageIndex"]);
        else 
            treeList.PageIndex = Mypageindex;
       
       
        UpdatePanel.Update();
       
    }
    protected void treeList_PageIndexChanged(object sender, EventArgs e)
    {
        Mypageindex = treeList.PageIndex;


    }

    public void Delete(int Id)
    {

        TreeListNode tr = (TreeListNode)treeList.FindNodeByKeyValue(Id.ToString());

       DataRow Dr_Delete = Hall.DeleteRow(Id);
        string Message = "";
        if (Dr_Delete != null)
        {
            Message = Dr_Delete[1].ToString();
            if (bool.Parse(Dr_Delete[0].ToString()))
            {
                
                DataTable dt = Portal.Image.SelectAll(null, null, new object[] { "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "hallImage", Id });
                foreach (DataRow item in dt.Rows)
                {
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Small\\" + item.ItemArray[2].ToString())))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Small\\" + item.ItemArray[2].ToString()));
                    }
                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Large\\" + item.ItemArray[2].ToString())))
                    {
                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Large\\" + item.ItemArray[2].ToString()));
                    }
                    Portal.Image.DeleteRow(Convert.ToInt32(item.ItemArray[1].ToString()));
                }
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("SuccessSubmit('{0}')", Message), true);


            if (tr.HasChildren)
            {

                for (int i = 0; i < tr.ChildNodes.Count; i++)
                {
                    Delete(Convert.ToInt32(tr.ChildNodes[i].Key));
                }
            }
            
        }
        else
            Message = "خطا : حذف انجام نشد";



        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("SuccessSubmit('{0}')", Message), true);

        
    }

    protected void imgBtnDelete_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (hfId.Value != "")
            {

                int Id = Convert.ToInt32(hfId.Value);
                Delete(Id);
                Bindgrid();
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("SuccessSubmit('{0}')", "حذف با موفقیت انجام شد"), true);

            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("SuccessSubmit('{0}')", "لطفا دوباره تلاش کنید"), true);


        }

        catch
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "لطفا دوباره تلاش کنید"), true);

        }
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        rblselectTypeHall.Items[0].Selected = true;
        Bindgrid();
        
    }


     
    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }

    #region Opretion
    //protected void grdHall_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
        
    //    else if (e.CommandName == "EditRow")
    //    {
    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}','{1}')", e.CommandArgument, "AddHall.aspx"), true);
    //    }
    //    else if (e.CommandName == "BlockManage")
    //    {
    //        string[] info = e.CommandArgument.ToString().Split('~');
    //        Response.Redirect("BlockManage.aspx?HallId=" + info[0] +"&typ="+info[2]+ "&Name=" + info[1]);
    //    }

    //    else if (e.CommandName == "DeleteRow")
    //    {
    //        GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

    //        DataRow Dr_Delete = Hall.DeleteRow(Convert.ToInt32(grdHall.DataKeys[row.RowIndex].Values[0]));
    //        string Message = "";
    //        if (Dr_Delete != null)
    //        {
    //            Message = Dr_Delete[1].ToString();
    //            if (bool.Parse(Dr_Delete[0].ToString()))
    //            {
    //                DataTable dt = Portal.Image.SelectAll(null, null, new object[] { "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "hallImage", grdHall.DataKeys[row.RowIndex].Values[0] });
    //                foreach (DataRow item in dt.Rows)
    //                {
    //                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Small\\" + item.ItemArray[2].ToString())))
    //                    {
    //                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Small\\" + item.ItemArray[2].ToString()));
    //                    }
    //                    if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Large\\" + item.ItemArray[2].ToString())))
    //                    {
    //                        System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Large\\" + item.ItemArray[2].ToString()));
    //                    }
    //                    Portal.Image.DeleteRow(Convert.ToInt32(item.ItemArray[1].ToString()));
    //                }
    //            }
    //            Bindgrid();
    //        }
    //        else
    //            Message = "خطا : حذف انجام نشد";



    //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
    //    }
    //}
    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
        
    }
   

    [WebMethod]
    public static bool CheckHasBlock(int HallId,int PageIndex)
    {
        bool hasBlock = false;
        Mypageindex = PageIndex;
        hasBlock = Block.checkForExistBlock(new object[] { "HallId", HallId });
        if (hasBlock)
            return true;
        else
        {
           
            return false;
        }



    }

    [WebMethod]
    public static bool CheckHasManager(int HallId)
    {
        bool hasManager = false;
        hasManager = Hall.checkForExistManager(new object[] { "HallId" ,HallId}); 
        if (hasManager)
            return true;
        else
            return false;



    }

    public string ShowHallType(string HallType, bool IsLessChair)
    {
        string message = "";
        switch (HallType)
        {
            case "0":
            case "2" :
                message= IsLessChair?" بدون انتخاب صندلی ":"با انتخاب صندلی";
                break;
            case "1":
                message= "سالن ورزشی";
                break;
            case "3":
                message = "سالن اجتماعات";
                break;
            case "4":
                message = "مرکز مشاوره";
                break;
            case "5":
                message = "مکان های تفریحی";
                break;
            case "6":
                message = "باغ های بانوان";
                break;
            case "7":
                message = "میعاد شبانه";
                break;
        }
        return message;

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
            if (rblselectTypeHall.SelectedValue == "4")
            {
                DataTable dtCenter = dt.Select("Type=1").OrderBy(r => r.Field<int>("HallId")).CopyToDataTable(); //type=1 مراکز مشاوره
                DataView view2 = new DataView(dtCenter);
                dtQueryTable = view2.ToTable(false, new string[] { "Name" });
            }
            else
            {
                DataView view = new DataView(dt.AsEnumerable().OrderBy(r => r.Field<int>("HallId")).CopyToDataTable());
                dtQueryTable = view.ToTable(false, new string[] { "Name" });
            }
            dtQueryTable.Columns["Name"].ColumnName = "عنوان";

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

    protected void imgbtnHallExort_Click(object sender, EventArgs e)
    {
        btnExport_Click(sender, e);
        //string  HallId = ((ImageButton)sender).CommandArgument;
        //DataTable dtinfo = dt.Select("IdParent=" + HallId).CopyToDataTable();
        //ExportToExcelTimeLine(dtinfo);
    }
    public void ExportToExcelTimeLine(DataTable dt,string name)
    {
        if (dt.Rows.Count > 0)
        {
            DataTable dtQueryTable = null;
            DataView view = new DataView(dt);
            dtQueryTable = view.ToTable(false, new string[] { "Name" });
            dtQueryTable.Columns["Name"].ColumnName = "عنوان";

            DataGrid dgGrid = new DataGrid();
            dgGrid.Caption = " زمانبندی های تعریف شده برای مشاورین " + name;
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

    protected void btnExport_Click(object sender, EventArgs e)
    {
        string[] Hallinfo = hfCenterId.Value.Split('~');
        DataRow[] dr = dt.Select("IdParent=" + Hallinfo[0]);
        if (dr.Count() > 0)
        {
            DataTable dtinfo =dr.CopyToDataTable();
            ExportToExcelTimeLine(dtinfo, Hallinfo[1]);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("SuccessSubmit('{0}')", "داده ای برای گزارش گیری وجود ندارد ."), true);
    }

    protected void btnBack_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("ManagementConsultants.aspx?HallId="+Request.QueryString["HallId"]);
    }
}