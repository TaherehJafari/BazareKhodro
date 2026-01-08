using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Collections.Specialized;
using System.Xml.Linq;
using System.IO;

/// <summary>
/// Summary description for SateManagment
/// </summary>
public class SateManagment
{
    public void UpdateCooki(string cookieName, Dictionary<string, string> dic)
    {
        if (GetHttpRequest().Cookies[cookieName] != null)
        {
            HttpContext.Current.Request.Cookies.Clear();
            HttpCookie hc = new HttpCookie(cookieName);
            foreach (KeyValuePair<string, string> val in dic)
            {
                hc.Values.Add(val.Key,val.Value);
            }
            hc.Expires = DateTime.Now.AddDays(+7);
            GetHttpResponse().Cookies.Add(hc);
        }

    }

    public void EditCookieItemCount(string cookieName, int Id, int Count, int orderType)
    {
        if (GetHttpRequest().Cookies[cookieName] != null)
        {
            HttpCookie hc = GetHttpRequest().Cookies[cookieName];
            XDocument xmlDoc;
            using (StringReader st = new StringReader(Encrypt.DecryptString(hc["Value"].ToString(), true)))
            {
                xmlDoc = XDocument.Load(st);
            }

            var items = from item in xmlDoc.Element("root").Elements("Info")
                        where Convert.ToInt32((item.Element("Id").Value)) == Id
                        select item;

            foreach (XElement itemElement in items)
            {
                itemElement.SetElementValue("Cn", Count);
                itemElement.SetElementValue("oTy", orderType);
            }

            if (xmlDoc.Element("root").HasElements)
            {
                hc["Value"] = Encrypt.EncryptString(xmlDoc.Document.ToString(), true);
                GetHttpResponse().Cookies.Add(hc);
            }
        }
    }

    public void DeleteRecord(string cookieName, int Id)
    {
        if (GetHttpRequest().Cookies[cookieName] != null)
        {
            HttpCookie hc = GetHttpRequest().Cookies[cookieName];
            //  var xmldoc = XDocument.Load(hc["Value"].ToString());
            XDocument xmldoc;
            using (StringReader s = new StringReader(Encrypt.DecryptString(hc["Value"].ToString(), true)))
            {
                xmldoc = XDocument.Load(s);
            }
            xmldoc.Element("root").Elements("Info")
      .Where(x => Convert.ToInt32((x.Element("Id").Value)) == Id).Remove();
            if (xmldoc.Element("root").HasElements)
            {
                hc["Value"] = Encrypt.EncryptString(xmldoc.Document.ToString(), true);
                GetHttpResponse().Cookies.Add(hc);
            }
            else
            {
                hc["Value"] = null;
                GetHttpResponse().Cookies.Add(hc);
                DeleteCooki(cookieName);
            }
        }
    }

    public void DeleteCooki(string cookieName)
    {
        HttpCookie cookie;

        cookie = GetHttpResponse().Cookies.Get(cookieName);
        if (cookie != null)
        {
            cookie = new HttpCookie(cookieName);
            cookie.Expires = DateTime.Now.AddDays(-10);
            GetHttpResponse().Cookies.Add(cookie);
        }

    }

    /// <summary>
    /// Used to get the individual cookie using the key.
    /// </summary>
    public string GetIndividualCookies(string cookieKey)
    {
        return GetHttpRequest().Cookies[cookieKey].Value;
    }

    /// <summary>
    /// Setting single value cookies.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="value"></param>
    public void SetIndividualCookies(string cookieName, string Xml)
    {
        if (GetHttpRequest().Cookies[cookieName] == null)
        {
            HttpCookie hc = new HttpCookie(cookieName);
            hc["Value"] = Encrypt.EncryptString(Xml, true);
            hc.Expires = DateTime.Now.AddDays(+7);

            GetHttpResponse().Cookies.Add(hc);
        }
        else
            GetHttpResponse().Cookies[cookieName].Value = Xml;
    }

    /// <summary>
    /// Used to get multiple values from single cookie.
    /// </summary>
    public string GetMultipleUsingSingleKeyCookies(string cookieName)
    {
        //creating dic to return as collection.
        string Xml=null;
 
        //Check whether the cookie available or not.
        if (GetHttpRequest().Cookies[cookieName] != null)
        {
            //Creating a cookie.

            HttpCookie cok = GetHttpRequest().Cookies[cookieName];


            if (cok != null)
            {
                if(cok["Value"]!=null)
                Xml =Encrypt.DecryptString( cok["Value"].ToString(),true);

            }
        }

    
        return Xml;
    }

