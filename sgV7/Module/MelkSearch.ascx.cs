using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Module_MelkSearch : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            drpProvince.ClearSelection();
            DataTable Dt_Province = Function.AddFirstRow(Province.SelectParent(0), "Id", "انتخاب نشده");
            //var ProvinceVar = Province.SelectParent();
            drpProvince.DataSource = Dt_Province;
            drpProvince.DataTextField = "Name";
            drpProvince.DataValueField = "Id";
            drpProvince.DataBind();
            drpProvince.Items.Insert(0, new ListItem("استان را انتخاب کنید", "0"));
            drpcity.Items.Insert(0, new ListItem("شهر را انتخاب کنید", "0"));
            drpRegion.Items.Insert(0, new ListItem("منطقه را انتخاب کنید", "0"));
            BindDrp();
            BindInfo();
        }

    }


    public void BindInfo()
    {

        if (Page.Request.Url.OriginalString.Contains("AmlakSearch"))
         {

         

             #region امکانات
             if (Page.RouteData.Values["fa"] != null)
             {
                 if (Page.RouteData.Values["fa"].ToString() != "0")
                 {
                     string ss = Page.RouteData.Values["fa"].ToString();

                     for (int i = 0; i < chFacility.Items.Count; i++)
                     {

                       if((from item in ss.Split(';') where item == chFacility.Items[i].Value select item).Count()>0)

                         chFacility.Items[i].Selected = true;
                      
                     }

                 }
           

             }
             #endregion امکانات


             #region کمترین و بیشترین قیمت
             if (Page.RouteData.Values["lp"] != null)
             {
                 txtLowPrice.Text = Page.RouteData.Values["lp"].ToString().Split(',')[0];
                 txthighPrice.Text = Page.RouteData.Values["lp"].ToString().Split(',')[1];


             }
             #endregion کمترین و بیشترین قیمت


             if (Page.RouteData.Values["pr"] != null)
                 if (Page.RouteData.Values["pr"].ToString() != "استان")
                 {
                 
                     drpProvince.SelectedValue =Page.RouteData.Values["pr"].ToString();
                 }



             if (Page.RouteData.Values["prCity"] != null)
             {
                 DataTable Dt_City = Function.AddFirstRow(Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue)), "Id", "شهر را انتخاب کنید");
                 //var ProvinceVar = Province.SelectParent();
                 drpcity.DataSource = Dt_City;
                 drpcity.DataTextField = "Name";
                 drpcity.DataValueField = "Id";
                 drpcity.DataBind();
                 if (Page.RouteData.Values["prCity"].ToString() != "شهر")
                 {


                     drpcity.SelectedValue = Page.RouteData.Values["prCity"].ToString();
                 }
             }
             if (Page.RouteData.Values["rg"] != null)
                 if (Page.RouteData.Values["rg"].ToString() != "منطقه")
                 {

                     DataTable Dt_Region = Function.AddFirstRow(Portal.Province.Region_SelectRow(Convert.ToInt32(drpcity.SelectedValue)), "Id", "منطقه را انتخاب کنید");
                     //var ProvinceVar = Province.SelectParent();
                     drpRegion.DataSource = Dt_Region;
                     drpRegion.DataTextField = "RegionName";
                     drpRegion.DataValueField = "Id";
                     drpRegion.DataBind();

                     drpRegion.SelectedValue = Page.RouteData.Values["rg"].ToString();
                 }

             if (Page.RouteData.Values["me"].ToString() != "0")
                 drpMeter.SelectedValue = Page.RouteData.Values["me"].ToString();

             if (Page.RouteData.Values["ty"].ToString() != "0")
                 drpMelkType.SelectedValue = Page.RouteData.Values["ty"].ToString();

             if (Page.RouteData.Values["assign"].ToString() != "0")
                 drpAssign.SelectedValue = Page.RouteData.Values["assign"].ToString();

             if (Page.RouteData.Values["Up"].ToString() != "0")
                 drpUnitPrice.SelectedValue = Page.RouteData.Values["Up"].ToString();

         }
    }
    public void BindDrp()
    {
        DataSet ds = Portal.TbPublic.SelectList();
        //----------------
        drpMelkType.DataSource = ds.Tables[0];
        drpMelkType.DataTextField = "Name";
        drpMelkType.DataValueField = "Value";
        drpMelkType.DataBind();
        drpMelkType.Items.Insert(0, new ListItem("نوع ملک", "0"));
        //-----------------
        drpAssign.DataSource = ds.Tables[2];
        drpAssign.DataTextField = "Name";
        drpAssign.DataValueField = "Value";
       drpAssign.DataBind();
       drpAssign.Items.Insert(0, new ListItem("نوع واگذاری", "0"));
        //-----------------
       drpUnitPrice.DataSource = ds.Tables[15];
       drpUnitPrice.DataTextField = "Name";
       drpUnitPrice.DataValueField = "Value";
       drpUnitPrice.DataBind();
       drpUnitPrice.Items.Insert(0, new ListItem("واحد قیمت", "0"));
        //-------------------

    }

    #region Search
    /// <summary>
    /// جست جو ملک 
    /// </summary>

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string facility = "0";
        string city = "شهر";
        string Prov = "استان";
         string region = "منطقه";


       
         for (int i = 0; i < Request.Form.ToString().Split('&').Count(); i++)
			{



                if (Request.Form.ToString().Split('&')[i].ToString().Contains("drpProvince"))
                {
                    Prov = Request.Form.ToString().Split('&')[i].ToString().Split('=')[1];
                    if (Prov == "0")
                        Prov = "استان";
                }

                if (Request.Form.ToString().Split('&')[i].ToString().Contains("drpcity"))
                {
                    city = Request.Form.ToString().Split('&')[i].ToString().Split('=')[1];
                    if (city == "0")
                        city = "شهر";
                }




                if (Request.Form.ToString().Split('&')[i].ToString().Contains("drpRegion"))
                {
                    region = Request.Form.ToString().Split('&')[i].ToString().Split('=')[1];
                    if (region == "0")
                        region = "منطقه";
                }
			}    
         
        
                //city = drpcity.SelectedValue;
         
          
                //Prov =Request.Form.ToString().Split('&')[1].Replace("	
     
 
      
        //pr=استان یا شهر drpcity or drpProvince
        //rg=منطقه drpRegion
        //ty=نوع ملک  drpMelkType
        //as=نوع واگذاری drpAssign
        //lp=کمترین قیمت txtLowPrice
        //hp=بیشترین قیمت txthighPrice
        //fa=امکانات  chFacility
        //Up=واحد قیمت drpUnitPrice
        //me=متراژ drpMeter


        
       
             for (int i = 0; i < chFacility.Items.Count; i++)
             {
                 if (chFacility.Items[i].Selected == true)
                 {
                     if(facility=="0")
                         facility = chFacility.Items[i].Value + ",";
                     else
                     facility += chFacility.Items[i].Value + ",";
                 }
             }
             if (facility != "0")
             {
                 facility = facility.Substring(0, facility.Length - 1);
             }
       

        Response.Redirect(Page.GetRouteUrl("ListSearch", new { pr = Prov, prCity=city, rg = region, ty = drpMelkType.SelectedValue, assign = drpAssign.SelectedValue, lp = (txtLowPrice.Text + ',' + txthighPrice.Text), me = drpMeter.SelectedValue, fa = facility, Up = drpUnitPrice.SelectedValue }));
        Response.End();
      //  Response.Redirect("~/ListSearch.aspx?pr="+city+"&rg="+region+"&ty="+drpMelkType.SelectedValue+"&Assign="+drpAssign.SelectedValue+"&lp="+txtLowPrice.Text+"&hp="+txthighPrice.Text+"&me="+drpMeter.SelectedValue+"&fa="+facility+"&Up="+drpUnitPrice.SelectedValue);
    }
    #endregion Search
    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
       // DivdrpCity.Attributes["style"] = "visibility: visible";
        drpcity.Enabled = true;
        DataTable dtcity = Portal.Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
        if (drpProvince.SelectedValue == "0")
        {
            drpcity.Enabled = false;
            drpRegion.Enabled = false;
        }
        drpcity.DataSource = dtcity;
        drpcity.DataTextField = "Name";
        drpcity.DataValueField = "Id";
        drpcity.DataBind();
        drpcity.Items.Insert(0, new ListItem("شهر", "0"));
    }

    protected void drpcity_SelectedIndexChanged(object sender, EventArgs e)
    {
        //DivdrpRegion.Attributes["style"] = "visibility: visible";
        drpRegion.Enabled = true;
        DataTable dtRegion = Portal.Province.Region_SelectRow(Convert.ToInt32(drpcity.SelectedValue));
        if (dtRegion.Rows.Count == 0)
        {
            drpRegion.Enabled = false;
        }
        drpRegion.DataSource = dtRegion;
        drpRegion.DataTextField = "RegionName";
        drpRegion.DataValueField = "Id";
        drpRegion.DataBind();
        drpRegion.Items.Insert(0, new ListItem("همه مناطق", "0"));
    }
    
}