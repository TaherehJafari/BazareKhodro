using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Drawing.Imaging;
using Portal;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

public partial class Admin_ImageAdd : System.Web.UI.Page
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
            txtDescription.SettingsHtmlEditing.AllowFormElements = true;
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 17))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 17);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }

            try
            {
                PageDrop();
            }
            catch { }
            if (Request.QueryString["Id"] != "")
            {
                BindData();
            }
            else
                GetSizeImage();

            if (!string.IsNullOrEmpty(Request.QueryString["Categories"])&& !string.IsNullOrEmpty(Request.QueryString["Product"]))
            {
                DataTable dt = ProductDetail.SelectProductDetailParentResult(Convert.ToInt32(Request.QueryString["Categories"]));
                if (dt.Rows.Count > 0)
                {
                    rpParent.DataSource = dt;
                    rpParent.DataBind();
                }
            }
        }
    }
    protected void txtDescription_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = true;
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
    public void PageDrop()
    {
        int Value = 0;
        if (Function.GetNullString(Request.QueryString["Product"]) != null)
            Value = 1;
        else if (Function.GetNullString(Request.QueryString["ShopProduct"]) != null)
            Value = 70;
        else if (Function.GetNullString(Request.QueryString["Categories"]) != null)
            Value = 2;
        else if (Function.GetNullString(Request.QueryString["menu"]) != null)
            Value = 3;
        else if (Function.GetNullString(Request.QueryString["HallImage"]) != null)
            Value = 11;
        else if (Function.GetNullString(Request.QueryString["EventId"]) != null)
            Value = 12;
        else if (Function.GetNullString(Request.QueryString["Advertisment"]) != null)
            Value = 63;
        
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Image", "Value1", Value });
        drpPublic.DataSource = dt;
        drpPublic.DataTextField = "Name";
        drpPublic.DataValueField = "Value";
        drpPublic.DataBind();

        if ((Request.QueryString["Product"] != "") || (Request.QueryString["EventId"] != ""))
        {
            drpPublic.SelectedValue = "13";
            txtShow.InnerHtml = "نمایش به عنوان پیش فرض";
            Hover.Visible = true;
        }
        switch (drpPublic.SelectedValue)
        {
            case "1":

                //case "27":

                divshowdate.Visible = true;
                divshowTime.Visible = true;
                break;
            case "57": //چندین عکس وارد می شود ولی فقط عکسی که نمایش به عنوان پیش فرض دارد نمایش داده می شود.
            case "53":
            case "61":
            case "49":
                Hover.Visible = divChangeShow.Visible = divshowdate.Visible = divshowTime.Visible = false;
                Show.Visible = true;
                break;

            case "55":
                Show.Visible = Hover.Visible = false;
                break;
            case "51"://بنر کنسرت
            case "56":
            case "69":
            case "78":

                txtShow.InnerHtml = "فعال";
                Hover.Visible = false;
                Show.Visible = true;
                break;
            case "68"://بنر فبلم
                txtShow.InnerHtml = "فعال";
                Hover.Visible = false;
                Show.Visible = true;
                divChangeShow.Visible = false;
                divshowdate.Visible = true;
                divshowTime.Visible = true;
                break;
            default:
                divshowdate.Visible = false;
                divshowTime.Visible = false;
                Show.Visible = Hover.Visible = divChangeShow.Visible = true;
                break;
        }
    }
    public void BindData()
    {
        DataTable Dt_Image = Portal.Image.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Image.Rows.Count > 0)
        {
            if (Dt_Image.Rows[0]["PositionId"].ToString()=="68"|| Dt_Image.Rows[0]["PositionId"].ToString() == "1")//Dt_Image.Rows[0]["ExpireDate"] != DBNull.Value
            {
                divshowdate.Visible = true;
                divshowTime.Visible = true;
                if (Dt_Image.Rows[0]["ExpireDate"] != DBNull.Value)
                {
                    DateTime date = (DateTime)(Dt_Image.Rows[0]["ExpireDate"]);
                    StartDate.Text = Function.ConvertToShamsi(date.Date);
                    MKB.TimePicker.TimeSelector.AmPmSpec am_pm;
                    if ((date.ToString("tt") == "AM") || (date.ToString("tt") == "ق.ظ"))
                    {
                        am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.AM;
                    }
                    else
                    {
                        am_pm = MKB.TimePicker.TimeSelector.AmPmSpec.PM;
                    }
                    TimeSelectorStart.SetTime(date.Hour, date.Minute, am_pm);
                }
            }

            if (Dt_Image.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_Image.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/Image/Small/" + Dt_Image.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
            drpPublic.Enabled = false;
            
            if ((Dt_Image.Rows[0]["PositionId"].ToString()=="57")||(Dt_Image.Rows[0]["PositionId"].ToString() == "61") || (Dt_Image.Rows[0]["PositionId"].ToString() == "49") || (Dt_Image.Rows[0]["PositionId"].ToString() == "53"))//تصویر بلیت کنسرت
                 Hover.Visible = divChangeShow.Visible = false;
            if ((Dt_Image.Rows[0]["PositionId"].ToString() == "55"))
                Show.Visible = Hover.Visible = false;
            if ((Dt_Image.Rows[0]["PositionId"].ToString() == "51")|| (Dt_Image.Rows[0]["PositionId"].ToString() == "56") || (Dt_Image.Rows[0]["PositionId"].ToString() == "69") || (Dt_Image.Rows[0]["PositionId"].ToString() == "68") || (Dt_Image.Rows[0]["PositionId"].ToString() == "78"))
            {
                txtShow.InnerHtml = "فعال";
                Hover.Visible = false;
            }
            drpPublic.SelectedValue = Function.GetNullString(Dt_Image.Rows[0]["PositionId"]);
            txtAdress.Text = Function.GetNullString(Dt_Image.Rows[0]["Adress"]);
            txttitle.Text = Function.GetNullString(Dt_Image.Rows[0]["Title"]);
            txtDescription.Html = Function.GetNullString(Dt_Image.Rows[0]["Description"]);
            chbShow.Checked = Function.GetNotNullBooleanValue(Dt_Image.Rows[0]["IsShow"]);
            chbHover.Checked = Function.GetNotNullBooleanValue(Dt_Image.Rows[0]["IsHover"]);
            GetSizeImage();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        
        try
        {
            if (Session["Admin"] != null)
            {
                string Name = null;
                string Url = null;
                bool isBanner = false;

                //فقط برای شاهین شو این تغییر اعمال شود
                //if (drpPublic.SelectedItem.Value == "1" || drpPublic.SelectedItem.Value == "3" || drpPublic.SelectedItem.Value == "29")
                //    isBanner = true;

                if (FileUpload.HasFile || hfFileUploadImage.Value != "")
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
                 
                    string directory = Server.MapPath(@"~\Upload\Image\Small\\");
                    
                        Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, hfColor.Value, ChekRsize.Checked, true, isBanner);
                                      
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

                    string directoryLarge = Server.MapPath(@"~\Upload\Image\Large\\");
                    Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directoryLarge, WidthLarge, HeightLarge, hfColor.Value, ChekRsize.Checked, false, isBanner);
                    if (Save != 0)
                        throw (new Exception(Save.ToString()));
                    #endregion LargeImage
                   
                }
                else
                {
                    if (hfImagename.Value != "")
                        Name = hfImagename.Value;
                    else
                        throw (new Exception("-3"));
                }
               
                #region ImageDetailResult
                StringBuilder DetailResualt = new StringBuilder("<root>");
                foreach (RepeaterItem item in rpParent.Items)
                {
                    Repeater rp = (Repeater)item.FindControl("rpPChield");

                    foreach (RepeaterItem itch in rp.Items)
                    {
                        HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                        HiddenField hfType = (HiddenField)itch.FindControl("hfType");

                        switch (Convert.ToInt16(hfType.Value))
                        {
                            case 5:
                            case 3:
                                Repeater rep = (Repeater)itch.FindControl("rpValue");
                                foreach (RepeaterItem itemValue in rep.Items)
                                {
                                    HiddenField hfIdDetail = (HiddenField)itemValue.FindControl("hfIdDetail");
                                    CheckBox chbSelect = (CheckBox)itemValue.FindControl("chbSelect");
                                    if (chbSelect.Checked)
                                    {
                                        DetailResualt.Append("<it><PId>" + hfid.Value + "</PId><DId>" + hfIdDetail.Value + "</DId>");
                                        DetailResualt.Append("</it>");
                                    }
                                }
                                break;
                        }
                    }
                }
                DetailResualt.Append("</root>");
                #endregion ImageDetailResult


                if (Function.GetNullString(txtAdress.Text) != null)
                    if (txtAdress.Text.ToString().StartsWith("http"))
                        Url = txtAdress.Text;
                    else
                        Url = "http://" + txtAdress.Text;
                
                string product = null;
                if (!string.IsNullOrEmpty(Request.QueryString["Product"]) )
                    product = Function.GetNullString(Request.QueryString["Product"]);
                if (!string.IsNullOrEmpty(Request.QueryString["ShopProduct"]))
                    product = Function.GetNullString(Request.QueryString["ShopProduct"]);
                if (product == null && !string.IsNullOrEmpty(Request.QueryString["Categories"]))
                    product = Function.GetNullString(Request.QueryString["Categories"]);
                if (product == null && !string.IsNullOrEmpty(Request.QueryString["menu"]))
                    product = Function.GetNullString(Request.QueryString["menu"]);
                if (product == null && !string.IsNullOrEmpty( Request.QueryString["HallImage"] ))
                    product = Function.GetNullString(Request.QueryString["HallImage"]);
                if (product == null && !string.IsNullOrEmpty( Request.QueryString["EventId"]))
                    product = Function.GetNullString(Request.QueryString["EventId"]);
                if (product == null && !string.IsNullOrEmpty( Request.QueryString["Advertisment"]))
                    product = Function.GetNullString(Request.QueryString["Advertisment"]);
                DateTime? result = null;
                if (StartDate.Text.Length > 0)
                {
                    string timestart = TimeSelectorStart.Date.ToString("hh:mm tt", CultureInfo.InvariantCulture);
                    DateTime timestart24 = DateTime.Parse(timestart);
                    timestart = timestart24.ToString("HH:mm", CultureInfo.CurrentCulture);
                    TimeSpan t2 = TimeSpan.Parse(timestart);
                    DateTime? dt = Function.ConvertToMiladi(StartDate.Text);
                    result = dt + t2;
                }
               
                DataRow Dr_Save = Portal.Image.InsertRow(Function.GetNullString(Name), Function.GetNotNullIntegerValue(drpPublic.SelectedValue), Url, txttitle.Text, Function.GetNotNullIntegerValue(Session["Admin"]), DateTime.Now, DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString(), result, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "Product", product, "IsShow", chbShow.Checked, "IsHover", chbHover.Checked, "Description", txtDescription.Html.Replace("&#39;", "'") });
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
        catch (Exception ex)

        {
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')","ffffffffffffffffffff" +ex.Message), true);
            if (ex.Message.ToString() == "-1")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "حجم  عکس زیاد می باشد"), true);
            if (ex.Message.ToString() == "-2")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);

            if (ex.Message.ToString() == "-3")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "عکس را انتخاب کنید"), true);

            return;
        }
    }
    private static Size GetNewImageSize(int width, int height, int maxSize)
    {
        double multiplier;
        if (width > maxSize)
        {
            if (width > height)
            {
                // Landscape
                multiplier = (double)maxSize / (double)width;
            }
            else
            {
                // Portrait
                multiplier = (double)maxSize / (double)height;
            }
            return new Size(Convert.ToInt32(multiplier * width), Convert.ToInt32(multiplier * height));
        }
        else
            return new Size(Convert.ToInt32(width), Convert.ToInt32(height));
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
    protected void drpPublic_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetSizeImage();
        DropDownList drp = (DropDownList)sender;
        divshowdate.Visible = false;
        divshowTime.Visible = false;
        switch (drp.SelectedValue)
        {
            case "1":
               
            //case "25":
             
            //case "26":
                
            //case "27":
               
            //case "51":
                 divshowdate.Visible = true;
                 divshowTime.Visible = true;
                break;
            case "57": //چندین عکس وارد می شود ولی فقط عکسی که نمایش به عنوان پیش فرض دارد نمایش داده می شود.
            case "53":
            case "61":
            case "49":
            Hover.Visible = divChangeShow.Visible = false;
                Show.Visible = true;
                break;
           
            case "55":
                Show.Visible = Hover.Visible =  false;
                break;
            case "51":
            case "56":
            case "69":
            case "78":
                txtShow.InnerHtml = "فعال";
                Hover.Visible = false;
                Show.Visible = true;
                divChangeShow.Visible = false;
                break;
           case "68"://بنر فبلم
                txtShow.InnerHtml = "فعال";
                Hover.Visible = false;
                Show.Visible = true;
                divChangeShow.Visible = false;
                divshowdate.Visible = true;
                divshowTime.Visible = true;
                break;
            default:
               divshowdate.Visible = false;
               divshowTime.Visible = false;
                Show.Visible = Hover.Visible = divChangeShow.Visible = true;
                break;
        }
       
    }
    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(Convert.ToInt32(drpPublic.SelectedValue), ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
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
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = Portal.Image.ImageDetailResultSelect(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), 
                Function.GetIntegerValue(Request.QueryString["Product"]), Int32.Parse(Session["Admin"].ToString()));
            Repeater rp = (Repeater)e.Item.FindControl("rpPChield");
            rp.DataSource = dt;
            rp.DataBind();
        }
    }
    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DropDownList drpValueList = (DropDownList)e.Item.FindControl("drpValueList");
            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
            PlaceHolder plc = (PlaceHolder)e.Item.FindControl("plcType");
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsShow")))
            {
                switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
                {
                    case 3:
                    case 5:
                        Repeater rep = (Repeater)e.Item.FindControl("rpValue");
                        DataTable dt = Portal.Image.ImageDetailResultSelectValue(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), 
                            Function.GetIntegerValue(Request.QueryString["Product"]), Function.GetIntegerValue(Request.QueryString["Id"]), Int32.Parse(Session["Admin"].ToString()));
                        rep.DataSource = dt;
                        rep.DataBind();
                        break;
                }
                dvMain.Visible = true;
            }
        }
    }
    protected void rpValue_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField ProductDetailId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            CheckBox chbSelect = (CheckBox)e.Item.FindControl("chbSelect");
            HiddenField hfId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            bool Id = false;

            if (chbSelectValue.Value != string.Empty)
                Id = (from i in chbSelectValue.Value.ToString().Split(';') where (i.Split('/')[1].ToString() == ProductDetailId.Value) && (i.Split('/')[2].ToString() == ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()) select new { i }).Any();

            if (Id == false)
            {
                chbSelectValue.Value += chbSelectValue.Value != "" ? ";" : "";
                chbSelectValue.Value += chbSelect.UniqueID.ToString() + "/" + ProductDetailId.Value + "/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString() + "/" + chbSelect.Checked;
            }
        }
    }
}
