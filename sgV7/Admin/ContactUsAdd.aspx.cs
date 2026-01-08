using System;
using System.Web.UI;
using System.Data;
using Portal;
using System.Text;
using System.Web.UI.WebControls;
using System.IO;
using System.Web;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_ContactUs : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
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
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");

                }
            }
            if (Request.QueryString["Id"] != "")
                BindData();

            BindDrp();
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
    public void BindDrp()
    {
        DataTable dtTitle = ContactUsSection.SelectActive();
        if (dtTitle.Rows.Count > 0)
        {
            drpTitle.DataSource = dtTitle;
            drpTitle.DataTextField = "Title";
            drpTitle.DataValueField = "Id";
            drpTitle.DataBind();
            drpTitle.Items.Insert(0, new ListItem("اتنخاب کنید", ""));

        }
    }
    public void BindData()
    {
        DataTable Dt_ContactUs = ContactUs.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_ContactUs.Rows.Count > 0)
        {
            txtName.Text = Function.GetNullString(Dt_ContactUs.Rows[0]["Name"]);
            txtFamily.Text = Function.GetNullString(Dt_ContactUs.Rows[0]["LastName"]);
            txtEmail.Text = Function.GetNullString(Dt_ContactUs.Rows[0]["Email"]);
            txtMobile.Text = Function.GetNullString(Dt_ContactUs.Rows[0]["Mobile"]);
            txtTitle.Text = Function.GetNullString(Dt_ContactUs.Rows[0]["Title"]);
            txtDescription.Text = Function.GetNullString(Dt_ContactUs.Rows[0]["Description"]);
            if (Dt_ContactUs.Rows[0]["TitleId"].ToString()!="")
             drpTitle.SelectedValue = Function.GetNullString(Dt_ContactUs.Rows[0]["TitleId"]);
            if(!string.IsNullOrEmpty(Dt_ContactUs.Rows[0]["FileNam"].ToString()))
            {
                btnDownload.Visible = true;
                hfFile.Value=Dt_ContactUs.Rows[0]["FileNam"].ToString();
            }
        }
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {
            //Button btn = (Button)sender;
            string strURL = hfFile.Value;
            string _exeption = Path.GetExtension(strURL);
           // string fileName = btn.CommandName;

            Response.ContentType = "application/octet-stream";

            byte[] Content = File.ReadAllBytes(Server.MapPath(@"~\Upload\FileUpload\ContactUs\\" + strURL));
            Response.AddHeader("content-disposition", "attachment; filename=" + HttpUtility.UrlEncode(strURL, System.Text.Encoding.UTF8));
            //Response.AddHeader("content-disposition", "attachment; filename=" + strURL);

           // Response.AddHeader("content-disposition", "attachment; filename=" + strURL.Substring(0, strURL.Length - strURL.Split('.')[strURL.Split('.').Length - 1].Length - 1) + _exeption);
            Response.BufferOutput = true; 
            Response.OutputStream.Write(Content, 0, Content.Length);
           // HttpContext.Current.ApplicationInstance.CompleteRequest();
            Response.End();
        }
        catch (Exception ex)
        {
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            string fileUploadname = null;
            //string uploadId = null;

            if (FileUpload.HasFile)
            {
                string extension = null;
                extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();

                if (FileUpload.FileName != "")
                    fileUploadname = FileUpload.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;
                //if (FileUpload.FileName != "" && hfImagename.Value != "")
                //    name = hfImagename.Value.Split('.')[0] + extension;

                string directory = Server.MapPath(@"~\Upload\FileUpload\ContactUs\\");
                // hfImagename.Value = name;

                FileUpload.SaveAs(directory + fileUploadname);
            }
            else
                fileUploadname = hfFile.Value;

            DataRow Dr_Save = ContactUs.InsertRow(txtName.Text, txtFamily.Text, txtEmail.Text, txtMobile.Text, txtTitle.Text, txtDescription.Text, DateTime.Now, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "section", Function.GetNullString(drpTitle.SelectedValue), "FileNam", fileUploadname });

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