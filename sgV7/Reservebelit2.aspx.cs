using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;
using System.Collections;
using System.Xml;

public partial class Reservebelit2 : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null && Request["mod"] != null)
        {
            Response.Redirect("~/Admin/Login.aspx", false);
        }
        if ((Request.QueryString["edId"] == null) || (Request.QueryString["Hallid"] == null) || (Request.QueryString["eId"] == null))
            Response.Redirect("ConcertIndex.aspx");
       
           
        // ScriptManager.RegisterStartupScript(UpdatePanel, UpdatePanel.GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}','{4}')", Request.QueryString["eId"], Request.QueryString["edId"], Request.QueryString["edId"], Request.QueryString["Hallid"], Request.QueryString["edId"]), true);
        //string query_string = Request.QueryString["edId"].ToString() + "~" + Request.QueryString["Hallid"].ToString() + Request.QueryString["eId"].ToString();

        //// Only store the query string in Session if there is nothing in Session for it
        //if (null == Session["GUID"])
        //{
        //    Session["GUID"] = query_string;
        //}

     
        //// Always check to see if the query string value matches what is in Session
        //string GUID = "";
        //try
        //{
        //    GUID = Session["GUID"].ToString();
        //}
        //catch (Exception)
        //{
        //    //Session.Abandon();
        //    Session.Remove("GUID");
        //    Response.Redirect("ConcertIndex.aspx");
        //    return;
        //}

        //if (GUID.Equals(Request.QueryString["edId"].ToString() + "~" + Request.QueryString["Hallid"].ToString() + Request.QueryString["eId"].ToString()) == false)
        //{
        //    //Session.Abandon();
        //    Session.Remove("GUID");
        //    Response.Redirect("ConcertIndex.aspx");
        //}
        if (!IsPostBack)
        {
         
            // جایگاههای مربوط ب این سانس را میاورد
            #region timePosition

            hfedId.Value = Request.QueryString["edId"].ToString();
            hfHallId.Value = Request.QueryString["Hallid"].ToString();
            hfeId.Value = Request.QueryString["eId"].ToString();
            ShowHallMap(hfedId.Value, hfHallId.Value, hfeId.Value);//اگر برای سالن نقشه تعریف شده باشد


            //---------------------پیدا کردن لیست و تعداد جایگاه ها----------------
            DataTable dt = Block.SelectAll(null, null, new object[] { "HallId", hfHallId.Value });
            if (dt != null)
            {

                //-------------------اگر تعداد جایگاه های یک سالن زیاد باشد ابتدا لیست جایگاه هاو لیست قیمت های هر جایگاه را می آورد
                if (dt.Rows.Count > 1)
                {
                    pnlPosition.Visible = true;
                    pnlShowPosition.Visible = false;
                    //------------------لیست جایگاه هاو لیست قیمت های هر جایگاه---------------
                 //   DataTable dtBlockTypeChair = EventDayBlock.GetListChairType(null, null, new object[] { "Id", hfedId.Value });
                    //--------------------نمایش لیست قیمت ها
                    //grdPrice.DataSource = dtBlockTypeChair;
                    //grdPrice.DataBind();
                    //----------------------نمایش لیست جایگاه ها-------------------------

                    //DataView dView = new DataView(dt);
                    //dView.Sort = "PositionOrder ASC";
                    //dt = dView.ToTable();

                    //repPosition.DataSource = dt;
                    //repPosition.DataBind();
                }
                //else //------------------------اگر سالن یک جایگاه داشته باشد به صفحه ای میرود که صندلی های جایگاه را نشان می دهد----------
                //    if (dt.Rows.Count == 1)
                //    {
                //        //-------------------------آیدی جایگاه و آیدی زمان اجرا فرستاده می شود
                //        if (Session["AdminReserv"] != null || Request["mod"] != null)
                //        {
                //            ScriptManager.RegisterStartupScript(UpdatePanel, UpdatePanel.GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}')", dt.Rows[0]["Id"].ToString(), Request.QueryString["CId"], Request.QueryString["Tid"], Request.QueryString["Hid"] + "&mod=1"), true);
                //        }
                //        else
                //            ScriptManager.RegisterStartupScript(UpdatePanel, UpdatePanel.GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}')", dt.Rows[0]["Id"].ToString(), Request.QueryString["CId"], Request.QueryString["Tid"], Request.QueryString["Hid"]), true);

                //        // Response.Redirect("ShowChair.aspx?Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["Id"] + "&TId=" + btn.CommandArgument + "&Hid=" + Request.QueryString["Hid"]);
                //    }
            }
            else
            {
                //-------------------آیدی زمان اجرا فرستاده می شود-----------

                if (Session["AdminReserv"] != null && Request["mod"] != null)
                {
                    Response.Redirect("Reservebelit.aspx?TId=" + Request.QueryString["Tid"] + "&Hid" + Request.QueryString["Hid"] + "&Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["CId"] + "&mod=1");
                }
                else
                    Response.Redirect("Reservebelit.aspx?TId=" + Request.QueryString["Tid"] + "&Hid" + Request.QueryString["Hid"] + "&Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["CId"]);

            }

            #endregion timePosition




            ////----------------------اگر در صفحه نمایش صندلی ها صندلی خاصی را رزرو کرده بود در اینجا نشان می دهد-----------
            ////-----------------------اول در دیتابیس چک می شود که هر صندلی هنوز رزرو است یا نه بعد از 20 دقیقه از رزرو در میآید---------------------

            //Reserve.ReserveCheak(Convert.ToInt32(Request.QueryString["Id"]));

            if (Request.QueryString["bId"] != null)
            { // string.Format("OpenShowChair('{0}','{1}','{2}','{3}','{4}')", Request.QueryString["eId"], Request.QueryString["edId"], Request.QueryString["edId"], Request.QueryString["Hallid"], Request.QueryString["edId"])
            //    //  ScriptManager.RegisterStartupScript(this, GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}','{4}');", Request.QueryString["bId"], Request.QueryString["eId"], Request.QueryString["edId"], Request.QueryString["Hallid"], "ss"), true);
            //       return;
              //  ScriptManager.RegisterStartupScript(UpdatePanel, UpdatePanel.GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}','{4}');", Request.QueryString["bId"], Request.QueryString["eId"], Request.QueryString["edId"], Request.QueryString["Hallid"], "ss"), true);
                //Response.Write("<script>" + string.Format("OpenShowChair('{0}','{1}','{2}','{3}','{4}');", Request.QueryString["bId"], Request.QueryString["eId"], Request.QueryString["edId"], Request.QueryString["Hallid"], "ss") + "</script>");
                //ScriptManager.RegisterStartupScript(UpdatePanel, UpdatePanel.GetType(), "aa", "OpenShowChair2();", true);

                //ScriptManager.RegisterStartupScript(this, typeof(Page), "Testing", "OpenShowChair2();", true);
                ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:OpenShowChair2(); ", true);
            }

            
           // ScriptManager.RegisterStartupScript(this, GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}','{4}');", Request.QueryString["bId"], Request.QueryString["eId"], Request.QueryString["edId"], Request.QueryString["Hallid"], "ss"), true);
 


        }
      
    }

    //protected void btnReserve_Click(object sender, EventArgs e)
    //{
    //    Button btn = (Button)sender;
    //    RepeaterItem ritem = (RepeaterItem)btn.NamingContainer;
    //    hfTimeId.Value = btn.CommandArgument;
    //    hfTimeId.Value = btn.CommandArgument;
    //    hfTimeId.Value = btn.CommandArgument;

    //    //---------------------پیدا کردن لیست و تعداد جایگاه ها----------------
    //    DataTable dt = Position.SelectHall(Convert.ToInt32(Request.QueryString["Hid"]));
    //    if (dt != null)
    //    {
    //        //-------------------اگر تعداد جایگاه های یک سالن زیاد باشد ابتدا لیست جایگاه هاو لیست قیمت های هر جایگاه را می آورد
    //        if (dt.Rows.Count > 1)
    //        {
    //            pnlPosition.Visible = true;
    //            pnlShowPosition.Visible = false;
    //            //------------------لیست جایگاه هاو لیست قیمت های هر جایگاه---------------
    //            DataTable dtPricePosition = PriceChair.SelectAllChairPricePosition(Convert.ToInt32(Request.QueryString["Id"]));
    //            //--------------------نمایش لیست قیمت ها
    //            grdPrice.DataSource = dtPricePosition;
    //            grdPrice.DataBind();
    //            //----------------------نمایش لیست جایگاه ها-------------------------
    //            repPosition.DataSource = dt;
    //            repPosition.DataBind();
    //        }
    //        else
    //            //------------------------اگر سالن یک جایگاه داشته باشد به صفحه ای میرود که صندلی های جایگاه را نشان می دهد----------
    //            if (dt.Rows.Count == 1)
    //            {
    //                pnlShowPosition.Visible = true;
    //                pnlPosition.Visible = false;
    //                //-------------------------آیدی جایگاه و آیدی زمان اجرا فرستاده می شود
    //                ScriptManager.RegisterClientScriptBlock(UpdatePanel, UpdatePanel.GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}')", dt.Rows[0]["Id"].ToString(), Request.QueryString["Id"], btn.CommandArgument, Request.QueryString["Hid"]), true);

    //               // Response.Redirect("ShowChair.aspx?Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["Id"] + "&TId=" + btn.CommandArgument + "&Hid=" + Request.QueryString["Hid"]);
    //            }
    //    }

    //    else
    //    {//-------------------آیدی زمان اجرا فرستاده می شود-----------
    //        Response.Redirect("Reservebelit.aspx?TId=" + btn.CommandArgument + "&Hid" + Request.QueryString["Hid"] + "&Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["Id"]);
    //    }
    //}

    protected void btnShowPosition_Click(object sender, EventArgs e)
    {
        LinkButton linkbtn = (LinkButton)sender;
        //------------Id=آیدی جایگاه
        //------------cId=آیدی کنسرت
        //------------TId=آیدی زمان اجرا
        // ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}')", linkbtn.CommandArgument, Request.QueryString["Id"], hfTimeId.Value, Request.QueryString["Hid"]), true);

        //ScriptManager.RegisterClientScriptBlock(UpdatePanel, UpdatePanel.GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}')", linkbtn.CommandArgument, Request.QueryString["Id"], hfTimeId.Value, Request.QueryString["Hid"] + "&mod=1"), true);

        //  Response.Redirect("ShowChair.aspx?Id=" + linkbtn.CommandArgument + "&CId=" + Request.QueryString["Id"] + "&TId=" + hfTimeId.Value + "&Hid=" + Request.QueryString["Hid"]);
    }

    //protected void repTimes_RowCommand(object sender, RepeaterCommandEventArgs e)
    //{
    //   // Button btn = (Button)sender;
    //    //RepeaterItem ritem = (RepeaterItem)btn.NamingContainer;
    //    hfTimeId.Value = e.CommandArgument.ToString();
    //    hfHId.Value = Request.QueryString["Hid"].ToString();//--------------ب خاطر اینکه جایگاهها لینک شد ایندو مقدار لازمه
    //    hfId.Value = Request.QueryString["Id"].ToString();

    //    //---------------------پیدا کردن لیست و تعداد جایگاه ها----------------
    //    DataTable dt = Position.SelectHallInfo(Convert.ToInt32(Request.QueryString["Hid"]), Convert.ToInt32(hfTimeId.Value), Convert.ToInt32(hfId.Value));
    //    if (dt != null)
    //    {

    //        //-------------------اگر تعداد جایگاه های یک سالن زیاد باشد ابتدا لیست جایگاه هاو لیست قیمت های هر جایگاه را می آورد
    //        if (dt.Rows.Count > 1)
    //        {
    //             if (Session["AdminReserv"] != null && Request["mod"] != null)
    //        {
    //            Response.Redirect("Reservebelit.aspx?TId=" + e.CommandArgument + "&Hid" + Request.QueryString["Hid"] + "&Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["Id"] + "&mod=1");
    //        }
    //        else
    //            Response.Redirect("Reservebelit.aspx?TId=" + e.CommandArgument + "&Hid" + Request.QueryString["Hid"] + "&Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["Id"] );

    //        }
    //        else //------------------------اگر سالن یک جایگاه داشته باشد به صفحه ای میرود که صندلی های جایگاه را نشان می دهد----------
    //            if (dt.Rows.Count == 1)
    //            {
    //                pnlShowPosition.Visible = true;
    //                pnlPosition.Visible = false;
    //                //-------------------------آیدی جایگاه و آیدی زمان اجرا فرستاده می شود
    //                if (Session["AdminReserv"] != null || Request["mod"] != null)
    //                {
    //                    ScriptManager.RegisterStartupScript(UpdatePanel, UpdatePanel.GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}')", dt.Rows[0]["Id"].ToString(), Request.QueryString["Id"], e.CommandArgument, Request.QueryString["Hid"]+"&mod=1"), true);
    //                }
    //                else
    //                    ScriptManager.RegisterStartupScript(UpdatePanel, UpdatePanel.GetType(), "aa", string.Format("OpenShowChair('{0}','{1}','{2}','{3}')", dt.Rows[0]["Id"].ToString(), Request.QueryString["Id"], e.CommandArgument, Request.QueryString["Hid"]), true);

    //                // Response.Redirect("ShowChair.aspx?Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["Id"] + "&TId=" + btn.CommandArgument + "&Hid=" + Request.QueryString["Hid"]);
    //            }
    //    }
    //    else
    //    {
    //        //-------------------آیدی زمان اجرا فرستاده می شود-----------

    //        if (Session["AdminReserv"] != null && Request["mod"] != null)
    //        {
    //            Response.Redirect("Reservebelit.aspx?TId=" + e.CommandArgument + "&Hid" + Request.QueryString["Hid"] + "&Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["Id"] + "&mod=1");
    //        }
    //        else
    //            Response.Redirect("Reservebelit.aspx?TId=" + e.CommandArgument + "&Hid" + Request.QueryString["Hid"] + "&Id=" + dt.Rows[0]["Id"].ToString() + "&CId=" + Request.QueryString["Id"] );

    //    }

    //}
    protected void repPosition_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        //{
        //    Image ImgPosition = e.Item.FindControl("ImgPosition") as Image;
        //    HiddenField hfposition = e.Item.FindControl("hfposition") as HiddenField;
        //    HiddenField hfpositionNam = e.Item.FindControl("hfpositionNam") as HiddenField;
        //    HiddenField hfFreeCount = e.Item.FindControl("hfFreeCount") as HiddenField;

        //    ImgPosition.ToolTip = hfposition.Value + Environment.NewLine + "جایگاه :" + hfpositionNam.Value + Environment.NewLine;
        //   // + "تعداد صندلی آزاد :" + hfFreeCount.Value;
        //    //تعداد صندلی آزاد بدون بلاک شده ها حساب شده و فقط از دید کاربر است.
        //}
    }

    protected void ShowHallMap(string edId, string HallId, string eId)
    {
        DataTable dt = Hall.SelectRow(Convert.ToInt32(HallId));
        string HallName = dt.Rows[0]["Name"].ToString();
        XmlDocument doc = new XmlDocument();
        if (dt.Rows[0]["HallImageMap"].ToString() != "")
        {
            doc.LoadXml(dt.Rows[0]["HallImageMap"].ToString());
            XmlNodeList itemNodesimg = doc.SelectNodes("//root/item/Img");
            string img = itemNodesimg[0].FirstChild.Value;
            imgHallMapImage.ImageUrl = "~/Upload/Concert/HallMap/" + img;
            literalArea.Text = "<map id=\"map34\"  name=\"map34\">";
            XmlNodeList itemNodes = doc.SelectNodes("//root/item/Pr/d");
            string Shap = "";

            foreach (XmlNode itemNode in itemNodes)
            {
                XmlNode BlockNameNode = itemNode.SelectSingleNode("BlockName");
                XmlNode BlockIdNode = itemNode.SelectSingleNode("BlockId");
                XmlNode ShapeNode = itemNode.SelectSingleNode("Shape");
                XmlNode CoordNode = itemNode.SelectSingleNode("Coord");
                if (ShapeNode.FirstChild.Value == "0")
                    Shap = "poly";
                else if (ShapeNode.FirstChild.Value == "1")
                    Shap = "rect";
                else
                    Shap = "circle";
                literalArea.Text += "<area  shape=\"" + Shap + "\" coords=\"" + CoordNode.FirstChild.Value + "\" href=\"\"  ";
                DataTable dtEventBlocks = EventDayBlock.SelectRow(Int32.Parse(edId), Int32.Parse(BlockIdNode.FirstChild.Value.ToString()));
                if (dtEventBlocks.Rows.Count > 0)
                {
                    if (Convert.ToBoolean(dtEventBlocks.Rows[0]["Enable"].ToString()))
                        literalArea.Text += " onclick=\"return  OpenShowChair('" + BlockIdNode.FirstChild.Value + "','" + eId + "','" + edId + "','" + HallId + "','" + HallName + "')\" title=\"" + BlockNameNode.FirstChild.Value+ "\" ";
                    else
                        literalArea.Text += Server.HtmlDecode("onclick=\"return  false\" title=\"" + BlockNameNode.FirstChild.Value + "\r\n" + " موجود نیست" + "\" ");
                }
                else
                    literalArea.Text += "onclick=\"return  false\" title=\"" + BlockNameNode.FirstChild.Value + "\r\n" + " موجود نیست" + "\" ";
                literalArea.Text += "/>";

            }
            literalArea.Text += "</map>";
        }
        //else
        // {
        DataTable dtAllBlock = Block.SelectAll(null, null, new object[] { "HallId", hfHallId.Value, "edId", hfedId.Value });
        repPosition.DataSource = dtAllBlock;
        repPosition.DataBind();

        //}

    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        string url = string.Format("OpenShowChair('{0}','{1}','{2}','{3}')",6,7,40,2,"" );
             ScriptManager.RegisterStartupScript(this,this.GetType(), "popUp", url, true);
    }
}