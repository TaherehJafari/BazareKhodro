using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_AdvertiseCategory_DropDown : System.Web.UI.UserControl
{ 
    public int? CategoryId { get; set; }
    public Int16 PublicId { get; set; }
    public int? ParentId { get; set; }
    public bool IsShowIndex
    {
        get
        {
            return isShowIndex;
        }
        set
        {
            isShowIndex = value;
        }
    }
    private bool isShowIndex = true;
    public bool ShowTitle
    {
        get
        {
            return showTitle;
        }
        set
        {
            showTitle = value;
        }
    }
    private bool showTitle = true;
    protected void Page_Load(object sender, EventArgs e)
    {
        string uniqueKey = Guid.NewGuid().ToString("N");
        DataTable dtAll = AdvCategory.SelectAll(null, null);

        HtmlGenericControl divAll = new HtmlGenericControl("div");
        divAll.Attributes.Add("class", "dropdown-menu search-menu");

        HtmlGenericControl divTabs = new HtmlGenericControl("div");
        divTabs.Attributes["class"] = "tab col-md-3 col-md-3 col-xs-4 noPad equal-height";

        HtmlGenericControl btnAll = new HtmlGenericControl("button");
        btnAll.Attributes["class"] = "tablinks cls2_" + uniqueKey;
        btnAll.Attributes.Add("type", "button");
        btnAll.Attributes.Add("onclick", "gotoPage('AdvertiseList.aspx');");
        btnAll.InnerText = "همه موارد";
        divTabs.Controls.Add(btnAll);
        divAll.Controls.Add(divTabs);

        if (CategoryId != null && CategoryId > 0)
        {
            DataRow[] drSelect = dtAll.Select("Id = " + CategoryId);
            txtSearch.Attributes.Add("placeholder", drSelect[0]["Title"].ToString());
        }

        var drsParents = dtAll.Select("IdParent = 0");
        foreach (DataRow catParents in drsParents)
        {
            HtmlGenericControl btnCategory = new HtmlGenericControl("button");
            btnCategory.Attributes["class"] = "tablinks cls2_" + uniqueKey;
            btnCategory.Attributes.Add("type", "button");
            btnCategory.Attributes.Add("onmouseover", "openCity(event, '" + catParents["Id"].ToString() + "','" + uniqueKey + "')");
            btnCategory.Attributes.Add("onclick", "return gotoPage('" + Page.GetRouteUrl("AdvertiseList", new { CId = catParents["Id"] }) + "');");
            btnCategory.InnerText = catParents["Title"].ToString();
            divTabs.Controls.Add(btnCategory);
        }
        divAll.Controls.Add(divTabs);

        HtmlGenericControl divTabContent = new HtmlGenericControl("div");
        divTabContent.Attributes["class"] = "col-md-9 col-sm-9 col-xs-8 bg-color noPad equal-height";
        foreach (DataRow catParents in drsParents)
        {
            HtmlGenericControl div = new HtmlGenericControl("div");
            div.Attributes["class"] = "tabcontent cls_" + uniqueKey;
            div.Attributes["id"] = catParents["Id"].ToString();

            ParentId = Convert.ToInt32(catParents["Id"]);
            DataRow[] drFirstChilds = dtAll.Select("IdParent=" + ParentId);
            if (drFirstChilds.Count() > 0)
            {
                foreach (DataRow dr in drFirstChilds)
                {
                    HtmlGenericControl divInner = new HtmlGenericControl("div");
                    divInner.Attributes["class"] = "col-md-3 pdrl-5";

                    HtmlGenericControl h4 = new HtmlGenericControl("h4");
                    h4.InnerText = dr["Title"].ToString();

                    HyperLink hl = new HyperLink();
                    hl.NavigateUrl = Page.GetRouteUrl("AdvertiseList", new { CId = dr["Id"] });
                    hl.Controls.Add(h4);
                    
                    divInner.Controls.Add(hl);

                    DataRow[] drInnerChilds = dtAll.Select("IdParent=" + dr["Id"]);
                    if (drInnerChilds.Count() > 0)
                    {
                        foreach (DataRow dr2 in drInnerChilds)
                        {
                            HtmlGenericControl p = new HtmlGenericControl("p");
                            p.InnerText = dr2["Title"].ToString();

                            HyperLink hl2 = new HyperLink();
                            hl2.NavigateUrl = Page.GetRouteUrl("AdvertiseList", new { CId = dr2["Id"] });
                            hl2.Controls.Add(p);

                            divInner.Controls.Add(hl2);
                        }
                    }
                    div.Controls.Add(divInner);
                }
            }
            divTabContent.Controls.Add(div);
        }
        divAll.Controls.Add(divTabContent);
        pAdvCategory.Controls.Add(divAll);
    }

    [WebMethod]
    public static string GetGroupAdv(int CatId)
    {
        return string.Empty;
    }

    private HtmlGenericControl GenerateSubPart(DataTable subCategory, DataTable dtAll)
    {
        HtmlGenericControl div = new HtmlGenericControl("div");
        try
        {
            foreach (DataRow dr in subCategory.Rows)
            {
                HtmlGenericControl divParent = new HtmlGenericControl("div");
                divParent.Attributes.Add("class", "col-menu col-md-4 col-sm-4 col-xs-12");

                Label lblHeader = new Label();
                lblHeader.Text = dr["Title"].ToString();
                lblHeader.Style.Add(HtmlTextWriterStyle.FontSize, "large");
                lblHeader.Style.Add(HtmlTextWriterStyle.Color, "Blue");
                divParent.Controls.Add(lblHeader);

                DataRow[] drChild = dtAll.Select("IdParent=" + dr["Id"].ToString());
                if (drChild.Count() > 0)
                {
                    DataTable dtChild = drChild.CopyToDataTable();
                    foreach (DataRow drCh in dtChild.Rows)
                    {
                        HtmlGenericControl divInner = new HtmlGenericControl("div");
                        divInner.Style.Add(HtmlTextWriterStyle.FontSize, "medium");
                        divInner.Style.Add(HtmlTextWriterStyle.Color, "black");
                        divInner.InnerHtml += drCh["Title"].ToString() + " <br/> ";
                        divParent.Controls.Add(divInner);
                    }
                }

                HtmlGenericControl divEnter = new HtmlGenericControl("div");
                divEnter.InnerHtml = " <br/><br/><br/>";
                divParent.Controls.Add(divEnter);

                div.Controls.Add(divParent);
            }
        }
        catch (Exception ex) { }
        return div;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {

    }
}