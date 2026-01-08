using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_PagingQuerystring : System.Web.UI.UserControl
{


    public string Link { get; set; }
    public int NumberPage { get; set; }
    public int totalPages { get; set; }
    public int PgSize { get; set; }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            int PageIndex = 1;

           
                if (Request.QueryString["Page"]!= null)
                {
                    PageIndex = Convert.ToInt32(Page.RouteData.Values["Page"]);
                }
            
            if (totalPages != 0)
            {

                GetPagingDone(PageIndex, totalPages, PgSize, NumberPage);
            }
            else
            {

                hfNext.Visible = false;
                hfLast.Visible = false;
                hfPrev.Visible = false;
                hfFirst.Visible = false;
            }
        }
    }

    private void GetPagingDone(int thisPageNo, int totalCount, int pageSize, int CountPage)
    {


        int pageno = 0;

        int start = 0;

        int loop = totalCount / pageSize;

        int remainder = totalCount % pageSize;

        if (remainder != 0)
            loop += 1;


        int StartPage = (thisPageNo % CountPage != 0 ? thisPageNo - (thisPageNo % CountPage) : thisPageNo - CountPage) + 1;
      
        if(start<=0)
            StartPage=1;
       
        int End = StartPage + CountPage < loop ? StartPage + CountPage : loop;

        hfFirst.NavigateUrl = Link + "?Page=1" ;
        hfLast.NavigateUrl = Link + "?Page=" + loop; 

        for (int i = StartPage; i <= End; i++)
        {

            pageno = i;




            if (pageno.Equals(thisPageNo))
            {
                if (pageno.Equals(loop))
                {
                    hfNext.Visible = false;
                    hfLast.Visible = false;
                }
                else
                    hfNext.NavigateUrl = Link+"?Page=" + pageno + 1 ; 
                if (pageno.Equals(1))
                {
                    hfPrev.Visible = false;
                    hfFirst.Visible = false;
                }
                else
                    hfPrev.NavigateUrl = Link + "?Page=" + (Convert.ToInt32(pageno) -1).ToString(); 

                HtmlGenericControl dive = new HtmlGenericControl("div");
                dive.Attributes.Add("class", "pagenav");
                dive.InnerText = pageno.ToString();
                plcPage.Controls.Add(dive);

            }

            else
            {

                HyperLink hf = new HyperLink();
                hf.Target = "_parent";
                hf.NavigateUrl = Link + "?Page=" + pageno ;
                hf.Text = pageno.ToString();
                hf.CssClass = "pagenav";
                plcPage.Controls.Add(hf);

            }
            start += pageSize;


        }



    }



}