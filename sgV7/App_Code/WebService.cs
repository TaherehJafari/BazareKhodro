using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.UI;
using System.Text.RegularExpressions;
using System.Web.Routing;
using Newtonsoft.Json;
using System.Xml;
using System.IO;
using System.Reflection;
using System.Configuration;
using System.Web.Script.Serialization;
using System.Globalization;
using System.Net.NetworkInformation;

/// <summary>
/// Summary description for WebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class WebService : System.Web.Services.WebService
{


    public WebService()
    {
        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    public string[] BindSearch(string textsearch)
    {
        var page = HttpContext.Current.Handler as Page;
        //Page page = ASP.News_aspx;
        DataTable dtcategory = new DataTable();
        DataTable dtproduct = new DataTable();
        DataTable dtNews = new DataTable();
        DataTable dtBlogPost = new DataTable();
        DataTable dtMenu = new DataTable();


        List<string> search = new List<string>();
        string toolbar = "";
        string toolbarpro = "";
        string toolbarNews = "";
        string toolbarBlog = "";
        string toolbarMenu = "";



        DataSet ds = Portal.Category.Search(textsearch);
        //===========================category======================
        dtcategory = ds.Tables[0];
        dtproduct = ds.Tables[1];
        dtNews = ds.Tables[2];
        dtBlogPost = ds.Tables[3];
        dtMenu = ds.Tables[4];
        toolbar = "<ul><h1>" + Resources.Resource.Groupsofgoods + "</h1>";
        if (dtcategory.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dtcategory.Rows)
            {
                //  HtmlGenericControl li1 = new HtmlGenericControl("li");
                //li1.InnerHtml=dtrow["Title"].ToString();
                //ulAll.Controls.Add(li1);

                if (Convert.ToInt32(dtrow["RedirectLink"].ToString()) == 1)
                    toolbar += string.Format(@"<li> <a ID='Url' href='/Category/{0}'   >{1}</a></li>", dtrow["Id"].ToString(), dtrow["Title"].ToString().Trim().Replace(" ", "-").Replace("*", "-"));



                if (Convert.ToInt32(dtrow["RedirectLink"].ToString()) == 2)
                    toolbar += string.Format(@"<li> <a ID='Url' href='/ListProduct/{0}'   >{1}</a></li>", dtrow["Id"].ToString(), dtrow["Title"].ToString().Trim().Replace(" ", "-").Replace("*", "-"));



            }

        }
        else
            toolbar += "<li>" + Resources.Resource.NotFindCategory + "!</li>";
        toolbar += "</ul>";
        //=========================product============================
        toolbarpro += "<ul><h1>" + Resources.Resource.Product + "</h1>";
        if (dtproduct.Rows.Count > 0)
        {

            foreach (DataRow dtrow in dtproduct.Rows)
            {
                //  HtmlGenericControl li1 = new HtmlGenericControl("li");
                //li1.InnerHtml=dtrow["Title"].ToString();
                //ulAll.Controls.Add(li1);
                // toolbarpro += "<li>" + dtrow["Title"].ToString() + "</li>";
                toolbarpro += string.Format(@"<li> <a ID='Url' href='/Product/{0}/{1}'   >{1}</a></li>", dtrow["Id"].ToString(), dtrow["Title"].ToString().Trim().Replace(" ", "-").Replace("*", "-"));
            }

        }
        else
            toolbarpro += "<li>" + Resources.Resource.NotFindProduct + "!</li>";
        toolbarpro += "</ul>";
        //=========================News============================
        toolbarBlog += "<ul><h1>" + Resources.Resource.BlogPosts + "</h1>";
        if (dtBlogPost.Rows.Count > 0)
        {

            //HtmlGenericControl ulnews = new HtmlGenericControl("ul");
            foreach (DataRow dtrow in dtBlogPost.Rows)
            {
                toolbarBlog += string.Format(@"<li> <a ID='Url' href='/BlogPosts/{0}/{1}' runat='server'  >{1}</a></li>", dtrow["Id"].ToString(), dtrow["Title"].ToString().Trim().Replace(" ", "-").Replace("*", "-"));
            }

        }
        else
            toolbarBlog += "<li>" + Resources.Resource.NotFindNews + "!</li>";
        toolbarBlog += "</ul>";
        //=======================================================

        //=========================News============================
        toolbarMenu += "<ul><h1>" + Resources.Resource.Menu + "</h1>";
        if (dtMenu.Rows.Count > 0)
        {

            //HtmlGenericControl ulnews = new HtmlGenericControl("ul");
            foreach (DataRow dtrow in dtMenu.Rows)
            {
                toolbarMenu += string.Format(@"<li> <a ID='Url' href='/Menu/{0}/{1}' runat='server'  >{1}</a></li>", dtrow["Id"].ToString(), dtrow["Title"].ToString().Trim().Replace(" ", "-").Replace("*", "-"));
            }

        }
        else
            toolbarMenu += "<li>" + Resources.Resource.NotFindmenu + "!</li>";
        toolbarMenu += "</ul>";
        //=======================================================

        search.Add(toolbar);
        search.Add(toolbarpro);
        search.Add(toolbarNews);

        search.Add(toolbarBlog);
        search.Add(toolbarMenu);


        // string ss = ulnews.ToString();
        // search.Add(new LiteralControl(ulnews.InnerText));
        // search.Add(ulnews.Controls.ToString());
        //literal.InnerText = ulAll.ToString();
        //}
        return search.ToArray();
    }

    public class Pd
    {
        public long? Price { get; set; }
        public bool Check { get; set; }
        public bool? OrderIsActive { get; set; }
        public Int16? prepareTime { get; set; }
        public string PriceOrder { get; set; }
        public string PriceOff { get; set; }
        public bool ComingSoon { get; set; }
        public bool? IsMinOrder { get; set; }
        public Int16? MinOrder { get; set; }
        public string ButtonAdd { get; set; }
        public string lblPriceOrder { get; set; }
        public string lblMinOrdermsg { get; set; }
        public bool IsUserChanged { get; set; }
        public string CompanyName { get; set; }
        public string CompanyLogo { get; set; }
        public int? UserId { get; set; }
    }

    [WebMethod(EnableSession = true)]
    public Pd[] GetP(string Id, int Count, string ProductId, string ProducerId)
    {
        DataTable dt = new DataTable();
        List<Pd> details = new List<Pd>();

        //Thread.Sleep(30000);
        dt = Product.ProductCheck(Id, Count, Convert.ToInt32(ProductId), Function.GetIntegerValue(ProducerId));//, Convert.ToInt32(Session[""]));

        foreach (DataRow dtrow in dt.Rows)
        {
            Pd prod = new Pd();
            prod.PriceOff = dtrow["PriceOff"].ToString();
            prod.Price = Function.GetLongValue(dtrow["Price"].ToString());
            prod.Check = Convert.ToBoolean(dtrow["CheckCount"].ToString());
            prod.OrderIsActive = Function.GetBooleanValue(dtrow["OrderIsActive"]);
            prod.prepareTime = Function.GetInteger16Value(dtrow["prepareTime"].ToString());//زمان آماده شدن سفارش
            prod.PriceOrder = dtrow["PriceOrder"].ToString();//حداقل مبلغی که بعنوان پیش پرداخت باید واریز شود
            prod.ComingSoon = Convert.ToBoolean(dtrow["ComingSoon"].ToString());
            prod.IsMinOrder = Function.GetBooleanValue(dtrow["IsMinOrder"]);
            prod.IsUserChanged = Function.GetNotNullBooleanValue(dtrow["IsUserChanged"]);
            prod.MinOrder = Function.GetInteger16Value(dtrow["MinOrder"].ToString());//حداقل تعداد سفارش
            prod.UserId = Function.GetIntegerValue(dtrow["UserId"].ToString());
            if (prod.UserId != null)
                prod.ButtonAdd = Resources.Resource.AddBasket;
            else
            {
                prod.ButtonAdd = Resources.Resource.NoProduct;
            }
            prod.CompanyLogo = dtrow["CompanyLogo"].ToString();
            prod.CompanyName = dtrow["CompanyName"].ToString();
            if (Convert.ToBoolean(dtrow["CheckCount"].ToString()) == false)
            {
                if (Function.GetBooleanValue(dtrow["OrderIsActive"]) == false)
                    prod.ButtonAdd = Resources.Resource.NoProduct;
                else
                {
                    prod.ButtonAdd = Resources.Resource.Order;
                    prod.lblPriceOrder = string.Format(Resources.Resource.MinimomOrder, prod.PriceOrder, prod.prepareTime);
                    if (prod.IsMinOrder == true)
                    {
                        prod.lblMinOrdermsg = string.Format(Resources.Resource.OrderMinProduct, prod.MinOrder);
                    }
                }
            }
            details.Add(prod);
        }
        return details.ToArray();
    }

    //     [WebMethod(EnableSession = true)]
    //public  Orderdetail[] BindDetailOrder(int Id)
    //  {
    //      DataTable dt = new DataTable();
    //      List<Orderdetail> details = new List<Orderdetail>();
    //      if (HttpContext.Current.Session["UserId"] != null)
    //      {
    //          // Thread.Sleep(30000);
    //          dt = OrderDetail.SelectAll(null, null, new object[] { "OrderId", Function.GetIntegerValue(Id), "UserId", HttpContext.Current.Session["UserId"] });


    //          foreach (DataRow dtrow in dt.Rows)
    //          {
    //              Orderdetail Orderdetail = new Orderdetail();
    //              Orderdetail.RowNumber = dtrow["RowNumber"].ToString();
    //              Orderdetail.ProductTitle = dtrow["ProductTitle"].ToString();
    //              Orderdetail.Quantity = dtrow["Quantity"].ToString();
    //              Orderdetail.Price = dtrow["SumPrice"].ToString();


    //              details.Add(Orderdetail);

    //          }
    //      }
    //      return details.ToArray();
    //  }

    [WebMethod(EnableSession = true)]
    public UserDetail[] BindDetailUser(int Id)
    {
        DataTable dt = new DataTable();
        List<UserDetail> userdetails = new List<UserDetail>();
        if (HttpContext.Current.Session["UserId"] != null)
        {
            string UserId = "";
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "4")//کنسرت
            {
                string[] info = HttpContext.Current.Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
                UserId = info[0];
            }
            else
                UserId = HttpContext.Current.Session["UserId"].ToString();
            // Thread.Sleep(30000);
            dt = CustomerDetail.SelectUserShopCustomer(Convert.ToInt32(Function.GetIntegerValue(Id)), Convert.ToInt32(UserId));


            foreach (DataRow dtrow in dt.Rows)
            {
                UserDetail UserDetails = new UserDetail();
                UserDetails.mobile = dtrow["Mobile"].ToString();
                UserDetails.address = dtrow["Adress"].ToString();
                UserDetails.tell = dtrow["Tell"].ToString();


                userdetails.Add(UserDetails);

            }
        }
        return userdetails.ToArray();
    }

    public class Orderdetail
    {
        public string RowNumber { get; set; }
        public string ProductTitle { get; set; }
        public string Quantity { get; set; }
        public string Price { get; set; }
    }

    public class Category
    {
        public string Title { get; set; }
    }

    public class UserDetail
    {
        public string mobile { get; set; }
        public string tell { get; set; }
        public string address { get; set; }


    }

    public class LoaddataBox
    {
        public string Body { get; set; }
        public int? Count { get; set; }
        public Int16? PageCount { get; set; }
        public Int16? PageNumber { get; set; }

    }

    [WebMethod(EnableSession = true)]
    public City[] getRegion(int CityID)
    {
        DataTable dt = new DataTable();
        List<City> details = new List<City>();

        // Thread.Sleep(30000);
        dt = Portal.Province.Region_SelectRow(Convert.ToInt32(CityID));

        foreach (DataRow dtrow in dt.Rows)
        {
            City city = new City();
            city.Id = dtrow["Id"].ToString();
            city.Name = dtrow["RegionName"].ToString();



            details.Add(city);

        }

        return details.ToArray();
    }


    [WebMethod(EnableSession = true)]
    public City[] getCity(int ProvinceID)
    {
        DataTable dt = new DataTable();
        List<City> details = new List<City>();

        // Thread.Sleep(30000);
        dt = Portal.Province.SelectParent(ProvinceID);

        foreach (DataRow dtrow in dt.Rows)
        {
            City city = new City();
            city.Id = dtrow["Id"].ToString();
            city.Name = dtrow["Name"].ToString();



            details.Add(city);

        }

        return details.ToArray();
    }

    public class City
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    [WebMethod(EnableSession = true)]
    public int AddAvailableInfo(int ProductId)
    {
        if (HttpContext.Current.Session["UserId"] != null)
        {
            Product.InsertProductAvailableInfo(Convert.ToInt32(ProductId), Convert.ToInt32(Session["UserId"]));
            return 1;
        }
        else
            return 0;
    }
    [WebMethod(EnableSession = true)]
    public int CheckUnq(string Id, string Value, int FormId)//, string Value=null, string FormId=null
    {
        DataTable dt = FormBuilderOutput.CheckUniq(Id, Value, FormId);

        return Convert.ToInt16(dt.Rows[0]["val"]);
    }

    public DateTime GetCurentDate()
    {
        return new DateTime();
    }

    [WebMethod(EnableSession = true)]
    public BoxData CheckDetails(int BoxId)
    {
        Int16 PublicId = 0;
        DataTable dt = BoxSettings.SelectAllTableClient(BoxId, null, ref PublicId);

        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {

                if (col.ColumnName == "DetailValuesImage")
                {
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(dr[col].ToString());
                    string jsonText = JsonConvert.SerializeXmlNode(doc);

                    row.Add(col.ColumnName, jsonText);
                }
                else
                    row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }

        BoxData bx = new BoxData();
        bx.Data = serializer.Serialize(rows);
        bx.Type = PublicId;

        return bx;

    }

    [WebMethod(EnableSession = true)]
    public LoaddataBox GetUserControlScript(int Id, bool ShowPage, Int16 PageIndex)
    {
        Page page = new Page();

        LoaddataBox loadBox = new LoaddataBox();
        //UserControl control = (Module_Product)page.LoadControl(userControl);
        //(control.FindControl("lblMessage") as Label).Text = message;
        if (ShowPage == true)
        {
            DataTable dt = BoxSettings.SelectAllTableCount(Id);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Count"].ToString() != "")
                {
                    loadBox.Count = Convert.ToInt32(dt.Rows[0]["Count"].ToString());
                    loadBox.PageCount = Convert.ToInt16(dt.Rows[0]["PageCount"].ToString());
                    loadBox.PageNumber = Convert.ToInt16(dt.Rows[0]["PageNumber"].ToString());
                }
            }
        }

        Control control = LoadControl(page, "Box.ascx", Id, (PageIndex - 1));
        HtmlForm form = new HtmlForm();
        form.Controls.Add(control);
        page.Controls.Add(form);
        StringWriter writer = new StringWriter();
        HttpContext.Current.Server.Execute(page, writer, false);

        loadBox.Body = writer.ToString();



        return loadBox;

    }
    public int PlaceId { get; set; }
    public bool Isload { get; set; }


    [WebMethod(EnableSession = true)]
    public string GetScript(int Id, bool ShowPage, Int16 PageIndex)
    {
        Int16 PublicIdBox = 0;
        string Count = string.Empty, PageNumber = string.Empty;
        int PageCount = 1;

        //if (ShowPage == true)
        //{
        DataTable dtCnt = BoxSettings.SelectAllTableCount(Id);
        if (dtCnt.Rows.Count > 0)
        {
            if (dtCnt.Rows[0]["Count"].ToString() != "")
            {
                Count = dtCnt.Rows[0]["Count"].ToString();
                PageCount = Convert.ToInt32(dtCnt.Rows[0]["PageCount"].ToString());
                PageNumber = dtCnt.Rows[0]["PageNumber"].ToString();
            }
        }
        //}

        DataTable dt = BoxSettings.SelectAllTableClient(Id, PageIndex != 0 ? ((PageIndex - 1) * PageCount) : PageIndex, ref PublicIdBox);

        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return (serializer.Serialize(rows) + "-" + Count + "-" + PageCount + "-" + PageNumber).ToString();
    }

    [WebMethod(EnableSession = true)]
    public string GetUserControl(int Id)
    {
        DataTable dt = BoxSettings.SelectAll(null, null, new object[] { "PlaceId", PlaceId, "Clinet", true, "Id", Id });
        if (dt != null && dt.Rows.Count > 0)
        {
            Page page = new Page();
            Control control = LoadControl(page, "Box.ascx", Id);
            HtmlForm form = new HtmlForm();
            form.Controls.Add(control);
            page.Controls.Add(form);
            StringWriter writer = new StringWriter();
            HttpContext.Current.Server.Execute(page, writer, false);
            return writer.ToString();
        }
        else
        return "";

        #region Commented
        //try
        //{
        //    DataTable dt = BoxSettings.SelectAll(null, null, new object[] { "PlaceId", PlaceId, "Clinet", true, "Id", Id });
        //    if (dt.Rows.Count > 0)
        //    {
        //        int Count = 0;
        //        bool CheckAddscript = true;
        //        StringWriter writer1 = new StringWriter();
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            if (dt.Rows[i]["PageCount"].ToString() != "")
        //                Count = Convert.ToInt32(dt.Rows[i]["PageCount"].ToString());

        //            HtmlGenericControl div = new HtmlGenericControl("div");
        //            HtmlGenericControl divTitleMaster = new HtmlGenericControl("div");

        //            if (dt.Rows[i]["ImageName"] != DBNull.Value)
        //            {
        //                System.Web.UI.WebControls.Image img = new System.Web.UI.WebControls.Image();
        //                img.ImageUrl = @"~\Upload\BoxSetiing\" + dt.Rows[i]["ImageName"];
        //                // img.AlternateText = dt.Rows[i]["Title"].ToString();
        //                img.Attributes.Add("class", "img-box");
        //                img.Style.Add("margin", " 5px");
        //                divTitleMaster.Controls.Add(img);
        //            }

        //            HtmlGenericControl divBody = new HtmlGenericControl("div");
        //            HtmlGenericControl span = new HtmlGenericControl("span");
        //            span.InnerHtml = dt.Rows[i]["Title"].ToString();
        //            divTitleMaster.Controls.Add(span);
        //            divBody.ID = dt.Rows[i]["Id"].ToString();

        //            if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 1)
        //            {
        //                string strScript = string.Empty;
        //                if (CheckAddscript)
        //                {
        //                    strScript = "<script type='text/javascript'>$(document).ready(function () { $('#" + dt.Rows[i]["Id"].ToString() + "').cycle();function onAfter(curr, next, opts, fwd) {var index = opts.currSlide;var $ht = $(this).height();$(this).parent().animate({height: $ht});}});</script>";
        //                    CheckAddscript = false;
        //                }
        //            }

        //            HtmlGenericControl Marquee = new HtmlGenericControl("marquee");
        //            if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
        //            {
        //                Marquee.Attributes.Add("onMouseOver", "this.stop();");
        //                Marquee.Attributes.Add("OnMouseOut", "this.start();");
        //                Marquee.Attributes.Add("scrollamount", "2");
        //                Marquee.Attributes.Add("scrolldelay", "80");
        //                Marquee.Attributes.Add("direction", "up");
        //                Marquee.Style.Add("behavior", "scroll");
        //                //Marquee.Style.Add("width", "210px");
        //                //Marquee.Style.Add("height", "100px");
        //                Marquee.Style.Add("float", "right");
        //                Marquee.Style.Add("margin", "5px 5px");
        //                //Marquee.Attributes.Add("Class", "box_div_Slide");
        //                divBody.Controls.Add(Marquee);
        //            }

        //            #region cssClass
        //            DataTable dtTable = Setting.SelectBoxSetting(ConfigurationManager.AppSettings["Master"].ToString(), PlaceId);
        //            string Main = "col-md-12 col-xs-12 main-box";
        //            string Title = "col-md-12 col-xs-12 title-box";
        //            string Body = "col-md-12 col-xs-12 body-box";
        //            if (dtTable.Rows.Count > 0)
        //            {
        //                DataRow[] drSetting = dtTable.Select("PublicId=" + Convert.ToInt16(dt.Rows[i]["TypeBox"]));
        //                if (drSetting.Count() > 0)
        //                {
        //                    if (drSetting[0]["CssClassdivMain"].ToString() != "")
        //                        Main = drSetting[0]["CssClassdivMain"].ToString();

        //                    if (drSetting[0]["CssClassdivTitle"].ToString() != "")
        //                        Title = drSetting[0]["CssClassdivTitle"].ToString();

        //                    if (drSetting[0]["CssClassdivContent"].ToString() != "")
        //                        Body = drSetting[0]["CssClassdivContent"].ToString();
        //                }
        //            }

        //            div.Attributes.Add("class", Main);
        //            divTitleMaster.Attributes.Add("class", Title);
        //            divBody.Attributes.Add("class", Body);
        //            #endregion cssClass

        //            if (Convert.ToInt16(dt.Rows[i]["TypeBox"]) == 1)
        //            {
        //                Int16 PublicIdBox = 0;
        //                DataTable Dt_Info = BoxSettings.SelectAllTableClient(Convert.ToInt32(dt.Rows[i]["Id"]), null, ref PublicIdBox);
        //                string strInfo = string.Empty;
        //                HtmlGenericControl divMain = new HtmlGenericControl("div");
        //                divMain.Attributes.Add("Main", "col-md-12 info-box");
        //                if (Dt_Info.Rows.Count > 0)
        //                    foreach (DataRow dr in Dt_Info.Rows)
        //                    {
        //                        Label lbl1 = new Label();
        //                        lbl1.Text = dr["Descroption"].ToString();
        //                        divMain.Controls.Add(lbl1);
        //                    }

        //                if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
        //                    Marquee.Controls.Add(divMain);
        //                else
        //                    divBody.Controls.Add(divMain);
        //                div.Controls.Add(divTitleMaster);
        //                div.Controls.Add(divBody);

        //                HtmlGenericControl divfooter = new HtmlGenericControl("div");
        //                divfooter.ID = "footer";
        //                divfooter.Attributes.Add("class", "footer");

        //                HtmlForm form1 = new HtmlForm();
        //                form1.Controls.Add(div);
        //                form1.Controls.Add(divfooter);
        //                page.Controls.Add(form1);

        //                HttpContext.Current.Server.Execute(page, writer1, false);
        //            }
        //            else
        //            {
        //                Control control = LoadControl(page, "Box.ascx", Id);
        //                HtmlForm form = new HtmlForm();
        //                form.Controls.Add(control);
        //                page.Controls.Add(form);
        //                //StringWriter writer = new StringWriter();
        //                HttpContext.Current.Server.Execute(page, writer1, false);

        //            }


        //    switch (Convert.ToInt16(dt.Rows[i]["TypeBox"]))
        //{
        //    case 1:
        //        Int16 PublicIdBox = 0;
        //        DataTable Dt_Info = BoxSettings.SelectAllTableClient(Convert.ToInt32(dt.Rows[i]["Id"]), null, ref PublicIdBox);
        //        string strInfo = string.Empty;
        //        HtmlGenericControl divMain = new HtmlGenericControl("div");
        //        divMain.Attributes.Add("Main", "col-md-12 info-box");
        //        if (Dt_Info.Rows.Count > 0)
        //            foreach (DataRow dr in Dt_Info.Rows)
        //            {
        //                Label lbl1 = new Label();
        //                lbl1.Text = dr["Descroption"].ToString();
        //                divMain.Controls.Add(lbl1);
        //            }

        //        if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
        //            Marquee.Controls.Add(divMain);
        //        else
        //            divBody.Controls.Add(divMain);
        //        break;

        //    //                case 2:
        //    //                    Module_ImageSmallTitl ModuleImage = (Module_ImageSmallTitl)Page.LoadControl("~/Module/ImageSmallTitl.ascx");
        //    //                    ModuleImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //    //                    if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
        //    //                        Marquee.Controls.Add(ModuleImage);
        //    //                    else
        //    //                        divBody.Controls.Add(ModuleImage);

        //    //                    break;


        //    //                case 3:
        //    //                    Module_Poll ModulePollBox = (Module_Poll)Page.LoadControl("~/Module/Poll.ascx");

        //    //                    ModulePollBox.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);

        //    //                    divBody.Controls.Add(ModulePollBox);


        //    //                    break;
        //    //                case 4:
        //    //                    Module_Link ModuleLink = (Module_Link)Page.LoadControl("~/Module/Link.ascx");

        //    //                    ModuleLink.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);


        //    //                    if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
        //    //                        Marquee.Controls.Add(ModuleLink);
        //    //                    else
        //    //                        divBody.Controls.Add(ModuleLink);
        //    //                    break;
        //    case 5:
        //        //<marquee onmousemove="this.stop()" onmouseout="this.start()" scrollamount="3" direction="up" style="width: 210px; height: 170px; float: right; margin: 5px 5px">
        //        switch (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]))
        //        {
        //                                    case 2:
        //            //                            Module_News News = (Module_News)Page.LoadControl("~/Module/News.ascx");

        //            //                            News.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                News.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                News.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                News.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                News.Top = Count;
        //            //                            }
        //            //                            divBody.Controls.Add(News);
        //                                        break;

        //            //                        case 3:

        //            //                            Module_News ModuleNews2 = (Module_News)Page.LoadControl("~/Module/News.ascx");
        //            //                            ModuleNews2.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                ModuleNews2.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                ModuleNews2.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                ModuleNews2.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                ModuleNews2.Top = Count;
        //            //                            }
        //            //                            Marquee.Controls.Add(ModuleNews2);

        //            //                            break;

        //            //                        case 18:

        //            //                            Module_NewsSlider NewsSliderserial = (Module_NewsSlider)Page.LoadControl("~/Module/NewsSlider.ascx");
        //            //                            NewsSliderserial.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            NewsSliderserial.Mode = 1;
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                NewsSliderserial.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                NewsSliderserial.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }

        //            //                            if (Count != 0)
        //            //                            {
        //            //                                NewsSliderserial.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                NewsSliderserial.Top = Count;
        //            //                            }
        //            //                            divBody.Controls.Add(NewsSliderserial);

        //            //                            break;
        //            //                        case 19:

        //            //                            Module_NewsSlider NewsSliderslide = (Module_NewsSlider)Page.LoadControl("~/Module/NewsSlider.ascx");
        //            //                            NewsSliderslide.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            NewsSliderslide.Mode = 2;
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                NewsSliderslide.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                NewsSliderslide.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                NewsSliderslide.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                NewsSliderslide.Top = Count;
        //            //                            }

        //            //                            divBody.Controls.Add(NewsSliderslide);

        //            //                            break;

        //            //                        case 21:

        //            //                            NewsSlide_LeftImage NewsSlide_LeftImage = (NewsSlide_LeftImage)Page.LoadControl("~/Module/NewsSlide_LeftImage.ascx");
        //            //                            NewsSlide_LeftImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                NewsSlide_LeftImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                NewsSlide_LeftImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                NewsSlide_LeftImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                NewsSlide_LeftImage.Top = Count;
        //            //                            }

        //            //                            divBody.Controls.Add(NewsSlide_LeftImage);

        //            //                            break;

        //            //                        case 12:

        //            //                            Module_News_TopImage News_TopImage = (Module_News_TopImage)Page.LoadControl("~/Module/News-TopImage.ascx");
        //            //                            News_TopImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                News_TopImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                News_TopImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                News_TopImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                News_TopImage.Top = Count;
        //            //                            }

        //            //                            divBody.Controls.Add(News_TopImage);

        //            //                            break;

        //            //                        case 16:
        //            //                            Module_News_TitleAndImage Module_News_TitleAndImage = (Module_News_TitleAndImage)Page.LoadControl("~/Module/News_TitleAndImage.ascx");
        //            //                            Module_News_TitleAndImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                Module_News_TitleAndImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                Module_News_TitleAndImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                Module_News_TitleAndImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                Module_News_TitleAndImage.Top = Count;
        //            //                            }
        //            //                            divBody.Controls.Add(Module_News_TitleAndImage);
        //            //                            break;

        //            //                        case 15:
        //            //                            Module_NewsTitle ModuleNewsTitle = (Module_NewsTitle)Page.LoadControl("~/Module/NewsTitle.ascx");
        //            //                            ModuleNewsTitle.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                ModuleNewsTitle.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                ModuleNewsTitle.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                ModuleNewsTitle.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                ModuleNewsTitle.Top = Count;
        //            //                            }
        //            //                            divBody.Controls.Add(ModuleNewsTitle);
        //            //                            break;

        //            //                        case 22:

        //            //                            Module_NewsTitleAndDate NewsTitleAndDate = (Module_NewsTitleAndDate)Page.LoadControl("~/Module/NewsTitleAndDate.ascx");
        //            //                            NewsTitleAndDate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                NewsTitleAndDate.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                NewsTitleAndDate.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                NewsTitleAndDate.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                NewsTitleAndDate.Top = Count;
        //            //                            }

        //            //                            divBody.Controls.Add(NewsTitleAndDate);

        //            //                            break;
        //            //                        case 23:

        //            //                            Module_NewsHover NewsHover = (Module_NewsHover)Page.LoadControl("~/Module/NewsHover.ascx");
        //            //                            NewsHover.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                NewsHover.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                NewsHover.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                NewsHover.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                NewsHover.Top = Count;
        //            //                            }

        //            //                            divBody.Controls.Add(NewsHover);

        //            //                            break;

        //            //                        case 14:

        //            //                            Module_News_WithoutDate News_WithoutDate = (Module_News_WithoutDate)Page.LoadControl("~/Module/News_WithoutDate.ascx");
        //            //                            News_WithoutDate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //                            {
        //            //                                News_WithoutDate.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //                                News_WithoutDate.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //                            }
        //            //                            if (Count != 0)
        //            //                            {
        //            //                                News_WithoutDate.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //                                News_WithoutDate.Top = Count;
        //            //                            }

        //            //                            divBody.Controls.Add(News_WithoutDate);

        //            //                            break;

        //            //case 20:

        //            //    Module_NewsSlide NewsSlide = (Module_NewsSlide)Page.LoadControl("~/Module/NewsSlide.ascx");
        //            //    NewsSlide.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //            //    if (dt.Rows[i]["ColumCount"].ToString() != "")
        //            //    {
        //            //        NewsSlide.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //            //        NewsSlide.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //            //    }
        //            //    if (Count != 0)
        //            //    {
        //            //        NewsSlide.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //            //        NewsSlide.Top = Count;
        //            //    }

        //            //    divBody.Controls.Add(NewsSlide);

        //            //    break;

        //        }

        //        break;
        //        //                case 6:
        //        //                    Module_Rss ModuleRSS = (Module_Rss)Page.LoadControl("~/Module/Rss.ascx");
        //        //                    ModuleRSS.Count = Function.GetNotNullIntegerValue(dt.Rows[i]["CountModule"]);
        //        //                    ModuleRSS.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                    if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
        //        //                        Marquee.Controls.Add(ModuleRSS);
        //        //                    else
        //        //                        divBody.Controls.Add(ModuleRSS);
        //        //                    break;
        //        //                case 7:

        //        //                    switch (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]))
        //        //                    {
        //        //                        case 3:

        //        //                            Module_BlogPosts Module_BlogPosts_marqe = (Module_BlogPosts)Page.LoadControl("~/Module/BlogPosts.ascx");
        //        //                            Module_BlogPosts_marqe.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                Module_BlogPosts_marqe.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                Module_BlogPosts_marqe.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }

        //        //                            Marquee.Controls.Add(Module_BlogPosts_marqe);

        //        //                            break;
        //        //                        case 11:
        //        //                            Module_BlogPosts ModuleBlogPosts = (Module_BlogPosts)Page.LoadControl("~/Module/BlogPosts.ascx");
        //        //                            ModuleBlogPosts.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                ModuleBlogPosts.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                ModuleBlogPosts.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                ModuleBlogPosts.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                ModuleBlogPosts.Top = Count;
        //        //                            }
        //        //                            divBody.Controls.Add(ModuleBlogPosts);
        //        //                            break;


        //        //                        case 12:
        //        //                            Module_BlogPosts_TopImage Module_BlogPosts_TopImage = (Module_BlogPosts_TopImage)Page.LoadControl("~/Module/BlogPosts-TopImage.ascx");
        //        //                            Module_BlogPosts_TopImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                Module_BlogPosts_TopImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                Module_BlogPosts_TopImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                Module_BlogPosts_TopImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                Module_BlogPosts_TopImage.Top = Count;
        //        //                            }
        //        //                            divBody.Controls.Add(Module_BlogPosts_TopImage);
        //        //                            break;


        //        //                        case 13:
        //        //                            Module_BlogPostHexagon Module_BlogPostHexagon = (Module_BlogPostHexagon)Page.LoadControl("~/Module/BlogPostHexagon.ascx");
        //        //                            Module_BlogPostHexagon.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                Module_BlogPostHexagon.RepeatCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                Module_BlogPostHexagon.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                Module_BlogPostHexagon.Top = Count;
        //        //                            }
        //        //                            divBody.Controls.Add(Module_BlogPostHexagon);
        //        //                            break;


        //        //                        case 14:
        //        //                            Module_BlogPosts_WithoutDate Module_BlogPosts_WithoutDate = (Module_BlogPosts_WithoutDate)Page.LoadControl("~/Module/BlogPosts_WithoutDate.ascx");
        //        //                            Module_BlogPosts_WithoutDate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                Module_BlogPosts_WithoutDate.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                Module_BlogPosts_WithoutDate.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                Module_BlogPosts_WithoutDate.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                Module_BlogPosts_WithoutDate.Top = Count;
        //        //                            }
        //        //                            divBody.Controls.Add(Module_BlogPosts_WithoutDate);
        //        //                            break;


        //        //                        case 15:
        //        //                            Module_BlogPostsTitle ModuleBlogPostsTitle = (Module_BlogPostsTitle)Page.LoadControl("~/Module/BlogPostsTitle.ascx");
        //        //                            ModuleBlogPostsTitle.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                ModuleBlogPostsTitle.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                ModuleBlogPostsTitle.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                ModuleBlogPostsTitle.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                ModuleBlogPostsTitle.Top = Count;
        //        //                            }
        //        //                            divBody.Controls.Add(ModuleBlogPostsTitle);
        //        //                            break;


        //        //                        case 16:
        //        //                            Module_BlogPosts_TitleAndImage Module_BlogPosts_TitleAndImage = (Module_BlogPosts_TitleAndImage)Page.LoadControl("~/Module/BlogPosts_TitleAndImage.ascx");
        //        //                            Module_BlogPosts_TitleAndImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                Module_BlogPosts_TitleAndImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                Module_BlogPosts_TitleAndImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                Module_BlogPosts_TitleAndImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                Module_BlogPosts_TitleAndImage.Top = Count;
        //        //                            }
        //        //                            divBody.Controls.Add(Module_BlogPosts_TitleAndImage);
        //        //                            break;



        //        //                        case 20:
        //        //                            Module_BlogPostsSlide Module_BlogPostsSlide = (Module_BlogPostsSlide)Page.LoadControl("~/Module/BlogPostsSlide.ascx");
        //        //                            Module_BlogPostsSlide.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                Module_BlogPostsSlide.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                Module_BlogPostsSlide.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                Module_BlogPostsSlide.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                Module_BlogPostsSlide.Top = Count;
        //        //                            }
        //        //                            divBody.Controls.Add(Module_BlogPostsSlide);
        //        //                            break;

        //        //                        case 2:

        //        //                            Module_BlogPostSlider BlogPostserial = (Module_BlogPostSlider)Page.LoadControl("~/Module/BlogPostSlider.ascx");
        //        //                            BlogPostserial.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            BlogPostserial.Mode = 1;
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                BlogPostserial.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                BlogPostserial.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }

        //        //                            if (Count != 0)
        //        //                            {
        //        //                                BlogPostserial.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                BlogPostserial.Top = Count;
        //        //                            }
        //        //                            divBody.Controls.Add(BlogPostserial);

        //        //                            break;

        //        //                        case 1:

        //        //                            Module_BlogPostSlider BlogPostslider = (Module_BlogPostSlider)Page.LoadControl("~/Module/BlogPostSlider.ascx");
        //        //                            BlogPostslider.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            BlogPostslider.Mode = 2;
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                BlogPostslider.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                BlogPostslider.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                BlogPostslider.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                BlogPostslider.Top = Count;
        //        //                            }

        //        //                            divBody.Controls.Add(BlogPostslider);

        //        //                            break;

        //        //                        case 21:

        //        //                            BlogPost_LeftImage BlogPostLeftImage = (BlogPost_LeftImage)Page.LoadControl("~/Module/BlogPost_LeftImage.ascx");
        //        //                            BlogPostLeftImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                BlogPostLeftImage.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                BlogPostLeftImage.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                BlogPostLeftImage.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                BlogPostLeftImage.Top = Count;
        //        //                            }

        //        //                            divBody.Controls.Add(BlogPostLeftImage);

        //        //                            break;

        //        //                        case 22:

        //        //                            Module_BlogPostsTitleAndDate BlogPostsTitleAndDate = (Module_BlogPostsTitleAndDate)Page.LoadControl("~/Module/BlogPostsTitleAndDate.ascx");
        //        //                            BlogPostsTitleAndDate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                BlogPostsTitleAndDate.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                BlogPostsTitleAndDate.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                BlogPostsTitleAndDate.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                BlogPostsTitleAndDate.Top = Count;
        //        //                            }

        //        //                            divBody.Controls.Add(BlogPostsTitleAndDate);

        //        //                            break;

        //        //                        case 23:

        //        //                            Module_BlogPostsHover BlogPostsHover = (Module_BlogPostsHover)Page.LoadControl("~/Module/BlogPostsHover.ascx");
        //        //                            BlogPostsHover.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                            {
        //        //                                BlogPostsHover.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                                BlogPostsHover.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                            }
        //        //                            if (Count != 0)
        //        //                            {
        //        //                                BlogPostsHover.Start = Function.GetNotNullIntegerValue(Start) * Count;
        //        //                                BlogPostsHover.Top = Count;
        //        //                            }

        //        //                            divBody.Controls.Add(BlogPostsHover);

        //        //                            break;


        //        //                    }




        //        //                    break;
        //        //                case 8:
        //        //                    Module_Statistics Module_Statistics = (Module_Statistics)Page.LoadControl("~/Module/Statistics.ascx");
        //        //                    divBody.Controls.Add(Module_Statistics);
        //        //                    break;
        //        //                case 9:

        //        //                    Module_ContactUs ContactUs = (Module_ContactUs)Page.LoadControl("~/Module/ContactUs.ascx");
        //        //                    divBody.Controls.Add(ContactUs);
        //        //                    break;
        //        //                case 10:

        //        //                    Module_Product product = (Module_Product)Page.LoadControl("~/Module/Product.ascx");
        //        //                    product.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);

        //        //                    if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                    {
        //        //                        product.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                        product.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));

        //        //                    }

        //        //                    if (Count != 0)
        //        //                    {
        //        //                        product.Start = Function.GetNotNullIntegerValue(Start) * Count;

        //        //                    }

        //        //                    //product.ColumCss = columcss;
        //        //                    //product.ColumCount = ColumCount;

        //        //                    if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 1)
        //        //                        product.Mode = 2;

        //        //                    product.ID = "pr" + (dt.Rows[i]["Id"]);

        //        //                    divBody.Controls.Add(product);


        //        //                    break;
        //        //                case 11:

        //        //                    Module_Category Category = (Module_Category)Page.LoadControl("~/Module/Category.ascx");
        //        //                    Category.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                    divBody.Controls.Add(Category);


        //        //                    break;
        //        //                case 12:

        //        //                    Module_Newsletter Newsletter = (Module_Newsletter)Page.LoadControl("~/Module/Newsletter.ascx");
        //        //                    divBody.Controls.Add(Newsletter);


        //        //                    break;


        //        //                case 13:
        //        //                    Int16 PublicId = 0;
        //        //                    DataTable dtdata = BoxSettings.SelectAllTableClient(Convert.ToInt32(dt.Rows[i]["Id"]), null, ref PublicId);
        //        //                    Module_FBRender FBRender = (Module_FBRender)Page.LoadControl("~/Module/FBRender.ascx");
        //        //                    FBRender.ID = "Usercontrol_" + dt.Rows[i]["Id"].ToString();
        //        //                    FBRender.showTitle = false;
        //        //                    FBRender.IdForm = Convert.ToInt32(dtdata.Rows[0]["Id"]);
        //        //                    divBody.Controls.Add(FBRender);

        //        //                    break;

        //        //                case 14:

        //        //                    int Type = Convert.ToInt32(dt.Rows[i]["DisplayId"]);
        //        //                    int? cat = null;

        //        //                    switch (Type)
        //        //                    {
        //        //                        case 4:
        //        //                            Module_Concert_Event_TicketRate_TopImage Module_Concert_Event_TicketRate_TopImage = (Module_Concert_Event_TicketRate_TopImage)Page.LoadControl("~/Module/Concert_Event_TicketRate_TopImage.ascx");
        //        //                            Module_Concert_Event_TicketRate_TopImage.CategoryId = cat;
        //        //                            Module_Concert_Event_TicketRate_TopImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            Module_Concert_Event_TicketRate_TopImage.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
        //        //                            Module_Concert_Event_TicketRate_TopImage.DataBind();
        //        //                            divBody.Controls.Add(Module_Concert_Event_TicketRate_TopImage);
        //        //                            break;

        //        //                        case 5:
        //        //                            Module_Concert_Event_EventDay concert_Event_EventDay = (Module_Concert_Event_EventDay)Page.LoadControl("~/Module/Concert_Event_EventDay.ascx");
        //        //                            concert_Event_EventDay.CategoryId = cat;
        //        //                            concert_Event_EventDay.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            concert_Event_EventDay.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
        //        //                            concert_Event_EventDay.DataBind();
        //        //                            divBody.Controls.Add(concert_Event_EventDay);
        //        //                            break;

        //        //                        case 6:
        //        //                            Module_ConcertEventWithEventDay concertEventWithEventDay = (Module_ConcertEventWithEventDay)Page.LoadControl("~/Module/ConcertEventWithEventDay.ascx");
        //        //                            concertEventWithEventDay.CategoryId = cat;
        //        //                            concertEventWithEventDay.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            concertEventWithEventDay.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
        //        //                            concertEventWithEventDay.DataBind();
        //        //                            divBody.Controls.Add(concertEventWithEventDay);
        //        //                            break;

        //        //                        case 7:
        //        //                            Module_Concert_Event concert_Event = (Module_Concert_Event)Page.LoadControl("~/Module/Concert_Event.ascx");
        //        //                            concert_Event.CategoryId = cat;
        //        //                            concert_Event.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            concert_Event.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
        //        //                            concert_Event.DataBind();
        //        //                            divBody.Controls.Add(concert_Event);
        //        //                            break;

        //        //                        case 8:
        //        //                            Module_Concert_Event_ByCat concert_Event_ByCat = (Module_Concert_Event_ByCat)Page.LoadControl("~/Module/Concert_Event_ByCat.ascx");
        //        //                            concert_Event_ByCat.CategoryId = cat;
        //        //                            concert_Event_ByCat.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            concert_Event_ByCat.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
        //        //                            concert_Event_ByCat.DataBind();
        //        //                            divBody.Controls.Add(concert_Event_ByCat);

        //        //                            break;



        //        //                        case 9:
        //        //                            Module_Concert_Event_TicketRate Module_Concert_Event_TicketRate = (Module_Concert_Event_TicketRate)Page.LoadControl("~/Module/Concert_Event_TicketRate.ascx");
        //        //                            Module_Concert_Event_TicketRate.CategoryId = cat;
        //        //                            Module_Concert_Event_TicketRate.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            Module_Concert_Event_TicketRate.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
        //        //                            Module_Concert_Event_TicketRate.DataBind();
        //        //                            divBody.Controls.Add(Module_Concert_Event_TicketRate);


        //        //                            break;


        //        //                        case 10:
        //        //                            Module_Cinema_Event_TopImage Module_Cinema_Event_TopImage = (Module_Cinema_Event_TopImage)Page.LoadControl("~/Module/Cinema_Event_TopImage.ascx");
        //        //                            Module_Cinema_Event_TopImage.CategoryId = cat;
        //        //                            Module_Cinema_Event_TopImage.Top = Function.GetIntegerValue(dt.Rows[i]["CountModule"]);
        //        //                            Module_Cinema_Event_TopImage.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                            Module_Cinema_Event_TopImage.DataBind();
        //        //                            divBody.Controls.Add(Module_Cinema_Event_TopImage);

        //        //                            break;

        //        //                    }
        //        //                    break;


        //        //                case 17://film
        //        //                        //<marquee onmousemove="this.stop()" onmouseout="this.start()" scrollamount="3" direction="up" style="width: 210px; height: 170px; float: right; margin: 5px 5px">

        //        //                    if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 17)
        //        //                    {
        //        //                        Module_FilmsOnlinePlay Module_FilmsOnlinePlay = (Module_FilmsOnlinePlay)Page.LoadControl("~/Module/FilmsOnlinePlay.ascx");
        //        //                        Module_FilmsOnlinePlay.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                        //Module_Films.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                        if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                        {
        //        //                            Module_FilmsOnlinePlay.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                            Module_FilmsOnlinePlay.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
        //        //                        }
        //        //                        divBody.Controls.Add(Module_FilmsOnlinePlay);
        //        //                    }
        //        //                    else if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 24)
        //        //                    {
        //        //                        Module_FilmsList_Play Module_FilmsList_Play = (Module_FilmsList_Play)Page.LoadControl("~/Module/FilmsList_Play.ascx");
        //        //                        Module_FilmsList_Play.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                        //Module_Films.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                        if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                        {
        //        //                            Module_FilmsList_Play.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                            Module_FilmsList_Play.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
        //        //                        }
        //        //                        divBody.Controls.Add(Module_FilmsList_Play);
        //        //                    }
        //        //                    else
        //        //                    {
        //        //                        Module_Films Module_Films = (Module_Films)Page.LoadControl("~/Module/Films.ascx");
        //        //                        Module_Films.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                        //Module_Films.BoxId = Convert.ToInt32(dt.Rows[i]["Id"]);
        //        //                        if (dt.Rows[i]["ColumCount"].ToString() != "")
        //        //                        {
        //        //                            Module_Films.ColumCount = Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString());
        //        //                            Module_Films.ColumCss = CssColum(Convert.ToInt16(dt.Rows[i]["ColumCount"].ToString()));
        //        //                        }
        //        //                        if (Function.GetNotNullIntegerValue(dt.Rows[i]["DisplayId"]) == 3)
        //        //                            Marquee.Controls.Add(Module_Films);
        //        //                        else
        //        //                            divBody.Controls.Add(Module_Films);
        //        //                    }

        //        //                    break;


        //        //                case 18://BlogPost category

        //        //                    if (Convert.ToInt32(dt.Rows[i]["DisplayId"]) == 16)
        //        //                    {
        //        //                        Module_BlogPostMultiResponsive Module_BlogPostMultiResponsive = (Module_BlogPostMultiResponsive)Page.LoadControl("~/Module/BlogPostMultiResponsive.ascx");
        //        //                        Module_BlogPostMultiResponsive.DataBind();
        //        //                        divBody.Controls.Add(Module_BlogPostMultiResponsive);

        //        //                    }

        //        //                    break;
        //}

        //div.Controls.Add(divTitleMaster);
        //div.Controls.Add(divBody);

        //HtmlGenericControl divfooter = new HtmlGenericControl("div");
        //divfooter.ID = "footer";
        //divfooter.Attributes.Add("class", "footer");

        //HtmlForm form1 = new HtmlForm();
        //form1.Controls.Add(div);
        //form1.Controls.Add(divfooter);
        //page.Controls.Add(form1);

        //HttpContext.Current.Server.Execute(page, writer1, false);
        ////plcInfo.Controls.Add(div);
        ////plcInfo.Controls.Add(divfooter);
        //}
        //        return writer1.ToString();
        //    }
        //    else
        //        return string.Empty;
        //}
        //catch (Exception ex)
        //{
        //    return string.Empty;
        //}








        //Control control = LoadControl(page, "Box.ascx", Id);
        //HtmlForm form = new HtmlForm();
        //form.Controls.Add(control);
        //page.Controls.Add(form);
        //StringWriter writer = new StringWriter();
        //HttpContext.Current.Server.Execute(page, writer, false);
        #endregion Commented
    }

    [WebMethod]
    public string GetVideoScript(int Id)
    {
        string result = "";

        DataTable dt = Portal.Film.SelectRow(Id);
        string hostName = HttpContext.Current.Request.ServerVariables["SERVER_NAME"];
        string scheme = HttpContext.Current.Request.Url.Scheme;
        if (dt.Rows[0]["Type"].ToString() == "2" || dt.Rows[0]["Type"].ToString() == "3")//آپلودو آدرس فیلم=3
        {

            if (dt.Rows[0]["Type"].ToString() == "3")
                result += @"<video width ='320' height = '240' controls autoplay loop >
                         <source src =  '" + dt.Rows[0]["ValueType"].ToString() + @"' type = 'video/mp4' />
                         </video>";
            else
                result += @"<video width ='320' height = '240' controls autoplay loop >
                         <source src =  '" + scheme + "://" + hostName + "/Upload/Film/Video/" + dt.Rows[0]["ValueType"].ToString() + @"' type = 'video/mp4' />
                         </video>";
            //with ifram
            // result = @"<script type='text/javascript' charset='utf-8'>     
            //          var iframe = document.createElement('iframe');
            //          document.body.appendChild(iframe);
            //";
            //            if (dt.Rows[0]["Type"].ToString() == "3")
            //                result += "iframe.src = '" + dt.Rows[0]["ValueType"].ToString();
            //            else
            //                result += "iframe.src = '" + hostName + "/Upload/Film/Video/" + dt.Rows[0]["ValueType"].ToString();

            //            result += @"';
            //                        ifream.width='200';
            //                        ifram.lenght='200';
            //                        </script>";
        }
        else // کداسکریت=1 
            result = dt.Rows[0]["ValueType"].ToString();
        return result;
    }

    [WebMethod(EnableSession = true)]
    public  void  CheckType(string lat, string lng)
    {
        string result = "";
        result = lat + "~" + lng;
      //  Session["Location"] = result;
        if (HttpContext.Current.Request.Cookies["LocationCookie"] == null)
        {
            HttpCookie LocationCookie = new HttpCookie("LocationCookie");
            LocationCookie.Value = result;
            LocationCookie.Expires = DateTime.Now.AddDays(1);
            HttpContext.Current.Response.Cookies.Add(LocationCookie);
        }
        


    }


    public string Get_User_Ip()
    {
        string ipList = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

        if (!string.IsNullOrEmpty(ipList))
        {
            return ipList.Split(',')[0];
        }

        return HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];


    }
    [WebMethod]
    public LikeInfo Like(int TableId, int TableType, Int16 TypeLike)
    {
        LikeInfo lik = new LikeInfo();
        lik.Up = 0;
        lik.Down = 0;
        bool ExistIp = Likes.CheckExistIp(Get_User_Ip(), TableType, TableId);
        if (!ExistIp)
            return lik;//قبلا نظر ثبت کرده
        else
        {
            DataSet ds = Portal.Likes.Insert(TableId, TableType, Get_User_Ip(), TypeLike);
            DataTable dt = ds.Tables[0];


            lik.Up = Int32.Parse(dt.Rows[0]["Up"].ToString());
            lik.Down = Int32.Parse(dt.Rows[0]["Down"].ToString());

            return lik;

        }

    }

    [WebMethod]
    public int RatingSave(int TableId, Int16 TableType, int Score)
    {

        bool ExistIp = Rating.CheckExistIp(Get_User_Ip(), TableType, TableId);
        if (ExistIp)
            return -1;
        else
        {
            DataSet ds = Rating.Insert(TableId, TableType, Get_User_Ip(), Score);
            DataTable dt = ds.Tables[0];
            return Int32.Parse(dt.Rows[0]["Score"].ToString());

        }

    }

    [WebMethod]
    public string AddToCompare(string ProductId)
    {
        string[] listid = ProductId.Split(',');
        string Result = "";
        int count = 0;
        string Xml = "<root>";
        foreach (string s in listid)
        {
            if (s.Length > 0)
                Xml += "<item><p>" + s + "</p></item>";

        }
        Xml += "</root>";
        if (Xml.Length > 14) //<root></root>
        {


            DataSet dtinfo = Portal.Product.GetProductForCompare(Xml);

            DataTable dt = dtinfo.Tables[0];




            foreach (DataRow row in dt.Rows)
            {
                Result += @"<div class='compare-list-product'>
                        <div class='compare-product'>
                        <img src = '../Upload/Image/Small/" + row.ItemArray[2].ToString() + @"' class='compare-product-image' alt=''>
                    </div>
                <div class='compare-product-title'>" + row.ItemArray[1].ToString() + @"</div>
                <i class='product-remove fa fa-window-close' onclick=DelCompare(" + row.ItemArray[0].ToString() + @");></i>
                </div>  ";

            }
        }
        return Result;
    }
    [WebMethod]
    public string AddToCompareList(string ProductId)
    {
        string[] listid = ProductId.Split(',');
        string Result = "";
        int count = 0;
        string Xml = "<root>";
        foreach (string s in listid)
        {
            if (s.Length > 0)
                Xml += "<item><p>" + s + "</p></item>";

        }
        Xml += "</root>";
        if (Xml.Length > 14) //<root></root>
        {

            DataSet dtinfo = Portal.Product.GetProductForCompare(Xml);

            DataTable dt = dtinfo.Tables[0];




            foreach (DataRow row in dt.Rows)
            {

                Result += @"<div class='col-md-3 col-sm-3 col-xs-3 list-compare-product'>
                                <a class='div-compare-img' href='#'>
                    <img class='img-responsive-compare' src='../Upload/Image/Small/" + row.ItemArray[2].ToString() + @"' />
                </a>
                <div class='div-compare-text'>
                    <p>" + row.ItemArray[1].ToString() + @"</p>
                    <p class='c-price'>" + ((Int64)row.ItemArray[3]).ToString("N0") + " " + row.ItemArray[4].ToString() + @"</p>
                </div>
                 <a class='btn btn-info w-100' href='/Product/" + row.ItemArray[0].ToString() + "/" + row.ItemArray[1].ToString() + @"'>مشاهده و  خرید محصول</a>
               
                    <i class='product-remove fa fa-window-close' name='IdProduct' data-url='" + row.ItemArray[0].ToString() + @"' ></i>
              
               </div>";

            }
        }
        return Result;
    }



    //[WebMethod]
    //public string RemoveFromCompareList(string ProductId)
    //{

    //    string Result = "";
    //    for (int i = dtCompare.Rows.Count - 1; i >= 0; i--)
    //    {
    //        DataRow dr = dtCompare.Rows[i];
    //        if (dr["ProductId"].ToString() == ProductId)
    //            dr.Delete();
    //    }
    //    dtCompare.AcceptChanges();

    //    foreach (DataRow row in dtCompare.Rows)
    //    {
    //        Result += @"<div class='compare-list-product'>
    //                    <div class='compare-product'>
    //                    <img src = '../Upload/Image/Small/" + row.ItemArray[2].ToString() + @"' class='compare-product-image' alt=''>
    //                </div>
    //            <div class='compare-product-title'>" + row.ItemArray[1].ToString() + @"</div>
    //            <i class='product-remove fa fa-window-close' onclick=DelCompare(" + row.ItemArray[0].ToString() + @");></i>
    //            </div>  ";

    //    }
    //    return Result;
    //}






    [WebMethod(EnableSession = true)]
    public string AddToListCompare(int CategoryId, string Product)
    {
        string Result = "";
        int? UserID = null;

        if (Session["UserId"] != null && Function.GetNullString(Session["UserId"].ToString()) != string.Empty)
            UserID = Function.GetNotNullIntegerValue(Session["UserId"]);

        DataTable dt = Portal.Product.GetListProductByCategoryId(CategoryId, Product, UserID);

        foreach (DataRow row in dt.Rows)
        {
            Result += @"<div   class='col-md-4 col-sm-4 col-xs-12' >
                                       <div id='SimilarProduct'  onclick=AddTo(" + row.ItemArray[0].ToString() + @"); class='list-compare-product-modal'  data-dismiss='modal'>
                               <img class='img-responsive-compare' src='../Upload/Image/Small/" + row.ItemArray[2].ToString() + @"'>
                               <p>" + row.ItemArray[1].ToString() + @"</p>
                           </div>
                       </div>
               
             ";

        }

        return Result;
    }




    //[WebMethod]
    //public void CreateCompareList(string ProductId)
    //{

    //    string ddd = ProductId;
    //    HttpCookie myCompareCookie = null;
    //    if (HttpContext.Current.Request.Cookies["myCompareCookie"] == null)
    //    {
    //        myCompareCookie = new HttpCookie("myCompareCookie");
    //        myCompareCookie.Value = Server.UrlEncode(ProductId);
    //    }
    //    else
    //    {
    //        myCompareCookie = HttpContext.Current.Request.Cookies["myCompareCookie"];
    //        myCompareCookie.Value = Server.UrlEncode(ProductId);
    //    }
    //    // myCompareCookie.Expires = DateTime.Now.AddMonths(1);
    //    HttpContext.Current.Response.Cookies.Add(myCompareCookie);
    //    string ssf= Server.UrlDecode(myCompareCookie.Value);
    //   // HttpContext.Current.Response("Compare.aspx", true);
    //  // HttpContext.Current.Response.RedirectLocation = "";
    //    Context.Response.StatusCode = 307;
    //    Context.Response.AddHeader("Location", "~/Compare.aspx");
    //   // return null;
    //}




    [WebMethod]
    public Favorite AddFavorite(int TableId, int TableType, int UserId)
    {
        Favorite FavoriteStatus = new Favorite();
        FavoriteStatus.Access = false;
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FavoriteType" });
        if (dt.Rows[0]["Value"].ToString() == "1")//براساس کوکی
        {
            FavoriteStatus.Access = true;
            FavoriteCookie favorite = new FavoriteCookie();
            DataTable dr = null;
            if (TableType == 10)//product
                dr = Product.SelectRow(TableId);
            else if (TableType == 7)//blogpost
                dr = BlogPosts.SelectRow(TableId);
            else if (TableType == 20)//Advertisment
                dr = Advertisment.SelectAll(null, null, null, new object[] { "Id", TableId });
            else
                dr = News.SelectRow(TableId);//news



            List<String> flist = new List<String>();
            flist.Add(TableId.ToString());
            flist.Add(TableType.ToString());
            if (dr.Rows.Count > 0)
            {
                flist.Add(dr.Rows[0]["Title"].ToString());
                flist.Add(dr.Rows[0]["Image"].ToString());
            }
            flist.Add(DateTime.Now.Date.ToString());
            string newvalue = "";
            string objCartListString = string.Join(",", flist);
            HttpCookie myCookie = null;
            if (HttpContext.Current.Request.Cookies["CartCookie2"] == null)
            {
                myCookie = new HttpCookie("CartCookie2");
                //HttpContext.Current.Response.Cookies["CartCookie2"].Value = Server.UrlEncode(objCartListString);
                myCookie.Value = Server.UrlEncode(objCartListString);
            }

            else
            {
                //چک کردن برای موجود بودن در لیست
                myCookie = HttpContext.Current.Request.Cookies["CartCookie2"];
                // string objCartListString2 = Server.UrlDecode(HttpContext.Current.Request.Cookies["CartCookie2"].Value.ToString());
                string objCartListString2 = Server.UrlDecode(myCookie.Value);

                bool checkExist = false;
                string[] objCartListStringSplit = objCartListString2.Split('|');
                if (objCartListString2.Length > 0)
                {

                    // string[] objCartListStringSplit = newvalue.Split('|');

                    for (int i = 0; i < objCartListStringSplit.Length; i++)
                    {
                        string[] info = objCartListStringSplit[i].Split(',');
                        if (info[0].Length > 0)
                            if (Int32.Parse(info[0]) == TableId)
                            {
                                checkExist = true;
                                break;
                            }
                    }
                }
                //if (objCartListString2.Length > 0)
                //{


                //    foreach (string x in objCartListStringSplit)
                //    {
                //        if ((x.Length == 0) && objCartListStringSplit.Length == 1)
                //        {
                //            newvalue = Server.UrlDecode(HttpContext.Current.Request.Cookies["CartCookie2"].Value.ToString()) + "|" + objCartListString;
                //            //HttpContext.Current.Response.Cookies["CartCookie2"].Value = Server.UrlEncode(newvalue);
                //            myCookie.Value = Server.UrlEncode(newvalue);

                //        }
                //        else
                //        if (x.Contains(TableId.ToString()) && x.Length > 0)
                //        {
                //            //newvalue = Server.UrlDecode(HttpContext.Current.Request.Cookies["CartCookie2"].Value.ToString()) + "|" + objCartListString;
                //            checkExist = true;
                //            break;
                //        }
                //    }
                //}
                if (!checkExist)
                {
                    //newvalue = Server.UrlDecode(HttpContext.Current.Request.Cookies["CartCookie2"].Value.ToString()) + "|" + objCartListString;
                    if (objCartListString2.Length > 0)
                        newvalue = Server.UrlDecode(myCookie.Value) + "|" + objCartListString;
                    else
                        newvalue = objCartListString + "|";
                    //HttpContext.Current.Response.Cookies["CartCookie2"].Value = Server.UrlEncode(newvalue);
                    myCookie.Value = Server.UrlEncode(newvalue);
                }
                else
                {

                    // newvalue = Server.UrlDecode(HttpContext.Current.Request.Cookies["CartCookie2"].Value.ToString());
                    newvalue = Server.UrlDecode(myCookie.Value);

                    int index = newvalue.IndexOf(objCartListString);
                    string cleanPath = (index < 0)
                        ? newvalue
                        : newvalue.Remove((index > 0 ? index - 1 : index), (index > 0) ? (objCartListString.Length + 1) : ((objCartListStringSplit.Length > 1) ? (objCartListString.Length + 1) : objCartListString.Length));
                    // HttpContext.Current.Response.Cookies["CartCookie2"].Value = Server.UrlEncode(cleanPath);
                    myCookie.Value = Server.UrlEncode(cleanPath);
                }



            }
            myCookie.Expires = DateTime.Now.AddMonths(1);
            // HttpContext.Current.Response.Cookies["CartCookie2"].Expires = DateTime.Now.AddMonths(1);
            HttpContext.Current.Response.Cookies.Add(myCookie);




        }
        else
        {


            if (UserId != 0)
            {
                FavoriteStatus.Value = Portal.Favorite.AddFavorite(TableType, TableId, UserId);
                FavoriteStatus.Access = true;

            }
            else
            {
                FavoriteStatus.Access = false;
            }
        }

        return FavoriteStatus;
    }


    [WebMethod]
    public bool AddClass(int TableId, int TableType, int UserId)
    {
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FavoriteType" });

        if (dt.Rows.Count > 0 && dt.Rows[0]["Value"].ToString() == "1")//براساس کوکی
        {
            bool result = false;
            if (HttpContext.Current.Request.Cookies["CartCookie2"] != null && HttpContext.Current.Request.Cookies["CartCookie2"].Value.Length > 0)
            {
                string newvalue = Server.UrlDecode(HttpContext.Current.Request.Cookies["CartCookie2"].Value.ToString());
                string[] objCartListStringSplit = newvalue.Split('|');

                for (int i = 0; i < objCartListStringSplit.Length; i++)
                {
                    string[] info = objCartListStringSplit[i].Split(',');
                    if (info[0].Length > 0)
                        if (Int32.Parse(info[0]) == TableId)
                            result = true;
                }
                // int index=  = newvalue.IndexOf(objCartListString);
                //int index = newvalue.IndexOf(TableId.ToString());
                //if (index > 0)
                ///   result= true;
                //else
                // result= false;
            }
            return result;
        }
        else
        {
            return Portal.Favorite.CheckFavorite(TableType, TableId, UserId);
        }


    }

    [WebMethod]
    public bool DeleteFavorite(string objCartListString, int length)
    {
        bool result = false;
        if (objCartListString.Length > 0)
        {

            string newvalue = Server.UrlDecode(HttpContext.Current.Request.Cookies["CartCookie2"].Value.ToString());
            string[] objCartListStringSplit = newvalue.Split('|');
            //int index = 0;
            int id = 0;
            for (int i = 0; i < objCartListStringSplit.Length; i++)
            {
                string[] info = objCartListStringSplit[i].Split(',');
                if (info[0] == objCartListString)
                {
                    id = i;
                    break;
                }
            }
            int index = newvalue.IndexOf(objCartListStringSplit[id]);
            string cleanPath = "";
            if (index == 0)
                cleanPath = newvalue.Remove(index, length);
            else
                cleanPath = newvalue.Remove((index - 1), (length + 1));
            HttpContext.Current.Response.Cookies["CartCookie2"].Value = Server.UrlEncode(cleanPath);
            result = true;

        }
        return result;
    }


    [WebMethod(EnableSession = true)]
    public string GetFavorite()
    {
        string Result = "";
        int count = 0;
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FavoriteType" });
        if ((dt != null) && (dt.Rows.Count > 0))
        {
            if (dt.Rows[0]["Value"].ToString() == "1")//براساس کوکی
            {

                if (HttpContext.Current.Request.Cookies["CartCookie2"] != null)
                {
                    string objCartListString2 = Server.UrlDecode(HttpContext.Current.Request.Cookies["CartCookie2"].Value.ToString());

                    if (objCartListString2.Length > 0)
                    {
                        string[] objCartListStringSplit = objCartListString2.Split('|');

                        int i = 1;

                        foreach (string s in objCartListStringSplit)
                        {
                            string[] ss = s.Split(',');
                            if (ss[0].Length > 0)
                            {
                                count++;
                                Page p = new Page();
                                List<String> flist = new List<String>();
                                flist.Add(ss[0]);
                                flist.Add(ss[1]);
                                flist.Add(ss[2].ToString());
                                flist.Add(ss[3].ToString());
                                flist.Add(ss[4].ToString());
                                string objCartListString = string.Join(",", flist);


                                Result += @"<div class='blogBox moreBox'" + (i > 3 ? "style='display: none;'" : "") + @">
                      <div class='item'>
                      <a class='W-100' href='" + (ss[1] == "10" ? p.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(ss[2].ToString()), ProductId = ss[0] }) :
                      (ss[1] == "7") ? p.GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(ss[2].ToString()), Id = ss[0] }) :
                      (ss[1] == "20") ? p.GetRouteUrl("AdvertiseDetail", new { Name = Encrypt.EncodeText(ss[2].ToString()), AdvertiseId = ss[0] }) :
                      p.GetRouteUrl("News", new { Title = Encrypt.EncodeText(ss[2].ToString()), Id = ss[0] })) + @"'>
                        <div class='image'>
                            <img src = '" + (ss[1] != "7" ? "/Upload/Image/large/" + ss[3].ToString() :
                            "/Upload/BlogPosts/Large/" + ss[3].ToString()) + @"' style='width: 55px;vertical-align: inherit;' alt='' />
                        </div>
                        <div class='description'>
                            <i class='glyphicon glyphicon-time'></i><span style='display: inline-block;padding-right: 5px;'>اضافه شده در " + ((DateTime.Now - DateTime.Parse(ss[4])).Days.ToString() == "0" ? " امروز " : (DateTime.Now - DateTime.Parse(ss[4])).Days.ToString() + " روز پیش ") + @"  </span>
                            <span>" + ss[2].ToString() + @"</span>
                        </div>
                       </a>
                       <div id='delete-btn' class='buttons' onclick=DelFavorite(" + ss[0] + "," + objCartListString.Length + @");>
                            <span dir='rtl' class='delete-btn'></span>
                       </div>
                    </div>
             </div>";

                                i++;
                            }
                        }
                        if (count > 0)
                            Result += "@" + count.ToString();
                        else
                            Result += "<div style='padding:20px 0'>لیست علاقه مندی شما خالی می باشد </div>";

                    }
                    else
                    {
                        Result = "<div style='padding:20px 0'>لیست علاقه مندی شما خالی می باشد </div>" + "@" + count;
                    }
                }
                else
                {
                    Result = "<div style='padding:20px 0'>لیست علاقه مندی شما خالی می باشد </div>" + "@" + count;
                }
            }
            else
            {
                if (HttpContext.Current.Session["UserId"] != null)
                {
                    // int totalCount = 0;
                    DataTable dtfavorite = new DataTable();
                    dtfavorite = Portal.Favorite.SelectAll(null, null, Int32.Parse(Session["UserId"].ToString()), null);
                    int i = 1;

                    foreach (DataRow row in dtfavorite.Rows)
                    {

                        count++;
                        Page p = new Page();
                        List<String> flist = new List<String>();
                        flist.Add(row["TableId"].ToString());
                        flist.Add(row["TypeTable"].ToString());
                        flist.Add(row["Title"].ToString());
                        flist.Add(row["Image"].ToString());
                        string objCartListString = string.Join(",", flist);


                        Result += @"  <div class='blogBox moreBox'" + (i > 3 ? "style='display: none;'" : "") + @">
                       
                      <div class='item'>
                           <a class='W-100' href='" + (row["TypeTable"].ToString() == "10" ?
                           p.GetRouteUrl("ProductDetail", new { Name = Encrypt.EncodeText(row["Title"].ToString()), ProductId = row["TableId"].ToString() }) :
                           (row["TypeTable"].ToString() == "20") ? p.GetRouteUrl("AdvertiseDetail", new { Name = Encrypt.EncodeText(row["Title"].ToString()), AdvertiseId = row["TableId"].ToString() }) :
                           p.GetRouteUrl("BlogPosts", new { Title = Encrypt.EncodeText(row["Title"].ToString()), Id = row["TableId"].ToString() })) + @"'>
                        <div class='image'>
                            <img src = '" + (row["TypeTable"].ToString() != "7" ? "/Upload/Image/large/" + row["Image"].ToString() :
                            "/Upload/BlogPosts/Large/" + row["Image"].ToString()) + @"' style='width: 55px;vertical-align: inherit;' alt='' />
                        </div>
                        <div class='description'>
                            <i class='glyphicon glyphicon-time'></i><span style='display: inline-block;padding-right: 5px;'>اضافه شده در " + ((DateTime.Now - DateTime.Parse(row["CreateDate"].ToString())).Days.ToString() == "0" ? " امروز " : (DateTime.Now - DateTime.Parse(row["CreateDate"].ToString())).Days.ToString() + " روز پیش ") + @" </span>
                            <span>" + row["Title"].ToString() + @"</span>
                            
                        </div>
                                </a>
                        <div class='buttons' onclick=DelFavorite(" + row["TableId"].ToString() + "," + objCartListString.Length + @");>
                            <span dir='rtl' class='delete-btn'></span>
                        </div>
                    </div>
             </div>";

                        i++;
                        //}
                    }
                    Result += "@" + count.ToString();

                }
                else
                {
                    Result = "<div>برای مشاهده لیست علاقه مندی خود <a href='Login.aspx'>وارد</a> سایت شوید </div>" + "@" + count;

                }
            }
        }
        if (Result.Length == 0)
            Result = "<div style='padding:20px 0'>لیست علاقه مندی شما خالی می باشد </div></br>";
        return Result;

    }


    [WebMethod(EnableSession = true)]
    public UserInfo GetSession()
    {
        UserInfo info = new UserInfo();
        info.Name = "";
        if (HttpContext.Current.Session["Admin"] != null)
        {
            info.Name = "مدیریت سایت";
            info.Email = "";
        }
        else if (HttpContext.Current.Session["UserId"] != null)
        {
            string UserId = "";
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "4")//کنسرت
            {
                string[] Sessioninfo = HttpContext.Current.Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
                UserId = Sessioninfo[0];
            }
            else
                UserId = HttpContext.Current.Session["UserId"].ToString();
            DataTable dt = ShopUser.SelectRow(Int32.Parse(UserId));
            if (dt != null && dt.Rows.Count > 0)
            {
                info.Name = (dt.Rows[0]["Name"].ToString().Length > 0) ? dt.Rows[0]["Name"].ToString() + " " + dt.Rows[0]["LastName"].ToString() : dt.Rows[0]["UserName"].ToString();
                info.Email = dt.Rows[0]["Email"].ToString();
            }
        }
        return info;
    }

    [WebMethod(EnableSession = true)]
    public void LogOutSesstion()
    {
        HttpContext.Current.Session.Abandon();
    }

    [WebMethod]
    public ResponseInfo Response(int CommentId)
    {
        ResponseInfo res = new ResponseInfo();
        res.ID = 0;
        res.Name = "";
        if (CommentId > 0)
        {
            DataTable dt = Comment.SelectAllClient(new object[] { "Id", CommentId });
            if (dt.Rows.Count > 0)
            {
                res.ID = Int32.Parse(dt.Rows[0]["Id"].ToString());
                res.Name = "پاسخ به : " + dt.Rows[0]["Name"].ToString();
            }
        }
        return res;
    }
    [WebMethod]
    public void CommentSave(int CommentId, int TableId, int TypeTable, int UserId, int AdminId, string Name, string Email, string CommentText, bool IsPrivate)//
    {
        Comment.InsertRow(CommentText, TableId, TypeTable, UserId, AdminId, CommentId, Name, Email, false, IsPrivate);//
    }

    [WebMethod]
    public string GetDate(string SansDate, int minSession)
    {

        var persianDate = new PersianDateTime((DateTime)Function.ConvertToMiladi(SansDate));
        string lstDate = "";
        // string EndDate = persianDate.Year + "/" + (persianDate.Month.ToString().Length==1?"0"+ persianDate.Month.ToString(): persianDate.Month.ToString()) + "/" + (persianDate.Day.ToString().Length == 1 ? "0" + persianDate.Day.ToString() : persianDate.Day.ToString());
        if(minSession>1)
        for (int i = 0; i < minSession; i++)
        {
                var d = persianDate.AddDays(((i + 1) - 1) * 7);

                lstDate += d.Year + "/" + (d.Month.ToString().Length == 1 ? "0" + d.Month.ToString() : d.Month.ToString()) + "/" + (d.Day.ToString().Length == 1 ? "0" + d.Day.ToString() : d.Day.ToString()) + ",";
        }

        var EndReserve = persianDate.AddDays((minSession - 1) * 7);
        var result = EndReserve.Year + "/" + (EndReserve.Month.ToString().Length == 1 ? "0" + EndReserve.Month.ToString() : EndReserve.Month.ToString()) + "/" + (EndReserve.Day.ToString().Length == 1 ? "0" + EndReserve.Day.ToString() : EndReserve.Day.ToString());
        if (lstDate.Length > 0)
            result = result + "~" + lstDate;

        return result.ToString();

    }
    [WebMethod]
    public string GetCountDay(string StartDate, string EndDate)
    {

        DateTime SDate = (DateTime)Function.ConvertToMiladi(StartDate);
        DateTime EDate = (DateTime)Function.ConvertToMiladi(EndDate);
        TimeSpan difference = EDate - SDate;
        var days = difference.TotalDays + 1;
        return days.ToString();

    }

    [WebMethod]
    public string GetEndSansReserve(string CountSesstion, string EndDate,string HallSansId)
    {
        string mynumber = Regex.Replace(CountSesstion, @"\D", "");
        string  result = Hall.CheckForHallSportEndDate(new object[] { "CountSession", Int32.Parse(mynumber), "StartDate", EndDate, "HallSandId",HallSansId });
        string lstDate = "";
        var persianDate = new PersianDateTime((DateTime)Function.ConvertToMiladi(EndDate));
        if (Int32.Parse(mynumber) > 1)
            for (int i = 0; i < Int32.Parse(mynumber); i++)
            {
                var d = persianDate.AddDays(((i + 1) - 1) * 7);

                lstDate += d.Year + "/" + (d.Month.ToString().Length == 1 ? "0" + d.Month.ToString() : d.Month.ToString()) + "/" + (d.Day.ToString().Length == 1 ? "0" + d.Day.ToString() : d.Day.ToString()) + ",";
            }
        var results = "";
        if (lstDate.Length > 0 || mynumber=="1")
            results = result.ToString() + "~" + lstDate;
        //PersianDateTime persianDate = new PersianDateTime((DateTime)Function.ConvertToMiladi(EndDate));

        // var EndReserve = persianDate.AddDays((Int32.Parse(mynumber) - 1) * 7);
        //return EndReserve.Year + "/" + (EndReserve.Month.ToString().Length == 1 ? "0" + EndReserve.Month.ToString() : EndReserve.Month.ToString()) + "/" + (EndReserve.Day.ToString().Length == 1 ? "0" + EndReserve.Day.ToString() : EndReserve.Day.ToString());
        return results.ToString();
    }


    private UserControl LoadControl(Page page, string UserControlPath, params object[] constructorParameters)
    {
        List<Type> constParamTypes = new List<Type>();
        foreach (object constParam in constructorParameters)
        {
            constParamTypes.Add(constParam.GetType());
        }

        UserControl ctl = page.LoadControl("~/Module/" + UserControlPath) as UserControl;
        // Find the relevant constructor
        ConstructorInfo constructor = ctl.GetType().BaseType.GetConstructor(constParamTypes.ToArray());
        //And then call the relevant constructor
        if (constructor == null)
        {
            throw new MemberAccessException("The requested constructor was not found on : " + ctl.GetType().BaseType.ToString());
        }
        else
        {
            constructor.Invoke(ctl, constructorParameters);
        }

        // Finally return the fully initialized UC
        return ctl;
    }

    public class BoxData
    {
        public string Data { get; set; }
        public Int16 Type { get; set; }
    }

    public class HallSans
    {
        public Int32 MinSession { get; set; }
        public Int32 MaxSession { get; set; }
        public Int64 DefaultPrice { get; set; }
        public Int16 Time { get; set; }
        public string ManagerName { get; set; }
        public string PriceType { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }

    }


    [Serializable]
    public class FavoriteCookie
    {
        public string Title { get; set; }
        public Int32 Type { get; set; }
        public Int32 Id { get; set; }
    }


    public class LikeInfo
    {
        public int Up { get; set; }
        public int Down { get; set; }

    }

    public class Favorite
    {
        public bool Value { get; set; }
        public bool Access { get; set; }

    }
    public class ResponseInfo
    {
        public int ID { get; set; }
        public String Name { get; set; }

    }

    public class UserInfo
    {
        public string Name { get; set; }
        public string Email { get; set; }

    }


    [WebMethod]
    [ScriptMethod(UseHttpGet = false, ResponseFormat = ResponseFormat.Json)]
    public string HelloWorld()
    {
        JavaScriptSerializer oJavaScriptSerializer = new JavaScriptSerializer();

        return (oJavaScriptSerializer.Serialize("Hello World"));
    }
    public class ReservationInfo
    {
        public int ContractSubgroup { get; set; }
        public string Subject { get; set; }
        public int PersonType { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }

        public string NationalCode { get; set; }

        public string State { get; set; }

        public string City { get; set; }

        public string Address { get; set; }

        public string PostalCode { get; set; }

        public string Mobile { get; set; }
        public int SourceOfIncome { get; set; }//منیع درآمد
        public int HallSportInfoId { get; set; } //کد دووره

        public string StartDate { get; set; } //تاریخ شورع دوره
        public string EndDate { get; set; } //تاریخ پایان دوره
        public int HallSansId { get; set; } //کد سانس

        public int Tariff { get; set; } //تعرفه

        public decimal UnitPrice { get; set; } //مبلغ واحد
        public decimal Count { get; set; } //تعداد
        public decimal DiscountPrice { get; set; } //مبلغ تخفیف
        public string TrackingCode { get; set; }
        public string TransactionDate { get; set; }
        public decimal TransactionPrice { get; set; } //مبلغ تراکنش

        public string ReservationSystemId { get; set; } //ای دی سیستم رزرواسیون

        public string ReservationDate { get; set; } //تاریخ سیستم رزرواسیون


    }
    [WebMethod]
    public List<ReservationInfo> GetReservationInfo(string FromDate,string ToDate)
    {
        List<ReservationInfo> details = new List<ReservationInfo>();
        DataTable dt =Hall.ReservationSystemGetInfo(FromDate,ToDate,false);

        foreach (DataRow dtrow in dt.Rows)
        {
            ReservationInfo reservationinfo = new ReservationInfo();
            reservationinfo.ContractSubgroup =Int32.Parse(dtrow["TicketId"].ToString());
            reservationinfo.Subject = dtrow["Subject"].ToString();
            reservationinfo.PersonType = Int32.Parse(dtrow["PersonType"].ToString());
            reservationinfo.Name = dtrow["CustomerName"].ToString();
            reservationinfo.LastName = dtrow["CustomerLastName"].ToString();
            reservationinfo.NationalCode = dtrow["NationalCode"].ToString();
            reservationinfo.State = dtrow["Ostan"].ToString();
            reservationinfo.City = dtrow["City"].ToString();
            reservationinfo.Address = dtrow["Adress"].ToString();
            reservationinfo.PostalCode = dtrow["PostalCode"].ToString();
            reservationinfo.Mobile = dtrow["Mobile"].ToString();
            reservationinfo.SourceOfIncome =Int32.Parse(dtrow["HallId"].ToString());
            reservationinfo.HallSportInfoId =Int32.Parse(dtrow["HallSportInfoId"].ToString());
            reservationinfo.StartDate = dtrow["StartDate"].ToString();
            reservationinfo.EndDate = dtrow["EndDate"].ToString();
            reservationinfo.HallSansId =Int32.Parse(dtrow["HallSansId"].ToString());
            reservationinfo.Tariff = Int32.Parse(dtrow["ChairTypeId"].ToString());
            reservationinfo.UnitPrice =decimal.Parse( dtrow["UnitAmout"].ToString());
            reservationinfo.Count = decimal.Parse(dtrow["ChairCount"].ToString());
            reservationinfo.DiscountPrice =decimal.Parse(dtrow["DiscountAmount"].ToString());
            reservationinfo.TrackingCode = dtrow["TrackingBank"].ToString();
            reservationinfo.TransactionDate = dtrow["TransactionDate"].ToString();
            reservationinfo.TransactionPrice=decimal.Parse( dtrow["TransactionAmount"].ToString());
            reservationinfo.ReservationSystemId = dtrow["TicketId"].ToString();
            reservationinfo.ReservationDate = dtrow["RegistrationDate"].ToString();
            details.Add(reservationinfo);

        }

        return details;
    }
    [WebMethod]
    public  void SaveSocialReport(string Type, int ProducerId, int ProductId,string LinkAddress)
    {
        string Ip= Get_User_Ip();
        NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
        string macAddress=nics[0].GetPhysicalAddress().ToString();
        SocialReport.InsertRow(new object[] { "Type",Type, "ProducerId",ProducerId, "ProductId",ProductId, "LinkAddress",LinkAddress, "Ip",Ip, "MacAddress",macAddress });
        
    }
}





