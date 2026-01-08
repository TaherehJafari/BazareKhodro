using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;
using System.Web.UI.HtmlControls;

public partial class ListSearch : System.Web.UI.Page
{
    //-------------------------------- لیست املاک جستجو شده-------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            BindRepeater();
        }

    }
    private void BindRepeater()
    {
        int PageIndex = 1;







        string highpriceValue = null;
        string lowpriceValue = null;
        string facilityValue="<root>";
     bool check=false;
      

        #region کمترین و بیشترین قیمت
        if (RouteData.Values["lp"] != null)
        {
          lowpriceValue   = RouteData.Values["lp"].ToString().Split(',')[0];
            highpriceValue = RouteData.Values["lp"].ToString().Split(',')[1];

        
        }
        #endregion کمترین و بیشترین قیمت


        #region امکانات
        if (RouteData.Values["fa"] != null)
        {
           if (RouteData.Values["fa"].ToString() != "0")
               for (int i = 0; i < RouteData.Values["fa"].ToString().Split(',').Count(); i++)
			    {

			     facilityValue+="<item><Id>"+ RouteData.Values["fa"].ToString().Split(',')[i].ToString()+"</Id></item>";
                 check=true;	
		
                }
                facilityValue+="</root>";                
        }
        #endregion امکانات

        int totalCount = 0;
        //get records to be shown in the current page

        int? ProvinceId_fk = null;
        if (RouteData.Values["pr"] != null)
            if (RouteData.Values["pr"].ToString() != "استان")
                ProvinceId_fk =Convert.ToInt32(RouteData.Values["pr"].ToString());


        
        int? ProvinceId_fkCity = null;
        if (RouteData.Values["prCity"] != null)
            if (RouteData.Values["prCity"].ToString() != "شهر")
                ProvinceId_fkCity =Convert.ToInt32(RouteData.Values["prCity"].ToString());





        totalCount = Portal.Melk.GetCount(ProvinceId_fk, ProvinceId_fkCity, RouteData.Values["ty"].ToString() != "0" ? Function.GetIntegerValue(RouteData.Values["ty"].ToString()) : null, RouteData.Values["assign"].ToString() != "0" ? Function.GetIntegerValue(RouteData.Values["assign"].ToString()) : null, RouteData.Values["rg"] != "منطقه" ? Function.GetIntegerValue(RouteData.Values["rg"].ToString()) : null, lowpriceValue != "" ? Function.GetDecimalValue(lowpriceValue) : null, highpriceValue != "" ? Function.GetDecimalValue(highpriceValue) : null, RouteData.Values["me"].ToString() != "0" ? Function.GetIntegerValue(RouteData.Values["me"].ToString()) : null, RouteData.Values["Up"].ToString() != "0" ? Function.GetIntegerValue(RouteData.Values["Up"].ToString()) : null, check == true ? facilityValue : null);
    
        if (Page.RouteData.Values.Count > 0)
        {
            // if (Page.RouteData.Values["Page"]!= null)
            if (RouteData.Values["Page"] != null)
            {
                // PageIndex = Convert.ToInt32(Page.RouteData.Values["Page"]);
                PageIndex = Convert.ToInt32(RouteData.Values["Page"]);
            }
        }
        if (totalCount != 0)
        {
            GetPagingDone(PageIndex, totalCount, 20, 9);
        }
        else
        {
            hfNext.Visible = false;
            hfLast.Visible = false;
            hfPrev.Visible = false;
            hfFirst.Visible = false;
        }


        if (totalCount != 0)
        {
            //if (RouteData.Values["CategoryId"] != null)
            //{
            //    DataTable dtTitle = Portal.Category.SelectRow(Convert.ToInt32(RouteData.Values["CategoryId"]));
            //    Page.Title = dtTitle.Rows[0]["Title"].ToString();
            //    Page.MetaKeywords = dtTitle.Rows[0]["Keyword"].ToString();
            //}
            //bind repeater PagingControl1.FirstItemIndex, PagingControl1.MaxItemIndex
            int Start = RouteData.Values["Page"] != null ? ((Convert.ToInt32(RouteData.Values["Page"]) * 20) - 20) : 0;
            int End = RouteData.Values["Page"] != null ? (Convert.ToInt32(RouteData.Values["Page"]) * 20) : 20;
            repListMelk.DataSource = Portal.Melk.SelectAllMaster(ProvinceId_fk, ProvinceId_fkCity, RouteData.Values["ty"].ToString() != "0" ? Function.GetIntegerValue(RouteData.Values["ty"].ToString()) : null, RouteData.Values["assign"].ToString() != "0" ? Function.GetIntegerValue(RouteData.Values["assign"].ToString()) : null, RouteData.Values["rg"].ToString() != "منطقه" ? Function.GetIntegerValue(RouteData.Values["rg"].ToString()) : null, lowpriceValue != "" ? Function.GetDecimalValue(lowpriceValue) : null, highpriceValue != "" ? Function.GetDecimalValue(highpriceValue) : null, RouteData.Values["me"].ToString() != "0" ? Function.GetIntegerValue(RouteData.Values["me"].ToString()) : null, RouteData.Values["Up"].ToString() != "0" ? Function.GetIntegerValue(RouteData.Values["Up"].ToString()) : null, check == true ? facilityValue : null, Start, null);
                //Start + 1, End, new object[] { "ProvinceId_fk", ProvinceId_fk, "Region", Region, "MelkTypeId_fk", MelkTypeId_fk, "AssignmentTypeId_fk",lowprice, lowpriceValue, highprice, highpriceValue, unitprice, unitpriceValue, "LowArea", lowArea, "highArea", highArea, "Show", 1, "OtherAllFacilities", facilityValue });
            repListMelk.DataBind();

            //Set number of records
            //PagingControl1.TotalRecordsCount = totalCount;
            ////build control
            //PagingControl1.BuildPages();
        }
        //else
        //{
        //    Response.RedirectToRoute("ListProduct", new { ListProductId = RouteData.Values["CategoryId"] });
        //    Response.End();
        //}
    }

    #region Paging
    private void GetPagingDone(int thisPageNo, int totalCount, int pageSize, int CountPage)
    {


        int pageno = 0;

        int start = 0;

        int loop = totalCount / pageSize;

        int remainder = totalCount % pageSize;

        if (remainder != 0)
            loop += 1;


        int StartPage = (thisPageNo % CountPage != 0 ? thisPageNo - (thisPageNo % CountPage) : thisPageNo - CountPage) + 1;
        int End = StartPage + CountPage < loop ? StartPage + CountPage : loop;

        hfFirst.NavigateUrl = Page.GetRouteUrl("ListSearch", new { pr = RouteData.Values["pr"], prCity = RouteData.Values["prCity"], rg = RouteData.Values["rg"], ty = RouteData.Values["ty"], assign = RouteData.Values["assign"], lp = RouteData.Values["lp"], me = RouteData.Values["me"], fa = RouteData.Values["fa"], Up = RouteData.Values["Up"], Page = 1 });
        hfLast.NavigateUrl =Page.GetRouteUrl("ListSearch", new { pr = RouteData.Values["pr"], prCity = RouteData.Values["prCity"], rg = RouteData.Values["rg"], ty = RouteData.Values["ty"], assign = RouteData.Values["assign"], lp = RouteData.Values["lp"], me = RouteData.Values["me"], fa = RouteData.Values["fa"], Up = RouteData.Values["Up"], Page = loop });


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

                    hfNext.NavigateUrl =Page.GetRouteUrl("ListSearch", new { pr = RouteData.Values["pr"], prCity = RouteData.Values["prCity"], rg = RouteData.Values["rg"], ty = RouteData.Values["ty"], assign = RouteData.Values["assign"], lp = RouteData.Values["lp"], fa = RouteData.Values["fa"], Up = RouteData.Values["Up"], me = RouteData.Values["me"], Page = pageno + 1 });

                if (pageno.Equals(1))
                {
                    hfPrev.Visible = false;
                    hfFirst.Visible = false;
                }
                else
                    hfPrev.NavigateUrl =Page.GetRouteUrl("ListSearch", new { pr = RouteData.Values["pr"], prCity = RouteData.Values["prCity"], rg = RouteData.Values["rg"], ty = RouteData.Values["ty"], assign = RouteData.Values["assign"], lp = RouteData.Values["lp"], me = RouteData.Values["me"], fa = RouteData.Values["fa"], Up = RouteData.Values["Up"], Page = pageno - 1 });

                HtmlGenericControl dive = new HtmlGenericControl("div");
                dive.Attributes.Add("class", "pagenav");
                dive.InnerText = pageno.ToString();
                plcPage.Controls.Add(dive);

            }

            else
            {

                HyperLink hf = new HyperLink();
                hf.Target = "_parent";
                hf.NavigateUrl = Page.GetRouteUrl("ListSearch", new { pr = RouteData.Values["pr"], prCity = RouteData.Values["prCity"], rg = RouteData.Values["rg"], ty = RouteData.Values["ty"], assign = RouteData.Values["assign"], lp = RouteData.Values["lp"], me = RouteData.Values["me"], fa = RouteData.Values["fa"], Up = RouteData.Values["Up"], Page = pageno });
                hf.Text = pageno.ToString();
                hf.CssClass = "pagenav";
                plcPage.Controls.Add(hf);

            }
            start += pageSize;


        }



    }
    #endregion



    protected void repListMelk_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        //Button btn = (Button)sender;
        //string melkId = btn.CommandArgument;
        //string a = ((ImageButton)sender).CommandArgument;
        if (e.CommandName == "ShowRow")
        {
            Response.Redirect(Page.GetRouteUrl("MelkDetail", new { IdMelk = e.CommandArgument }));
        }
    }
}