using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.IO;
using System.Threading;
using System.IO.Compression;
using System.Xml.Linq;
using System.Globalization;

public partial class Admin_SiteMapSetting : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            Response.End();
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
        Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dtSiteMap = SiteMapSetting.GetSiteMapSettingList();
            rptSetting.DataSource = dtSiteMap;
            rptSetting.DataBind();
        }
    }
    protected void rptSetting_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfFrequency = e.Item.FindControl("hfFrequency") as HiddenField;
            if (hfFrequency.Value != string.Empty)
            {
                DropDownList ddlFrequency = e.Item.FindControl("ddlFrequency") as DropDownList;
                ddlFrequency.SelectedValue = hfFrequency.Value;
            }
            HiddenField hfPriority = e.Item.FindControl("hfPriority") as HiddenField;
            if (hfPriority.Value != string.Empty)
            {
                DropDownList ddlpriority = e.Item.FindControl("ddlpriority") as DropDownList;
                ddlpriority.SelectedValue = hfPriority.Value;
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataTable dtSetting = new DataTable();
        dtSetting.Columns.Add("Id", typeof(int));
        dtSetting.Columns.Add("PublicValue", typeof(string));
        dtSetting.Columns.Add("TableName", typeof(string));
        dtSetting.Columns.Add("priority", typeof(string));
        dtSetting.Columns.Add("Frequency", typeof(string));
        dtSetting.Columns.Add("IsChecked", typeof(bool));

        foreach (RepeaterItem item in rptSetting.Items)
        {
            CheckBox chk = item.FindControl("chk") as CheckBox;
            HiddenField hfId = item.FindControl("hfId") as HiddenField;
            HiddenField hfValue = item.FindControl("hfValue") as HiddenField;
            HiddenField hfValue1 = item.FindControl("hfValue1") as HiddenField;
            dtSetting.Rows.Add();
            dtSetting.Rows[dtSetting.Rows.Count - 1]["Id"] = (hfId.Value == string.Empty ? (object)DBNull.Value : Convert.ToInt32(hfId.Value));
            dtSetting.Rows[dtSetting.Rows.Count - 1]["IsChecked"] = chk.Checked;
            dtSetting.Rows[dtSetting.Rows.Count - 1]["PublicValue"] = hfValue.Value;
            dtSetting.Rows[dtSetting.Rows.Count - 1]["TableName"] = hfValue1.Value;
            if (chk.Checked)
            {
                DropDownList ddlFrequency = item.FindControl("ddlFrequency") as DropDownList;
                DropDownList ddlpriority = item.FindControl("ddlpriority") as DropDownList;
                dtSetting.Rows[dtSetting.Rows.Count - 1]["priority"] = ddlpriority.SelectedItem.Value;
                dtSetting.Rows[dtSetting.Rows.Count - 1]["Frequency"] = ddlFrequency.SelectedItem.Value;
            }
        }

        //XDocument sitemap = XDocument.Load(file.FullName);
        //List<XElement> siteElements = (from site in sitemap.Root.Elements(xmlNs + "url")
        //                               where ((string)site.Element(xmlNs + "loc") ?? string.Empty).EndsWith(test.Btw.ToString())
        //                               select site).ToList();
        //foreach (var siteElement in siteElements)
        //{
        //    siteElement.ReplaceWith(
        //        new XElement(xmlNs + "url",
        //            new XElement(xmlNs + "loc",
        //                string.Format(CultureInfo.InvariantCulture,
        //                "{0}{1}", test.Taal == EnumTaal.Nl ? NlDomain : FrDomain,
        //                test.ToCompanyVat())),
        //            new XElement(xmlNs + "lastmod", string.Format("{0}", test.LastMod)),
        //            new XElement(xmlNs + "priority", "0.5")
        //            )
        //        );
        //}
        //sitemap.Save(file.FullName);

        DataTable dtRet = SiteMapSetting.SiteMapSettingSave(dtSetting);
        if (dtRet != null && dtRet.Rows.Count > 0)
        {
            try
            {
                string strMainSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><sitemapindex xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" xmlns:image=\"http://www.google.com/schemas/sitemap-image/1.1\"> ";
                string strSiteMap = string.Empty;
                string SiteName = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + "/";
                DataTable dtAllProvience = SenfProcedures.SelectAllParent(null, 1, false, new object[] { "GetAllCities", 1 });

                foreach (DataRow dr in dtRet.Rows)
                {
                    if (dr["PublicValue"].ToString() == "shopCategory")
                    {
                        strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/CatMap.xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                        DataTable dtCategory = SiteMapLinks.SelectAll("shopCategory");
                        if (dtCategory != null && dtCategory.Rows.Count > 0 && dtCategory.Columns.Count > 2)
                        {
                            foreach (DataRow drCat in dtCategory.Rows)
                            {
                                strSiteMap += "<url><loc>" + SiteName + drCat["PageLink"] + "</loc><lastmod>" + Convert.ToDateTime(drCat["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                    drCat["Frequency"] + "</changefreq><priority>" + drCat["Periority"] + "</priority></url>";
                            }

                            if (File.Exists(Server.MapPath("~/SiteMapPath/") + "CatMap.xml"))
                                File.Delete(Server.MapPath("~/SiteMapPath/") + "CatMap.xml");

                            using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/CatMap.xml") + ".gz"))
                            using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                            using (StreamWriter writer = new StreamWriter(compress))
                            {
                                strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                writer.WriteLine(strSiteMap.Trim());
                            }
                        }

                        DataTable dtShowCity = Category.ByShowCity();
                        if (dtShowCity != null && dtShowCity.Rows.Count > 0)
                        {
                            DataView view = new DataView(dtShowCity);
                            DataTable distinctValues = view.ToTable(true, "MainParentId");
                            foreach (DataRow drDistinct in distinctValues.Rows)
                            {
                                //برای وقتی که گروه محصولات تغییری نکرده ولی مجدد فایل ساخته میشود فایل شهرهای پاک نشد
                                strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/CatMapCity" + drDistinct["MainParentId"] + ".xml.gz</loc><lastmod>" + DateTime.Now.ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                                if (!File.Exists(Server.MapPath("~/SiteMapPath/") + "CatMapCity" + drDistinct["MainParentId"] + ".xml") || dtCategory.Columns.Count > 2)
                                {
                                    strSiteMap = string.Empty;
                                    DataRow[] drByParentId = dtShowCity.Select("MainParentId = " + drDistinct["MainParentId"]);
                                    foreach (DataRow drCat in drByParentId)
                                    {
                                        foreach (DataRow drCity in dtAllProvience.Rows)
                                        {
                                            if (drCity["IdParent"].ToString() == "0")
                                                strSiteMap += "<url><loc>" + SiteName + "ListProduct/" + drCat["CId"] + "/" + drCity["Id"] + "</loc><lastmod>" +
                                                    Convert.ToDateTime(drCat["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                                    drCat["Frequency"] + "</changefreq><priority>" + drCat["Periority"] + "</priority></url>";
                                            else if (drCity["IdParent"].ToString() != "0")
                                                strSiteMap += "<url><loc>" + SiteName + "ListProduct/" + drCat["CId"] + "/" + drCity["IdParent"] + "?CId=" + drCity["Id"] + "</loc><lastmod>" +
                                                    Convert.ToDateTime(drCat["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                                    drCat["Frequency"] + "</changefreq><priority>" + drCat["Periority"] + "</priority></url>";
                                        }
                                    }
                                    if (File.Exists(Server.MapPath("~/SiteMapPath/") + "CatMapCity" + drDistinct["MainParentId"] + ".xml"))
                                        File.Delete(Server.MapPath("~/SiteMapPath/") + "CatMapCity" + drDistinct["MainParentId"] + ".xml");
                                    using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/CatMapCity" + drDistinct["MainParentId"] + ".xml") + ".gz"))
                                    using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                                    using (StreamWriter writer = new StreamWriter(compress))
                                    {
                                        strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                        writer.WriteLine(strSiteMap.Trim());
                                    }
                                }
                            }
                        }
                    }
                    else if (dr["PublicValue"].ToString() == "shopProducts")
                    {
                        DataTable dtProduct = SiteMapLinks.SelectAll("shopProducts");
                        if (dtProduct != null && dtProduct.Rows.Count > 0)
                        {
                            if (dtProduct.Columns.Count > 2)
                            {
                                DataView view = new DataView(dtProduct);
                                DataTable distinctValues = view.ToTable(true, "ParentId");
                                foreach (DataRow drDistinct in distinctValues.Rows)
                                {
                                    strSiteMap = string.Empty;
                                    DataRow[] drByCatId = dtProduct.Select("ParentId = " + drDistinct["ParentId"]);
                                    foreach (DataRow drPro in drByCatId)
                                    {
                                        strSiteMap += "<url><loc>" + SiteName + drPro["PageLink"].ToString().Replace(' ', '-') + "</loc><lastmod>" + Convert.ToDateTime(drPro["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                            drPro["Frequency"] + "</changefreq><priority>" + drPro["Periority"] + "</priority></url>";
                                    }

                                    if (File.Exists(Server.MapPath("~/SiteMapPath/") + "Product" + drDistinct["ParentId"] + ".xml"))
                                        File.Delete(Server.MapPath("~/SiteMapPath/") + "Product" + drDistinct["ParentId"] + ".xml");

                                    using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/Product" + drDistinct["ParentId"] + ".xml") + ".gz"))
                                    using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                                    using (StreamWriter writer = new StreamWriter(compress))
                                    {
                                        strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                        writer.WriteLine(strSiteMap.Trim());
                                    }
                                    strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/Product" + drDistinct["ParentId"] + ".xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                                }
                            }
                            else
                            {
                                foreach (DataRow drPro in dtProduct.Rows)
                                {
                                    strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/Product" + drPro["ParentId"] + ".xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                                }
                            }
                        }
                    }
                    else if (dr["PublicValue"].ToString() == "AdvCategory")
                    {
                        strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/AdvMap.xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                        DataTable dtCategory = SiteMapLinks.SelectAll("AdvCategory");
                        if (dtCategory != null && dtCategory.Rows.Count > 0 && dtCategory.Columns.Count > 2)
                        {
                            foreach (DataRow drCat in dtCategory.Rows)
                            {
                                strSiteMap += "<url><loc>" + SiteName + drCat["PageLink"] + "</loc><lastmod>" + Convert.ToDateTime(drCat["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                    drCat["Frequency"] + "</changefreq><priority>" + drCat["Periority"] + "</priority></url>";
                            }

                            if (File.Exists(Server.MapPath("~/SiteMapPath/") + "AdvMap.xml"))
                                File.Delete(Server.MapPath("~/SiteMapPath/") + "AdvMap.xml");

                            using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/AdvMap.xml") + ".gz"))
                            using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                            using (StreamWriter writer = new StreamWriter(compress))
                            {
                                strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                writer.WriteLine(strSiteMap.Trim());
                            }

                            //DataTable dtShowCity = Category.ByShowCity();
                            //if (dtShowCity != null && dtShowCity.Rows.Count > 0)
                            //{
                            //    DataView view = new DataView(dtShowCity);
                            //    DataTable distinctValues = view.ToTable(true, "MainParentId");
                            //    foreach (DataRow drDistinct in distinctValues.Rows)
                            //    {
                            //        strSiteMap = string.Empty;
                            //        DataRow[] drByParentId = dtShowCity.Select("MainParentId = " + drDistinct["MainParentId"]);
                            //        foreach (DataRow drCat in drByParentId)
                            //        {
                            //            foreach (DataRow drCity in dtAllProvience.Rows)
                            //            {
                            //                if (drCity["IdParent"].ToString() == "0")
                            //                    strSiteMap += "<url><loc>" + SiteName + "ListProduct/" + drCat["CId"] + "/" + drCity["Id"] + "</loc><lastmod>" +
                            //                        Convert.ToDateTime(drCat["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                            //                        drCat["Frequency"] + "</changefreq><priority>" + drCat["Periority"] + "</priority></url>";
                            //                else if (drCity["IdParent"].ToString() != "0")
                            //                    strSiteMap += "<url><loc>" + SiteName + "ListProduct/" + drCat["CId"] + "/" + drCity["IdParent"] + "?CId=" + drCity["Id"] + "</loc><lastmod>" +
                            //                        Convert.ToDateTime(drCat["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                            //                        drCat["Frequency"] + "</changefreq><priority>" + drCat["Periority"] + "</priority></url>";
                            //            }
                            //        }
                            //        if (File.Exists(Server.MapPath("~/SiteMapPath/") + "CatMapCity" + drDistinct["MainParentId"] + ".xml"))
                            //            File.Delete(Server.MapPath("~/SiteMapPath/") + "CatMapCity" + drDistinct["MainParentId"] + ".xml");
                            //        using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/CatMap" + drDistinct["MainParentId"] + ".xml") + ".gz"))
                            //        using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                            //        using (StreamWriter writer = new StreamWriter(compress))
                            //        {
                            //            strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/CatMapCity" + drDistinct["MainParentId"] + ".xml.gz</loc><lastmod>" + DateTime.Now.ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                            //            strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                            //            writer.WriteLine(strSiteMap.Trim());
                            //        }
                            //    }
                            //}
                        }
                    }
                    else if (dr["PublicValue"].ToString() == "Advertisement")
                    {
                        DataTable dtProduct = SiteMapLinks.SelectAll("Advertisement");
                        if (dtProduct != null && dtProduct.Rows.Count > 0)
                        {
                            if (dtProduct.Columns.Count > 2)
                            {
                                DataView view = new DataView(dtProduct);
                                DataTable distinctValues = view.ToTable(true, "ParentId");
                                foreach (DataRow drDistinct in distinctValues.Rows)
                                {
                                    strSiteMap = string.Empty;
                                    DataRow[] drByCatId = dtProduct.Select("ParentId = " + drDistinct["ParentId"]);
                                    foreach (DataRow drPro in drByCatId)
                                    {
                                        strSiteMap += "<url><loc>" + SiteName + drPro["PageLink"].ToString().Replace(' ', '-') + "</loc><lastmod>" + Convert.ToDateTime(drPro["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                            drPro["Frequency"] + "</changefreq><priority>" + drPro["Periority"] + "</priority></url>";
                                    }

                                    if (File.Exists(Server.MapPath("~/SiteMapPath/") + "Advertisement" + drDistinct["ParentId"] + ".xml"))
                                        File.Delete(Server.MapPath("~/SiteMapPath/") + "Advertisement" + drDistinct["ParentId"] + ".xml");

                                    using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/Advertisement" + drDistinct["ParentId"] + ".xml") + ".gz"))
                                    using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                                    using (StreamWriter writer = new StreamWriter(compress))
                                    {
                                        strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                        writer.WriteLine(strSiteMap.Trim());
                                    }
                                    strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/Advertisement" + drDistinct["ParentId"] + ".xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                                }
                            }
                            else
                            {
                                foreach (DataRow drPro in dtProduct.Rows)
                                {
                                    strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/Advertisement" + drPro["ParentId"] + ".xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                                }
                            }
                        }
                    }
                    else if (dr["PublicValue"].ToString() == "senfCategorySetting")
                    {
                        strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/senfCat.xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                        strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/senfCatCity.xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                        DataTable dtSenfCategory = SiteMapLinks.SelectAll("senfCategorySetting");
                        if (dtSenfCategory != null && dtSenfCategory.Rows.Count > 0 && dtSenfCategory.Columns.Count > 2)
                        {
                            strSiteMap = string.Empty;
                            string strCitySiteMap = string.Empty;
                            foreach (DataRow drSC in dtSenfCategory.Rows)
                            {
                                strSiteMap += "<url><loc>" + SiteName + drSC["PageLink"] + "</loc><lastmod>" + Convert.ToDateTime(drSC["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                    drSC["Frequency"] + "</changefreq><priority>" + drSC["Periority"] + "</priority></url>";

                                if (!string.IsNullOrEmpty(drSC["CSId"].ToString()))
                                    foreach (DataRow drCity in dtAllProvience.Rows)
                                    {
                                        if (drCity["IdParent"].ToString() == "0")
                                            strCitySiteMap += "<url><loc>" + SiteName + drSC["PageLink"] + "&amp;PId=" + drCity["Id"] + "</loc><lastmod>" +
                                                Convert.ToDateTime(drSC["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                                drSC["Frequency"] + "</changefreq><priority>" + drSC["Periority"] + "</priority></url>";
                                        else if (drCity["IdParent"].ToString() != "0")
                                            strCitySiteMap += "<url><loc>" + SiteName + drSC["PageLink"] + "&amp;PId=" + drCity["IdParent"] + "&amp;CId=" + drCity["Id"] + "</loc><lastmod>" +
                                                Convert.ToDateTime(drSC["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                                drSC["Frequency"] + "</changefreq><priority>" + drSC["Periority"] + "</priority></url>";
                                    }
                            }

                            if (File.Exists(Server.MapPath("~/SiteMapPath/") + "senfCat.xml"))
                                File.Delete(Server.MapPath("~/SiteMapPath/") + "senfCat.xml");

                            using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/senfCat.xml") + ".gz"))
                            using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                            using (StreamWriter writer = new StreamWriter(compress))
                            {
                                strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                writer.WriteLine(strSiteMap.Trim());
                            }

                            if (File.Exists(Server.MapPath("~/SiteMapPath/") + "senfCatCity.xml"))
                                File.Delete(Server.MapPath("~/SiteMapPath/") + "senfCatCity.xml");

                            using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/senfCatCity.xml") + ".gz"))
                            using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                            using (StreamWriter writer = new StreamWriter(compress))
                            {
                                strCitySiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strCitySiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                writer.WriteLine(strCitySiteMap.Trim());
                            }
                        }
                    }
                    else if (dr["PublicValue"].ToString() == "SenfBuy")
                    {
                        strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/senfBuy.xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                        strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/senfBuyCity.xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                        DataTable dtSenfBuy = SiteMapLinks.SelectAll("SenfBuy");
                        if (dtSenfBuy != null && dtSenfBuy.Rows.Count > 0 && dtSenfBuy.Columns.Count > 2)
                        {
                            strSiteMap = string.Empty;
                            string strCitySiteMap = string.Empty;
                            foreach (DataRow drSC in dtSenfBuy.Rows)
                            {
                                strSiteMap += "<url><loc>" + SiteName + drSC["PageLink"] + "</loc><lastmod>" + Convert.ToDateTime(drSC["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                    drSC["Frequency"] + "</changefreq><priority>" + drSC["Periority"] + "</priority></url>";

                                if (!string.IsNullOrEmpty(drSC["CSId"].ToString()))
                                    foreach (DataRow drCity in dtAllProvience.Rows)
                                    {
                                        if (drCity["IdParent"].ToString() == "0")
                                            strCitySiteMap += "<url><loc>" + SiteName + drSC["PageLink"] + "&amp;PId=" + drCity["Id"] + "</loc><lastmod>" +
                                                Convert.ToDateTime(drSC["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                                drSC["Frequency"] + "</changefreq><priority>" + drSC["Periority"] + "</priority></url>";
                                    }
                            }

                            if (File.Exists(Server.MapPath("~/SiteMapPath/") + "senfBuy.xml"))
                                File.Delete(Server.MapPath("~/SiteMapPath/") + "senfBuy.xml");

                            using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/senfBuy.xml") + ".gz"))
                            using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                            using (StreamWriter writer = new StreamWriter(compress))
                            {
                                strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                writer.WriteLine(strSiteMap.Trim());
                            }

                            if (File.Exists(Server.MapPath("~/SiteMapPath/") + "senfBuyCity.xml"))
                                File.Delete(Server.MapPath("~/SiteMapPath/") + "senfBuyCity.xml");

                            using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/senfBuyCity.xml") + ".gz"))
                            using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                            using (StreamWriter writer = new StreamWriter(compress))
                            {
                                strCitySiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strCitySiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                writer.WriteLine(strCitySiteMap.Trim());
                            }
                        }
                    }
                    else if (dr["PublicValue"].ToString() == "BlogPost")
                    {
                        DataTable dtBlogPost = SiteMapLinks.SelectAll("BlogPost");
                        if (dtBlogPost != null && dtBlogPost.Rows.Count > 0)
                        {
                            strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/BlogPost.xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                            if (dtBlogPost.Columns.Count > 2)
                            {
                                strSiteMap = string.Empty;
                                string strCitySiteMap = string.Empty;
                                foreach (DataRow drSC in dtBlogPost.Rows)
                                {
                                    strSiteMap += "<url><loc>" + SiteName + drSC["PageLink"].ToString().Replace(' ', '-') + "</loc><lastmod>" + Convert.ToDateTime(drSC["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                        drSC["Frequency"] + "</changefreq><priority>" + drSC["Periority"] + "</priority></url>";
                                }

                                if (File.Exists(Server.MapPath("~/SiteMapPath/") + "BlogPost.xml"))
                                    File.Delete(Server.MapPath("~/SiteMapPath/") + "BlogPost.xml");

                                using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/BlogPost.xml") + ".gz"))
                                using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                                using (StreamWriter writer = new StreamWriter(compress))
                                {
                                    strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                    writer.WriteLine(strSiteMap.Trim());
                                }
                            }
                        }
                    }
                    else if (dr["PublicValue"].ToString() == "News")
                    {
                        DataTable dtNews = SiteMapLinks.SelectAll("News");
                        if (dtNews != null && dtNews.Rows.Count > 0)
                        {
                            strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/News.xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                            if (dtNews.Columns.Count > 2)
                            {
                                strSiteMap = string.Empty;
                                string strCitySiteMap = string.Empty;
                                foreach (DataRow drSC in dtNews.Rows)
                                {
                                    strSiteMap += "<url><loc>" + SiteName + drSC["PageLink"].ToString().Replace(' ', '-') + "</loc><lastmod>" + Convert.ToDateTime(drSC["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                        drSC["Frequency"] + "</changefreq><priority>" + drSC["Periority"] + "</priority></url>";
                                }

                                if (File.Exists(Server.MapPath("~/SiteMapPath/") + "News.xml"))
                                    File.Delete(Server.MapPath("~/SiteMapPath/") + "News.xml");

                                using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/News.xml") + ".gz"))
                                using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                                using (StreamWriter writer = new StreamWriter(compress))
                                {
                                    strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                    writer.WriteLine(strSiteMap.Trim());
                                }
                            }
                        }
                    }
                    else if (dr["PublicValue"].ToString() == "GeneratedPages")
                    {
                        DataTable dtNews = SiteMapLinks.SelectAll("GeneratedPages");
                        if (dtNews != null && dtNews.Rows.Count > 0)
                        {
                            strMainSiteMap += "<sitemap><loc>" + SiteName + "SiteMapPath/GeneratedPages.xml.gz</loc><lastmod>" + Convert.ToDateTime(dr["CreateDate"]).ToString("yyyy-MM-dd") + "</lastmod></sitemap>";
                            if (dtNews.Columns.Count > 2)
                            {
                                strSiteMap = string.Empty;
                                string strCitySiteMap = string.Empty;
                                foreach (DataRow drSC in dtNews.Rows)
                                {
                                    strSiteMap += "<url><loc>" + SiteName + drSC["PageLink"].ToString().Remove(0, 1).Replace(' ', '-').Replace("&", "&amp;") + "</loc><lastmod>" + Convert.ToDateTime(drSC["OprationDate"]).ToString("yyyy-MM-dd") + "</lastmod><changefreq>" +
                                        drSC["Frequency"] + "</changefreq><priority>" + drSC["Periority"] + "</priority></url>";
                                }

                                if (File.Exists(Server.MapPath("~/SiteMapPath/") + "GeneratedPages.xml"))
                                    File.Delete(Server.MapPath("~/SiteMapPath/") + "GeneratedPages.xml");

                                using (FileStream outFile = File.Create(Server.MapPath("~/SiteMapPath/GeneratedPages.xml") + ".gz"))
                                using (GZipStream compress = new GZipStream(outFile, CompressionMode.Compress))
                                using (StreamWriter writer = new StreamWriter(compress))
                                {
                                    strSiteMap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\" >" + strSiteMap.TrimEnd().TrimStart().Trim() + "</urlset>";
                                    writer.WriteLine(strSiteMap.Trim());
                                }
                            }
                        }
                    }
                }

                if (File.Exists(Server.MapPath("~") + "SiteMap.xml"))
                    File.Delete(Server.MapPath("~") + "SiteMap.xml");
                using (StreamWriter writer = new StreamWriter(Server.MapPath("~") + "SiteMap.xml", true))
                {
                    strMainSiteMap += "</sitemapindex>";
                    writer.WriteLine(strMainSiteMap.Trim());
                }

                DirectoryInfo dInf = new DirectoryInfo(Server.MapPath("~/SiteMapPath/"));
                FileInfo[] files = dInf.GetFiles();
                foreach (FileInfo strFile in files)
                {
                    if (!strMainSiteMap.Contains("SiteMapPath/" + strFile.Name))
                        File.Delete(Server.MapPath("~/SiteMapPath/") + strFile.Name);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Error", "ErrMsg('عملیات بدلیل خطا انجام نشد')", true);
            }
        }
    }
}