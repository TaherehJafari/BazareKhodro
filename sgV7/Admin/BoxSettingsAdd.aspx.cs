using DevExpress.Web;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;

public partial class Admin_BoxSettings : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 11))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 11);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            ViewState["SelectedFields"] = ",";
            if (!string.IsNullOrEmpty(Request.QueryString["ShowScript"]))
                BindScript(Request.QueryString["Id"]);
            else
            {
                bindModule();
                if (Request.QueryString["Id"] != "")
                    BindData();
            }
        }
        BindTree();
        BindTreeCat();
        ///////////////////my change  add rdTypeBox.SelectedValue == "6" rdTypeBox.SelectedValue == "6"  ||  
        if (rdTypeBox.SelectedValue == "5" || rdTypeBox.SelectedValue == "7" || rdTypeBox.SelectedValue == "10")
        {
            PlcPaging.Visible = true;
        }
        else
            PlcPaging.Visible = false;
        if (ChbPage.Checked == true)
        {
            ShowPagingSetting.Style.Add("display", "inline");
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
    public void BindTreeCat()
    {
        if ((rdTypeModule.SelectedValue == "4" && rdTypeBox.SelectedValue == "14")||(rdTypeBox.SelectedValue == "21"))
        {
            int? Id = null;
            if (Request.QueryString["Id"] != "")
                Id = Convert.ToInt32(Request.QueryString["Id"]);

            if(rdTypeBox.SelectedValue == "21")
                treeList.DataSource = BoxSettings.SelectAllForHall(Id, Convert.ToInt32(rdTypeBox.SelectedValue));
            else
                 treeList.DataSource = BoxSettings.SelectAllForCatEvent(Id, Convert.ToInt32(rdTypeBox.SelectedValue));
            treeList.DataBind();

            PlcCustom.Style.Add("display", "Inline");
            if (Id != null)
                if (!IsPostBack)
                {
                    string strSelected = string.Empty;
                    SelectCheck(treeList.Nodes, ref strSelected);
                    if (rdTypeModule.SelectedValue == "11")
                    {
                        txtCheckedIds.Value = strSelected;
                        btnLoadFields_Click(null, null);
                    }
                }
        }
    }
    public void BindTree()
    {
        if (rdTypeModule.SelectedValue == "1" || Request.QueryString["TypeBox"] == "1" || rdTypeModule.SelectedValue == "6" || rdTypeModule.SelectedValue == "8" || rdTypeModule.SelectedValue == "10" || rdTypeModule.SelectedValue == "11")
        {
            int? Id = null;
            if (Request["Id"] != "")
                Id = Convert.ToInt32(Request.QueryString["Id"]);

            treeList.DataSource = BoxSettings.SelectAllTable(Id, Convert.ToInt32(rdTypeBox.SelectedValue), new object[] { "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "CategoryId", ((ddNodes.KeyValue != null && ddNodes.KeyValue != "") ? ddNodes.KeyValue.ToString() : null), "rdTypeModule", rdTypeModule.SelectedValue });
            treeList.DataBind();

            PlcCustom.Style.Add("display", "Inline");
            if (Id != null)
                if (!IsPostBack)
                {
                    string strSelected = string.Empty;
                    SelectCheck(treeList.Nodes, ref strSelected);
                    if (rdTypeModule.SelectedValue == "11")
                    {
                        txtCheckedIds.Value = strSelected;
                        btnLoadFields_Click(null, null);
                    }
                }
        }
    }
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, ref string strSelected)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (Convert.ToBoolean(item.GetValue("Check").ToString()) == true)
            {
                item.Selected = true;
                strSelected += item.Key + ",";
            }

            if (item.HasChildren)
            {
                SelectCheck(item.ChildNodes, ref strSelected);
            }
        }
    }
    public void bindModule()
    {
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "TypeBox" });
        rdTypeBox.DataSource = dtPosition;
        rdTypeBox.DataTextField = "Name";
        rdTypeBox.DataValueField = "Value";
        rdTypeBox.DataBind();
        rdTypeBox.SelectedIndex = 0;


        string TypeId = rdTypeBox.SelectedValue;
        if (Request.QueryString["Id"] != "")
            TypeId = Request.QueryString["TypeBox"];
        DataTable dtTypeModule = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ProductSort", "AllValue1", TypeId });
        if (dtTypeModule.Rows.Count > 0)
        {
            rdTypeModule.DataSource = dtTypeModule;
            rdTypeModule.DataTextField = "Name";
            rdTypeModule.DataValueField = "Value";
            rdTypeModule.DataBind();
            //if(dtTypeModule.Rows.Count==1)
            //     rdTypeModule.Items[0].Selected = true;
        }
        else
            TypeModule.Visible = false;

        DataTable dtDisplayId = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DisplayModule", "AllValue1", TypeId });
        if (dtDisplayId.Rows.Count > 0)
        {
            rdDisplayId.DataSource = dtDisplayId;
            rdDisplayId.DataTextField = "Name";
            rdDisplayId.DataValueField = "Value";
            rdDisplayId.DataBind();
        }
        else
        {
            Display.Visible = false;
        }
    }
    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\BoxSetiing\\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\BoxSetiing\\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        Portal.BoxSettings.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        //    UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
    public void BindData()
    {
        DataTable Dt_BoxSettings = BoxSettings.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_BoxSettings.Rows.Count > 0)
        {
            drpCount.SelectedValue = Function.GetNullString(Dt_BoxSettings.Rows[0]["ColumCount"]);
            txtTitle.Text = Function.GetNullString(Dt_BoxSettings.Rows[0]["Title"]);
            rdTypeModule.SelectedValue = Function.GetNullString(Dt_BoxSettings.Rows[0]["TypeModule"]);
            rdTypeBox.SelectedValue = Function.GetNullString(Dt_BoxSettings.Rows[0]["TypeBox"]);

            ChbPage.Checked = Function.GetNotNullBooleanValue(Dt_BoxSettings.Rows[0]["ShowPaging"]);

            if (ChbPage.Checked == true)
            {
                txtPageCount.Text = Function.GetNullString(Dt_BoxSettings.Rows[0]["PageCount"]);
                txtNumberPage.Text = Function.GetNullString(Dt_BoxSettings.Rows[0]["PageNumber"]);
                ShowPagingSetting.Style.Add("display", "inline");
            }
            else
                ShowPagingSetting.Style.Add("display", "none");

            ShowComponet(Function.GetIntegerValue(Dt_BoxSettings.Rows[0]["CategoryId"]));

            rdDisplayId.SelectedValue = Function.GetNullString(Dt_BoxSettings.Rows[0]["DisplayId"]);
            txtCountModule.Text = Function.GetNullString(Dt_BoxSettings.Rows[0]["CountModule"]);
            txtFromCountModule.Text = Function.GetNullString(Dt_BoxSettings.Rows[0]["FromCountModule"]);
            if (Dt_BoxSettings.Rows[0]["ImageName"] != DBNull.Value)
            {
                hfImagename.Value = Dt_BoxSettings.Rows[0]["ImageName"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/BoxSetiing/" + Dt_BoxSettings.Rows[0]["ImageName"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
        }

        rdTypeBox.Enabled = false;

        if (rdTypeBox.SelectedValue == "8" || rdTypeBox.SelectedValue == "9")
        {
            Display.Visible = false; TypeModule.Visible = false; CountModule.Visible = false;
        }
        if (rdTypeModule.SelectedValue == "9")
        {
            ddlACategory.SelectedValue = Dt_BoxSettings.Rows[0]["AdvCatId"].ToString();
            ddlAType.SelectedValue = Dt_BoxSettings.Rows[0]["AdvTypeId"].ToString();
        }
        if (rdTypeModule.SelectedValue == "11")
            PlcFields.Style.Add("display", "inline");
        else
            PlcFields.Style.Add("display", "none");
        //else
        //{
        //    rdTypeModule.SelectedIndex = 0;
        //    Display.Visible = true; TypeModule.Visible = true; CountModule.Visible = true;
        //    rdDisplayId.SelectedIndex = 0;

        //}
        //if (rdTypeModule.SelectedValue == "1")
        //{
        //    PlcCustom.Style.Add("display", "Inline");
        //    CountModule.Visible = false;
        //}
        //else
        //{
        //    PlcCustom.Style.Add("display", "none");
        //    CountModule.Visible = true;

        //}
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
    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (item.HasChildren)
            {
                category = SelectNode(item.ChildNodes, category);
            }
            else
                if (item.Selected)
            {
                if (((rdTypeBox.SelectedValue == "10") && (rdTypeModule.SelectedValue == "1")) || ((rdTypeBox.SelectedValue == "14") && (rdTypeModule.SelectedValue == "1")))
                    category.Append("<Item><Id>" + item["ProductId"] + "</Id></Item>");
                else
                    category.Append("<Item><Id>" + item["Id"] + "</Id></Item>");
            }
        }
        return category;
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
                    
                    System.Drawing.Image imgFile = System.Drawing.Image.FromStream(FileUpload.PostedFile.InputStream);
                    int newWidth = Convert.ToInt32(imgFile.PhysicalDimension.Width);
                    int newHeight = Convert.ToInt32(imgFile.PhysicalDimension.Height);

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

                    string directory = Server.MapPath(@"~\Upload\BoxSetiing\\");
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
                        }
                        else
                        {
                            if (extension == ".png")
                                lBMPS.Save(directory + name, PngEncoder, myEncoderParameters);
                        }
                    }
                    #endregion small
                }
            }

            int? advTypeId = null;
            int? advCatId = null;
            if (rdTypeModule.SelectedValue == "9")
            {
                advTypeId = Convert.ToInt32(ddlAType.SelectedItem.Value);
                advCatId = Convert.ToInt32(ddlACategory.SelectedItem.Value);
            }

            string xmlValue = null;
            int? count = null;
            if(rdTypeModule.SelectedValue == "11")
            {
                count = 0;
                xmlValue = string.Empty;
                foreach (RepeaterItem ri in repProductDetail.Items)
                {
                    HiddenField hfAttribute = (HiddenField)ri.FindControl("hfAttribute");
                    HiddenField hfType = (HiddenField)ri.FindControl("hfType");
                    CheckBoxList chValueList = (CheckBoxList)ri.FindControl("chboxValueList");
                    CheckBox chbOneValue = (CheckBox)ri.FindControl("chbOneValue");
                    Label lblTitle = (Label)ri.FindControl("lblTitle");

                    if (hfType.Value == "5")
                    {
                        DropDownList drpValueList = (DropDownList)ri.FindControl("drpValueList");
                        if (drpValueList.SelectedValue != "" && drpValueList.SelectedValue != "انتخاب کنید")
                        {
                            xmlValue += "<it><Id>" + drpValueList.SelectedValue + "</Id></it>";
                            count++;
                        }
                    }

                    if (hfType.Value == "3")
                    {
                        bool flag = false;
                        for (int j = 0; j < chValueList.Items.Count; j++)
                        {
                            if (chValueList.Items[j].Selected == true)
                            {
                                xmlValue += "<it><Id>" + chValueList.Items[j].Value + "</Id></it>";
                                if (!flag)
                                {
                                    count++;
                                    flag = true;
                                }
                            }
                        }
                    }
                    if (hfType.Value == "2" && chbOneValue.Visible && chbOneValue.Checked)
                    {
                        xmlValue += "<it><Pd>" + hfAttribute.Value + "</Pd></it>";
                        count++;
                    }
                }
                xmlValue = "<root>" + xmlValue + "</root>";
            }

            DataRow Dr_Save = BoxSettings.InsertRow(txtTitle.Text, Function.GetInteger16Value(rdTypeBox.SelectedValue),
            Function.GetInteger16Value(Request.QueryString["PlaceId"]), null, Function.GetInteger16Value(rdTypeModule.SelectedValue),
            Function.GetNullString(name), Function.GetInteger16Value(rdDisplayId.SelectedValue), Function.GetInteger16Value(txtCountModule.Text),
            new object[] { "FromCountModule", txtFromCountModule.Text, "ColumCount", Function.GetIntegerValue(drpCount.SelectedValue), "Id",
                    Function.GetIntegerValue(Request.QueryString["Id"]), "AdvCatId", advCatId, "AdvTypeId", advTypeId, "CategoryId",
                    ((ddNodes.KeyValue != null && ddNodes.KeyValue != "") ? ddNodes.KeyValue.ToString() : null), "ShowPaging", ChbPage.Checked, "PageCount",
                    (ChbPage.Checked == true ? txtPageCount.Text : null), "PageNumber", (ChbPage.Checked == true ? txtNumberPage.Text : null), "FielsParam", xmlValue, "FielsCount", count });
            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    if (rdTypeModule.SelectedValue == "1" || rdTypeModule.SelectedValue == "6" || ((rdTypeModule.SelectedValue == "4") && (rdTypeBox.SelectedValue == "14")) ||
                        (rdTypeBox.SelectedValue == "21") || rdTypeModule.SelectedValue == "8" || rdTypeModule.SelectedValue == "10" || rdTypeModule.SelectedValue == "11")
                    {
                        StringBuilder product = new StringBuilder();
                        product.Append("<root>");
                        SelectNode(treeList.Nodes, product);
                        product.Append("</root>");

                        BoxSettings.InsertTable(Convert.ToInt32(Dr_Save[2]), product.ToString(), Request.QueryString["Id"] == "" ? false : true, Convert.ToInt32(rdTypeModule.SelectedValue));
                    }
                    if (Request.QueryString["PlaceId"] != "0")
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                    else
                        BindScript(Dr_Save[2].ToString());
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
    }
    public Int16 CssColum(Int16 Count)
    {
        switch (Count)
        {
            case 1:
                return 12;
            case 2:
                return 6;
            case 3:
                return 4;
            case 4:
                return 3;
            case 6:
                return 2;
            case 12:
                return 1;
            default:
                return 12;
        }
    }
    public void BindScript(string Id)
    {
        if (Request.QueryString["Id"] != "")
        {
            DataTable Dt_BoxSettings = BoxSettings.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
            if (Dt_BoxSettings.Rows.Count > 0)
            {
                ChbPage.Checked = Function.GetNotNullBooleanValue(Dt_BoxSettings.Rows[0]["ShowPaging"]);
            }
        }

        DataTable dt = BoxSettings.SelectAll(null, null, new object[] { "Clinet", true, "Id", Id });
        Int16 colCSS = CssColum(Function.GetNotNullInteger16Value(dt.Rows[0]["ColumCount"].ToString()));
        string strScript = "", strHtml = string.Empty;

        #region Commented
        //if (ChbPage.Checked)
        //{
        //    strHtml = "<script src='/Themes/Public/scripts-main/grids.js' type='text/javascript'></script>" +
        //              "<div class='col-md-12 col-sm-12 col-xs-12 data-box noPad' id='LoadData" + Id +
        //              "'><div class='col-md-12 col-sm-12 col-xs-12' id='LoadDataBody" + Id + "'><div class='col-md-12 col-xs-12 main-box'>" +
        //              "<div class='col-md-12 col-xs-12 title-box'><span>" + dt.Rows[0]["Title"].ToString() +
        //              "</span></div><div class='col-md-12 col-xs-12 body-box' id='BoxData" + Id +
        //              "'></div></div></div><div class='col-md-12 col-sm-12 col-xs-12' id='LDFooter" + Id + @"'></div></div>";
        //    strScript = "<script type='text/javascript'>if(!$(\"link[href='/Themes/ModuleCss/paging.css']\").length)" +
        //      "$('<link href=\"/Themes/ModuleCss/paging.css\" rel=\"stylesheet\">').appendTo(\"head\");" +
        //     @"var Count_" + Id + @"=0;var PageCnt" + Id + "=0;var PageNum" + Id + "=0;function Getdata_" + Id + "(PIndex, ShowPaging){";
        //}
        //else
        //{
        //    strHtml = "<script src='/Themes/Public/scripts-main/grids.js' type='text/javascript'></script>" +
        //              "<div id=\"LoadData" + Id + "\">" + "<div class='col-md-12 col-xs-12 main-box'>" +
        //              "<div class='col-md-12 col-xs-12 title-box'><span>" + dt.Rows[0]["Title"].ToString() +
        //              "</span></div><div class='col-md-12 col-xs-12 body-box' id='BoxData" + Id + "'></div></div></div >";
        //    strScript = "<script type=\"text/javascript\">var PIndex=" + (txtFromCountModule.Text == string.Empty ? "0" : txtFromCountModule.Text) + ";";
        //}

        //strScript += "var i={Id:" + Id + ",ShowPage:" + ChbPage.Checked.ToString().ToLower() + ",PageIndex:PIndex};" +
        //                     "$.ajax({" +
        //                     "type:\"POST\"," +
        //                     "url:\"/WebService/WebService.asmx/GetScript\"," +
        //                     "data:JSON.stringify(i)," +
        //                     "contentType:\"application/json; charset=utf-8\"," +
        //                     "dataType:\"json\"," +
        //                     @"success:function(r){var strContent='';var splited=(r.d).split('-');var cnt=splited[0].split('},{');";

        //if (rdTypeBox.SelectedValue == "5" && (/*rdDisplayId.SelectedValue == "12" ||*/ rdDisplayId.SelectedValue == "14" || rdDisplayId.SelectedValue == "16" || rdDisplayId.SelectedValue == "19"))
        //{
        //    if (rdDisplayId.SelectedValue == "12")
        //    {
        //        //Module_News_TopImage
        //        strScript += "if (!$(\"link[href='/Themes/ModuleCss/BlogPosts-TopImage.css']\").length)";
        //        strScript += "$('<link href=\"/Themes/ModuleCss/BlogPosts-TopImage.css\" rel=\"stylesheet\">').appendTo(\"head\");";
        //        strScript += " $.each(JSON.parse(splited[0]), function (i, item) { ";
        //        strScript += "if(((i+" + dt.Rows[0]["ColumCount"] + ")%" + dt.Rows[0]["ColumCount"] + ")==0) strContent += \"<div class='row'> \"; ";
        //        strScript += "strContent += \" <div class='col-md-" + colCSS + " col-sm-" + colCSS + " col-xs-12 mb-15 topPost'>\";";
        //        strScript += "strContent += \" <a class='link-post newsHeight' href='/News/\"+item.Id+'/'+item.Title.trim().replace(/" +
        //            @"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]" + "/g, '-').replace(/ /g,'-') + \"'>\";";
        //        strScript += "strContent += \" <section class='post-block' data-wow-duration='1s' data-wow-delay='0.1s'><div class='service-box svbox_type1 custom_icon'><figure class='icon'>\"; ";
        //        strScript += "strContent += \"<img class='img-responsive img-respnsive-blog'style='visibility: \";";
        //        strScript += "if(item.Image=='')strContent+= \"hidden\";";
        //        strScript += "else strContent+= \"visible\";";
        //        strScript += "strContent+= \"' src='\";";
        //        strScript += "if (item.Image.toLowerCase().substring(0, 4)=='http')strContent+= tem.Image;";
        //        strScript += "else strContent += \"/Upload/News/Large/\" + item.Image;";
        //        strScript += "strContent+= \"' alt='\" + item.Title + \" ' /> \";";
        //        strScript += "strContent+= \" </figure> <div class='service-box_body'> <div class='service-box_txt link-yellow'> <h3>\";";
        //        strScript += "strContent+= item.Title;";
        //        strScript += "strContent+= \"</h3><p class='txt-over' > \";";
        //        strScript += "strContent+= item.Summary; ";
        //        strScript += "strContent+= \"</p><div class='btn btn-sm btn-continue'>خواندن مطلب</div></div></div></div></section></a></div>\";";
        //        strScript += "if((((i+" + dt.Rows[0]["ColumCount"] + ") % " + dt.Rows[0]["ColumCount"] + ") == (" + dt.Rows[0]["ColumCount"] + "-1))||(cnt.length==i+1))strContent+=\"</div>\"; });";
        //    }
        //    else if (rdDisplayId.SelectedValue == "14")
        //    {
        //        //Module_News_WithoutDate.ascx
        //        strHtml += "<script type = 'text/javascript'>";
        //        strHtml += " $(window).load(function() { $('.news-h').responsiveEqualHeightGrid() }); </script> ";
        //        strScript += "if(!$(\"link[href='/Themes/ModuleCss/News.css']\").length)";
        //        strScript += "$('<link href=\"/Themes/ModuleCss/News.css\" rel=\"stylesheet\">').appendTo(\"head\");";
        //        strScript += "$.each(JSON.parse(splited[0]),function(i,item){";
        //        strScript += "if(((i+" + dt.Rows[0]["ColumCount"] + ")%" + dt.Rows[0]["ColumCount"] + ")==0)strContent+= \"<div class='row'>\";";
        //        strScript += "strContent+=\"<div class='col-md-" + colCSS + " col-sm-" + colCSS + " col-xs-12 mb-15'>\";";
        //        strScript += "strContent+=\"<div class='news col-md-12 col-xs-12 col-sm-12 noPad news-h'>\";";
        //        strScript += "strContent+=\"<a id='Url' class='link-news col-md-12 col-xs-12 col-sm-12 noPad' href='/News/\"+item.Id+'/'+item.Title.trim().replace(/" +
        //            @"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]" + "/g, '-').replace(/ /g,'-')+\"'><div class='news-img col-md-3 col-xs-3 col-sm-3 noPad' visible='\";";
        //        strScript += "if(item.Image=='')strContent+=\"false\";";
        //        strScript += "else strContent+=\"true\";";
        //        strScript += "strContent+=\"'><img class='img-responsive img-news' style='visibility:\";";
        //        strScript += "if(item.Image=='')strContent+=\"hidden\";";
        //        strScript += "else strContent+=\"visible\";";
        //        strScript += "strContent+=\"' src='\";";
        //        strScript += "if(item.Image.toLowerCase().substring(0,4)=='http')strContent+=item.Image;";
        //        strScript += "else strContent+=\"/Upload/News/Small/\"+item.Image;";
        //        strScript += "strContent+=\"' alt='\"+item.Title+\"'/>\";";
        //        strScript += "strContent+=\"</div><div class='news-content col-md-9 col-xs-9 col-sm-9'><div class='news-title'>\";";
        //        strScript += "strContent+=\"<h3><span class='lbl-title' id='lblNewsSummary'>\"+item.Title+\"</span></h3></div>\";";
        //        strScript += "strContent+=\"<div class='news-text'><p class='descnews'><div class='txt-over'>\"+item.Summary+\"</div></p></div><span class='news-link1'>ادامه مطلب</span>\";";
        //        strScript += "strContent+=\"</div></a></div></div>\";";
        //        strScript += "if((((i+" + dt.Rows[0]["ColumCount"] + ")%" + dt.Rows[0]["ColumCount"] + ")==(" + dt.Rows[0]["ColumCount"] + "-1))||(cnt.length==i+1))strContent+=\"</div>\";";
        //        strScript += "});strContent+= \"</div> \";";
        //    }
        //    else if (rdDisplayId.SelectedValue == "16")
        //    {
        //        //Module_News_TitleAndImage
        //        strHtml += "<style type='text/css'>.img-respnsive-news {width: 100%;}";
        //        strHtml += ".link-news1 {margin-bottom: 15px;width: 100%;float: right;}";
        //        strHtml += ".news -block {margin-bottom: 15px;} </style>";
        //        strHtml += "<script type = 'text/javascript'>";
        //        strHtml += " $(window).load(function() { $('.service-height').responsiveEqualHeightGrid() }); </script> ";
        //        strHtml += "<script src ='/Themes/Public/scripts-main/grids.js?version=2' type='text/javascript' ></script>";

        //        strScript += "if(!$(\"link[href = '/Themes/ModuleCss/News.css']\").length)";
        //        strScript += "$.each(JSON.parse(splited[0]),function(i,item){";
        //        strScript += "if(((i+" + dt.Rows[0]["ColumCount"] + ") % " + dt.Rows[0]["ColumCount"] + ")==0)strContent+= \"<div class='row'> \"; ";
        //        strScript += "strContent+= \" <div class='col-md-" + colCSS + " col-sm-" + colCSS + " col-xs-12 mb-15 topPost'>\";";
        //        strScript += "strContent+= \" <a class='link-news1' href='/News/\" + item.Id + '/' + item.Title.trim().replace(/" +
        //            @"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]" + "/g, '-').replace(/ /g,'-') + \"'>\";";
        //        strScript += "strContent+= \" <section class='news-block' data-wow-duration='1s' data-wow-delay='0.1s'><div class='service-box svbox_type1 custom_icon'> \"; ";
        //        strScript += "strContent+= \" <figure class='icon'>";
        //        strScript += "<img class='img-responsive img-respnsive-news' style='visibility:\";";
        //        strScript += "if (item.Image=='')strContent += \"hidden\";";
        //        strScript += "else strContent+= \"visible\";";
        //        strScript += "strContent+=\"' src='\";";
        //        strScript += "if (item.Image.toLowerCase().substring(0, 4) == 'http') strContent += item.Image;";
        //        strScript += "else strContent += \"/Upload/News/Large/\" + item.Image;";
        //        strScript += "strContent+= \"' alt='\"+item.Title + \" ' /> \";";
        //        strScript += "strContent+= \"</figure><div class='service-box_body service-height'><div class='service-box_txt link-yellow'><h5 style='font-size: 12px' >\";";
        //        strScript += "strContent+= item.Title; ";
        //        strScript += "strContent+= \"</h5</div></div></div></section></a></div>\";";
        //        strScript += "if((((i+" + dt.Rows[0]["ColumCount"] + ")%" + dt.Rows[0]["ColumCount"] + ")==(" + dt.Rows[0]["ColumCount"] + "-1))||(cnt.length==i+1))strContent+=\"</div>\";});";
        //    }
        //    else if (rdDisplayId.SelectedValue == "19")
        //    {
        //        //Module_NewsSlider
        //        strHtml += "<style>.carousel{margin-bottom:0;padding:0 40px 0px 40px;}.carousel-control{left:-12px;}.carousel-control.right{right:-12px;}" +
        //            ".carousel-indicators{right:50%;top:auto;bottom:0px;margin-right:-19px;}.carousel-indicators li{background:#c0c0c0;}.carousel-indicators.active{" +
        //            "background:#333333;}.carousel-control.right{background-image:none;}.carousel-control{top:34%;width:4%;font-size:35px;color:#333;height:0;}" +
        //            ".middle-title{background-color:#454545;padding:5px 8px 5px 5px;font-size:15px;border-top:1px solid #ccc;}.carousel.thumbnail{padding:0;" +
        //            "border:1px solid #afafaf;background:#454545;color:#fff;}.carousel.carousel-inner img{max-height:200px;width:100%;}.lbl-left{display:block;text-align:left;}</style>";
        //        strHtml += "<script src='/Themes/Public/scripts-main/grids.js' type='text/javascript'></script>" +
        //            "<script type='text/javascript'>$(document).ready(jQuery(function (n) { n('.carousel .news-slider-h').responsiveEqualHeightGrid() });});</script>";
        //        //"<script type='text/javascript'>$(document).ready(function(){ $('#MultiSlide" + Id + "').carousel({interval:5000});});</script>";

        //        strScript += "strContent+=\"<div id='myCarousel' class='carousel slide'><div class='carousel-inner'>\";";
        //        strScript += "$.each(JSON.parse(splited[0]),function(i,item){";
        //        strScript += "if(((i+" + dt.Rows[0]["ColumCount"] + ")%" + dt.Rows[0]["ColumCount"] + ")==0)strContent+=\"<div class='item\"+((i==0)?\" active'\":\"'\")+\"><div class='row'>\";";
        //        strScript += "strContent+=\"<div class='col-md-" + colCSS + " col-sm-" + colCSS + " col-xs-6 mb-15'>\";";
        //        strScript += "strContent+=\"<a class='thumbnail news-slider-h' href='/News/\"+item.Id+'/'+item.Title.trim().replace(/" +
        //            @"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]" + "/g, '-').replace(/ /g,'-') + \"'>\";";
        //        strScript += "strContent+=\"<img class='img-responsive' style='visibility:\";";
        //        strScript += "if(item.Image=='')strContent+=\"hidden\";";
        //        strScript += "else strContent+= \"visible\";";
        //        strScript += "strContent+=\"' src='\";";
        //        strScript += "if(item.Image.toLowerCase().substring(0, 4)=='http')strContent+=item.Image;";
        //        strScript += "else strContent+=\"/Upload/News/Large/\"+item.Image;";
        //        strScript += "strContent+=\"' alt='\"+item.Title + \"' />\";";
        //        strScript += "strContent+=\"<div class='middle-title'><span class='title'>\"+item.Title+\"</span>\";";
        //        strScript += "strContent+=\"<span id='LblDate' class='lbl-left'>\"+item.CreatDate+\"</span>\";";
        //        strScript += "strContent+=\"</div></a></div>\"; ";
        //        strScript += "if((((i+" + dt.Rows[0]["ColumCount"] + ")%" + dt.Rows[0]["ColumCount"] + ")==(" + dt.Rows[0]["ColumCount"] + "-1))||(cnt.length==i+1))strContent+=\"</div></div>\";});";
        //        strScript += "strContent+= \"</div><a class='right carousel-control' href='#myCarousel' data-slide='prev'>‹</a><a class='left carousel-control' href='#myCarousel' data-slide='next'>›</a></div>\";";
        //    }

        //    if (ChbPage.Checked)
        //    {
        //        strScript += "if(splited[1]!='')Count_" + Id + "=splited[1];if(splited[2]!=null)PageCnt" + Id + "=splited[2];if(splited[3]!=null)PageNum" + Id +
        //                     "=splited[3]-1;GetPagingDone_" + Id + "(PIndex,Count_" + Id + ",PageCnt" + Id + ",PageNum" + Id + ");$('#BoxData" + Id +
        //                     "').html(strContent);},error:function(e){}});} Getdata_" + Id +
        //                     "(1,true);function GetPagingDone_" + Id + "(CurentPage,totalCount,pageSize,CountPage){";
        //        strScript += "var pageno=0;var start=0;var loop=Math.ceil(totalCount/pageSize);";
        //        strScript += "var remainder=totalCount%pageSize;";
        //        strScript += "var StartPage=(CurentPage%CountPage!=0?CurentPage-(CurentPage%CountPage):CurentPage-CountPage)+1;";
        //        strScript += "var End=StartPage+CountPage<loop?StartPage+CountPage:loop;var i;var Link='';var Next='';var Prev='';";
        //        strScript += "for(i=StartPage;i<=End;i++)";
        //        strScript += "{pageno=i;if(CurentPage==pageno){if(pageno!=loop)";
        //        strScript += "Next=\"<a class='pagenav' href=\\\"javascript:Getdata_" + Id + "('\"+(parseInt(CurentPage)+1)+\"','false')\\\">«</a>\";";
        //        strScript += "if(pageno!=1)";
        //        strScript += "Prev=\"<a class='pagenav' href=\\\"javascript:Getdata_" + Id + "('\"+(parseInt(CurentPage)-1) + \"','false')\\\">»</a>\";}";
        //        strScript += "Link=Link+\"<a class=\\\" \" + ((CurentPage == pageno) ? \"pagenav Pageactive\" : \"pagenav\")+\" \\\" title='\"+pageno+\"' href=\\\"javascript:Getdata_" + Id + "('\" + (pageno).toString() + \"','false')\\\" >\" + pageno + \"</a>\"; ";
        //        strScript += "start += pageSize;}$('#LDFooter" + Id + @"').html(Link);if (loop > CountPage){$('#LDFooter" + Id +
        //                    "').prepend(Prev);$('#LDFooter" + Id + "').prepend(\"<a class='pagenav' href=\\\"javascript:Getdata_" + Id + "('\"+1+\"','false')\\\">»»</a>\"); ";
        //        strScript += "$('#LDFooter" + Id + "').append(Next);";
        //        strScript += "$('#LDFooter" + Id + "').append(\"<a class='pagenav' href=\\\"javascript:Getdata_" + Id + "('\"+loop+\"','false')\\\">««</a>\");}}";
        //        strScript += " </script>";
        //    }
        //    else
        //    {
        //        strScript += "$('#BoxData" + Id + "').html(strContent);}," +
        //                     "error:function(e){}});</script>";
        //    }

        //    #region
        //    //if (rdDisplayId.SelectedValue == "20")
        //    //{
        //    //    //Module_NewsSlide.ascx
        //    //    lblScript.Text += "var strContent = \" <div id = 'news-slider' class='owl-carousel' style='direction: ltr !important;'> \" ";
        //    //    //lblScript.Text += "var strContent += \" <%# (Container.ItemIndex + ColumCount) % ColumCount == 0 ? '<div class=\'row\'>' : string.Empty %> ";
        //    //    //lblScript.Text += "   <div class='col-md-" + ColumCss + " col-sm-12 col-xs-12 noPad' > ";
        //    //    lblScript.Text += @"     <div class='post-slide'> 
        //    //                                     <div class='post-img' runat='server' visible='<%# Eval('Image').ToString()==''?false:true %>'>
        //    //                        <asp:Image ID = 'Image1' Visible='<%# Eval('Image').ToString()==''?false:true %>' runat='server' ImageUrl='<%# (Eval('Image').ToString().ToLower().StartsWith('http')) ? Eval('Image') : ('~/Upload/News/Large/'+ Eval('Image')) %>' AlternateText='<%#Eval('Title')%> '></asp:Image>
        //    //                                    </div>
        //    //                                    <div class='post-review'>
        //    //                                        <h3 class='post-title'>
        //    //                                            <asp:HyperLink runat = 'server' ID='Url'>
        //    //                                                <asp:Label runat = 'server' ClientIDMode='Static' CssClass='lbl-title' ID='lblNewsSummary' Text='<%#Eval('Title')%> '>
        //    //                                                </asp:Label>
        //    //                                            </asp:HyperLink>
        //    //                                        </h3>
        //    //                                        <span class='post-date'>
        //    //                                            <asp:Label runat = 'server' ClientIDMode='Static' ID='LblDate' Text='<%#Eval('CreatDate')%> '></asp:Label></span>
        //    //                                        <p class='post-description'>
        //    //                                            <%#Eval('Summary')%>
        //    //                                        </p>
        //    //                                    </div>

        //    //                                </div>
        //    //                            </div>
        //    //                            <%# (Container.ItemIndex + ColumCount) % ColumCount == ColumCount-1 || count==Container.ItemIndex+1 ? '</div>' : string.Empty %>
        //    //                </div>";
        //    //}
        //    #endregion

        //    lblScript.Text = strHtml + strScript;
        //    if (rdDisplayId.SelectedValue == "19")
        //        lblScript.Text += "<script type='text/javascript'>$('#BoxData" + Id + "').load(jQuery(function (n) {n('.carousel .news-slider-h').responsiveEqualHeightGrid();}));</script>";

        //}
        //else if (rdTypeBox.SelectedValue == "7" && rdDisplayId.SelectedValue == "23")
        //{
        //    if (rdDisplayId.SelectedValue == "23")
        //    {
        //        //Module_BlogPostsHover
        //        strScript += "if(!$(\"link[href='/Themes/ModuleCss/BlogPostsHover.css']\").length)";
        //        strScript += "$('<link href=\"/Themes/ModuleCss/BlogPostsHover.css\" rel=\"stylesheet\">').appendTo(\"head\");";
        //        strScript += "strContent+=\"<div class='grid'><ul class='grid cs-style-4'>\";";
        //        strScript += "$.each(JSON.parse(splited[0]),function(i,item) { ";
        //        strScript += "if(((i+" + dt.Rows[0]["ColumCount"] + ")%" + dt.Rows[0]["ColumCount"] + ")==0)strContent+=\"<div class='row'>\";";
        //        strScript += "strContent+=\"<li class='col-md-" + colCSS + " col-sm-" + colCSS + " col-xs-6'>\";";
        //        strScript += "strContent+=\"<figure><div><img style='visibility:\";";
        //        strScript += "if(item.Image=='')strContent+=\"hidden\";";
        //        strScript += "else strContent+=\"visible\";";
        //        strScript += "strContent+=\"' src='\";";
        //        strScript += "if(item.Image.toLowerCase().substring(0,4)=='http')strContent+=item.Image;";
        //        strScript += "else strContent+=\"/Upload/BlogPosts/Large/\"+item.Image;";
        //        strScript += "strContent+=\"' alt='\"+item.Title+\"'/></div><figcaption><h2>\"+item.Title+\"</h2><h3>\";";
        //        strScript += "strContent+=item.Summary+\"<i class='fa fa-television blogposticon' aria-hidden='true'></i>\";";
        //        strScript += "strContent+=\"<a class='linkfloat' href='/BlogPosts/\"+item.Id+'/'+item.Title.trim().replace(/" +
        //            @"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]" + "/g, '-').replace(/ /g,'-') + \"'>مشاهده</a></figcaption></figure></li>\";";
        //        strScript += "if((((i+" + dt.Rows[0]["ColumCount"] + ")%" + dt.Rows[0]["ColumCount"] + ")==(" + dt.Rows[0]["ColumCount"] + "-1))||(cnt.length==i+1))strContent+=\"</div>\";";
        //        strScript += "});strContent+= \"</ul></div>\";";
        //    }

        //    if (ChbPage.Checked)
        //    {
        //        strScript += "if(splited[1]!='')Count_" + Id + "=splited[1];if(splited[2]!=null)PageCnt" + Id + "=splited[2];if(splited[3]!=null)PageNum" + Id +
        //                     "=splited[3]-1;GetPagingDone_" + Id + "(PIndex,Count_" + Id + ",PageCnt" + Id + ",PageNum" + Id + ");$('#BoxData" + Id +
        //                     "').html(strContent);},error:function(e){}});} Getdata_" + Id +
        //                     "(1,true);function GetPagingDone_" + Id + "(CurentPage,totalCount,pageSize,CountPage){";
        //        strScript += "var pageno=0;var start=0;var loop=Math.ceil(totalCount/pageSize);";
        //        strScript += "var remainder=totalCount%pageSize;";
        //        strScript += "var StartPage=(CurentPage%CountPage!=0?CurentPage-(CurentPage%CountPage):CurentPage-CountPage)+1;";
        //        strScript += "var End=StartPage+CountPage<loop?StartPage+CountPage:loop;var i;var Link='';var Next='';var Prev='';";
        //        strScript += "for(i=StartPage;i<=End;i++)";
        //        strScript += "{pageno=i;if(CurentPage==pageno){if(pageno!=loop)";
        //        strScript += "Next=\"<a class='pagenav' href=\\\"javascript:Getdata_" + Id + "('\"+(parseInt(CurentPage)+1)+\"','false')\\\">«</a>\";";
        //        strScript += "if(pageno!=1)";
        //        strScript += "Prev=\"<a class='pagenav' href=\\\"javascript:Getdata_" + Id + "('\"+(parseInt(CurentPage)-1) + \"','false')\\\">»</a>\";}";
        //        strScript += "Link=Link+\"<a class=\\\" \" + ((CurentPage == pageno) ? \"pagenav Pageactive\":\"pagenav\")+\" \\\" title='\"+pageno+\"' href=\\\"javascript:Getdata_" + Id + "('\" + (pageno).toString() + \"','false')\\\" >\" + pageno + \"</a>\"; ";
        //        strScript += "start += pageSize;}$('#LDFooter" + Id + @"').html(Link);if (loop > CountPage){$('#LDFooter" + Id +
        //                    "').prepend(Prev);$('#LDFooter" + Id + "').prepend(\"<a class='pagenav' href=\\\"javascript:Getdata_" + Id + "('\"+1+\"','false')\\\">»»</a>\"); ";
        //        strScript += "$('#LDFooter" + Id + "').append(Next);";
        //        strScript += "$('#LDFooter" + Id + "').append(\"<a class='pagenav' href=\\\"javascript:Getdata_" + Id + "('\"+loop+\"','false')\\\">««</a>\");}}";
        //        strScript += " </script>";
        //    }
        //    else
        //    {
        //        strScript += "$('#BoxData" + Id + "').html(strContent);}," +
        //                     "error:function(e){}});</script>";
        //    }

        //    lblScript.Text = strHtml + strScript;
        //}
        //else
        #endregion Commented
        {
            if (!ChbPage.Checked)
            {
                lblScript.Text = "<div Id=\"LoadData" + Id + "\">" + "</div>" +
                                 "<script type=\"text/javascript\"> " + "var i={Id:" + Id + "};" + "$.ajax({" +
                                 "type:\"POST\"," +
                                 "url:\"/WebService/WebService.asmx/GetUserControl\"," +
                                 "data:JSON.stringify(i)," +
                                 "contentType: \"application/json;charset=utf-8\"," +
                                 "dataType: \"json\"," +
                                 "success:function(r){" +
                                 "$('#LoadData" + Id + "').html(r.d);}," +
                                 "error:function(e) {" + "}" + " });</script>";
            }
            else
                lblScript.Text = lblScript.Text.Replace("_IdBlogPost_", Id);
        }

        PlcScript.Visible = true;
        PlcSave.Visible = false;
    }
    public void ShowComponet(int? CategoryId = null)
    {
        if (rdTypeBox.SelectedValue == "7" || rdTypeBox.SelectedValue == "5" || rdTypeBox.SelectedValue == "20")
        {
            CountModule.Visible = false;
            PlcCustom.Style.Add("display", "none");
            Category.Visible = false;
            treeList.Visible = false;
            if (rdTypeModule.SelectedValue == "9")
            {
                ddlAType.Items.Clear();
                ddlAType.DataSource = AdvType.SelectAll();
                ddlAType.DataTextField = "TypeName";
                ddlAType.DataValueField = "Id";
                ddlAType.DataBind();
                ddlAType.Items.Insert(0, new ListItem("همه موارد", "-1"));

                ddlACategory.Items.Clear();
                ddlACategory.DataSource = AdvCategory.SelectAll(null, null);
                ddlACategory.DataTextField = "Title";
                ddlACategory.DataValueField = "Id";
                ddlACategory.DataBind();
                ddlACategory.Items.Insert(0, new ListItem("همه موارد", "-1"));

                divAdvType.Visible = true;
            }
            else
                divAdvType.Visible = false;
            if (rdTypeModule.SelectedValue == "4" || rdTypeModule.SelectedValue == "1")
            {
                ddNodes.Text = null;
                ddNodes.KeyValue = null;
                ddNodes.EnableViewState = false;

                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                if (tvNodes.DataSource == null)
                {
                    DataTable dtCategory = null;

                    if (rdTypeBox.SelectedValue == "5")
                        dtCategory = Portal.NewsCategory.SelectAll();
                    else if (rdTypeBox.SelectedValue == "7")
                        dtCategory = Portal.BlogPostCategory.SelectAll();
                    else if (rdTypeBox.SelectedValue == "20")
                        dtCategory = AdvCategory.SelectAll(null, null);

                    if (dtCategory.Rows.Count > 0)
                    {
                        ViewState["CheckBlog"] = true;
                        ViewState["Check"] = null;
                        Category.Visible = true;

                        CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0", CategoryId);
                        tvNodes.ExpandAll();
                    }
                }

                if (rdTypeModule.SelectedValue == "4")
                {
                    PlcCustom.Style.Add("display", "none");

                    btnSearch.Visible = false;
                    treeList.Visible = false;
                }
                else
                {
                    treeList.Visible = true;
                    PlcCustom.Style.Add("display", "inline");
                }
            }
        }
        //#endregion BlogPost

        if (rdTypeModule.SelectedValue != "1")
        {
            if (((rdTypeBox.SelectedValue == "14") && (rdTypeModule.SelectedValue == "4")) || (rdTypeBox.SelectedValue == "21"))
                PlcCustom.Style.Add("display", "inline");
            else
                PlcCustom.Style.Add("display", "none");
            CountModule.Visible = true;
        }
        else
        {
            divAdvType.Visible = false;
            CountModule.Visible = false;
        }

        if (rdTypeModule.SelectedValue == "6" || rdTypeModule.SelectedValue == "8" || rdTypeModule.SelectedValue == "10" || rdTypeModule.SelectedValue == "11")
        {
            divAdvType.Visible = false;
            treeList.Visible = true;
            PlcCustom.Style.Add("display", "inline");
        }
        if(rdTypeModule.SelectedValue == "11")
            PlcFields.Style.Add("display", "inline");
        else
            PlcFields.Style.Add("display", "none");
    }
    protected void rdTypeModule_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowComponet();
    }
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID, int? CategoryId = null)
    {
        for (int i = 0; i < table.Rows.Count; i++)
        {
            if (CategoryId != null)
                if (Convert.ToInt32(table.Rows[i]["ID"]) == CategoryId)
                {
                    ddNodes.Text = table.Rows[i]["Title"].ToString();
                    ddNodes.KeyValue = CategoryId;

                }

            if ((table.Columns.Contains("ParentID") && table.Rows[i]["ParentID"].ToString() == parentID) ||
                (table.Columns.Contains("IdParent") && table.Rows[i]["IdParent"].ToString() == parentID))
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Title"].ToString(), table.Rows[i]["ID"].ToString());
                nodesCollection.Add(node);
                CreateTreeViewNodesRecursive(table, node.Nodes, node.Name, CategoryId);
            }
        }
    }
    protected void rdTypeBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        CountModule.Visible = false;
        ddNodes.Text = null;
        ddNodes.KeyValue = null;

        if ((rdTypeBox.SelectedValue == "14")||(rdTypeBox.SelectedValue == "21"))
            PlcCustom.Style.Add("display", "inline");
        else
             PlcCustom.Style.Add("display", "none");
        DataTable dtDisplayId = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "DisplayModule", "AllValue1", rdTypeBox.SelectedValue });
        if (dtDisplayId.Rows.Count > 0)
        {
            rdDisplayId.DataSource = dtDisplayId;
            rdDisplayId.DataTextField = "Name";
            rdDisplayId.DataValueField = "Value";
            rdDisplayId.DataBind();
            Display.Visible = true;
        }
        else
            Display.Visible = false;

        DataTable dtTypeModule = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ProductSort", "AllValue1", rdTypeBox.SelectedValue });
        if (dtTypeModule.Rows.Count > 0)
        {
            rdTypeModule.DataSource = dtTypeModule;
            rdTypeModule.DataTextField = "Name";
            rdTypeModule.DataValueField = "Value";
            rdTypeModule.DataBind();
           // rdTypeModule.Items[0].Selected = true;
            TypeModule.Visible = true;
        }
        else
            TypeModule.Visible = false;
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        int? Id = null;
        if (Request.QueryString["Id"] != "")
            Id = Convert.ToInt32(Request.QueryString["Id"]);

        treeList.DataSource = BoxSettings.SelectAllTable(Id, Convert.ToInt32(rdTypeBox.SelectedValue), new object[] { "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "CategoryId", ((ddNodes.KeyValue != null && ddNodes.KeyValue != "") ? ddNodes.KeyValue.ToString() : null) });
        treeList.DataBind();
        PlcCustom.Style.Add("display", "Inline");
        if (Id != null)
            if (!IsPostBack)
            {
                string strSelected = string.Empty;
                SelectCheck(treeList.Nodes, ref strSelected);
                if (rdTypeModule.SelectedValue == "11")
                {
                    txtCheckedIds.Value = strSelected;
                    btnLoadFields_Click(null, null);
                }
            }
    }
    public void GetListSelected(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes,ref string strSelected)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (item.Selected)
                strSelected += item.Key + ",";
           
            if (item.HasChildren)
                GetListSelected(item.ChildNodes,ref strSelected);
        }
    }
    protected void repProductDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfAttribute = (HiddenField)e.Item.FindControl("hfAttribute");
            HiddenField hfType = (HiddenField)e.Item.FindControl("hfType");
            CheckBoxList chValueList = (CheckBoxList)e.Item.FindControl("chboxValueList");
            CheckBox chbOneValue = (CheckBox)e.Item.FindControl("chbOneValue");

            if (hfType.Value == "3")
            {
                chValueList.Visible = true;
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(hfAttribute.Value), new object[] { "BoxId", Request["Id"] });
                chValueList.DataSource = dt;
                chValueList.DataTextField = "ValueName";
                chValueList.DataValueField = "Id";
                chValueList.DataBind();
                if (!IsPostBack && Request["Id"] != "")
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (dr["Selected"] != null && dr["Selected"].ToString() != string.Empty)
                        {
                            chValueList.Items.FindByValue(dr["Selected"].ToString()).Selected = true;
                            ViewState["SelectedFields"] += dr["Selected"].ToString() + ",";
                        }
                    }
                }
                else
                {
                    try
                    {
                        string[] strSplited = ViewState["SelectedFields"].ToString().Remove(ViewState["SelectedFields"].ToString().Length - 1, 1).Remove(0, 1).Split(',');
                        foreach (string str in strSplited)
                        {
                            try
                            {
                                chValueList.Items.FindByValue(str).Selected = true;
                            }
                            catch (Exception ex) { }
                        }
                    }
                    catch (Exception ex) { }
                }
            }
            if (hfType.Value == "5")
            {
                DropDownList drpValueList = (DropDownList)e.Item.FindControl("drpValueList");
                HiddenField hfDrpPrevValue = (HiddenField)e.Item.FindControl("hfDrpPrevValue");
                drpValueList.Visible = true;
                DataTable dt = Portal.ProductDetail.DetailValues_SelectedList(Convert.ToInt32(hfAttribute.Value), new object[] { "BoxId", Request["Id"] });
                drpValueList.DataSource = dt;
                drpValueList.DataTextField = "ValueName";
                drpValueList.DataValueField = "Id";
                drpValueList.DataBind();
                drpValueList.Items.Insert(0, new ListItem(Resources.Resource.Select, null));
                if (!IsPostBack && Request["Id"] != "")
                {
                    foreach (DataRow dr in dt.Rows)
                        if (dr["Selected"] != null && dr["Selected"].ToString() != string.Empty)
                        {
                            drpValueList.SelectedValue = dr["Selected"].ToString();
                            ViewState["SelectedFields"] += dr["Selected"].ToString() + ",";
                            hfDrpPrevValue.Value = dr["Selected"].ToString();
                        }
                }
                else
                {
                    try
                    {
                        string[] strSplited = ViewState["SelectedFields"].ToString().Remove(ViewState["SelectedFields"].ToString().Length - 1, 1).Remove(0, 1).Split(',');
                        foreach (string str in strSplited)
                            try
                            {
                                drpValueList.Items.FindByValue(str).Selected = true;
                                hfDrpPrevValue.Value = str;
                            }
                            catch (Exception ex) { }
                    }
                    catch (Exception ex) { }
                }
            }
            else if (hfType.Value == "2")
            {
                chbOneValue.Visible = true;
            }
        }
    }
    protected void btnLoadFields_Click(object sender, EventArgs e)
    {
        string strIds = string.Empty;
        GetListSelected(treeList.Nodes, ref strIds);
        txtCheckedIds.Value = strIds;
        DataTable dtDetail = ProductDetail.CategoryDetailList(txtCheckedIds.Value);
        repProductDetail.DataSource = dtDetail;
        repProductDetail.DataBind();
    }
    protected void chboxValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckBoxList chk = sender as CheckBoxList;
        string result = Request.Form["__EVENTTARGET"];
        string[] checkedBox = result.Split('$'); ;
        int index = int.Parse(checkedBox[checkedBox.Length - 1]);

        if (chk.Items[index].Selected)
        {
            if (!ViewState["SelectedFields"].ToString().Contains("," + chk.Items[index].Value + ","))
                ViewState["SelectedFields"] += chk.Items[index].Value + ",";
        }
        else
        {
            if (ViewState["SelectedFields"].ToString().Contains("," + chk.Items[index].Value + ","))
              ViewState["SelectedFields"] = ViewState["SelectedFields"].ToString().Replace("," + chk.Items[index].Value + ",", ",");
        }
    }
    protected void drpValueList_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList drp = sender as DropDownList;
        HiddenField hfDrpPrevValue = drp.Parent.FindControl("hfDrpPrevValue") as HiddenField;

        if (ViewState["SelectedFields"].ToString().Contains("," + hfDrpPrevValue.Value + ","))
            ViewState["SelectedFields"] = ViewState["SelectedFields"].ToString().Replace("," + hfDrpPrevValue.Value + ",", ",");

        if (drp.SelectedItem.Value != "انتخاب کنید" && !ViewState["SelectedFields"].ToString().Contains("," + drp.SelectedItem.Value + ","))
            ViewState["SelectedFields"] += drp.SelectedItem.Value + ",";
    }
}