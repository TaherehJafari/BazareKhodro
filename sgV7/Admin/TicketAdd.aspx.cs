using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_TicketAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            if (Request["Id"] != "")
            {
                BindDrp();
                txtName.Text = "مدیریت";
            }
        }
    }
    public void BindDrp()
    {
        DataTable ds = Portal.PublicTable.SelectTickList();
        //----------------
        DataTable dtTitle = Section.SelectActive();
        drpTitle.DataSource = dtTitle;
        drpTitle.DataTextField = "Title";
        drpTitle.DataValueField = "Id";
        drpTitle.DataBind();
        //-----------------
        drpPriority.DataSource = ds;
        drpPriority.DataTextField = "Name";
        drpPriority.DataValueField = "Value";
        drpPriority.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int userId = 0;
        if (Session["Admin"] != null)
        {
            string fileUploadname = null;
            string uploadId = null;

            if (FileUpload.HasFile)
            {
                string extension = null;
                extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();

                if (FileUpload.FileName != "")
                    fileUploadname = FileUpload.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;
                
                string directory = Server.MapPath(@"~\Upload\FileUpload\Ticket\\");

                FileUpload.SaveAs(directory + fileUploadname);
            }
            if (Request.QueryString["Id"] != null)
            {
                DataRow Dr_Save = Ticket.InsertRow(0, Convert.ToInt32(Request.QueryString["Id"]), 0,txtName.Text, txtsubject.Text, Convert.ToInt32(drpTitle.SelectedValue), Convert.ToInt32(drpPriority.SelectedValue), txtContent.Text, DateTime.Now, 0, new object[] { "FileUpload", fileUploadname, "FileTitle", txtTitleFileUpload.Text });
                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
        }
    }
}