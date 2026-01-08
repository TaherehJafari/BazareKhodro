using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using iFinity.Providers.GoogleSiteMap;

/// <summary>
/// Summary description for Public
/// </summary>
public class PortalSiteMap
{
    public static void AddSiteMap(string Url, string ChangeFreq="")
    {
        try
        {
            //SitePage sitePage = new iFinity.Providers.GoogleSiteMap.SitePage();
            //var doc = XDocument.Load(HttpContext.Current.Server.MapPath("~/sitemap.xml"));
            ////var doc = XDocument.Load("https://webnab.ir/sitemap.xml");
            //sitePage.Priority = 0.8;

            ////if (ChangeFreq == "")
            ////    sitePage.ChangeFreq = ChangeFrequencies.monthly;
            ////else
            ////    sitePage.ChangeFreq = (ChangeFrequencies)Enum.Parse(typeof(ChangeFrequencies), ChangeFreq, true);
            //var alaska = doc.Root;
            //var atr = new XElement("url",
            //    new XElement("loc", Url),
            //    new XElement("lastmod", System.DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss:zzz")),
            //    //new XElement("changefreq", sitePage.ChangeFreq.ToString()),
            //    new XElement("priority", sitePage.Priority.ToString())
            //);

            //alaska.Add(atr);

            //doc.Save(HttpContext.Current.Server.MapPath("~/sitemap.xml"));
        }
        catch(Exception ex)
        { }
    }
    public static void UpdateSiteMap(string UrlNew,string Url,string ChangeFreq="")
    {
        try
        {
            //Remove(Url);
            //AddSiteMap(UrlNew);
        }
        catch
        { }
    
    }

    public static void Remove(string Url)
    {
        try
        {
            //var doc = XDocument.Load(HttpContext.Current.Server.MapPath("~/sitemap.xml"));
            //(from c in doc.Root.Elements("url").Elements("loc") where c.Value.Equals(Url) select c.Parent).Remove();
            //doc.Save(HttpContext.Current.Server.MapPath("~/sitemap.xml"));
        }
        catch { }
    }


}