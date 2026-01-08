using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

using System.Text.RegularExpressions;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Module_BlogPostHexagon : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {



                Int16 PlId = 0;
                DataTable dt = new DataTable();
                if (BoxId == null)
                    dt = BlogPosts.SelectMainClient(Start, Top == 0 ? (int?)null : Top, new object[] { "PositionId", PublicId, "BlogPostCategoryId", CategoryId });
                else
                    dt = BoxSettings.SelectAllTableClient(BoxId, Start, ref PlId);


                if (dt.Rows.Count > 0)
                {
                    int start = 0;
                  //  Portal.HelperCode.AddCss("~/Themes/ModuleCss/BlogPosts.css", this.Page, "BlogPosts.css");
                    int Mode=RepeatCount%2;
                    for (int i = RepeatCount; i > 0; i--)
                    {
                
                        HtmlGenericControl section = new HtmlGenericControl("section");
                        section.Attributes.Add("data-wow-duration", "0.6s");
                        section.Attributes.Add("data-wow-duration", "1.2s");
                  

                        if (i % 2 == Mode)
                            section.Attributes.Add("class", "wow fadeInRight");
                        else
                            section.Attributes.Add("class", "wow fadeIn");
           HtmlGenericControl ul = new HtmlGenericControl("ul");
           if (dt.Rows.Count < start)
               break;
  
           for (int j = start; j < i + start; j++)
                        {
                            if (dt.Rows.Count-1 < j)
                                break;
                            HtmlGenericControl li = new HtmlGenericControl("li");
                            HtmlGenericControl div = new HtmlGenericControl("div");
                            div.Attributes.Add("class", "service-box hexagon");
                          
 
                            if (dt.Rows[j]["Image"].ToString() != "")
                            {
                                HtmlGenericControl figure = new HtmlGenericControl("figure");
                                figure.Attributes.Add("class", "icon");
                                System.Web.UI.WebControls.Image Img = new System.Web.UI.WebControls.Image();
                                Img.CssClass = "img-responsive-hex";
                                Img.ImageUrl = "~/Upload/BlogPosts/Small/" + dt.Rows[j]["Image"].ToString();
                                figure.Controls.Add(Img);
                                div.Controls.Add(figure);
                            }
                            HtmlGenericControl service = new HtmlGenericControl("div");
                            HtmlGenericControl btn = new HtmlGenericControl("div");
                            HyperLink lbl = new HyperLink();
                            lbl.CssClass = "btn btn-inverse btn-normal btn-primary";
                            if (Convert.ToBoolean(dt.Rows[j]["IsLink"]) == true)
                                lbl.NavigateUrl =(GetRouteUrl("BlogPosts", new { Title =Encrypt.EncodeText( dt.Rows[j]["Title"].ToString()), Id = dt.Rows[j]["Id"].ToString() }));

                            lbl.Text = dt.Rows[j]["Title"].ToString();
                            lbl.CssClass = "btn btn-inverse btn-normal btn-primary";

                            btn.Controls.Add(lbl);
                            service.Controls.Add(btn);

                        
              

                            div.Controls.Add(service);
                            li.Controls.Add(div);
                            ul.Controls.Add(li);


                            
                        }
           start += i;
                        section.Controls.Add(ul);

                        PlcContact.Controls.Add(section);
                    }
                 
           
                }
            }
            catch
            {

            }

        }
    }

    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!]", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }





   

    private int repeatCount = 3;
    public int RepeatCount
    {
        get
        {
            return repeatCount;
        }
        set
        {
            repeatCount = value;
        }
    }

    public int? PublicId { get; set; }
    public int? BoxId { get; set; }
    public int Top { get; set; }
    public int Start { get; set; }
    public int? CategoryId { get; set; }

}