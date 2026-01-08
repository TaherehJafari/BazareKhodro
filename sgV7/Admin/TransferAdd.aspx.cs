using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_TransferAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 48))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 48);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");

                }
            }
            if (Request.QueryString["Id"] != "")
            {
                BindData();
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

    public void BindData()
    {
        DataTable Dt_ProductDetail = Portal.Transfer.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_ProductDetail.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_ProductDetail.Rows[0]["Title"]);
            txtDescription.Text = Function.GetNullString(Dt_ProductDetail.Rows[0]["Description"]);
            txtPrice.Text = Function.GetNullString(Dt_ProductDetail.Rows[0]["Price"]);
            txtPriceDesc.Text = Function.GetNullString(Dt_ProductDetail.Rows[0]["PriceDesc"]);
            chPriceIsDefine.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["PriceIsDefine"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["IsShow"]);
           
            if (Dt_ProductDetail.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_ProductDetail.Rows[0]["Image"].ToString();
                ProductImage.ImageUrl = "~/Upload/Transfer/Small/" + Dt_ProductDetail.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                ProductImage.Visible = false;
            }
        }
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            string name = hfImagename.Value;
            if (FileUpload.HasFile)
            {
                string extension = null;
                extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();
                if ((extension != ".jpg") && (extension != ".gif") && (extension != ".bmp") && (extension != ".png") && (extension != ".dib") && (extension != ".jpeg") && (extension != ".jpe") && (extension != ".jfif") && (extension != ".tif") && (extension != ".tiff"))
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("ShowAlert('{0}')", "فایل ارسالی باید تصویر باشد"), true);
                    return;
                }
                else
                {

                    if (hfImagename.Value == "")
                        name = FileUpload.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;

                    int newWidth = 50;
                    int newHeight = 50;//newWidth / sngRatio;
                    int LargWidth = 200;
                    int LargHeight = 200;
                    //  DataTable dt = Portal.Setting.SelectRow(Convert.ToInt32(drpPublic.SelectedValue), ConfigurationManager.AppSettings["Master"].ToString(), "Image");
                    //if (dt.Rows.Count > 0)
                    //{
                    if (lblSizeImageSmall.Value != "")
                    {
                        newWidth = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[0]);
                        newHeight = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[1]);
                    }
                    if (lblSizeImageW.Text != "")
                    {
                        LargWidth = Convert.ToInt32(lblSizeImageW.Text);
                        LargHeight = Convert.ToInt32(lblSizeImageH.Text);
                    }
                    //}


                    Bitmap bmp1 = new Bitmap(FileUpload.FileContent);
                    ImageCodecInfo PngEncoder = GetEncoder(ImageFormat.Jpeg);
                    switch (extension)
                    {
                        case ".gif":
                            PngEncoder = GetEncoder(ImageFormat.Gif);
                            break;
                        case ".png":
                            PngEncoder = GetEncoder(ImageFormat.Png);
                            break;

                    }


                    System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;
                    EncoderParameters myEncoderParameters = new EncoderParameters(1);
                    EncoderParameter myEncoderParameter = new EncoderParameter(myEncoder, 80L);
                    myEncoderParameters.Param[0] = myEncoderParameter;

                    #region small

                    string directory = Server.MapPath(@"~\Upload\Transfer\Small\\");
                    if (extension == ".gif")
                        bmp1.Save(directory + name);
                    else
                    {

                        Bitmap lBMPS = new Bitmap(bmp1, newWidth, newHeight);
                        Graphics oGraphicsS = Graphics.FromImage(lBMPS);
                        oGraphicsS.SmoothingMode = SmoothingMode.AntiAlias;
                        oGraphicsS.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        oGraphicsS.DrawImage(bmp1, 0, 0, newWidth, newHeight);
                        ImageConverter small = new ImageConverter();
                        byte[] byS = (byte[])small.ConvertTo(lBMPS, typeof(byte[]));
                        if (byS.Length >= 150000 || extension == ".jpg")
                        {
                            lBMPS.Save(directory + name, GetEncoder(ImageFormat.Jpeg), myEncoderParameters);
                            lBMPS.Dispose();
                        }
                        else
                        {
                            if (extension == ".png")
                                lBMPS.Save(directory + name, PngEncoder, myEncoderParameters);
                        }
                    }
                    #endregion small

                    #region Large

                    string directoryNortmal = Server.MapPath(@"~\Upload\Transfer\Large\\");

                    if (bmp1.Size.Height == LargHeight && bmp1.Size.Width == LargWidth)
                    {
                        FileUpload.SaveAs(directoryNortmal + name);
                    }
                    else
                    {
                        Bitmap lBMP = new Bitmap(bmp1, LargWidth, LargHeight);
                        if (extension == ".gif")
                            lBMP.Save(directoryNortmal + name);
                        else
                        {
                            Graphics oGraphicsl = Graphics.FromImage(lBMP);
                            oGraphicsl.SmoothingMode = SmoothingMode.AntiAlias;
                            oGraphicsl.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            oGraphicsl.DrawImage(bmp1, 0, 0, LargWidth, LargHeight);
                            ImageConverter ss = new ImageConverter();
                            byte[] by = (byte[])ss.ConvertTo(lBMP, typeof(byte[]));


                            if (by.Length >= 150000 || extension == ".jpg")
                            {

                                lBMP.Save(directoryNortmal + name, GetEncoder(ImageFormat.Jpeg), myEncoderParameters);
                                lBMP.Dispose();

                            }
                            else
                            {
                                if (extension == ".png")
                                    lBMP.Save(directoryNortmal + name, PngEncoder, myEncoderParameters);

                            }
                        }
                    }
                    #endregion

                }
            }




            DataRow Dr_Save = Transfer.InsertRow(txtTitle.Text, txtDescription.Text, Function.GetNullString(name), Function.GetNotNullIntegerValue(Session["Admin"]), DateTime.Now, chPriceIsDefine.Checked, Function.GetNotNullIntegerValue(txtPrice.Text.Replace(",", "")), txtPriceDesc.Text, ChbIsShow.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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
    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(10, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {

            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
            lblSizeImageSmall.Value = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();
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