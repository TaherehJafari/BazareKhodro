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

public partial class Module_BlogPosts113 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
        }
        if (IsSearch)
            BindData();
    }


    public void BindData()
    {
    
     try
            {

                DataTable dt = BlogPosts.SelectMainClient(Start, Top == 0 ? (int?)null : Top, new object[] { "PositionId",
                    PublicId, "BlogPostCategoryId", CategoryId, "Title", Title, "KeywordTitle", string.Empty, "KeyWord", (IsSearch?true:false) });


                if (dt.Rows.Count > 0)
                {
         
                    //  Portal.HelperCode.AddCss("~/Themes/ModuleCss/BlogPosts.css", this.Page, "BlogPosts.css");
          
                    for (int i = 0; i <dt.Rows.Count; i++)
                    {

     

                        HtmlGenericControl div = new HtmlGenericControl("div");

                        HtmlGenericControl DivImage = new HtmlGenericControl("div");

                        HtmlGenericControl DivMatn = new HtmlGenericControl("div");


                        string classdiv = "col-md-3 block3";


                        string clasImage = "col-md-12 div-img";
                        string clasMatn = "col-md-12 div-text";

                        if (i == 0)
                        { 
                            classdiv = "col-md-12 block1";
                            clasImage = "col-md-6";
                             clasMatn = "col-md-6";
                        }

                        if (i == 1 || i == 2)
                            classdiv = "col-md-6 block2";

                        div.Attributes.Add("class", classdiv);
                        DivImage.Attributes.Add("class", clasImage);
                        DivMatn.Attributes.Add("class", clasMatn);

                        if (dt.Rows[i]["Image"].ToString() != "")
                        {
                         
                            System.Web.UI.WebControls.Image Img = new System.Web.UI.WebControls.Image();
                            Img.CssClass = "img-responsive";
                            Img.ImageUrl = "~/Upload/BlogPosts/Large/" + dt.Rows[i]["Image"].ToString();
                            DivImage.Controls.Add(Img);
                        }


                        HtmlGenericControl h4 = new HtmlGenericControl("h4");
                        HyperLink lbl = new HyperLink();
               
                        if (Convert.ToBoolean(dt.Rows[i]["IsLink"]) == true)
                            lbl.NavigateUrl = GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(dt.Rows[i]["Title"].ToString()), Id = dt.Rows[i]["Id"].ToString() });

                        lbl.Text = dt.Rows[i]["Title"].ToString();
                        h4.Controls.Add(lbl);

                        DivMatn.Controls.Add(h4);

                        HtmlGenericControl PMatn = new HtmlGenericControl("p");
                        PMatn.InnerHtml = dt.Rows[i]["Summary"].ToString();
                        DivMatn.Controls.Add(PMatn);

                        div.Controls.Add(DivImage);
                        div.Controls.Add(DivMatn);

                          PlcContact.Controls.Add(div);

                       


                        }
                    
                      
                    }


                }
            
            catch
            {

            }
    }

    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!]", RegexOptions.IgnoreCase); return r.Replace(html, "");
    }
    public bool IsSearch { get; set; }
    public string Title { get; set; }
    public int? PublicId { get; set; }
    public int? BoxId { get; set; }
    public int Top { get; set; }
    public int Start { get; set; }
    public int? CategoryId { get; set; }


}