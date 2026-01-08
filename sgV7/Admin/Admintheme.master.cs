using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_Admintheme : System.Web.UI.MasterPage
{
    public string CssName { get; set; }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        DataTable dtcss = Portal.TbPublic.SelectAll(null, null, null, ConfigurationManager.AppSettings["Master"].ToString(), "AdminThemeCss", true);
        if (dtcss!=null && dtcss.Rows.Count > 0)
            CssName = dtcss.Rows[0]["Name"].ToString();
        else
           CssName = "stylesheet.css";
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((Session["Admin"] == null) || (Session["IsSysAdmin"] == null))
        {
            Response.Redirect("~/Admin/Login.aspx");
        }
        else if (Session["Admin"] != null)
        {
            lblLoginUserName.Text = Session["UserName"].ToString();
        }

        if (!IsPostBack)
        {
            FillVerticalMenu();
            
            FillHorizontalMenu();
            //if (Request.Cookies["ReturnAddress"] == null)
            //{
            //    HttpCookie MyCookie = new HttpCookie("ReturnAddress", Server.UrlEncode(Request.RawUrl.ToString()));
            //    MyCookie.Expires = DateTime.Now.AddHours(1);
            //    Response.Cookies.Add(MyCookie);
            //}

        }
        //string Type = ConfigurationManager.AppSettings["Type"].ToString();

        //if (Type == "2")
        //{
        //    lishopuser.HRef = "CMSUser.aspx";
        //}
        //if (!IsPostBack)
        //{

        //            try
        //            {
        //                DataTable dt = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", "Master"});

        //                for (int i = 0; i < dt.Rows.Count; i++)
        //            {


        //            HtmlGenericControl li = new HtmlGenericControl("li");
        //            HtmlGenericControl div = new HtmlGenericControl("div");
        //            div.Attributes.Add("class","right_li");
        //            Image img=new Image();
        //            img.ImageUrl="~/Themes/Admin/Image/folder1.gif";
        //            HyperLink hf=new HyperLink();
        //            hf.NavigateUrl=dt.Rows[i]["Value1"].ToString();
        //    hf.Text=dt.Rows[i]["Name"].ToString();
        //                div.Controls.Add(img);
        //                div.Controls.Add(hf);
        //            li.Controls.Add(div);
        //    MenuAdmin.Controls.Add(li);
        //}
        //            }
        //            catch
        //            {

        //            }

        //<li><div class="right_li"><img src="../Themes/Admin/Image/folder1.gif" /><a href="User.aspx">مدیریت</a></div></li>

        // }
    }
    protected void LnExis_Click(object sender, EventArgs e)
    {
        Session.Remove("Admin");
        Response.Redirect("~/Admin/Login.aspx");
       
    }

    private void FillVerticalMenu()
    {
        LiteralVerticalMenu.Text = "";
        DataTable dtMenu = new DataTable();
        dtMenu = Pages.SelectRow(0, null, 1, Convert.ToInt32(Session["Admin"]));
        if(dtMenu!=null)
        foreach (DataRow dr in dtMenu.Rows)
        {
            LiteralVerticalMenu.Text += @" <li><a class='toggle' href='javascript: void(0); '>" + dr["Title"].ToString() + @"</a>";
            DataTable dtsubMenu = new DataTable();
            dtsubMenu = Pages.SelectRow(Int32.Parse(dr["PageId"].ToString()), null, 1, Convert.ToInt32(Session["Admin"]));//عمودی
            if (dtsubMenu.Rows.Count > 0)
            {
                LiteralVerticalMenu.Text += @"<ul class='inner'>";
               

                string path = HttpContext.Current.Request.Url.AbsolutePath;
              

                int pFrom = path.IndexOf("/") + "/".Length;
                int pTo = path.LastIndexOf("/");

                String result = path.Substring(pFrom, pTo - pFrom);


                string url = "";
                foreach (DataRow drsub in dtsubMenu.Rows)
                {
                    string []cssClass = drsub.ItemArray[5].ToString().Split(',');
                    int pFrom2 = drsub["Url"].ToString().IndexOf("/") + "/".Length;
                    int pTo2 = drsub["Url"].ToString().LastIndexOf("/");
                    String result2 = drsub["Url"].ToString().Substring(pFrom2, pTo2 - pFrom2);
                    //if (result == result2)
                    //    url = "../.."+ drsub["Url"].ToString();
                    //else if (result=="Admin/Concert")
                        url = drsub["Url"].ToString();
                        //else
                        //    url = "../../Admin" + drsub["Url"].ToString();
                        if (bool.Parse(drsub["Enable"].ToString()))
                            LiteralVerticalMenu.Text += @"<li>
                                                        <img src='../../Themes/Admintheme/Image/" + cssClass[0] + @"' /><a href='" +url + @"'>" + drsub["Title"].ToString() + @"</a></li>";
                        else
                            LiteralVerticalMenu.Text += @"<li>
                                                        <img src='../../Themes/Admintheme/Image/" + cssClass[0] + @"' /><a href='#' title='"+"این امکان برای شما فعال نمی باشد"+@"' >" + drsub["Title"].ToString() + @"</a></li>";
                    }
                LiteralVerticalMenu.Text += @"</ul>";
                    







                }
            LiteralVerticalMenu.Text += @"</li>";

        }
   


    }
    private void FillHorizontalMenu()
    {
        LiteralhorizontalMenu.Text = "";
        DataTable dtMenu = new DataTable();
        dtMenu = Pages.SelectRow(0, null,2, Convert.ToInt32(Session["Admin"]));
        if(dtMenu!=null)
        foreach (DataRow dr in dtMenu.Rows)
        {
            LiteralhorizontalMenu.Text += @" <li><a href='#'>" + dr["Title"].ToString() + @"</a>";
            DataTable dtsubMenu = new DataTable();
            dtsubMenu = Pages.SelectRow(Int32.Parse(dr["PageId"].ToString()), null, 2, Convert.ToInt32(Session["Admin"]));
            if (dtsubMenu.Rows.Count > 0)
            {
                LiteralhorizontalMenu.Text += @"<ul>";
                foreach (DataRow drsub in dtsubMenu.Rows)
                {
                        if (bool.Parse(drsub["Enable"].ToString()))
                            LiteralhorizontalMenu.Text += @"<li>
                                                        <a  href='" + drsub["Url"].ToString() + @"'>" + drsub["Title"].ToString() + @"</a></li>";
                        else
                            LiteralhorizontalMenu.Text += @"<li>
                                                        <a  href='#' title='" + "این امکان برای شما فعال نمی باشد" + @"' >" + drsub["Title"].ToString() + @"</a></li>";

                    }
                LiteralhorizontalMenu.Text += @"</ul>";
            }
            LiteralhorizontalMenu.Text += @"</li>";

        }



    }
    //protected void TimerTime_Tick(object sender, EventArgs e)
    //{
    //    lblDate.Text = DateTime.Now.ToString("hh:mm:ss");
    //}

}
