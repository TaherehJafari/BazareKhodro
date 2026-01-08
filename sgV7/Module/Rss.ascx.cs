using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Xml;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Text;

public partial class Module_Rss : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
             DataTable Dt_Rss=new DataTable();
            if (BoxId == null)
                Dt_Rss = Rss.SelectAll(null, null, new object[] { });
            else
            {
                Int16 PublicIdBox = 0;
                Dt_Rss = BoxSettings.SelectAllTableClient(BoxId,null,ref PublicIdBox);
            }
            if (Dt_Rss != null)
            {
                if (Dt_Rss.Rows.Count > 0)
                {
                    for (int i = 0; i < Dt_Rss.Rows.Count; i++)
                    {
                        try
                        {
                            ReadRss(Dt_Rss.Rows[i]["Adress"].ToString(), Dt_Rss.Rows[i]["Id"].ToString());
                        }
                        catch(Exception ex)
                        {
                            continue;
                        }
                    }
                }
            }
        
        }
    }

    public int? BoxId { get; set; }

    public void ReadRss(string rsslink,string Id)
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

            int CountRss = 0;
            // Loop for the <title>, <link>, <description> and all the other tags
            for (int i = 0; i < nodeChannel.ChildNodes.Count; i++)
            {
     
                if (nodeChannel.ChildNodes[i].Name == "item")
                {   
                    if (Count != null)
                        if (Count == CountRss)
                        break;
                    HtmlGenericControl p = new HtmlGenericControl("p");
                    HyperLink lbl = new HyperLink();
                    nodeItem = nodeChannel.ChildNodes[i];
                    if (nodeItem["title"] != null) {
                        lbl.Text = nodeItem["title"].InnerText+"  "; }
                    
                    if (nodeItem["pubDate"] != null) { }
                    if (nodeItem["link"] != null)
                    {
                        Uri c = new Uri(nodeItem["link"].InnerText);
                        lbl.NavigateUrl = GetRouteUrl("Info", new { Title = Convert.ToBase64String(Encoding.UTF8.GetBytes(c.ToString())), Id = Id });
                    }
                    p.Controls.Add(lbl);
                    plcRss.Controls.Add(p);
                    CountRss = CountRss + 1;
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
    public int? Count { get; set; }
}



//public class RSSReader
//{
//    XmlTextReader rssReader;
//    XmlDocument rssDoc;
//    XmlNode nodeRss;
//    XmlNode nodeChannel;
//    XmlNode nodeItem;
//    XmlNode nodeDesc;
//    public ArrayList getrss(string rsslink)
//    {
//        //ArrayList ar = (ArrayList)Parameters;


//        rssReader = new XmlTextReader(rsslink);
//        rssDoc = new XmlDocument();
//        string[] title = null;
//        string[] description = null;
//        try
//        {
//            rssDoc.Load(rssReader);


//            // Loop for the <rss> tag
//            for (int i = 0; i < rssDoc.ChildNodes.Count; i++)
//            {
//                // If it is the rss tag
//                if (rssDoc.ChildNodes[i].Name == "rss")
//                {
//                    // <rss> tag found
//                    nodeRss = rssDoc.ChildNodes[i];
//                }
//            }

//            // Loop for the <channel> tag
//            for (int i = 0; i < nodeRss.ChildNodes.Count; i++)
//            {
//                // If it is the channel tag
//                if (nodeRss.ChildNodes[i].Name == "channel")
//                {
//                    // <channel> tag found
//                    nodeChannel = nodeRss.ChildNodes[i];
//                }
//            }
//            title = new string[nodeChannel.ChildNodes.Count - 1];
//            description = new string[nodeChannel.ChildNodes.Count - 1];
//            for (int i = 0; i < nodeChannel.ChildNodes.Count; i++)
//            {
//                // If it is the item tag, then it has children tags which we will add as items to the ListView
//                if (nodeChannel.ChildNodes[i].Name == "item")
//                {
//                    nodeItem = nodeChannel.ChildNodes[i];
//                    title[i] = nodeItem["title"].InnerText;
//                    description[i] = nodeItem["description"].InnerText;
//                }
//            }

//        }
//        catch
//        {
//        }
//        ArrayList data = new ArrayList();
//        data.Add(title);
//        data.Add(description);
//        return data;
//    }
//}