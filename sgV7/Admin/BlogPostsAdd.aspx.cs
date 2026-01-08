using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Text;
using System.Drawing.Imaging;
using DevExpress.Web;
using System.Collections.Generic;
using System.Linq;


public partial class Admin_BlogPosts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
            //StringBuilder sb = new StringBuilder();
            //sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            //if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
            //    ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            //return;
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 10))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 10);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            txtDescriprion.SettingsHtmlEditing.AllowFormElements = true;
            if (Request.QueryString["Id"] != "")
                BindData();
            PageDrop();
            GetSizeImage();
            BindCategory();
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
       // , "AllValue1", rdPosition.SelectedValue
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Comment" });
        drpComment.DataSource = dt;
        drpComment.DataTextField = "Name";
        drpComment.DataValueField = "Value";
        drpComment.DataBind();

        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "PostPosition" });
        rdPosition.DataSource = dtPosition;
        rdPosition.DataTextField = "Name";
        rdPosition.DataValueField = "Value";
        rdPosition.DataBind();
        if (Request.QueryString["PositionId"] != null)
        {
            rdPosition.SelectedValue = Request.QueryString["PositionId"];
            rdPosition.Enabled = false;
        }

    }
    public void BindCategory()
    {
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {
            DataTable dtCategory = Portal.BlogPostCategory.SelectAll();
            if (dtCategory.Rows.Count > 0)
            {

                BlogPostCategory.Visible = true;

                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
                tvNodes.ExpandAll();
                //tvNodes.DataSource = ConvertToTankReadings(dtCategory);
                //tvNodes.DataBind();   
            }
        }
    }

    public void BindData()
    {
        DataTable Dt_BlogPosts = BlogPosts.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_BlogPosts.Rows.Count > 0)
        {
            if (Dt_BlogPosts.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_BlogPosts.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/BlogPosts/Small/" + Dt_BlogPosts.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
          
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
            txtTitle.Text = Function.GetNullString(Dt_BlogPosts.Rows[0]["Title"]);
            chbLink.Checked =Convert.ToBoolean(Dt_BlogPosts.Rows[0]["IsLink"]);
            if (Dt_BlogPosts.Rows[0]["BlogPostCategoryId"] != DBNull.Value)
            {


                ViewState["BlogCategoryId"] = Dt_BlogPosts.Rows[0]["BlogPostCategoryId"].ToString();
            }
            txtDescriprion.Html = Function.GetNullString(Dt_BlogPosts.Rows[0]["Descriprion"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_BlogPosts.Rows[0]["IsShow"]);
            txtSummary.Text = Function.GetNullString(Dt_BlogPosts.Rows[0]["Summary"]);
            txtKeyWord.Text = Function.GetNullString(Dt_BlogPosts.Rows[0]["KeyWord"]);
            txtDescriptionMeta.Text = Function.GetNullString(Dt_BlogPosts.Rows[0]["MetaDescription"]);
            drpComment.SelectedValue = Function.GetNullString(Dt_BlogPosts.Rows[0]["Comment"]);
            txtPassword.Text = Function.GetNullString(Dt_BlogPosts.Rows[0]["Password"]);
            rdPosition.SelectedValue = Function.GetNullString(Dt_BlogPosts.Rows[0]["PositionId"]);
        }



    }
    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {
        for (int i = 0; i < table.Rows.Count; i++)
        {
            if (ViewState["BlogCategoryId"] != null)
            {
                if (table.Rows[i]["Id"].ToString() == ViewState["BlogCategoryId"].ToString())
                {

                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "Drp", string.Format("SetValueDropDown('{0}','{1}')", table.Rows[i]["Id"].ToString(), table.Rows[i]["Title"].ToString()), true);


                }
            }
            if (table.Rows[i]["ParentID"].ToString() == parentID)
            {
                TreeViewNode node = new TreeViewNode(table.Rows[i]["Title"].ToString(), table.Rows[i]["ID"].ToString());
                nodesCollection.Add(node);
                CreateTreeViewNodesRecursive(table, node.Nodes, node.Name);
            }
        }
    }

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\BlogPosts\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\BlogPosts\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\BlogPosts\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\BlogPosts\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        News.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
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


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["Admin"] != null)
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
                    if (lblSizeImageSmall.Value != "")
                    {
                        Width = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[0]);
                        Height = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[1]);
                    }
                    string directory = Server.MapPath(@"~\Upload\BlogPosts\Small\\");
                    Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, null, false);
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

                    string directoryLarge = Server.MapPath(@"~\Upload\BlogPosts\Large\\");
                    Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directoryLarge, WidthLarge, HeightLarge, null, false, false);
                    if (Save != 0)
                        throw (new Exception(Save.ToString()));
                    #endregion LargeImage
                }
                else
                {
                    if (hfImagename.Value != "")
                        Name = hfImagename.Value;
                }

                string shortUrl = null;
                string urlString = null;
                if (Request["Id"] == null || Request["Id"].ToString() == string.Empty)
                {
                    shortUrl = RandomURL.GetURL();
                    urlString = Page.GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(txtTitle.Text), Id = -1 });
                }

                DataRow Dr_Save = BlogPosts.InsertRow(txtTitle.Text, txtDescriprion.Html.Replace("&#39;", "'"), ChbIsShow.Checked, txtSummary.Text, txtKeyWord.Text, 
                    txtDescriptionMeta.Text, Convert.ToInt32(Session["Admin"]), DateTime.Now, Convert.ToInt16(drpComment.SelectedValue), txtPassword.Text, 
                    Function.GetNullString(Name), Convert.ToInt16(rdPosition.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]),
                        "IsLink", chbLink.Checked, "ShortUrl", shortUrl, "UrlString", urlString, "BlogPostCategoryId",
                    (Request.QueryString["IdParent"] != null && Request.QueryString["IdParent"] != "null") ? Request.QueryString["IdParent"].ToString() : (ddNodes.KeyValue != null && ddNodes.KeyValue.ToString() != "") ? ddNodes.KeyValue.ToString() : null });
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
            if (ex.Message.ToString() == "-1")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "حجم  عکس زیاد می باشد"), true);
            if (ex.Message.ToString() == "-2")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
            return;
        }
    }

}