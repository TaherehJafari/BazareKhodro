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

public partial class Admin_SenfAddFetchField : System.Web.UI.Page
{
    private int? EditId
    {
        get {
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
            DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ProductDetail" });
            for (int i = dtPosition.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dtPosition.Rows[i];
                if (Convert.ToInt32(dr["value"]) > 3)
                    dr.Delete();
            }
            dtPosition.AcceptChanges();
            drpType.DataSource = dtPosition;
            drpType.DataTextField = "Name";
            drpType.DataValueField = "Value";
            drpType.DataBind();
            drpType.SelectedIndex = 0;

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
    protected void drpType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpType.SelectedValue == "3")
            divSeprator.Visible = true;
        else
            divSeprator.Visible = false;
    }
    protected void btnCheckNode_Click(object sender, EventArgs e)
    {
        HtmlDocument documentdes = new HtmlDocument();
        if (lblLink.Text != "")
        {
            LoadUrl(lblLink.Text, ref documentdes);
        }

        Button btn = (Button)(sender);

        if (btn.CommandName == "Field")
        {
            HtmlNode nodeField;
            if (!string.IsNullOrEmpty(txtFieldNode.Text))
            {
                if (drpField.SelectedValue == "url")
                    nodeField = ((HtmlNode)Session["Node"]).SelectSingleNode(txtFieldNode.Text);
                else
                    nodeField = documentdes.DocumentNode.SelectSingleNode(txtFieldNode.Text);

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
    protected void btnOk_Click(object sender, EventArgs e)
    {
        DataRow drSave = SenfResourceExteraFields.Save(Convert.ToInt32(Request["Id"]), txtTitle.Text, Convert.ToInt16(drpType.SelectedItem.Value), txtSeperator.Text,
            new object[] { "FieldNode", txtFieldNode.Text, "FieldProp", txtFieldAttr.Text, "FieldType", drpField.SelectedItem.Value, "Id", EditId, "AllowSearching", chkSearch.Checked});
        if (drSave != null)
        {
            if (Convert.ToBoolean(drSave["Valid"]))
            {
                Bindgrid();
                txtTitle.Text = txtSeperator.Text = txtFieldNode.Text = txtFieldAttr.Text = string.Empty;
                drpField.SelectedIndex = -1;
                drpType.SelectedIndex = -1;
                chkSearch.Checked = false;
                EditId = null;
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = SenfResourceExteraFields.GetCount(new object[] { "ResourceId", Convert.ToInt32(Request["Id"]) });
        if (totalPages == 0)
        { divPage.Visible = false; }
        else
        {
            divPage.Visible = true;
            int Start = ((grdExteraFields.PageIndex == 0 ? 1 : grdExteraFields.PageIndex) * grdExteraFields.PageSize) - grdExteraFields.PageSize;
            int Pages = totalPages % grdExteraFields.PageSize == 0 ? totalPages / grdExteraFields.PageSize : totalPages / grdExteraFields.PageSize + 1;
            custPager.TotalPages = Pages;
            grdExteraFields.DataSource = SenfResourceExteraFields.SelectAll(Start, grdExteraFields.PageSize, new object[] { "ResourceId", Convert.ToInt32(Request["Id"]) });
            grdExteraFields.DataBind();
            if (Paging)
            {
                Pager p = (Pager)Pg.FindControl("custPager");
                p.BindPaging(Pages);
            }
            UpdatePanel1.Update();
        }
    }
    protected void grdExteraFields_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdExteraFields.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdExteraFields.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {
                    SenfResourceExteraFields.DeleteRow(Convert.ToInt32(grdExteraFields.DataKeys[i].Values[0]));
                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", "حذف با موفقیت انجام شد"), true);
            Bindgrid();
        }
        else if (e.CommandName == "EditRow")
        {
            DataTable dtRet = SenfResourceExteraFields.SelectAll(null, null, new object[] { "Id", e.CommandArgument });
            if (dtRet != null && dtRet.Rows.Count > 0)
            {
                EditId = Convert.ToInt32(dtRet.Rows[0]["Id"].ToString());
                txtTitle.Text = dtRet.Rows[0]["Title"].ToString();
                txtSeperator.Text = dtRet.Rows[0]["SepratorParam"].ToString();
                txtFieldNode.Text = dtRet.Rows[0]["FieldNode"].ToString();
                txtFieldAttr.Text = dtRet.Rows[0]["FieldProp"].ToString();
                chkSearch.Checked = Convert.ToBoolean(dtRet.Rows[0]["AllowSearching"].ToString());
                drpType.SelectedValue = dtRet.Rows[0]["FieldDataType"].ToString();
                drpType_SelectedIndexChanged(null, null);
                drpField.SelectedValue = dtRet.Rows[0]["FieldType"].ToString();
            }
        }
        else if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;
            DataRow Dr_Delete = SenfResourceExteraFields.DeleteRow(Convert.ToInt32(grdExteraFields.DataKeys[row.RowIndex].Values[0]));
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
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdExteraFields.PageSize = e.CurrentPageSize;
        grdExteraFields.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }
}