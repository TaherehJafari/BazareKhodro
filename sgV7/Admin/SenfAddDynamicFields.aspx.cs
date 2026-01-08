using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SenfAddDynamicFields : System.Web.UI.Page
{
    private int? EditId
    {
        get
        {
            if (ViewState["EditId"] != null && ViewState["EditId"].ToString() != string.Empty)
                return Convert.ToInt32(ViewState["EditId"]);
            else
                return null;
        }
        set { ViewState["EditId"] = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dtRet = SenfResourceInfo.SelectAll(null, null, new object[] { "Id", Request["Id"].ToString() });
            if (dtRet != null && dtRet.Rows.Count > 0)
            {
                txtUrl.Text = dtRet.Rows[0]["SiteUrl"].ToString();
                txtNode.Text = dtRet.Rows[0]["MainNode"].ToString();
                txtLink.Text = dtRet.Rows[0]["InnerLink"].ToString();
                txtLinkAttr.Text = dtRet.Rows[0]["InnerLinkProp"].ToString();

                if (txtUrl.Text != string.Empty)
                {
                    HtmlDocument document = new HtmlDocument();
                    LoadUrl(txtUrl.Text, ref document);

                    HtmlNodeCollection node = document.DocumentNode.SelectNodes(txtNode.Text);
                    Session["Node"] = (HtmlNode)node[0];
                }
                if (!string.IsNullOrEmpty(txtLink.Text))
                {
                    Uri ui = new Uri(txtUrl.Text);
                    HtmlNode nodeTitle = ((HtmlNode)Session["Node"]).SelectSingleNode(txtLink.Text);
                    if (nodeTitle != null)
                    {
                        string Link = "";
                        if (string.IsNullOrEmpty(txtLinkAttr.Text))
                            Link = HttpUtility.UrlDecode(nodeTitle.InnerText);
                        else
                            Link = HttpUtility.UrlDecode(nodeTitle.Attributes[txtLinkAttr.Text].Value);

                        lblLink.Text = Link.Contains(ui.Host) ? (Link) : ((ui.Host.StartsWith("http") ? ui.Host : "http://" + ui.Host) + Link);
                        lblLink.NavigateUrl = lblLink.Text;
                    }
                    else
                        lblLink.Text = "مسیر صحیح نمی باشد";
                }
                Bindgrid(true);
            }
        }
    }
    public static void LoadUrl(string Url, ref HtmlDocument document)
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls |
                                       SecurityProtocolType.Tls11 |
                                       SecurityProtocolType.Tls12;

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
        request.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip,deflate");
        request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
        HttpWebResponse response = (HttpWebResponse)request.GetResponse();

        if (response.StatusCode == HttpStatusCode.OK)
        {
            Stream receiveStream = response.GetResponseStream();
            StreamReader readStream = null;

            if (response.CharacterSet == null)
            {
                readStream = new StreamReader(receiveStream);
            }
            else
            {
                readStream = new StreamReader(receiveStream, Encoding.GetEncoding(response.CharacterSet));
            }

            string data = readStream.ReadToEnd();

            response.Close();
            readStream.Close();

            document.LoadHtml(data);
        }
    }
    protected void grdDynamicFields_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdDynamicFields.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdDynamicFields.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    SenfResDynamicFields.DeleteRow(Convert.ToInt32(grdDynamicFields.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        else if (e.CommandName == "EditRow")
        {
            DataTable dtRet = SenfResDynamicFields.SelectAll(null, null, new object[] { "Id", e.CommandArgument });
            if (dtRet != null && dtRet.Rows.Count > 0)
            {
                EditId = Convert.ToInt32(dtRet.Rows[0]["Id"].ToString());
                txtTitle.Text = dtRet.Rows[0]["TitleNode"].ToString();
                txtTitleAttr.Text = dtRet.Rows[0]["TitleProp"].ToString();
                txtSeperator.Text = dtRet.Rows[0]["SepratorParam"].ToString();
                txtFieldNode.Text = dtRet.Rows[0]["FieldNode"].ToString();
                txtFieldAttr.Text = dtRet.Rows[0]["FieldProp"].ToString();
                txtMainNode.Text = dtRet.Rows[0]["MainNode"].ToString();
                drpField.SelectedValue = dtRet.Rows[0]["FieldType"].ToString();
            }
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = SenfResDynamicFields.DeleteRow(Convert.ToInt32(grdDynamicFields.DataKeys[row.RowIndex].Values[0]));
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = "خطا : حذف انجام نشد";
                else
                    Bindgrid();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = SenfResDynamicFields.GetCount(new object[] { "ResourceId", Convert.ToInt32(Request["Id"]) });
        if (totalPages == 0)
        { divPage.Visible = false; }
        else
        {
            divPage.Visible = true;
            int Start = ((grdDynamicFields.PageIndex == 0 ? 1 : grdDynamicFields.PageIndex) * grdDynamicFields.PageSize) - grdDynamicFields.PageSize;
            int Pages = totalPages % grdDynamicFields.PageSize == 0 ? totalPages / grdDynamicFields.PageSize : totalPages / grdDynamicFields.PageSize + 1;
            custPager.TotalPages = Pages;
            grdDynamicFields.DataSource = SenfResDynamicFields.SelectAll(Start, grdDynamicFields.PageSize, new object[] { "ResourceId", Convert.ToInt32(Request["Id"]) });
            grdDynamicFields.DataBind();
            if (Paging)
            {
                Pager p = (Pager)Pg.FindControl("custPager");
                p.BindPaging(Pages);
            }
            UpdatePanel1.Update();
        }
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        DataRow drSave = SenfResDynamicFields.Save(Convert.ToInt32(Request["Id"]), txtMainNode.Text, txtTitle.Text, txtTitleAttr.Text, txtSeperator.Text, new object[] { 
           "FieldNode", txtFieldNode.Text, "FieldProp", txtFieldAttr.Text, "FieldType", drpField.SelectedItem.Value, "Id", EditId });
        if (drSave != null)
        {
            if (Convert.ToBoolean(drSave["Valid"]))
            {
                Bindgrid();
                txtTitle.Text = txtSeperator.Text = txtFieldNode.Text = txtFieldAttr.Text = string.Empty;
                drpField.SelectedIndex = -1;
                EditId = null;
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    protected void btnCheckNode_Click(object sender, EventArgs e)
    {
        HtmlDocument documentdes = new HtmlDocument();
        if (lblLink.Text != "")
        {
            LoadUrl(lblLink.Text, ref documentdes);
        }

        Button btn = (Button)(sender);

        HtmlNodeCollection node;
        if (btn.CommandName == "Main")
        {
            if (!string.IsNullOrEmpty(txtMainNode.Text))
            {
                if (drpField.SelectedValue == "url")
                    node = ((HtmlNode)Session["Node"]).SelectNodes(txtMainNode.Text);
                else
                    node = documentdes.DocumentNode.SelectNodes(txtMainNode.Text);

                if (node != null)
                {
                    lblMain.Text = "تعداد یافت شده:" + node.Count() + "\n";
                }
                else
                    lblMain.Text = "مسیر صحیح نمی باشد";
            }
        }
        else if (btn.CommandName == "Field")
        {
            HtmlNode nodeField;
            if (!string.IsNullOrEmpty(txtFieldNode.Text))
            {
                if (!string.IsNullOrEmpty(txtMainNode.Text))
                {
                    if (drpField.SelectedValue == "url")
                        node = ((HtmlNode)Session["Node"]).SelectNodes(txtMainNode.Text);
                    else
                        node = documentdes.DocumentNode.SelectNodes(txtMainNode.Text);
                    nodeField = node[0].SelectSingleNode(txtFieldNode.Text);
                }
                else
                {
                    if (drpField.SelectedValue == "url")
                        nodeField = ((HtmlNode)Session["Node"]).SelectSingleNode(txtFieldNode.Text);
                    else
                        nodeField = documentdes.DocumentNode.SelectSingleNode(txtFieldNode.Text);
                }

                if (nodeField != null)
                {
                    if (string.IsNullOrEmpty(txtFieldAttr.Text))
                        lblField.Text = HttpUtility.UrlDecode(nodeField.InnerText);
                    else
                        lblField.Text = HttpUtility.UrlDecode(nodeField.Attributes[txtFieldAttr.Text].Value);
                }
                else
                    lblField.Text = "مسیر صحیح نمی باشد";
            }
        }
        else if (btn.CommandName == "Title")
        {
            HtmlNode nodeField;
            if (!string.IsNullOrEmpty(txtTitle.Text))
            {
                if (!string.IsNullOrEmpty(txtMainNode.Text))
                {
                    if (drpField.SelectedValue == "url")
                        node = ((HtmlNode)Session["Node"]).SelectNodes(txtMainNode.Text);
                    else
                        node = documentdes.DocumentNode.SelectNodes(txtMainNode.Text);
                    nodeField = node[0].SelectSingleNode(txtTitle.Text);
                }
                else
                {
                    if (drpField.SelectedValue == "url")
                        nodeField = ((HtmlNode)Session["Node"]).SelectSingleNode(txtTitle.Text);
                    else
                        nodeField = documentdes.DocumentNode.SelectSingleNode(txtTitle.Text);
                }

                if (nodeField != null)
                {
                    if (string.IsNullOrEmpty(txtTitleAttr.Text))
                        lblTitleValue.Text = HttpUtility.UrlDecode(nodeField.InnerText);
                    else
                        lblTitleValue.Text = HttpUtility.UrlDecode(nodeField.Attributes[txtTitleAttr.Text].Value);
                }
                else
                    lblTitleValue.Text = "مسیر صحیح نمی باشد";
            }
            if(string.IsNullOrEmpty(txtTitle.Text) && (txtTitleAttr.Text.Trim().ToLower() == "innertext" || txtTitleAttr.Text.Trim().ToLower() == "innerhtml"))
            {
                if (!string.IsNullOrEmpty(txtMainNode.Text))
                {
                    if (drpField.SelectedValue == "url")
                        node = ((HtmlNode)Session["Node"]).SelectNodes(txtMainNode.Text);
                    else
                        node = documentdes.DocumentNode.SelectNodes(txtMainNode.Text);
                    nodeField = node[0];
                }
                else
                {
                    if (drpField.SelectedValue == "url")
                        nodeField = ((HtmlNode)Session["Node"]).SelectSingleNode(txtTitle.Text);
                    else
                        nodeField = documentdes.DocumentNode.SelectSingleNode(txtTitle.Text);
                }

                if (nodeField != null)
                {
                    lblTitleValue.Text = HttpUtility.UrlDecode(nodeField.InnerText);
                }
                else
                    lblTitleValue.Text = "مسیر صحیح نمی باشد";
            }
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdDynamicFields.PageSize = e.CurrentPageSize;
        grdDynamicFields.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
}