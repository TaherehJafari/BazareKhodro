using System;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

public partial class Rss : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                int? Id=null;
                if (RouteData.Values.Count > 0)
                {
                    if (RouteData.Values["Id"] != null)
                    {
                      Id=Function.GetIntegerValue(RouteData.Values["Id"]);
                    }
                }
                //RepeaterRSS.DataSource = Portal.News.SelectAllClient(null, null, 20, ",Summary");
                //    RepeaterRSS.DataBind();

                DataTable dtSiteSetting = Portal.SiteSetting.SelectRow();
                string Description = "";
                string Title = "";

                if (dtSiteSetting != null)
                {
                    if (dtSiteSetting.Rows.Count > 0)
                    {

                        Description = dtSiteSetting.Rows[0]["MetaDescription"].ToString();
                    }
                }
                DataTable Dt_Info = Portal.Info.SelectRow(1, true);
                if (Dt_Info.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(Dt_Info.Rows[0]["Descroption"].ToString()))
                        Title = getText(Function.GetNullString(Dt_Info.Rows[0]["Descroption"].ToString()));
                }

                DataTable dt = Portal.News.SelectAllClient(null, null, 20, ",Summary", Id);
                Response.Clear();
                Response.ContentType = "text/xml";
                XmlTextWriter TextWriter = new XmlTextWriter(Response.OutputStream, Encoding.UTF8);
                TextWriter.WriteStartDocument();

                //Below tags are mandatory rss tag
                TextWriter.WriteStartElement("rss");
                TextWriter.WriteAttributeString("version", "2.0");

                // Channel tag will contain RSS feed details
                TextWriter.WriteStartElement("channel");
                TextWriter.WriteElementString("title",Title);
                TextWriter.WriteElementString("link", GetUrlRss());
                TextWriter.WriteElementString("description", Description);
              //  TextWriter.WriteElementString("copyright", "Copyright 2013 - 2014 codedisplay.com. All rights reserved.");

                foreach (DataRow oFeedItem in dt.Rows)
                {
                    TextWriter.WriteStartElement("item");
                    TextWriter.WriteElementString("title", oFeedItem["Title"].ToString());
                    if (oFeedItem["Image"].ToString()!="")
                    { 
                    TextWriter.WriteStartElement("description");
                    TextWriter.WriteCData("<img src=\"" + GetUrlRss() + "/Upload/News/Large/" + oFeedItem["Image"].ToString() + "\"  width=\"100\" height=\"100\"   alt=\"" + GetUrlRss() + "\" title=\"" + oFeedItem["Title"].ToString() + "\"  border=\"0\" align=\"left\"/>" + oFeedItem["Summary"].ToString());
                    TextWriter.WriteEndElement();
                    }
                    else
                    TextWriter.WriteElementString("description", oFeedItem["Summary"].ToString());
                    TextWriter.WriteElementString("link", (GetUrlRss() + "/News/" + oFeedItem["Id"].ToString() +"/"+ getText(oFeedItem["Title"].ToString()).TrimEnd(' ').TrimStart(' ').Replace(' ', '-')) );
                    TextWriter.WriteEndElement();
          
                }
                TextWriter.WriteEndElement();
                TextWriter.WriteEndElement();
                TextWriter.WriteEndDocument();
                TextWriter.Flush();
                TextWriter.Close();
                Response.End();

            }
            catch(Exception ex)
            {
            }
        }
    }

    public string getText(string html)
    {
        Regex r = new Regex("<(.|\n)*?>", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }
    protected string RemoveIllegalCharacters(object input)
    {
        // cast the input to a string
        string data = input.ToString();

        // replace illegal characters in XML documents with their entity references
        data = data.Replace("&", "&amp;");
        data = data.Replace("\"", "&quot;");
        data = data.Replace("'", "&apos;");
        data = data.Replace("<", "&lt;");
        data = data.Replace(">", "&gt;");

        return data;
    }
  

    public string GetUrlRss()
    {
        return (Request.Url.GetLeftPart(UriPartial.Authority).StartsWith("http") ? (Request.Url.GetLeftPart(UriPartial.Authority) ) : ("http://" + Request.Url.GetLeftPart(UriPartial.Authority) ));
    }

}