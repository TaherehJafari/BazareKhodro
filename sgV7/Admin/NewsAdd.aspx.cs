using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Web;
using System.Text;
using DevExpress.Web.ASPxHtmlEditor;
using DevExpress.Web;
using System.Collections.Generic;
using System.Linq;

public partial class Admin_News : System.Web.UI.Page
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

            txtDescriprion.SettingsHtmlEditing.AllowFormElements = true;
            PageDrop();
            if (Request.QueryString["Id"] != "")
                BindData();
            GetSizeImage();
            BindCategory();
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 1))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 1);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");

                }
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
    protected void txtDescriprion_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = false;
    }

    public void PageDrop()
    {
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Comment" });
        drpComment.DataSource = dt;
        drpComment.DataTextField = "Name";
        drpComment.DataValueField = "Value";
        drpComment.DataBind();
 }


    public void BindCategory()
    {
        if (Request.QueryString["IdParent"] == "null" || Request.QueryString["IdParent"] == null)
        {

            DataTable dtCategory = Portal.NewsCategory.SelectAll();
            if (dtCategory.Rows.Count > 0)
            {

                NewsCategory.Visible = true;

                ASPxTreeView tvNodes = ddNodes.FindControl("tvNodes") as ASPxTreeView;
                CreateTreeViewNodesRecursive(dtCategory, tvNodes.Nodes, "0");
                tvNodes.ExpandAll();
                //tvNodes.DataSource = ConvertToTankReadings(dtCategory);
                //tvNodes.DataBind();   
            }
        }
        }
 


   

    private void CreateTreeViewNodesRecursive(DataTable table, TreeViewNodeCollection nodesCollection, string parentID)
    {
        for (int i = 0; i < table.Rows.Count; i++)
        {

            if (ViewState["NewsCategoryId"]!=null)
            { 
                if (table.Rows[i]["Id"].ToString() == ViewState["NewsCategoryId"].ToString())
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
private IEnumerable<CategoryNews> ConvertToTankReadings(DataTable dataTable)
{
        foreach (DataRow row in dataTable.Rows)
        {
            yield return new CategoryNews
                                  {  
                Id = Convert.ToInt32(row["Id"]),      
                ParentId = Convert.ToInt32(row["ParentId"]),      
                Title = row["Title"].ToString() ,


                                  };
        }

}
    public class CategoryNews
    {
        public int Id { get; set; }
        public int ParentId { get; set; } 
        public string Title { get; set; }
    
    }
    public void BindData()
    {
        DataTable Dt_News = News.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_News.Rows.Count > 0)
        {
            drpComment.SelectedValue = Function.GetNullString(Dt_News.Rows[0]["Comment"]);
            hfTitle.Value = Function.GetNullString(Dt_News.Rows[0]["Title"]);
            txtTitle.Text = Function.GetNullString(Dt_News.Rows[0]["Title"]);
            txtSumery.Text = Function.GetNullString(Dt_News.Rows[0]["Summary"]);
            
            txtDescriprion.Html = Function.GetNullString(Dt_News.Rows[0]["Descriprion"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_News.Rows[0]["IsShow"]);
            ChbIsSpecial.Checked = Function.GetNotNullBooleanValue(Dt_News.Rows[0]["IsSpecial"]);

            if (Dt_News.Rows[0]["NewsCategoryId"] != DBNull.Value)
            {


                ViewState["NewsCategoryId"] = Dt_News.Rows[0]["NewsCategoryId"].ToString();
            }

        if (Dt_News.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_News.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/News/Small/" + Dt_News.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
          
            txtKeyWord.Text = Function.GetNullString(Dt_News.Rows[0]["KeyWord"]);
            txtDescriptionMeta.Text = Function.GetNullString(Dt_News.Rows[0]["MetaDescription"]);
        
        }
    }
    public string getText(string html)
    {
        Regex r = new Regex("<(.|\n)*?>", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }

    public string IngorText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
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
                    string directory = Server.MapPath(@"~\Upload\News\Small\\");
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

                    string directoryLarge = Server.MapPath(@"~\Upload\News\Large\\");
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

                string Sumery = txtSumery.Text;


                if (txtSumery.Text != "")
                    Sumery = txtSumery.Text;
                // Sumery = getText(txtDescriprion.Html);

                if (Sumery.Length > 300)
                    Sumery = Sumery.Substring(0, 300) + ".....";


                DataRow Dr_Save = News.InsertRow(txtTitle.Text, txtDescriprion.Html.Replace("&#39;", "'"), ChbIsShow.Checked, Function.GetNullString(Name), Sumery, txtKeyWord.Text != "" ? txtKeyWord.Text.Replace('،', ',') : null, txtDescriptionMeta.Text != "" ? txtDescriptionMeta.Text.Replace('،', ',') : null, Function.GetNotNullIntegerValue(Session["Admin"]), DateTime.Now, Convert.ToInt16(drpComment.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "IsSpecial", ChbIsSpecial.Checked, "NewsCategoryId", (Request.QueryString["IdParent"] != null && Request.QueryString["IdParent"] != "null") ? Request.QueryString["IdParent"].ToString() : ((ddNodes.KeyValue != null) ? ddNodes.KeyValue.ToString() : null) });

                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                    {
                        if (Request.QueryString["Id"] == "")
                        {
                            PortalSiteMap.AddSiteMap("http://" + Request.Url.Host + GetRouteUrl("News", new { Title =Encrypt.EncodeText(txtTitle.Text.ToString()), Id = Dr_Save[2] }), null);
                        }
                        else
                        {
                            string UrlN = "http://" + Request.Url.Host + GetRouteUrl("News", new { Title = Encrypt.EncodeText(txtTitle.Text.ToString()), Id = Dr_Save[2] });
                            string UrlOld ="http://" + Request.Url.Host + GetRouteUrl("News", new { Title =Encrypt.EncodeText( hfTitle.Value.ToString()), Id = Dr_Save[2] });

                            PortalSiteMap.UpdateSiteMap(UrlN, UrlOld);

                        }
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                    }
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

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\News\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\News\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\News\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\News\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        News.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }


    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(9, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {

            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
            lblSizeImageSmall.Value = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();
        }
    }
}