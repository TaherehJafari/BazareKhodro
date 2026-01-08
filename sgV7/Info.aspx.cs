using System;
using System.Data;
using System.Text;
using System.Xml;

public partial class Rss : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                if (RouteData.Values.Count > 0)
                {
                    if (RouteData.Values["Id"] != null)
                    {
                        byte[] adress = Convert.FromBase64String(RouteData.Values["Title"].ToString());

                        string url = UTF8Encoding.UTF8.GetString(adress);
                        DataTable Dt_Rss = Portal.Rss.SelectAll(null, null, new object[] { "Id", RouteData.Values["Id"] });

                        if (Dt_Rss.Rows.Count > 0)
                        {

                            ReadRss(Dt_Rss.Rows[0]["Adress"].ToString(), Dt_Rss.Rows[0]["Id"].ToString(), url);
                        }
                    }
                }

            }
            catch
            {
            }
         
        }
           

    }
    public void ReadRss(string rsslink, string Id,string Link)
    {


        XmlTextReader rssReader;
        rssReader = new XmlTextReader(rsslink);
        XmlDocument rssDoc;
        rssDoc = new XmlDocument();
        rssDoc.Load(rssReader);
        XmlNode nodeRss = null;
        XmlNode nodeChannel = null;
        XmlNode nodeItem = null;
        try
        {
            if (rssDoc == null)
            {
                return;
            }

            // Loop for the <rss> tag
            for (int i = 0; i < rssDoc.ChildNodes.Count; i++)
            {
                // If it is the rss tag
                if (rssDoc.ChildNodes[i].Name == "rss")
                {
                    nodeRss = rssDoc.ChildNodes[i];
                    break;
                }
            }

            if (nodeRss == null)
            {
                return;
            }
            for (int i = 0; i < nodeRss.ChildNodes.Count; i++)
            {
                if (nodeRss.ChildNodes[i].Name == "channel")
                {
                    nodeChannel = nodeRss.ChildNodes[i];
                    break;
                }
            }

            if (nodeChannel == null)
            {
                return;
            }

            // Loop for the <title>, <link>, <description> and all the other tags
            for (int i = 0; i < nodeChannel.ChildNodes.Count; i++)
            {
                if (nodeChannel.ChildNodes[i].Name == "item")
                {
               
                    nodeItem = nodeChannel.ChildNodes[i];
                    if (nodeItem["link"] != null)
                    {
                        Uri c = new Uri(nodeItem["link"].InnerText);

                        if (c.ToString() == Link)
                        {
                            hfLink.NavigateUrl = c.ToString();
                            lblTitle.Text = nodeItem["title"].InnerText;
                            lblDescription.Text = nodeItem["description"].InnerText + "  ";
                            break;
                        }
                    }

                }
            }
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            nodeRss = null;
            nodeChannel = null;
            nodeItem = null;
        }
    }
}