    public int GetCount(string cookieName)
    {
        //creating dic to return as collection.
        int cn = 0;

        //Check whether the cookie available or not.
        if (GetHttpRequest().Cookies[cookieName] != null)
        {
            //Creating a cookie.

            HttpCookie cok = GetHttpRequest().Cookies[cookieName];


            if (cok != null)
            {
                if (cok["Value"] != null)
                {
                    XDocument xmldoc;
                    using (StringReader s = new StringReader(Encrypt.DecryptString(cok["Value"].ToString(), true)))
                    {
                        xmldoc = XDocument.Load(s);
                    }
                    cn = xmldoc.Element("root")
                       .Elements("Info").Elements("Cn").Sum(nd => Int32.Parse(nd.Value));
                    //  .Single(x => Convert.ToInt32(x.Element("IdP").Value) == IdP && x.Element("r").ToString() == Xml);

                }
            }
        }

        return cn;
    }
    
    public string GetMultipleUsingSingleKeyCookies(string cookieName,string Key)
    {
     
        string Xml=null;
   
        //Check whether the cookie available or not.
        if (GetHttpRequest().Cookies[cookieName] != null)
        {
            //Creating a cookie.

            HttpCookie cok = GetHttpRequest().Cookies[cookieName];


            if (cok != null)
            {
                Xml = Encrypt.DecryptString(cok[Key].ToString(), true);
            }
        }

        return Xml;
    }

    public void SetMultipleUsingSingleKeyCookies(string cookieName, string Xml)
    {
        if (GetHttpRequest().Cookies[cookieName] == null)
        {
            HttpCookie hc = new HttpCookie(cookieName);
            hc["Value"] = Encrypt.EncryptString(Xml, true);
            hc.Expires = DateTime.Now.AddDays(+7);
            GetHttpResponse().Cookies.Add(hc);
        }
        else
        {
            HttpCookie hc = GetHttpRequest().Cookies[cookieName];
            hc["Value"] = Encrypt.EncryptString(Xml.ToString(), true);
            hc.Expires = DateTime.Now.AddDays(+7);
            GetHttpResponse().Cookies.Add(hc);
        }
    }

    //Setting multiple values to the single cookie.
    public void SetMultipleUsingSingleKeyCookies(string cookieName,int IdP,string Count, string orderType, int ProducerId, string Xml)
    {
        if (GetHttpRequest().Cookies[cookieName] == null)
        {
            HttpCookie hc = new HttpCookie(cookieName);

            //This adds multiple cookie in the same key.

            Xml = "<root><Info><Id>1</Id><oTy>" + orderType + "</oTy><Cn>" + Count.ToString() + "</Cn> <IdP>" + IdP.ToString() + 
                "</IdP><ProId>" + ProducerId + "</ProId>" + Xml + "</Info></root>";
            hc["Value"] = Encrypt.EncryptString(Xml, true);


            //Setting 1 day expire.
            hc.Expires = DateTime.Now.AddDays(+7);

            GetHttpResponse().Cookies.Add(hc);
        }
        else
        {
            HttpCookie hc = GetHttpRequest().Cookies[cookieName];
            //  var xmldoc = XDocument.Load(hc["Value"].ToString());
            XDocument xmldoc;
            using (StringReader s = new StringReader(Encrypt.DecryptString(hc["Value"].ToString(), true)))
            {
                xmldoc = XDocument.Load(s);
            }
            int count = xmldoc.Element("root").Elements("Info").Count();
            var result = xmldoc.Element("root").Elements("Info").Where(x => Convert.ToInt32(x.Element("IdP").Value) == IdP && Convert.ToInt32(x.Element("ProId").Value) == ProducerId && ((x.Element("r") == null) || (x.Element("r") != null && x.Element("r").ToString() == Xml)));

            if (result.Count() == 0)
            {
                Random rand = new Random();
                int randomNumber1 = rand.Next(1, 999999);
                string xml = xmldoc.Document.ToString().Replace("<root>", "<root>" + "<Info><Id>" + (randomNumber1) + "</Id><oTy>" + orderType + 
                    "</oTy><Cn>" + Count.ToString() + "</Cn><IdP>" + IdP.ToString() + "</IdP><ProId>" + ProducerId + "</ProId>" + Xml + "</Info>");

                //   Xml = "<root></root>";
                hc["Value"] = Encrypt.EncryptString(xml.ToString(), true);
            }
            else
            {
                result.Single().Element("Cn").Value = (Convert.ToInt32(result.Single().Element("Cn").Value) + Convert.ToInt32(Count)).ToString();
                //  hc.Values.Add("Value", result.ToString());
                hc["Value"] = Encrypt.EncryptString(result.Single().Document.ToString(), true);
            }

            GetHttpResponse().Cookies.Add(hc);
        }
    }   

    //Creating Http request.
    public static HttpRequest GetHttpRequest()
    {
        return HttpContext.Current.Request;
    }

    //Creating http response.
    public static HttpResponse GetHttpResponse()
    {
        return HttpContext.Current.Response;
    }

}