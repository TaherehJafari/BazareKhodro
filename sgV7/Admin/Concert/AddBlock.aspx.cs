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

public partial class Admin_Concert_AddBlock : System.Web.UI.Page
{
     public static string  hallId = string.Empty;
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 86))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 86);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            BindDropDown();
            BindDropDownPisition();
           if (Request.QueryString["Id"] != null)
           {
               BindData();
               lblNotification.Visible = true;
           }
           //if (Request.QueryString["Halltype"] != null)
           //    divChairCount.Visible = true;
           //else
           //    divChairCount.Visible = false;
              
          GetSizeImage();
         
          if (Request.UrlReferrer != null)
          {
              
              var q = HttpUtility.ParseQueryString(Request.UrlReferrer.Query);
              hallId = q["HallId"];
          }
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
    public void BindDropDown()
    {
        DataTable dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DirectionHall" });
        drpDirection.DataSource = dt;
        drpDirection.DataTextField = "Name";
        drpDirection.DataValueField = "Value";
        drpDirection.DataBind();
    }
     public void BindDropDownPisition()
    {
        DataTable dt = TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "PositionBlock" });
        drpPosition.DataSource = dt;
        drpPosition.DataTextField = "Name";
        drpPosition.DataValueField = "Value";
        drpPosition.DataBind();
    }
    
    public void BindData()
    {
       
        DataTable dt = Block.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        txtName.Text = dt.Rows[0]["BlockName"].ToString();
        txtDescription.Text = dt.Rows[0]["BlockDes"].ToString();
        txtOrder.Text = dt.Rows[0]["BlockOrder"].ToString();
        drpDirection.SelectedValue = dt.Rows[0]["Direction"].ToString();
        drpPosition.SelectedValue= dt.Rows[0]["Position"].ToString();
        hfImagename.Value = dt.Rows[0]["BlockImage"].ToString();
       // txtChairCount.Text = dt.Rows[0]["ChairCount"].ToString();
       
      
        if (dt.Rows[0]["BlockImage"] != DBNull.Value)
        {
            hfImagename.Value = dt.Rows[0]["BlockImage"].ToString();
            btnDeleteImage.Visible = true;
            BlockImage.ImageUrl = "~/Upload/Concert/Block/" + dt.Rows[0]["BlockImage"].ToString();
            BlockImage.Visible = true;
        }
        else
        {
            btnDeleteImage.Visible = false;
            BlockImage.Visible = false;
        }



        chActive.Checked =bool.Parse(dt.Rows[0]["IsActive"].ToString() );
    }
    public void GetSizeImage()

    {
        DataTable dt = Portal.Setting.SelectRow(41, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();

            if ((dt.Rows[0]["ImageSmallW"].ToString().Length>0 ) || (dt.Rows[0]["ImageSmallH"].ToString().Length>0))
            lblSizeImageSmall.Text = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();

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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            string Name = null;

            if (FileUpload.HasFile)
            {
                if (hfImagename.Value != "")
                    Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
                else
                    Name = DateTime.Now.Ticks.ToString();
                int Save = 0;
                #region SmallImage
                int? Width = null;
                int? Height = null;
                if (lblSizeImageSmall.Text != "")
                {
                    Width = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                    Height = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
                }
                string directory = Server.MapPath(@"~\Upload\Concert\Block\");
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
            //int ChairCount = 0;
            //if (Request.QueryString["Halltype"] != null)
            //    ChairCount =Int32.Parse(txtChairCount.Text);
            DataRow Dr_Save = Block.InsertRow(txtName.Text, Name, Int32.Parse(txtOrder.Text), txtDescription.Text, Int32.Parse(hallId), Convert.ToInt32(drpDirection.SelectedValue), chActive.Checked, Convert.ToInt32(drpPosition.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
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

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Concert\\Block\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Concert\\Block\" + hfImagename.Value));
        }
       

        hfImagename.Value = "";
        DataRow Dr_Delete = Portal.Block.DeleteImage(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        BlockImage.ImageUrl = "";
        if (Dr_Delete != null)
        {
            if (Convert.ToBoolean(Dr_Delete[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", Dr_Delete[1].ToString()), true);
        }
            UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
}