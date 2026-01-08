using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class TicketDetail : System.Web.UI.Page
{
    //--------------------------------صفحه مشاهده جزییات تیکت های هر شخص و پاسخ به تیکت و ارسال تیکت----------------------------------
    public string fileuploadId = null;

    protected void Page_Init(object sender, EventArgs e)
    {
        //if (Session["UserId"] != null)
        //{
            if (Request["Id"] != "")
            { 
                ucTicket.TicketId = Convert.ToInt32(Request["Id"]);
                ucTicket.IsShow = true;
                ucTicket.BindInfo();
            }
        //}
        //else
        //    Response.Redirect(Page.GetRouteUrl("Login", null), false);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
        }
    }
    //public void BindDrp()
    //{
    //    DataTable ds = Portal.PublicTable.SelectTickList();
    //    //----------------
    //    DataTable dtTitle = Section.SelectActive();
    //    drpTitle.DataSource = dtTitle;
    //    drpTitle.DataTextField = "Title";
    //    drpTitle.DataValueField = "Id";
    //    drpTitle.DataBind();
    //    drpTitle.SelectedValue = ViewState["Section"].ToString();
    //    //-----------------
    //    drpPriority.DataSource = ds;
    //    drpPriority.DataTextField = "Name";
    //    drpPriority.DataValueField = "Value";
    //    drpPriority.DataBind();
    //    drpPriority.SelectedValue = ViewState["Priority"].ToString();
    //    //drpPriority.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
    //}
    //protected void btnsendTicket_Click(object sender, EventArgs e)
    //{
    //    divTicketAdd.Visible = true;
    //   // int parentId = 0;

    //    if (Session["UserId"] != null)
    //    {
    //        DataTable dt = CMSUser.SelectName(Convert.ToInt32(Session["UserId"].ToString()));
    //        txtName.Text = dt.Rows[0]["UserName"].ToString() ;
    //    }

    //}
    //protected void btnSubmit_Click(object sender, EventArgs e)
    //{
    //    if (Session["UserId"] != null)
    //    {
    //    string fileUploadname =null;
    //    string uploadId = null;

    //    if (FileUpload.HasFile)
    //    {
    //        string extension = null;
    //        extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();

    //        if (FileUpload.FileName != "")
    //            fileUploadname = FileUpload.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;
    //        //if (FileUpload.FileName != "" && hfImagename.Value != "")
    //        //    name = hfImagename.Value.Split('.')[0] + extension;

    //        string directory = Server.MapPath(@"~\Upload\FileUpload\Ticket\\");
    //        // hfImagename.Value = name;

    //        FileUpload.SaveAs(directory + fileUploadname);
    //    }
    //        if (Request.QueryString["Tic"] != null)
    //        {
    //            DataRow Dr_Save = Portal.Ticket.InsertRow(Convert.ToInt32(Session["UserId"].ToString()), 0, Convert.ToInt32(Request.QueryString["Tic"]), txtName.Text, txtsubject.Text, Function.GetIntegerValue(drpTitle.SelectedValue), Convert.ToInt32(drpPriority.SelectedValue), txtContent.Text, DateTime.Now, 0, new object[] { "FileUpload", fileUploadname, "FileTitle", txtTitleFileUpload.Text, "IsPrivate", chIsPrivate.Checked });
    //            if (Dr_Save != null)
    //            {
    //                if (Convert.ToBoolean(Dr_Save[0]))
    //                {
    //                    if (string.IsNullOrEmpty(Dr_Save[2].ToString()))
    //                    {
    //                        if (Session["UserId"] != null)
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "message", string.Format("alert('{0}');location.href='ListTicket.aspx'", Resources.Resource.RegistrationWasSuccessful), true);
    //                        else
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "message", string.Format("alert('{0}');location.href='Default.aspx'", Resources.Resource.RegistrationWasSuccessful), true);
    //                    }
    //                    else
    //                    {
    //                        if (Session["UserId"] != null)
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "message", " alert('" + string.Format(Resources.Resource.SuccessfullyTracking, Dr_Save[2].ToString()) + "');location.href='ListTicket.aspx';", true);
    //                        else
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "message", " alert('" + string.Format(Resources.Resource.SuccessfullyTracking, Dr_Save[2].ToString()) + "');location.href='Default.aspx';", true);
    //                    }
    //                }
    //                else
    //                {
    //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('" + Resources.Resource.ErrorRegistration + "');", true);
    //                    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    //                }
    //            }
    //            else
    //            {
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('" + Resources.Resource.ErrorRegistration + "');", true);
    //                //ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    //            }
    //        }
    //    }
    //}
    //protected void btnDownload_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        Button btn = (Button)sender;
    //        string strURL = btn.CommandArgument;
    //        string _exeption = Path.GetExtension(strURL);
    //        string fileName = btn.CommandName;

    //        Response.ContentType = "application/octet-stream";

    //        byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\FileUpload\Ticket\\" + strURL));
    //        Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(strURL, System.Text.Encoding.UTF8));
    //        //Response.AddHeader("content-disposition", "attachment; filename=" + fileName + _exeption );
    //        Response.BufferOutput = true; ;
    //        Response.OutputStream.Write(Content, 0, Content.Length);
    //        Response.End();
    //    }
    //    catch (Exception ex)
    //    {
    //    }
    //}
}