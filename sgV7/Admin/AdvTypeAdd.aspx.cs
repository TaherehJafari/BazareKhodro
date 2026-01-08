using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Configuration;

public partial class Admin_AdvTypeAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 130))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 130);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }

            if (Request.QueryString["Id"].Length != 0)
                BindData();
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
        DataTable dtType = AdvType.SelectAll(new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
        if (dtType.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(dtType.Rows[0]["TypeName"]);

            if (dtType.Rows[0]["TypeImage"] != DBNull.Value)
            {
                hfImagename.Value = dtType.Rows[0]["TypeImage"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/Image/Small/" + dtType.Rows[0]["TypeImage"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
        }
    }
    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\\Large\" + hfImagename.Value));
        }

        hfImagename.Value = "";
        AdvType.DeleteImage(Convert.ToInt32(Request.QueryString["Id"]));
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string fileName = null;
        if (fUploadImage.HasFile || hfFileUploadImage.Value != "")
        {
            if (hfImagename.Value != "")
                fileName = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
            else
                fileName = DateTime.Now.Ticks.ToString();
            
            string fileExtension = "";
            int imgWidth = 0;
            int imgHeight = 0;
            int imgSmallH = 130;
            int imgSmallW = 130;
            DataTable dt = Portal.Setting.SelectRow(63, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
            if (dt.Rows.Count > 0)
            {
                try
                {
                    imgSmallH = Convert.ToInt32(dt.Rows[0]["ImageSmallH"].ToString());
                }
                catch
                {
                    imgSmallH = 130;
                }
                try
                {
                    imgSmallW = Convert.ToInt32(dt.Rows[0]["ImageSmallW"].ToString());
                }
                catch
                {
                    imgSmallW = 130;
                }
                try
                {
                    imgWidth = Convert.ToInt32(dt.Rows[0]["ImageLargeW"].ToString());
                }
                catch
                {
                    imgWidth = 0;
                }
                try
                {
                    imgHeight = Convert.ToInt32(dt.Rows[0]["ImageLargeH"].ToString());
                }
                catch
                {
                    imgHeight = 0;
                }
            }

            fileExtension = System.IO.Path.GetExtension(fUploadImage.FileName).ToLower();

            if (!string.IsNullOrEmpty(fileName))
            {
                if ((fileExtension != ".jpg") && (fileExtension != ".gif") && (fileExtension != ".bmp") && (fileExtension != ".png") && (fileExtension != ".jpeg") && (fileExtension != ".jpe"))
                {
                    throw (new Exception("فایل عکس نامعتبر است"));
                }
                else
                {
                    Bitmap bmp1 = new Bitmap(fUploadImage.PostedFile.InputStream);

                    System.Drawing.Imaging.ImageCodecInfo PngEncoder = GetEncoder(ImageFormat.Jpeg);
                    switch (fileExtension)
                    {
                        case ".gif":
                            PngEncoder = GetEncoder(ImageFormat.Gif);
                            break;
                        case ".png":
                            PngEncoder = GetEncoder(ImageFormat.Png);
                            break;
                    }

                    System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;
                    System.Drawing.Imaging.EncoderParameters myEncoderParameters = new System.Drawing.Imaging.EncoderParameters(1);
                    System.Drawing.Imaging.EncoderParameter myEncoderParameter = new System.Drawing.Imaging.EncoderParameter(myEncoder, 80L);
                    myEncoderParameters.Param[0] = myEncoderParameter;
                    #region Large


                    string directoryNortmal = HttpContext.Current.Server.MapPath("~/Upload/Image/Large/");
                    if (imgWidth == 0 && imgHeight == 0)
                    {
                        fUploadImage.SaveAs(directoryNortmal + fileName + fileExtension);
                    }
                    else
                    {
                        Bitmap lBMP = new Bitmap(bmp1, imgWidth, imgHeight);
                        Graphics oGraphicsl = Graphics.FromImage(lBMP);
                        oGraphicsl.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        oGraphicsl.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        oGraphicsl.DrawImage(bmp1, 0, 0, imgWidth, imgHeight);
                        ImageConverter ss = new ImageConverter();
                        byte[] by = (byte[])ss.ConvertTo(lBMP, typeof(byte[]));

                        if (by.Length >= 150000 || fileExtension == ".jpg")
                        {
                            lBMP.Save(directoryNortmal + fileName + fileExtension, GetEncoder(ImageFormat.Jpeg), myEncoderParameters);
                        }
                        else
                        {
                            if (fileExtension == ".png")
                                lBMP.Save(directoryNortmal + fileName + fileExtension, PngEncoder, myEncoderParameters);
                        }
                    }
                    #endregion

                    #region Small
                    string directorySmall = HttpContext.Current.Server.MapPath("~/Upload/Image/Small/");
                    Bitmap lBMPSmall = new Bitmap(bmp1, imgSmallW, imgSmallH);
                    Graphics oGraphicslS = Graphics.FromImage(lBMPSmall);
                    oGraphicslS.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    oGraphicslS.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    oGraphicslS.DrawImage(bmp1, 0, 0, imgSmallW, imgSmallH);
                    ImageConverter small = new ImageConverter();
                    byte[] bys = (byte[])small.ConvertTo(lBMPSmall, typeof(byte[]));
                    lBMPSmall.Save(directorySmall + fileName + fileExtension, GetEncoder(ImageFormat.Png), myEncoderParameters);
                    #endregion Small

                    fileName += fileExtension;
                }
            }
        }
        else
        {
            if (hfImagename.Value != "")
                fileName = hfImagename.Value;
        }

        DataTable DtSave = AdvType.Save(txtTitle.Text, string.Empty, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "TypeImage", fileName });
        if (DtSave != null)
        {
            if (Convert.ToBoolean(DtSave.Rows[0]["Valid"]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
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