using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class SiteMap : System.Web.UI.Page
{//-------------------------------siteMap کلی سایت----------------------
    protected void Page_Load(object sender, EventArgs e)
    {
              
        HtmlGenericControl ulAll = new HtmlGenericControl("ul");
        DataTable dt = Portal.Menu.SelectAllClient(ParentId, null, IsShowIndex);
        //if (System.Configuration.ConfigurationSettings.AppSettings["Master"] == "Temp222Master")
        //{
        //    this.Master.FindControl("PanelChild").Visible = true;
        //    this.Master.FindControl("PanelMain").Visible = false;
        //    this.Master.FindControl("PanelFooter").Visible = false;
        //    VMenuHolder3.Controls.Add(BindMenuTopHolder3(ParentId, ulAll, dt));
        //}
        //else
        //{
            //this.Master.FindControl("ContentPlaceHolder3").Visible = false;
            VMenu.Controls.Add(BindMenuTop(ParentId, ulAll, dt));
      //  }
          

        

    }


    static public string UrlDecode(string decode)
    {
        if (decode == null) return null;
        // Fix MS BS
        decode = decode.Replace("-25", "%25").Replace("-2A", "%2A").Replace("-26", "%26").Replace("-3A", "%3A");

        return HttpUtility.UrlDecode(decode);
    }
    public HtmlGenericControl BindMenuTop(int? catId, HtmlGenericControl ul, DataTable subCategory)
    {
        try
        {
            string CatId = CatId = "=" + catId.ToString();
            var subCategoryResult = subCategory.Select("IdParent" + CatId);

            foreach (DataRow catSub in subCategoryResult)
            {

                if ((Convert.ToBoolean(catSub["ShowIndex"]) == false))
                    if ((IsShowIndex == true))
                        continue;
                HtmlGenericControl li = new HtmlGenericControl("li");
                HyperLink hl = new HyperLink();

                if (Convert.ToBoolean(catSub["NewTab"]))
                    hl.Target = "_blank";

                if (Convert.ToInt16(catSub["Type"]) == 1)
                    hl.NavigateUrl = Page.GetRouteUrl("Menu", new { Title = Encrypt.EncodeText(catSub["Title"].ToString()), Id = catSub["Id"] });
                
                if (Convert.ToInt16(catSub["Type"]) == 2)
                {
                    Uri uc = new Uri(catSub["PageId"].ToString());
                    hl.NavigateUrl = GetRouteUrl(uc.Segments[uc.Segments.Count() - 1], null);
                }
                if (Convert.ToInt16(catSub["Type"]) == 3)
                {

                    hl.NavigateUrl = catSub["PageId"].ToString().StartsWith("httP") ? catSub["PageId"].ToString() : "http://" + catSub["PageId"].ToString();

                }

                hl.Text = catSub["Title"].ToString();
               
                li.Controls.Add(hl);

                ul.Controls.Add(li);

                DataRow[] child = subCategory.Select("IdParent=" + Convert.ToInt32(catSub["Id"]));

                if (child.Length > 0)
                {
                    HtmlGenericControl ulchild = new HtmlGenericControl("ul");
                    li.Controls.Add(ulchild);
                    ParentId = Convert.ToInt32(catSub["Id"]);
                    BindMenuTop(ParentId, ulchild, subCategory);
                }
            }
        }
        catch (Exception ex) { }
        return ul;
    }

    //public HtmlGenericControl BindMenuTopHolder3(int? catId, HtmlGenericControl ul, DataTable subCategory)
    //{
    //    try
    //    {
    //        string CatId = CatId = "=" + catId.ToString();
    //        var subCategoryResult = subCategory.Select("IdParent" + CatId);

    //        foreach (DataRow catSub in subCategoryResult)
    //        {

    //            if ((Convert.ToBoolean(catSub["ShowIndex"]) == false))
    //                if ((IsShowIndex == true))
    //                    continue;
    //            HtmlGenericControl li = new HtmlGenericControl("li");
    //            HyperLink hl = new HyperLink();

    //            if (Convert.ToBoolean(catSub["NewTab"]))
    //                hl.Target = "_blank";

    //            if (Convert.ToInt16(catSub["Type"]) == 1)
    //                hl.NavigateUrl = Page.GetRouteUrl("Menu", new { Title = Encrypt.EncodeText(catSub["Title"].ToString()), Id = catSub["Id"] });

    //            if (Convert.ToInt16(catSub["Type"]) == 2)
    //            {
    //                Uri uc = new Uri(catSub["PageId"].ToString());
    //                hl.NavigateUrl = GetRouteUrl(uc.Segments[uc.Segments.Count() - 1], null);
    //            }
    //            if (Convert.ToInt16(catSub["Type"]) == 3)
    //            {

    //                hl.NavigateUrl = catSub["PageId"].ToString().StartsWith("httP") ? catSub["PageId"].ToString() : "http://" + catSub["PageId"].ToString();

    //            }

    //            hl.Text = catSub["Title"].ToString();

    //            li.Controls.Add(hl);

    //            ul.Controls.Add(li);

    //            DataRow[] child = subCategory.Select("IdParent=" + Convert.ToInt32(catSub["Id"]));

    //            if (child.Length > 0)
    //            {
    //                HtmlGenericControl ulchild = new HtmlGenericControl("ul");
    //                li.Controls.Add(ulchild);
    //                ParentId = Convert.ToInt32(catSub["Id"]);
    //                BindMenuTopHolder3(ParentId, ulchild, subCategory);
    //            }
    //        }
    //    }
    //    catch (Exception ex) { }
    //    return ul;
    //}
    public int PublicId { get; set; }
    public int ParentId { get; set; }

    public Boolean? IsShowIndex { get; set; }
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

    //void startCreateTreeView()
    //{
    //    #region bind treeView
    //    HtmlGenericControl ulAll = new HtmlGenericControl("ul");
    //    DataTable dt = Portal.Menu.SelectAll(null, null, new object[] { "IsShow", true, "Client", true, "IdParent", ParentId == 0 ? (int?)null : ParentId, "ShowIndex", IsShowIndex });
    //   BindMenuTop(ParentId, ulAll, dt);

    //    int countNodeTreeView = dt.Rows.Count;
    //    //for (int p = 0; p < countNodeTreeView; p++)
    //    //{
    //    //    trvPhoneBook.Nodes.RemoveAt(0);
    //    //}
    //    //objt = getNode("0");
    //    for (int h = 0; h < countNodeTreeView; h++)
    //    {
    //        TreeNode node = new TreeNode();
    //        node.Text = dt.Rows[h]["Title"].ToString();
    //        node.Value = dt.Rows[h]["Id"].ToString();
    //        //-----------------------url----------------------------
    //        node.NavigateUrl = dt.Rows[h]["Id"].ToString();
    //        //-----------------------------url-----------------------
    //        addNodes(node);
    //        trvPhoneBook.Nodes.Add(node);
    //    }
    //    int countMenu = 0;
    //    foreach (XmlElement xElement in x)
    //    {
    //        if (xElement.ChildNodes[3].InnerText == "0")
    //            countMenu++;
    //    }
    //    countNodes.Text = trvPhoneBook.Nodes.Count.ToString();
    //    if (countNodes.Text != "-1" && countNodes.Text != countMenu.ToString())
    //    {
    //        for (int t = countMenu; t < countMenu * 2; t++)
    //        {
    //            trvPhoneBook.Nodes.RemoveAt(countMenu);
    //        }
    //    }
    //    #endregion
    //}
    //void addNodes(TreeNode node)
    //{
    //    #region add nodes to root node
    //    List<clsMenu> objt = new List<clsMenu>();
    //    objt = getNode(node.Value);
    //    for (int g = 0; g < objt.Count; g++)
    //    {
    //        TreeNode nNode = new TreeNode();
    //        nNode.Text = objt[g].name;
    //        nNode.Value = objt[g].id.ToString();
    //        //-----------------------url----------------------------
    //        string Url = (objt[g].link.StartsWith("http") ? "" : "http://") + objt[g].link;
    //        if (objt[g].link.ToString().StartsWith("newDescription.aspx"))
    //            Url = "\"http://" + Request.Url.Host + FriendlyUrl.Href("~/newDescription", "Menu", objt[g].link.ToString().Split('=')[1].TrimEnd(' ').TrimStart(' ').Replace(' ', '-'));
    //        //"\"http://" + Request.Url.Host +
    //        nNode.NavigateUrl = HttpUtility.UrlDecode(Url);
    //        //-----------------------------url-----------------------

    //        addNodes(nNode);
    //        node.ChildNodes.Add(nNode);
    //    }
    //    #endregion
    //}
}