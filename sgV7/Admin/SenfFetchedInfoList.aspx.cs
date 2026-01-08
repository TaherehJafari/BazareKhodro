using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Net;
using System.Configuration;
using System.Text;
using System.Drawing.Imaging;
using System.Drawing;

public partial class Admin_SenfFetchedInfoList : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
            Response.Redirect("Login.aspx", true);
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptManager sm = ScriptManager.GetCurrent(this.Page);
        sm.RegisterAsyncPostBackControl(btnRefresh);
        ChecKUser();
        if (!IsPostBack)
        {
            if (Request["St"] != null && Request["St"].ToString() != string.Empty)
                ddlStatus.SelectedValue = Request["St"].ToString();

            DataTable dt = SenfResourceInfo.SelectAll(null, null, new object[] { "Id", Request["Id"].ToString() });
            if (dt != null && dt.Rows.Count > 0)
            {
                Panel3.GroupingText += dt.Rows[0]["Title"].ToString();
                hfPath.Value = dt.Rows[0]["PathImage"].ToString();
            }

            rptFields.DataSource = SenfResDynamicFields.ForSearchWithValues(Convert.ToInt32(Request["Id"]));
            rptFields.DataBind();

            rptEFields.DataSource = SenfResourceExteraFields.SelectAll(null,null, new object[] { "ResourceId", Convert.ToInt32(Request["Id"]), "AllowSearching", true });
            rptEFields.DataBind();

            BindGrid(true);
            //PopulateNode(null, null);
        }
    }
    public void BindGrid(bool Paging = true)
    {
        string strJoinParams = string.Empty;
        int i = 1;
        foreach (RepeaterItem rptItem in rptFields.Items)
        {
            HiddenField hfValue = rptItem.FindControl("hfValue") as HiddenField;
            TextBox txtValue = rptItem.FindControl("txtSeValue") as TextBox;
            if (txtValue.Text != string.Empty)
                strJoinParams += "INNER JOIN [snf].[FetchDynamicInfo] D" + i + " ON [snf].[FetchInfo].[Id] = D" + i + ".[FetchId] AND D" + i + ".[DyTitle] = N'" + 
                    hfValue.Value + "' AND D" + i + ".[DyValue] LIKE N'%" + txtValue.Text + "%' ";
            i++;
        }
        foreach(RepeaterItem rptItem in rptEFields.Items)
        {
            HiddenField hfValue = rptItem.FindControl("hfValue") as HiddenField;
            TextBox txtValue = rptItem.FindControl("txtSeValue") as TextBox;
            if (txtValue.Text != string.Empty)
                strJoinParams += "INNER JOIN [snf].[FetchExteraInfo] E" + i + " ON [snf].[FetchInfo].[Id] = E" + i + ".[FetchId] AND E" + i + ".[ExtFieldId] = " + hfValue.Value +
                    "AND E" + i + ".[ExtValue] LIKE N'%" + txtValue.Text + "%' ";
            i++;
        }
        int totalPages = SenfFetchInfo.GetCount(new object[] { "ResourceId", Request["Id"].ToString(), "Status", ddlStatus.SelectedItem.Value, "Title", txtTitle.Text, "JoinParams", strJoinParams });
        int Start = ((grdFetchedInfo.PageIndex == 0 ? 1 : grdFetchedInfo.PageIndex) * grdFetchedInfo.PageSize) - grdFetchedInfo.PageSize;
        int Pages = totalPages % grdFetchedInfo.PageSize == 0 ? totalPages / grdFetchedInfo.PageSize : totalPages / grdFetchedInfo.PageSize + 1;
        custPager.TotalPages = Pages;
        grdFetchedInfo.DataSource = SenfFetchInfo.SelectAll(Start, grdFetchedInfo.PageSize, new object[] { "ResourceId", Request["Id"].ToString(),
            "Status", ddlStatus.SelectedItem.Value, "Title", txtTitle.Text, "JoinParams", strJoinParams});
        grdFetchedInfo.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager");
            p.BindPaging(Pages);
        }

        UpdatePanel1.Update();
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        grdFetchedInfo.PageIndex = 0;
        BindGrid(false);
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        grdFetchedInfo.PageIndex = 0;
        BindGrid(true);
    }
    protected void grdFetchedInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ShowDetail")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}','{1}','{2}')", e.CommandArgument.ToString().Split('-')[0], e.CommandArgument.ToString().Split('-')[1], "SenfFetchInfoDemo.aspx"), true);
        }
        else if (e.CommandName == "EditRow")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu('{0}','{1}','{2}')", e.CommandArgument.ToString().Split('-')[0], e.CommandArgument.ToString().Split('-')[1], "SenfFetchedInfoEdit.aspx"), true);
        }
        else if (e.CommandName == "DenyAllRow")
        {
            for (int i = 0; i < grdFetchedInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdFetchedInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    SenfFetchInfo.UpdateStatus(Convert.ToInt32(grdFetchedInfo.DataKeys[i].Values[0]), 0, Convert.ToInt32(grdFetchedInfo.DataKeys[i].Values[1]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "عدم تایید با موفقیت انجام شد"), true);
            BindGrid();
        }
        else if (e.CommandName == "InsertAllRow")
        {
            string strIds = string.Empty;
            for (int i = 0; i < grdFetchedInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdFetchedInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                    strIds += grdFetchedInfo.DataKeys[i].Values[0] + ",";
            }
            Session["FetchedIdsForInsert"] = strIds.Remove(strIds.Length - 1, 1);
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu2('{0}','{1}')", grdFetchedInfo.DataKeys[0].Values[1], "SenfCheckForSimilarProducts.aspx"), true);
        }
        else if (e.CommandName == "InsertImages")
        {
            for (int i = 0; i < grdFetchedInfo.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdFetchedInfo.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    int Id = Convert.ToInt32(grdFetchedInfo.DataKeys[i].Values[0]);
                    HiddenField hfPicName = grdFetchedInfo.Rows[i].FindControl("hfPicName") as HiddenField;
                    HiddenField hfProductId = grdFetchedInfo.Rows[i].FindControl("hfProductId") as HiddenField;
                    try
                    {
                        string filePath = hfPath.Value;
                        string fileName = hfPicName.Value;
                        byte[] images = File.ReadAllBytes(filePath + "\\" + fileName);
                        string fileExtension = "." + hfPicName.Value.Split('.')[1];
                        DataTable dtSenfSetting = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "AddLogo" });
                        DataRow[] drSetting = dtSenfSetting.Select("Value1=True");

                        try
                        {
                            string str_image = "";
                            int imgWidth = 0;
                            int imgHeight = 0;
                            int imgSmallH = 130;
                            int imgSmallW = 130;

                            int PublicId = 13;
                            DataTable dt = Portal.Setting.SelectRow(PublicId, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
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

                            if (!string.IsNullOrEmpty(fileName))
                            {
                                if ((fileExtension.ToLower() != ".jpg") && (fileExtension.ToLower() != ".gif") && (fileExtension.ToLower() != ".bmp") && (fileExtension.ToLower() != ".png") &&
                                    (fileExtension.ToLower() != ".jpeg") && (fileExtension.ToLower() != ".jpe"))
                                {
                                    throw (new Exception("فایل عکس نامعتبر است"));
                                }
                                else
                                {
                                    Guid gu = Guid.NewGuid();
                                    str_image = gu.ToString();
                                    Bitmap bmp1;
                                    using (var ms = new MemoryStream(images))
                                    {
                                        bmp1 = new Bitmap(ms);
                                    }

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

                                    System.Drawing.Image logoImage = null;
                                    if (drSetting[0]["Value"].ToString() == "1")
                                    {
                                        string directory = HttpContext.Current.Server.MapPath(@"~\Upload\");
                                        DataTable dtParent = Portal.User.SelectAll(null, null, new object[] { "IdParent", 0 });
                                        logoImage = System.Drawing.Image.FromFile(directory + dtParent.Rows[0]["CompanyLogo"].ToString());
                                        Bitmap bmpLogo = new Bitmap(logoImage);
                                    }

                                    string directoryNortmal = HttpContext.Current.Server.MapPath("~/Upload/Image/Large/");
                                    if (imgWidth == 0 && imgHeight == 0)
                                    {
                                        string fName = str_image + fileExtension;
                                        var stream = new MemoryStream(images);
                                        System.Drawing.Image upImage = System.Drawing.Image.FromStream(stream);
                                        if (drSetting[0]["Value"].ToString() == "1")
                                            using (Graphics g = Graphics.FromImage(upImage))
                                            {
                                                g.DrawImage(logoImage, new Point(upImage.Width - logoImage.Width - 5, upImage.Height - logoImage.Height - 5));
                                            }
                                        upImage.Save(Path.Combine(directoryNortmal, fName));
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

                                        if (drSetting[0]["Value"].ToString() == "1")
                                            oGraphicsl.DrawImage(logoImage, new Point(lBMP.Width - logoImage.Width - 5, lBMP.Height - logoImage.Height - 5));
                                        if (by.Length >= 150000 || fileExtension == ".jpg")
                                        {
                                            lBMP.Save(directoryNortmal + str_image + fileExtension, GetEncoder(ImageFormat.Jpeg), myEncoderParameters);
                                        }
                                        else
                                        {
                                            if (fileExtension == ".png")
                                                lBMP.Save(directoryNortmal + str_image + fileExtension, PngEncoder, myEncoderParameters);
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
                                    if (drSetting[0]["Value"].ToString() == "1")
                                        oGraphicslS.DrawImage(logoImage, new Point(lBMPSmall.Width - logoImage.Width - 5, lBMPSmall.Height - logoImage.Height - 5));
                                    lBMPSmall.Save(directorySmall + str_image + fileExtension, GetEncoder(ImageFormat.Jpeg), myEncoderParameters);
                                    #endregion Small

                                    DataRow Dr_Save = Portal.Image.InsertRow(str_image + fileExtension, 13, null, string.Empty, Function.GetNotNullIntegerValue(Session["Admin"]),
                                        DateTime.Now, null, null, new object[] {"MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "Product", hfProductId.Value,
                                            "IsShow", true, "IsSenfInsert", true });
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "خطا : بارگزاری تصاویر انجام نشد"), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "خطا : بارگزاری تصاویر انجام نشد"), true);
                    }
                }
            }
            BindGrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "عملیات با موفقیت انجام شد"), true);
        }
        else if (e.CommandName == "DenyRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = SenfFetchInfo.UpdateStatus(Convert.ToInt32(e.CommandArgument.ToString().Split('-')[0]), 0, Convert.ToInt32(e.CommandArgument.ToString().Split('-')[1]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : عدم تایید انجام نشد";
                else
                    BindGrid();
            }
            else
                Message = "خطا : عدم تایید انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdFetchedInfo.PageSize = e.CurrentPageSize;
        grdFetchedInfo.PageIndex = e.CurrentPageNumber;
        BindGrid(false);
    }
    protected string GetStatus(int State)
    {
        if (State == 0)
            return "تایید نشده";
        else if (State == 1)
            return "تایید شده";
        else if (State == 2)
            return "در حال بررسی";
        else
            return string.Empty;
    }
    protected void grdFetchedInfo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            if (ddlStatus.SelectedItem.Value == "2")
            {
                ImageButton imgBtnInsert = e.Row.FindControl("imgBtnInsert") as ImageButton;
                imgBtnInsert.Visible = true;
                //System.Web.UI.HtmlControls.HtmlButton imgBtnInsert = e.Row.FindControl("btnOpenModal") as System.Web.UI.HtmlControls.HtmlButton;
                //imgBtnInsert.Visible = true;
                ImageButton imgBtnDeny = e.Row.FindControl("imgBtnDeny") as ImageButton;
                imgBtnDeny.Visible = true;
            }
            else if (ddlStatus.SelectedItem.Value == "4")
            {
                ImageButton imgBtnImageInsert = e.Row.FindControl("imgBtnImageInsert") as ImageButton;
                imgBtnImageInsert.Visible = true;
            }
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
    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

    //protected void btnInsertAll_Click(object sender, EventArgs e)
    //{
    //    string strIds = string.Empty;
    //    for (int i = 0; i < grdFetchedInfo.Rows.Count; i++)
    //    {
    //        CheckBox ch = (CheckBox)grdFetchedInfo.Rows[i].FindControl("chbDelete");
    //        if (ch.Checked)
    //            strIds += grdFetchedInfo.DataKeys[i].Values[0] + ",";
    //    }
    //    Session["FetchedIdsForInsert"] = strIds.Remove(strIds.Length - 1, 1);
    //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu2('{0}','{1}')", grdFetchedInfo.DataKeys[0].Values[1], "SenfInsertFetchedRows.aspx"), true);
    //}

    //protected void btnCheckSimillar_Click(object sender, EventArgs e)
    //{
    //    string strIds = string.Empty;
    //    for (int i = 0; i < grdFetchedInfo.Rows.Count; i++)
    //    {
    //        CheckBox ch = (CheckBox)grdFetchedInfo.Rows[i].FindControl("chbDelete");
    //        if (ch.Checked)
    //            strIds += grdFetchedInfo.DataKeys[i].Values[0] + ",";
    //    }
    //    Session["FetchedIdsForInsert"] = strIds.Remove(strIds.Length - 1, 1);
    //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu2('{0}','{1}')", grdFetchedInfo.DataKeys[0].Values[1], "SenfCheckForSimilarProducts.aspx"), true);
    //    //ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenMenu3('{0}','{1}','{2}','{3}')", grdFetchedInfo.DataKeys[0].Values[1], txtPercentage.Text, hfCatId.Value, "SenfCheckForSimilarProducts.aspx"), true);
    //}

    //protected void tvCatPro_SelectedNodeChanged(object sender, EventArgs e)
    //{
    //    if (tvCatPro.SelectedNode.Value.Split('-')[1].ToString() == "1")
    //    {
    //        txtSelecedProduct.Text = tvCatPro.SelectedNode.Text;
    //        hfCatId.Value = tvCatPro.SelectedNode.Value.Split('-')[0];
    //    }
    //    else
    //    {
    //        txtSelecedProduct.Text = string.Empty;
    //        hfCatId.Value = null;
    //    }
    //}
    //protected void PopulateNode(Object sender, TreeNodeEventArgs e)
    //{
    //    tvCatPro.Nodes.Clear();
    //    System.Data.DataTable dtCategory = Portal.Product.SelectAllWithCategories(new object[] { "Title", txtSelecedProduct.Text });
    //    if (dtCategory.Rows.Count > 0)
    //    {
    //        BindTree(0, dtCategory, null);
    //        tvCatPro.CollapseAll();
    //        tvCatPro.ExpandAll();
    //    }
    //}
    //private void BindTree(int? catId, DataTable subCategory, TreeNode parentNode)
    //{
    //    var subCategoryResult = subCategory.Select("IdParent=" + catId);
    //    foreach (DataRow category in subCategoryResult)
    //    {
    //        TreeNode newNode = new TreeNode(category["Title"].ToString(), category["Id"].ToString() + "-" + category["IsProduct"].ToString());
    //        if (parentNode == null)
    //        {
    //            tvCatPro.Nodes.Add(newNode);
    //        }
    //        else
    //        {
    //            parentNode.ChildNodes.Add(newNode);
    //        }
    //        newNode.Collapse();
    //        if (catId.ToString() != category["Id"].ToString() && category["IsProduct"].ToString() == "0")
    //            BindTree(Convert.ToInt32(category["Id"].ToString()), subCategory, newNode);
    //    }
    //}
    //protected void btnHidden_Click(object sender, EventArgs e)
    //{
    //    PopulateNode(null, null);
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "showPop", "function pageLoad(){$find('ProdPopBehave').showPopup();}", true);
    //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "bbb", "showProductPopup()", true);
    //}
}