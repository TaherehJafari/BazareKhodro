using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AddEventCat : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 87))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 87);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }

            if (Request.QueryString["Id"] != "")
            {
                BindData();

            }
            BindRadiobutton();
            GetSizeImage();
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
    public void BindData()
    {
        DataTable Dt_EventCategory = EventCategory.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_EventCategory.Rows.Count > 0)
        {
            txtName.Text = Function.GetNullString(Dt_EventCategory.Rows[0]["Title"]);
            rbViewMode.SelectedValue = Dt_EventCategory.Rows[0]["Value"].ToString();

            if (Dt_EventCategory.Rows[0]["Pic"] != "")
            {
                hfImagename.Value = Dt_EventCategory.Rows[0]["Pic"].ToString();
                btnDeleteImage.Visible = true;
                EventCatImage.ImageUrl = "~/Upload/Concert/EventCat/" + Dt_EventCategory.Rows[0]["Pic"].ToString();
                EventCatImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                EventCatImage.Visible = false;
            }
        }
    }
    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Concert\EventCat\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Concert\EventCat\" + hfImagename.Value));
        }

        hfImagename.Value = "";
        EventCategory.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        EventCatImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {


            string Name = null;
            if (FileUpload.HasFile)
            {
                if (hfImagename.Value != "")
                    Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);

                int Save = 0;
                #region SmallImage
                int? Width = null;
                int? Height = null;
                if (lblSizeImageSmall.Text != "")
                {
                    Width = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                    Height = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
                }
                string directory = Server.MapPath(@"~\Upload\Concert\EventCat\");
                Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, null, false);
                if (Save != 0)
                    throw (new Exception(Save.ToString()));
                #endregion SmallImage

            }
            else
            {
                if (hfImagename.Value != "")
                    Name = hfImagename.Value;
            }



            DataRow Dr_Save = EventCategory.InsertRow(txtName.Text, Convert.ToInt32(Request.QueryString["IdParent"]), Name,Int32.Parse(rbViewMode.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]) });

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
        catch (Exception ex)
        {
            if (ex.Message.ToString() == "-1")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "حجم  عکس زیاد می باشد"), true);
            if (ex.Message.ToString() == "-2")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
            return;
        }
    }
    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(44, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
            lblSizeImageSmall.Text = (dt.Rows[0]["ImageSmallW"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallW"].ToString()) + "*" + (dt.Rows[0]["ImageSmallH"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallH"].ToString());

            if (!string.IsNullOrEmpty(dt.Rows[0]["Color"].ToString()))
                hfColor.Value = dt.Rows[0]["Color"].ToString();

            SizeImage.Visible = true;
        }
        else
        {

            SizeImage.Visible = false;
            lblSizeImageW.Text = "";
            lblSizeImageH.Text = "";
            lblSizeImageSmall.Text = "";
        }
    }

    public void BindRadiobutton()

    {

        DataTable dt = Portal.TbPublic.SelectAll("", null  ,"","", "ConcertRegister", null);
        if (dt.Rows.Count > 0)
        {
            rbViewMode.DataSource = dt;
            rbViewMode.DataValueField = "Value";
            rbViewMode.DataTextField = "Name";
            rbViewMode.DataBind();
            rbViewMode.Items[0].Selected = true;
            
        }

    }
    private ImageCodecInfo GetEncoder(ImageFormat format)
    {
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();

        foreach (ImageCodecInfo codec in codecs)
        {
            if (codec.FormatID == format.Guid)
            {
                return codec;
            }
        }
        return null;
    }
}