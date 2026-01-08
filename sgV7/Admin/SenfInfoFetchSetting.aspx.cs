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

public partial class Admin_SenfInfoFetchSetting : System.Web.UI.Page
{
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
                txtImage.Text = dtRet.Rows[0]["PictureNode"].ToString();
                drpImageAtrr.Text = dtRet.Rows[0]["PictureProp"].ToString();
                drpImage.SelectedValue = dtRet.Rows[0]["PicLinkType"].ToString();
                txtTitle.Text = dtRet.Rows[0]["TitleNode"].ToString();
                txtTitleAttr.Text = dtRet.Rows[0]["TitleProp"].ToString();
                drpTitle.SelectedValue = dtRet.Rows[0]["TitleLinkType"].ToString();
                txtPrice.Text = dtRet.Rows[0]["PriceNode"].ToString();
                txtPriceAttr.Text = dtRet.Rows[0]["PriceProp"].ToString();
                drpPrice.SelectedValue = dtRet.Rows[0]["PriceType"].ToString();
                txtDate.Text = dtRet.Rows[0]["DateNode"].ToString();
                txtDateAttr.Text = dtRet.Rows[0]["DateProp"].ToString();
                txtDateAttr.Text = dtRet.Rows[0]["DateFormat"].ToString();
                drpDate.SelectedValue = dtRet.Rows[0]["DateType"].ToString();
                txtPage.Text = dtRet.Rows[0]["PageNode"].ToString();
                txtPageatrr.Text = dtRet.Rows[0]["PageProp"].ToString();
                txtCountPage.Text = dtRet.Rows[0]["PageCount"].ToString();
                drpTypePage.SelectedValue = dtRet.Rows[0]["PageType"].ToString();
                txtUrlImage.Text = dtRet.Rows[0]["UrlImage"].ToString();
                txtPathImage.Text = dtRet.Rows[0]["PathImage"].ToString();
                txtHasProduct.Text = dtRet.Rows[0]["HasProductNode"].ToString();
                txtHasProductAttr.Text = dtRet.Rows[0]["HasProductProp"].ToString();
                drpHasProduct.SelectedValue = dtRet.Rows[0]["HasProductType"].ToString();
            }
        }
    }
    protected void btnCheckNode_Click(object sender, EventArgs e)
    {
        HtmlDocument documentdes = new HtmlDocument();
        if (lblLink.Text != "")
        {
            LoadUrl(lblLink.Text, ref documentdes);
        }

        if (ViewState["dtSearch"] != null)
        {
            treeList.ClearNodes();

            treeList.DataSource = ViewState["dtSearch"];
            treeList.DataBind();
        }

        Button btn = (Button)(sender);
        HtmlDocument document = new HtmlDocument();
        LoadUrl(txtUrl.Text, ref document);

        if (btn.CommandName == "Node")
        {
            try
            {
                if (!string.IsNullOrEmpty(txtNode.Text))
                {
                    HtmlNodeCollection node = document.DocumentNode.SelectNodes(txtNode.Text);
                    if (node != null)
                    {
                        lblMessage.Text = "تعداد یافت شده:" + node.Count() + "\n";

                        DataTable dt = new DataTable();
                        dt.Columns.Add("Name");
                        dt.Columns.Add("IdParnet");
                        dt.Columns.Add("Id");
                        dt.Columns.Add("Matn");
                        dt.Columns.Add("Adress");
                        int Id = 0;

                        //یکی از نود ها رو به دلخواه انتخاب کردیم برای نمایش اطلاعات اینحا نود شماره دو انتخاب شده
                        if (node[2].ChildNodes.Count != 0)
                            GetName(node[2].ChildNodes, dt, ref Id);
                        Session["Node"] = (HtmlNode)node[2];
                        treeList.Visible = true;
                        ViewState["dtSearch"] = dt;
                        treeList.ClearNodes();

                        treeList.DataSource = ViewState["dtSearch"];
                        treeList.DataBind();
                    }
                }
                else
                    lblMessage.Text = "مسیر صحیح نمی باشد";
            }
            catch (Exception ex)
            {

                lblMessage.Text = "مسیر صحیح نمی باشد";
            }
        }
        if (btn.CommandName == "Link")
        {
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
        }
        if (btn.CommandName == "Title")
        {
            HtmlNode nodeTitle;
            if (!string.IsNullOrEmpty(txtTitle.Text))
            {
                if (drpTitle.SelectedValue.ToLower() == "url")
                {
                    nodeTitle = ((HtmlNode)Session["Node"]).SelectSingleNode(txtTitle.Text);
                }
                else
                {
                    nodeTitle = documentdes.DocumentNode.SelectSingleNode(txtTitle.Text);
                }
                if (nodeTitle != null)
                {
                    if (string.IsNullOrEmpty(txtTitleAttr.Text))
                        lblTitle.Text = HttpUtility.UrlDecode(nodeTitle.InnerText);
                    else
                        lblTitle.Text = HttpUtility.UrlDecode(nodeTitle.Attributes[txtTitleAttr.Text].Value);
                }
                else
                    lblTitle.Text = "مسیر صحیح نمی باشد";
            }
        }
        if (btn.CommandName == "HasProduct")
        {
            HtmlNode nodeHasProduct;
            if (!string.IsNullOrEmpty(txtHasProduct.Text))
            {
                if (drpHasProduct.SelectedValue.ToLower() == "url")
                {
                    nodeHasProduct = ((HtmlNode)Session["Node"]).SelectSingleNode(txtHasProduct.Text);

                }
                else
                {
                    nodeHasProduct = documentdes.DocumentNode.SelectSingleNode(txtHasProduct.Text);
                }
                if (nodeHasProduct != null)
                {
                    if (string.IsNullOrEmpty(txtHasProductAttr.Text))
                        lblHasProduct.Text = HttpUtility.UrlDecode(nodeHasProduct.InnerText);
                    else
                        lblHasProduct.Text = HttpUtility.UrlDecode(nodeHasProduct.Attributes[txtHasProductAttr.Text].Value);
                }
                else
                    lblHasProduct.Text = "مسیر صحیح نمی باشد";
            }
        }
        if (btn.CommandName == "Price")
        {
            HtmlNode nodePrice;
            if (!string.IsNullOrEmpty(txtPrice.Text))
            {
                if (drpPrice.SelectedValue.ToLower() == "url")
                {
                    nodePrice = ((HtmlNode)Session["Node"]).SelectSingleNode(txtPrice.Text);
                }
                else
                {
                    nodePrice = documentdes.DocumentNode.SelectSingleNode(txtPrice.Text);
                }
                if (nodePrice != null)
                {
                    if (string.IsNullOrEmpty(txtPriceAttr.Text))
                        lblPrice.Text = HttpUtility.UrlDecode(nodePrice.InnerText);
                    else
                        lblPrice.Text = HttpUtility.UrlDecode(nodePrice.Attributes[txtPriceAttr.Text].Value);
                }
                else
                    lblPrice.Text = "مسیر صحیح نمی باشد";
            }
        }
        if (btn.CommandName == "Image")
        {
            HtmlNode nodeImage;
            if (!string.IsNullOrEmpty(txtImage.Text))
            {
                if (drpImage.SelectedValue.ToLower() == "url")
                {
                    nodeImage = ((HtmlNode)Session["Node"]).SelectSingleNode(txtImage.Text);
                }
                else
                {
                    nodeImage = documentdes.DocumentNode.SelectSingleNode(txtImage.Text);
                }
                if (nodeImage != null)
                {
                    string Image = "";
                    Uri ui = new Uri(txtUrl.Text);
                    if (string.IsNullOrEmpty(drpImageAtrr.Text))
                        Image = HttpUtility.UrlDecode(nodeImage.InnerText);
                    else
                        Image = HttpUtility.UrlDecode(nodeImage.Attributes[drpImageAtrr.Text].Value);

                    lblImage.Text = (Image.StartsWith("http") ? Image : (Image.StartsWith("/") ? ((ui.Host.StartsWith("http") ? ui.Host : "http://" + ui.Host) + Image) : "http://" + Image));

                    ;
                    lblImage.NavigateUrl = lblImage.Text;
                }
                else
                    lblImage.Text = "مسیر صحیح نمی باشد";
            }
        }
        if (btn.CommandName == "Page")
        {
            Int16 Type = Convert.ToInt16(drpTypePage.SelectedValue);
            string Link = "";
            if (Type == 1)
            {
                try
                {
                    HtmlNode nodePage;
                    if (!string.IsNullOrEmpty(txtPage.Text))
                    {
                        nodePage = document.DocumentNode.SelectSingleNode(txtPage.Text);
                        if (nodePage != null)
                        {
                            Uri ui = new Uri(txtUrl.Text);
                            if (string.IsNullOrEmpty(txtPageatrr.Text))
                                Link = HttpUtility.UrlDecode(nodePage.InnerText);
                            else
                                Link = HttpUtility.UrlDecode(nodePage.Attributes[txtPageatrr.Text].Value);

                            Link = Link.Contains(ui.Host) ? (Link) : ((ui.Host.StartsWith("http") ? ui.Host : "http://" + ui.Host) + Link);
                            lblPage.Text = Link;
                            lblPage.NavigateUrl = Link;
                        }
                        else
                            lblPage.Text = "مسیر صحیح نمی باشد";
                    }
                }
                catch
                {
                    lblPage.Text = "مسیر صحیح نمی باشد";
                }
            }
            else if (Type == 2)
            {
                lblPage.Text = txtPage.Text.Replace("{page}", "2");
                lblPage.NavigateUrl = lblPage.Text;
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
    public void GetName(HtmlNodeCollection node, DataTable dt, ref int Id)
    {
        int Idparent = Id;
        foreach (var item in node)
        {
            if (item.Name != "#text")
            {
                Id += 1;

                DataRow _ravi = dt.NewRow();
                _ravi["Name"] = item.Name;
                _ravi["IdParnet"] = Idparent;
                _ravi["Id"] = Id;
                _ravi["Matn"] = item.InnerText;
                String addtrs = item.Name;
                addtrs = "<table border=\"1\"><tr><th> آدرس </th><th> مشخصه </th></tr> ";
                addtrs += "<tr style=\"background-color:antiquewhite\"><td>" + item.Name + "</td><td>.//" + item.Name + "</td></tr>";

                foreach (var at in item.Attributes)
                {
                    if (at.Name == "class")
                        addtrs += "<tr style=\"background-color:darkseagreen\"><td>" + at.Name + "</td><td>.//" + item.Name + "[@class=\"" + at.Value + "\"]" + "</td></tr>";

                    else
                        addtrs += "<tr><td>" + at.Name + "</td><td>" + HttpUtility.UrlDecode(at.Value) + "</td></tr>";
                }
                addtrs += "</table>";
                _ravi["Adress"] = addtrs;
                dt.Rows.Add(_ravi);
                if (item.ChildNodes.Count != 0)
                    GetName(item.ChildNodes, dt, ref Id);
            }
        }
    }
    protected void drpTypePage_SelectedIndexChanged(object sender, EventArgs e)
    {
        Pagesetting(Convert.ToInt16(drpTypePage.SelectedValue));
    }
    public void Pagesetting(Int16 Type)
    {
        if (Type == 1)
        {
            lblPagedesc.Text = "مسیر دکمه بعدی";
        }
        if (Type == 2)
        {
            lblPagedesc.Text = "ادرس مسیر به صورتی که عدد صفحه بندی داخل {Page} باشد \n" +
                "مثال :https://www.iranjib.ir/jax/showarchive.php?p=1&_id={page}";
        }
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        DataRow drSave = SenfResourceDetail.Save(Convert.ToInt32(Request["Id"]), txtUrl.Text, txtNode.Text, txtLink.Text, txtLinkAttr.Text, txtImage.Text, drpImageAtrr.Text, drpImage.SelectedItem.Value,
            txtTitle.Text,txtTitleAttr.Text,drpTitle.SelectedItem.Value, txtPrice.Text, txtPriceAttr.Text, drpPrice.SelectedItem.Value, txtDate.Text, txtDateAttr.Text,drpDate.SelectedItem.Value, 
            txtFormatDate.Text, txtPage.Text, Convert.ToInt16(drpTypePage.SelectedItem.Value), Function.GetInteger16Value(txtCountPage.Text), txtPageatrr.Text, txtPathImage.Text, txtUrlImage.Text, 
            new object[] { "HasProductNode", txtHasProduct.Text, "HasProductType", drpHasProduct.SelectedItem.Value, "HasProductProp", txtHasProductAttr.Text});
        if (drSave != null)
        {
            if (Convert.ToBoolean(drSave["Valid"]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
}