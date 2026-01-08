using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_Paging : System.Web.UI.UserControl
{
    public bool RoutinLoad = true;
    public string Link { get; set; }
    public int NumberPage { get; set; }
    public int totalPages { get; set; }
    public int PgSize { get; set; }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack || !RoutinLoad)
        {
            GetPagingDone(totalPages, PgSize, NumberPage);
        }
    }

    public void GetPagingDone(int totalCount, int pageSize, int CountPage)
    {
        int PageIndex = 1;
        if (Page.RouteData.Values.Count > 0)
        {
            if (Page.RouteData.Values["Page"] != null)
            {
                PageIndex = Convert.ToInt32(Page.RouteData.Values["Page"]);
            }
        }
        if (totalPages != 0)
        {
            int pageno = 0;

            int start = 0;

            int loop = totalCount / pageSize;

            int remainder = totalCount % pageSize;

            if (remainder != 0)
                loop += 1;


            int StartPage = (PageIndex % CountPage != 0 ? PageIndex - (PageIndex % CountPage) : PageIndex - CountPage) + 1;
            int End = StartPage + CountPage < loop ? StartPage + CountPage : loop;
            if (End < StartPage)
                StartPage = End;

            if (Request.QueryString.Count > 0)
            {
                hfFirst.NavigateUrl = GetRouteUrl(Link, new { Page = 1 }) + "?" + Request.QueryString.ToString();
                hfLast.NavigateUrl = GetRouteUrl(Link, new { Page = loop }) + "?" + Request.QueryString.ToString();
            }
            else
            {
                hfFirst.NavigateUrl = GetRouteUrl(Link, new { Page = 1 });
                hfLast.NavigateUrl = GetRouteUrl(Link, new { Page = loop });
            }
            for (int i = StartPage; i <= End; i++)
            {

                pageno = i;

                if (pageno.Equals(PageIndex))
                {
                    if (pageno.Equals(loop))
                    {
                        hfNext.Visible = false;
                        hfLast.Visible = false;
                    }
                    else
                    {
                        if (Request.QueryString.Count > 0)
                            hfNext.NavigateUrl = GetRouteUrl(Link, new { Page = pageno + 1 }) + "?" + Request.QueryString.ToString();

                        else
                            hfNext.NavigateUrl = GetRouteUrl(Link, new { Page = pageno + 1 });
                    }
                    if (pageno.Equals(1))
                    {
                        hfPrev.Visible = false;
                        hfFirst.Visible = false;
                    }
                    else
                    {
                        if (Request.QueryString.Count > 0)
                            hfPrev.NavigateUrl = GetRouteUrl(Link, new { Page = pageno - 1 }) + "?" + Request.QueryString.ToString();

                        else
                            hfPrev.NavigateUrl = GetRouteUrl(Link, new { Page = pageno - 1 });
                    }
                    HtmlGenericControl dive = new HtmlGenericControl("div");
                    dive.Attributes.Add("class", "pagenav Pageactive");
                    dive.InnerText = pageno.ToString();
                    plcPage.Controls.Add(dive);
                }

                else
                {
                    HyperLink hf = new HyperLink();
                    hf.Target = "_parent";
                    if (Request.QueryString.Count > 0)
                        hf.NavigateUrl = GetRouteUrl(Link, new { Page = pageno }) + "?" + Request.QueryString.ToString();
                    else
                        hf.NavigateUrl = GetRouteUrl(Link, new { Page = pageno });
                    hf.Text = pageno.ToString();
                    hf.CssClass = "pagenav";
                    plcPage.Controls.Add(hf);
                }
                start += pageSize;
            }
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