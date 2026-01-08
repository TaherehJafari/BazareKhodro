using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_TicketInfoDownload : System.Web.UI.Page
{
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
         Response.Redirect("~/Admin/Login.aspx", true);
           
      
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        
       
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 99))
                    Response.Redirect("~/Admin/NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 99);
                    ViewState.Add("Permission", dtpermisson);
                   


                }
            }
            Bindgrid();
        }
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Event.SelectAll_custom_Count(new object[] { "EventName", Function.GetNullString(txtTitle.Text), "UserId",Session["Admin"] });

        int Start = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize) - grdEvent.PageSize;
        int End = ((grdEvent.PageIndex == 0 ? 1 : grdEvent.PageIndex) * grdEvent.PageSize);
        int Pages = totalPages % grdEvent.PageSize == 0 ? totalPages / grdEvent.PageSize : totalPages / grdEvent.PageSize + 1;
        custPager.TotalPages = Pages;
        grdEvent.DataSource = Event.SelectAll_custom(Start, End, new object[] { "EventName", Function.GetNullString(txtTitle.Text), "UserId", Session["Admin"] });
        grdEvent.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

    }
   
    

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        txtTitle.Text = "";
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdEvent.PageSize = e.CurrentPageSize;
        grdEvent.PageIndex = e.CurrentPageNumber;
        Bindgrid();
    }

    protected void btnDownLoadBarcodSoft_Click(object sender, EventArgs e)
    {
        string fileName = "Debug.rar";

        Response.ContentType = "application/octet-stream";

        byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\BarcodSoft\\" + fileName));
        Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8));
        Response.BufferOutput = true; ;
        Response.OutputStream.Write(Content, 0, Content.Length);
        Response.End();
    }
    protected void btnNetFramwork_Click(object sender, EventArgs e)
    {
        string fileName = "dotnetfx45_full_x86_x64.exe";

        Response.ContentType = "application/octet-stream";

        byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\BarcodSoft\\" + fileName));
        Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8));
        Response.BufferOutput = true; ;
        Response.OutputStream.Write(Content, 0, Content.Length);
        Response.End();
    }
    protected void btnSQLCE32_Click(object sender, EventArgs e)
    {
        string fileName = "SSCERuntime_x86-ENU.exe";

        Response.ContentType = "application/octet-stream";

        byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\BarcodSoft\\" + fileName));
        Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8));
        Response.BufferOutput = true; ;
        Response.OutputStream.Write(Content, 0, Content.Length);
        Response.End();
    }
    protected void btnSQLCE64_Click(object sender, EventArgs e)
    {
        string fileName = "SSCERuntime_x64-ENU.exe";

        Response.ContentType = "application/octet-stream";

        byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\BarcodSoft\\" + fileName));
        Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8));
        Response.BufferOutput = true; ;
        Response.OutputStream.Write(Content, 0, Content.Length);
        Response.End();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Bindgrid();
    }
    protected void grdEvent_DataBound(object sender, EventArgs e)
    {
        for (int i = 0; i < grdEvent.Rows.Count; i++)
        {
            Label lblEventId = (Label)(grdEvent.Rows[i].FindControl("lblEventId"));
            Label lblTypeName = (Label)(grdEvent.Rows[i].FindControl("lblTypeName"));
            DataSet dsinfo=EventDay.SelectAll(null, null, new object[] {"EventId", Int32.Parse(lblEventId.Text) });
            DataTable dtEventDay = dsinfo.Tables[0];
            GridView grvEventDay = (GridView)(grdEvent.Rows[i].FindControl("grdEventDay"));
            grvEventDay.DataSource = dtEventDay;
            grvEventDay.DataBind();
           

        }
    }


    public static void Compress(DirectoryInfo directorySelected)
    {
        foreach (FileInfo fileToCompress in directorySelected.GetFiles())
        {
            using (FileStream originalFileStream = fileToCompress.OpenRead())
            {
                if ((File.GetAttributes(fileToCompress.FullName) &
                   FileAttributes.Hidden) != FileAttributes.Hidden & fileToCompress.Extension != ".gz")
                {
                    using (FileStream compressedFileStream = File.Create(fileToCompress.DirectoryName + @"\Ticket.db"))//فایل  db
                    {
                        using (GZipStream compressionStream = new GZipStream(compressedFileStream,
                           CompressionMode.Compress))
                        {

                            originalFileStream.CopyTo(compressionStream);

                        }
                    }


                }

            }
        }
    }
    protected void grdEvent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Download")
        {

            GridViewRow rows = (GridViewRow)((LinkButton)e.CommandSource).NamingContainer;
            int id = int.Parse(e.CommandArgument.ToString());

            //GridViewRow row = grdValidations.Rows[];

            GridView gridViewRow = (GridView)grdEvent.Rows[rows.RowIndex].FindControl("grdEventDay");

            string xml="";
            foreach (GridViewRow row in gridViewRow.Rows)
            {
                CheckBox ch = (CheckBox)row.FindControl("ChbDownload");
                if(ch.Checked)
                    xml += "<it><id>" + gridViewRow.DataKeys[row.RowIndex].Value.ToString() + "</id></it>";
            }
            if (!string.IsNullOrEmpty(xml))
            {
             DataSet ds= Portal.ConcertTicket.SelectforDownload(id, "<r>" + xml + "</r>");
             if (ds.Tables.Count > 0)
             {
                 ds.Tables[0].TableName = "Tbl_Ticket";
                 ds.Tables[1].TableName = "Consert";
                 ds.Tables[2].TableName = "ConsertTime";
                

                 if ((System.IO.File.Exists(Server.MapPath("~") + @"\Upload\db\MyDatabase.db")))
                 {
                     System.IO.File.Delete(Server.MapPath("~") + @"\Upload\db\MyDatabase.db");
                 }

                 if ((System.IO.File.Exists(Server.MapPath("~") + @"\Upload\db\Ticket.db")))
                 {
                     System.IO.File.Delete(Server.MapPath("~") + @"\Upload\db\Ticket.db");
                 }

                    /////////////////////////////اعمال کد رهگیری برای حالت تکی و گروهی///////////////////////////////////////
                    
                    DataTable dtPrimaryInfo = ds.Tables[0];
             
                    dtPrimaryInfo.Columns.Add("Code", typeof(string));
                 
                    DataTable newTable = dtPrimaryInfo.Clone();
                    int TicketId = 1;
                    foreach (DataRow row in dtPrimaryInfo.Rows)
                    {
                      

                        if (bool.Parse(row["IsForLessChair"].ToString()))//بدون انتخاب صندلی
                        {

                            if (bool.Parse(row["IsGroupingPrint"].ToString()))
                            {
                                row["ID_Ticket"] = TicketId.ToString();
                                row["Code"] = (Convert.ToBoolean(row["IsForLessChair"].ToString()) ? "1" : "0") + row["TrackingCode"].ToString().Substring(0, 10).Replace("-", "") + row["Factor"].ToString() ;
                                newTable.Rows.Add(row.ItemArray);
                            }
                            else
                            {
                                for (int i = 0; i < Int32.Parse(row["CountChair"].ToString()); i++)
                                {
                                    DataRow rowinfo = row;
                                    rowinfo["ID_Ticket"] = TicketId.ToString();
                                    rowinfo["TicketChairId"] = (i + 1).ToString();
                                    rowinfo["Code"]= (Convert.ToBoolean(row["IsForLessChair"].ToString())?"1":"0") + row["TrackingCode"].ToString().Substring(0, 10).Replace("-", "") + row["Factor"].ToString()+ ("." + (i + 1).ToString()) ;

                                    newTable.Rows.Add(rowinfo.ItemArray);
                                    TicketId++;
                                }
                                TicketId--;

                            }
                        }
                        else
                        {
                            DataRow rowinfo = row;
                            rowinfo["Code"] = (Convert.ToBoolean(row["IsForLessChair"].ToString()) ? "1" : "0") + row["TrackingCode"].ToString().Substring(0, 10).Replace("-", "") + row["TicketChairId"].ToString();
                            rowinfo["ID_Ticket"] = TicketId.ToString();

                            newTable.Rows.Add(rowinfo.ItemArray);


                        }
                        TicketId++;
                    }
                

                    DataSet newds = new DataSet();
                    newTable.TableName = "Tbl_Ticket";
                    newTable.Columns.Remove(newTable.Columns["TrackingCode"]);
                    newTable.Columns["Code"].ColumnName = "TrackingCode";
                    newds.Tables.Add(newTable);
                    DataTable dtCopy = ds.Tables[1].Copy();
                    newds.Tables.Add(dtCopy);
                    DataTable dtCopy2 = ds.Tables[2].Copy();
                    newds.Tables.Add(dtCopy2);

                    /////////////////////////////////////////////////////////


                    //-----------------------------

                    //   System.IO.MemoryStream ms = new System.IO.MemoryStream();
                    // ds.WriteXml(Server.MapPath("~") + @"\Upload\db\MyDatabase.db", XmlWriteMode.WriteSchema);//فایل دیتابیس بصورت xml
                    newds.WriteXml(Server.MapPath("~") + @"\Upload\db\MyDatabase.db", XmlWriteMode.WriteSchema);//فایل دیتابیس بصورت xml

                    DirectoryInfo drin = new DirectoryInfo(Server.MapPath("~") + @"\Upload\db");
                 Compress(drin);

                 //-------------------------------دانلود فایل

                 string fileName = "Ticket.db";

                 Response.ContentType = "application/octet-stream";

                 byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\db\" + fileName));
                 Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8));
                 //Response.AddHeader("content-disposition", "attachment; filename=" + fileName + _exeption );
                 Response.BufferOutput = true; ;
                 Response.OutputStream.Write(Content, 0, Content.Length);
                 Response.End();
               

          


             }

            }

        
        
        }
    }
    public static byte[] ReadFully(Stream input)
    {
        byte[] buffer = new byte[16 * 1024];
        using (MemoryStream ms = new MemoryStream())
        {
            int read;
            while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                ms.Write(buffer, 0, read);
            }
            return ms.ToArray();
        }
    }
}