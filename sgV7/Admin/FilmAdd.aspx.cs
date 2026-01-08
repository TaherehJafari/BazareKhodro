using System;
using System.Web.UI;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Drawing.Imaging;
using System.Configuration;
using System.Text;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_Film : System.Web.UI.Page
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
            txtDescriprion.SettingsHtmlEditing.AllowFormElements = true;

            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 19))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 19);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");

                }
            }
            GetSizeImage();
            PageDrop();
            if (Request.QueryString["Id"] != "" && Request.QueryString["Id"].ToString()!="0")
                BindData();
            else
            {
                if (Request.QueryString["EventId"] != null && Request.QueryString["EventId"] != "0")
                {
                    divDes.Visible = divSummery.Visible = Password.Visible = divComment.Visible = Show.Visible = divmeta.Visible = divKeyword.Visible = divlike.Visible = false;
                    divlike.Visible = divCountVisit.Visible = divAutoPlay.Visible = divAutoRePlay.Visible = divshowwithvideo.Visible = false;
                    divTypeFilm.Visible = true;
                }
                else
                {
                    divDes.Visible = divSummery.Visible = Password.Visible = divComment.Visible = Show.Visible = divmeta.Visible = divKeyword.Visible = divlike.Visible = true;
                    divlike.Visible = divCountVisit.Visible = divAutoPlay.Visible = divAutoRePlay.Visible = divshowwithvideo.Visible = true;
                    divTypeFilm.Visible = false;
                }
            }
        }
        if (Request.QueryString["IsFilm"] == "0")
        {
            divFilm.Visible = false;
            //Password.Visible = true;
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
        DataTable Dt_Film = Portal.Film.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Film.Rows.Count > 0)
        {
            txtPass.Text = Function.GetNullString(Dt_Film.Rows[0]["Password"]);
            if (Dt_Film.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_Film.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/Film/Small/" + Dt_Film.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
            drpComment.SelectedValue = Function.GetNullString(Dt_Film.Rows[0]["Comment"]);
            rbType.SelectedValue = Function.GetNullString(Dt_Film.Rows[0]["Type"]);
            if (rbType.SelectedValue == "1")
            {
                divGetScript.Visible = true;
                txtGetScript.Text = Function.GetNullString(Dt_Film.Rows[0]["ValueType"]);
                divAutoPlay.Visible = divAutoRePlay.Visible = false;

            }
            else if (rbType.SelectedValue == "3")
            {
                divGetAddress.Visible = true;
                txtGetAddress.Text = Function.GetNullString(Dt_Film.Rows[0]["ValueType"]);
                if(Dt_Film.Rows[0]["ProductId"].ToString()!="0")
                    divAutoPlay.Visible = divAutoRePlay.Visible = false;
                else
                divAutoPlay.Visible = divAutoRePlay.Visible = true;
            }
            else
            {
                hfNameVido.Value = Function.GetNullString(Dt_Film.Rows[0]["ValueType"]);
                divFilm.Visible = true;
                divAutoPlay.Visible = divAutoRePlay.Visible = true;
            }



            txtTitle.Text = Function.GetNullString(Dt_Film.Rows[0]["Title"]);
            txtSummery.Text = Function.GetNullString(Dt_Film.Rows[0]["Summery"]);
            txtDescriprion.Html = Function.GetNullString(Dt_Film.Rows[0]["Description"]);
            txtKeyword.Text = Function.GetNullString(Dt_Film.Rows[0]["Keyword"]);
            txtDescriptionMeta.Text = Function.GetNullString(Dt_Film.Rows[0]["MetaDescription"]);
            chCountVisit.Checked = bool.Parse(Function.GetNullString(Dt_Film.Rows[0]["ActiveShowWebsite"]));
            chLike.Checked = bool.Parse(Function.GetNullString(Dt_Film.Rows[0]["ActiveLike"]));
            ChAutoPlay.Checked = bool.Parse(Function.GetNullString(Dt_Film.Rows[0]["AutoStart"]));
            ChAutoReplay.Checked = bool.Parse(Function.GetNullString(Dt_Film.Rows[0]["AutoReply"]));
            chVideoTag.Checked = bool.Parse(Function.GetNullString(Dt_Film.Rows[0]["UseVideoTag"]));
            GetSizeImage();
            if (Dt_Film.Rows[0]["ProductId"].ToString() != "0")
            {
                divDes.Visible = divSummery.Visible = Password.Visible = divComment.Visible = Show.Visible = divmeta.Visible = divKeyword.Visible = divlike.Visible = false;
                divlike.Visible = divCountVisit.Visible = divAutoPlay.Visible = divAutoRePlay.Visible = divshowwithvideo.Visible = false;
                divTypeFilm.Visible = true;
                rbtypeFilm.SelectedValue= Function.GetNullString(Dt_Film.Rows[0]["VideoType"]);
                rbtypeFilm.Enabled = false;
            }
            else
            {
                divDes.Visible = divSummery.Visible = Password.Visible = divComment.Visible = Show.Visible = divmeta.Visible = divKeyword.Visible = divlike.Visible = true;
                divlike.Visible = divCountVisit.Visible = divAutoPlay.Visible = divAutoRePlay.Visible = divshowwithvideo.Visible = true;
                divTypeFilm.Visible = false;
            }
        }
    }


    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Film\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Film\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Film\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Film\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        Portal.Image.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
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

    public void GetSizeImage()
    {
        try
        {
            DataTable dt = Portal.Setting.SelectRow(8, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
            if (dt.Rows.Count > 0)
            {

                lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
                lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
                lblSizeImageSmall.Value = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();
            }
        }
        catch
        { }
    }

    public void PageDrop()
    {
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Comment" });
        drpComment.DataSource = dt;
        drpComment.DataTextField = "Name";
        drpComment.DataValueField = "Value";
        drpComment.DataBind();
        // TypeFilmInfo
        DataTable dtTypeFilmInfo = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "TypeFilmInfo" });
        rbType.DataSource = dtTypeFilmInfo;
        rbType.DataTextField = "Name";
        rbType.DataValueField = "Value";
        rbType.DataBind();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["Admin"] != null)
            {
                string Name = null;

                if (ftpImage.HasFile)
                {

                    if (hfImagename.Value != "")
                        Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
                    int Save = 0;

                    #region SmallImage
                    int? Width = null;
                    int? Height = null;
                    if (lblSizeImageSmall.Value != "")
                    {
                        Width = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[0]);
                        Height = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[1]);
                    }
                    string directory = Server.MapPath(@"~\Upload\Film\Small\\");
                    Save = ImgeFixSize.SaveImage(ref Name, ftpImage, directory, Width, Height, hfColor.Value, ChekRsize.Checked);
                    if (Save != 0)
                        throw (new Exception(Save.ToString()));
                    #endregion SmallImage

                    #region LargeImage
                    int? WidthLarge = null;
                    int? HeightLarge = null;
                    if (lblSizeImageW.Text != "")
                        WidthLarge = Convert.ToInt32(lblSizeImageW.Text);
                    if (lblSizeImageH.Text != "")
                        HeightLarge = Convert.ToInt32(lblSizeImageH.Text);

                    string directoryLarge = Server.MapPath(@"~\Upload\Film\Large\\");
                    Save = ImgeFixSize.SaveImage(ref Name, ftpImage, directoryLarge, WidthLarge, HeightLarge, hfColor.Value, ChekRsize.Checked, false);
                    if (Save != 0)
                        throw (new Exception(Save.ToString()));
                    #endregion LargeImage


                }
                else
                    Name = hfImagename.Value;

                string nameFilm = hfNameVido.Value;
                string directoryVido = Server.MapPath(@"~\Upload\Film\Video\\");


                if (ftpFilm.HasFile)
                {
                    string extension = null;
                    extension = System.IO.Path.GetExtension(ftpFilm.FileName).ToLower();
                    if ((extension != ".mp4") && (extension != ".flv"))
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("ShowAlert('{0}')", "فایل ارسالی باید فیلم باشد"), true);
                        return;
                    }
                    else
                    {
                        if (hfNameVido.Value == "" || ftpFilm.HasFile)
                            nameFilm = ftpFilm.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;

                        ftpFilm.SaveAs(directoryVido + nameFilm);
                    }
                }

                string ValueTyp = "";
                if (rbType.SelectedValue == "1")//کد اسکریپت از سایت های دیگر
                    ValueTyp = txtGetScript.Text;
                else if (rbType.SelectedValue == "2")
                    ValueTyp = Function.GetNullString(nameFilm);
                else
                    ValueTyp = txtGetAddress.Text;

                DataRow Dr_Save = Film.InsertRow(ValueTyp, txtTitle.Text, Function.GetNullString(Name), txtDescriprion.Html, txtKeyword.Text,
                    Function.GetNotNullIntegerValue(Session["Admin"]), DateTime.Now, Int16.Parse(rbType.SelectedValue), txtSummery.Text, chLike.Checked,
                    chCountVisit.Checked, txtDescriptionMeta.Text, Int16.Parse(drpComment.SelectedValue), ChAutoPlay.Checked, ChAutoReplay.Checked, chVideoTag.Checked,
                    new object[] { "Id", (Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "Password", txtPass.Text, "ProductId", Request.QueryString["EventId"].ToString(), "VideoType",rbtypeFilm.SelectedValue });

                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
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


    protected void rbType_SelectedIndexChanged(object sender, EventArgs e)
    {
        //TypeFilmInfo=1,2,3
        if (rbType.SelectedValue == "1")//اسکریپت از سایت های دیگر
        {
            divGetScript.Visible = true;
            divGetAddress.Visible = false;
            divFilm.Visible = false;
            divAutoPlay.Visible = false;
            divAutoRePlay.Visible = false;
        }
        else if (rbType.SelectedValue == "2")
        {
            divGetScript.Visible = false;
            divGetAddress.Visible = false;
            divFilm.Visible = true;
            divAutoPlay.Visible = true;
            divAutoRePlay.Visible = true;
        }
        else
        {
            divGetScript.Visible = false;
            divGetAddress.Visible = true;
            divFilm.Visible = false;
            if (Request.QueryString["EventId"] != null && Request.QueryString["EventId"] != "0")
                divAutoPlay.Visible = divAutoRePlay.Visible = false;
            else
                divAutoPlay.Visible = divAutoRePlay.Visible = true;
           

        }


    }
}