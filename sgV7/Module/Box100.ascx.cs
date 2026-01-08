using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Portal;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;

public partial class Module_Box100 : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!IsPostBack)
        //{
            try
            {
                DataTable dt = BoxSettings.SelectAll(null, null, new object[] { "PlaceId", PlaceId, "Clinet", true });

                if (dt.Rows.Count > 0)
                {
                Int16 PublicId = 0;
                bool CheckAddscript = true;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataTable dtdata = BoxSettings.SelectAllTableClient(Convert.ToInt32(dt.Rows[i]["Id"]),null,ref PublicId);

                        HtmlGenericControl div = new HtmlGenericControl("div");
                    

                        HtmlGenericControl divTitleMaster = new HtmlGenericControl("div");
                

                
       

                        if (dt.Rows[i]["ImageName"] != DBNull.Value)
                        {
                            System.Web.UI.WebControls.Image img = new System.Web.UI.WebControls.Image();
                            img.ImageUrl = @"~\Upload\BoxSetiing\" + dt.Rows[i]["ImageName"];
                           // img.AlternateText = dt.Rows[i]["Title"].ToString();
                            img.Attributes.Add("class", "img-box");
                            img.Style.Add("margin", " 5px");

                            divTitleMaster.Controls.Add(img);
                        }
                        HtmlGenericControl divBody = new HtmlGenericControl("div");
                        HtmlGenericControl span = new HtmlGenericControl("span");




                        span.InnerHtml = dt.Rows[i]["Title"].ToString();
                        divTitleMaster.Controls.Add(span);

                        divBody.ID = dt.Rows[i]["Id"].ToString();



                        if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 1)
                        { 
                            
                            if (CheckAddscript)
                            {
                                ltScript.Visible = true;

                                ltScript.Text = "<script type='text/javascript'>$(document).ready(function () { $('#" + dt.Rows[i]["Id"].ToString() + "').cycle();function onAfter(curr, next, opts, fwd) {var index = opts.currSlide;var $ht = $(this).height();$(this).parent().animate({height: $ht});}});</script>";
                                CheckAddscript = false;
                            }

                                         
                        }
                      
                       
                        HtmlGenericControl Marquee = new HtmlGenericControl("marquee");
                        if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                        {

                            Marquee.Attributes.Add("onMouseOver", "this.stop();");
                            Marquee.Attributes.Add("OnMouseOut", "this.start();");
                            Marquee.Attributes.Add("scrollamount", "2");
                            Marquee.Attributes.Add("scrolldelay", "80");
                            Marquee.Attributes.Add("direction", "up");
                            //Marquee.Style.Add("width", "210px");
                            //Marquee.Style.Add("height", "100px");
                            Marquee.Style.Add("float", "right");
                            Marquee.Style.Add("margin", "5px 5px");
                            //Marquee.Attributes.Add("Class", "box_div_Slide");
                            divBody.Controls.Add(Marquee);
                        }

                        #region cssClass

                        DataTable dtTable = Setting.SelectBoxSetting(ConfigurationManager.AppSettings["Master"].ToString(), PlaceId);


                       string Main="col-md-12";
                       string Title="col-md-12";
                       string Body = "col-md-12";


                        if (dtTable.Rows.Count > 0)
                        {
                            DataRow[] drSetting = dtTable.Select("PublicId=" + Convert.ToInt16(dt.Rows[i]["TypeBox"]));
                            if (drSetting.Count() > 0)
                            {
                                if (drSetting[0]["CssClassdivMain"].ToString() != "")
                                    Main = drSetting[0]["CssClassdivMain"].ToString();

                                if (drSetting[0]["CssClassdivTitle"].ToString() != "")
                                    Title = drSetting[0]["CssClassdivTitle"].ToString();


                                if (drSetting[0]["CssClassdivContent"].ToString() != "")
                                    Body = drSetting[0]["CssClassdivContent"].ToString();

                            }


                        }

                        div.Attributes.Add("class", Main);
                        divTitleMaster.Attributes.Add("class", Title);
                        divBody.Attributes.Add("class", Body);


                        #endregion cssClass


                        switch (Convert.ToInt16(dt.Rows[i]["TypeBox"]))
                        {
                            case 1:
                

                                Module_InfoBox ModuleInfoBox = (Module_InfoBox)Page.LoadControl("~/Module/InfoBox.ascx");
                                ModuleInfoBox.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                    Marquee.Controls.Add(ModuleInfoBox);
                                else
                                divBody.Controls.Add(ModuleInfoBox);

                                break;

                            case 2:
                                Module_ImageSmallTitl ModuleImage = (Module_ImageSmallTitl)Page.LoadControl("~/Module/ImageSmallTitl.ascx");
                                ModuleImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                    Marquee.Controls.Add(ModuleImage);
                                else
                                divBody.Controls.Add(ModuleImage);

                                break;


                            case 3:
                                Module_Poll ModulePollBox = (Module_Poll)Page.LoadControl("~/Module/Poll.ascx");

                                ModulePollBox.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);

                                divBody.Controls.Add(ModulePollBox);


                                break;
                            case 4:
                                Module_Link ModuleLink = (Module_Link)Page.LoadControl("~/Module/Link.ascx");

                                ModuleLink.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);


                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                    Marquee.Controls.Add(ModuleLink);
                                else
                                    divBody.Controls.Add(ModuleLink);
                                break;
                            case 5:
                                //<marquee onmousemove="this.stop()" onmouseout="this.start()" scrollamount="3" direction="up" style="width: 210px; height: 170px; float: right; margin: 5px 5px">




                                Module_SpecialNews100 ModuleNews = (Module_SpecialNews100)Page.LoadControl("~/Module/SpecialNews100.ascx");

                                ModuleNews.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);

                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                    Marquee.Controls.Add(ModuleNews);
                                else
                                    divBody.Controls.Add(ModuleNews);

                                break;
                            case 6:
                                Module_Rss ModuleRSS = (Module_Rss)Page.LoadControl("~/Module/Rss.ascx");
                                ModuleRSS.Count = Function.GetNotNullIntegerValue(dt.Rows[i]["CountModule"]);
                                ModuleRSS.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                    Marquee.Controls.Add(ModuleRSS);
                                else
                                    divBody.Controls.Add(ModuleRSS);
                                break;
                            case 7:
                                Module_BlogPosts100 ModuleBlogPosts = (Module_BlogPosts100)Page.LoadControl("~/Module/BlogPosts100.ascx");
                                ModuleBlogPosts.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
                                    Marquee.Controls.Add(ModuleBlogPosts);
                                else
                                    divBody.Controls.Add(ModuleBlogPosts);

                                break;
                            case 8:
                                Module_Statistics Module_Statistics = (Module_Statistics)Page.LoadControl("~/Module/Statistics.ascx");
                                divBody.Controls.Add(Module_Statistics);
                                break;
                            case 9:

                                Module_ContactUs ContactUs = (Module_ContactUs)Page.LoadControl("~/Module/ContactUs.ascx");
                                divBody.Controls.Add(ContactUs);
                                break;
                            case 10:

                                Module_Product product = (Module_Product)Page.LoadControl("~/Module/Product.ascx");
                                product.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);

                                product.ID = "pr" +(dt.Rows[i]["Id"]);
                                product.ShowCompare = false;
                                divBody.Controls.Add(product);


                                break;
                            case 11:

                                Module_Category Category = (Module_Category)Page.LoadControl("~/Module/Category.ascx");
                                Category.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
                                divBody.Controls.Add(Category);


                                break;
                            case 12:

                                Module_Newsletter Newsletter = (Module_Newsletter)Page.LoadControl("~/Module/Newsletter.ascx");
                               divBody.Controls.Add(Newsletter);


                                break;
                        }





                        div.Controls.Add(divTitleMaster);
                        //    if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) ==3)
                        //        div.Controls.Add(Marquee);
                        //else
                        div.Controls.Add(divBody);
                        plcInfo.Controls.Add(div);
                    }


                }

            }
            catch (Exception ex)
            {

            }
       // }
       
    }
    public string getText(string html)
    {
        Regex r = new Regex(@"[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]", RegexOptions.IgnoreCase); return r.Replace(html, " ");
    }
    public int PlaceId { get; set; }
}