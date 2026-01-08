using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Search : System.Web.UI.Page
{
    //------------------------صفحه جستجوی کلی سایت--------------------------------
    protected void Page_Load(object sender, EventArgs e)
    {

        DataTable dtcategory = new DataTable();
        DataTable dtproduct = new DataTable();
        DataTable dtNews = new DataTable();
        //List<string> search = new List<string>();
        string toolbar = "";
        string toolbarpro = "";
        string toolbarNews = "";
        lbltext.Text = Request["se"].ToString();
        DataSet ds = Portal.Category.Search(Request["se"].ToString());
        //===========================category======================
        dtcategory = ds.Tables[0];
        dtproduct = ds.Tables[1];
        dtNews = ds.Tables[2];
        toolbar = "<ul><h1>" + Resources.Resource.Groupsproducts + "</h1>";
        if (dtcategory.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dtcategory.Rows)
            {

                if (Convert.ToInt32(dtrow["RedirectLink"].ToString()) == 1)
                    toolbar += string.Format(@"<li> <a ID='Url' href='Category/{0}'   >{1}</a></li>", dtrow["Id"].ToString(), dtrow["Title"].ToString().Replace(" ", "-").Replace("*", "-"));



                if (Convert.ToInt32(dtrow["RedirectLink"].ToString()) == 2)
                    toolbar += string.Format(@"<li> <a ID='Url' href='ListProduct/{0}'   >{1}</a></li>", dtrow["Id"].ToString(), dtrow["Title"].ToString().Replace(" ", "-").Replace("*", "-"));


         
            }

        }
        else
            toolbar += "<li>" + Resources.Resource.NotFindGroupCategory + "!</li>";
        toolbar += "</ul>";
        div1.InnerHtml = toolbar;
        //=========================product============================
        toolbarpro += "<ul><h1>" + Resources.Resource.Product + "</h1>";
        if (dtproduct.Rows.Count > 0)
        {

            foreach (DataRow dtrow in dtproduct.Rows)
            {
                toolbarpro += string.Format(@"<li> <a ID='Url' href='Product/{0}/{1}'   >{1}</a></li>", dtrow["Id"].ToString(), dtrow["Title"].ToString().Replace(" ", "-").Replace("*", "-"));
            }

        }
        else
            toolbarpro += "<li>" + Resources.Resource.Productnofound + "!</li>";
        toolbarpro += "</ul>";
        divproduct.InnerHtml = toolbarpro;
        //=========================News============================
        toolbarNews += "<ul><h1>" + Resources.Resource.News + "</h1>";
        if (dtNews.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dtNews.Rows)
            {

                toolbarNews += string.Format(@"<li> <a ID='Url' href='News/{0}/{1}' runat='server'  >{1}</a></li>", dtrow["Id"].ToString(), dtrow["Title"].ToString()).Replace(" ", "-").Replace("*", "-");
            }

        }
        else
            toolbarNews += "<li>" + Resources.Resource.NotFoundNews + "!</li>";
        toolbarNews += "</ul>";
        //==================================================================
        divNews.InnerHtml = toolbarNews;
   

       // return search.ToArray();
    }
}