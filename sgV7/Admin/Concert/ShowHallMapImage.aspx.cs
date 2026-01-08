using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Admin_Concert_ShowHallMapImage : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Login.aspx");
           
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Header.DataBind();
        if (!IsPostBack)
            btnBack.PostBackUrl = "~/Admin/Concert/HallManage.aspx?PageIndex=" + Request.QueryString["PageIndex"];
        ShowHallMap();
    }
    public string CssName { get; set; }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        DataTable dtcss = Portal.TbPublic.SelectAll(null, null, null, null, "ReserveBlitCss", true);
        if (dtcss.Rows.Count > 0)
            CssName = dtcss.Rows[0]["Name"].ToString();
        else
            CssName = "Chair.css";
        Page.Header.DataBind();
    }
    protected void ShowHallMap()
    {  
        DataSet dt = EventDayBlock.SelectRowBlockForHallMap(Convert.ToInt32(Request.QueryString["Id"]));

        DataTable dtImageMap = dt.Tables[0];

        DataTable dtBlock = dt.Tables[1];

        if (dtImageMap.Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty(dtImageMap.Rows[0]["HallImageMap"].ToString()))
            {
                imgHallMapImage.Visible = true;

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(dtImageMap.Rows[0]["HallImageMap"].ToString());

                XmlNodeList itemNodesimg = doc.SelectNodes("//root/item/Img");
                string img = itemNodesimg[0].FirstChild.Value;
                imgHallMapImage.ImageUrl = "~/Upload/Concert/HallMap/" + img;
                literalArea.Text = "<map id=\"imagemap1\"  name=\"imagemap1\">";
                XmlNodeList itemNodes = doc.SelectNodes("//root/item/Pr/d");
                string Shap = "";

                foreach (XmlNode itemNode in itemNodes)
                {
                    XmlNode BlockIdNode = itemNode.SelectSingleNode("BlockId");
                    XmlNode ShapeNode = itemNode.SelectSingleNode("Shape");
                    XmlNode CoordNode = itemNode.SelectSingleNode("Coord");

                    DataRow[] dr = dtBlock.Select("BlockId=" + BlockIdNode.FirstChild.Value);



                    if (ShapeNode.FirstChild.Value == "0")
                        Shap = "poly";
                    else if (ShapeNode.FirstChild.Value == "1")
                        Shap = "rect";
                    else
                        Shap = "circle";
                    literalArea.Text += "<area  class=\"point\"   shape=\"" + Shap + "\" coords=\"" + CoordNode.FirstChild.Value + "\"  ";
                    if (dr.Length > 0)
                    {

                        string Nameblock = dr[0].ItemArray[0].ToString() + "(" + dr[0].ItemArray[1].ToString() + ")";
                        literalArea.Text += " data-toggle=\"modal\" data-target=\"#myModal\" onclick=\" GetRecords(" + BlockIdNode.FirstChild.Value + ")\" title=\"" + Nameblock + "\r\n" + "" + "\" ";

                    }

                    literalArea.Text += "/>";

                }
                literalArea.Text += "</map>";
            }
            else
            {
                string im = "";
                foreach (DataRow item in dtBlock.Rows)
                {

                    string Nameblock = item["BlockName"] + "(" + item["Position"] + ")";
                    im = " <img  data-toggle=\"modal\" data-target=\"#myModal\" onclick=\"GetRecords(" + item["BlockId"] + "," + "" + ",this)\"   title=\"" + Nameblock + "\r\n" + "" + "\" alt=\"" + Nameblock + "\r\n" + "" + " \" src=\"  " + "/Upload/Concert/Block/" + item["BlockImage"] + "\" />";
                    literalArea.Text += im;

                }

            }
        }
    }

    public bool GetLanguage()
    {
        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
        if (currentCulture.Name == "fa-IR")
            return true;
        else
            return false;
    }

    [WebMethod(EnableSession = true)]
    public static InfoChair TS0001(int Id)
    {

        DataSet dts = null;
        dts = Chair.GetChairListForBlockWithOutEvent(Id);
        InfoChair infoch = new InfoChair();
        if (dts.Tables.Count > 0)
        {
            DataTable distinctValues = dts.Tables[0];

            DataTable dtChair = dts.Tables[1];

            DataTable dtBlock = dts.Tables[2];

            List<Radif> lradif = new List<Radif>();
            DataTable DtData = Block.SelectRow(Id);
            if (DtData.Rows.Count > 0)
            {
                for (int i = 0; i < distinctValues.Rows.Count; i++)
                {
                    Radif rf = new Radif();
                    rf.Name = distinctValues.Rows[i]["RowCaption"].ToString();

                    rf.Chair = new List<Chair>();
                    DataRow[] dr = null;

                    if (DtData.Rows[0]["Direction"].ToString() == "42")//rtl
                    {
                        dr = dtChair.Select("ChairHallID=" + distinctValues.Rows[i]["ChairHallID"].ToString());

                    }
                    else
                        dr = dtChair.Select("ChairHallID=" + distinctValues.Rows[i]["ChairHallID"].ToString(), "ChairID desc");


                    for (int j = 0; j < dr.Length; j++)
                    {
                        Chair ch = new Chair();
                        ch.Discount = 0;
                        if (Function.GetNotNullBooleanValue(dr[j].ItemArray[8].ToString()))
                        {
                            ch.ClassName = "ChairNoExist";
                            ch.NoExist = true;
                        }
                        else
                        {
                            ch.NoExist = false;
                            ch.ChairHallID = Convert.ToInt32(distinctValues.Rows[i]["ChairHallID"].ToString());
                            ch.ChairID = Convert.ToInt32(dr[j].ItemArray[5].ToString());
                            ch.ChairInRadif = dr[j].ItemArray[7].ToString();
                            ch.Radif = dr[j].ItemArray[6].ToString();
                            ch.ClassName = "chairGreen";

                        }

                        rf.Chair.Add(ch);

                    }


                    lradif.Add(rf);

                }

                infoch.ShowChairInfo = new List<Radif>();
                infoch.ShowChairInfo = lradif;
            }
        }
        return infoch;
    }
    public class Radif
    {
        public string Name { get; set; }//عنوان ردیف //RowCaption in ChairHall

        public List<Chair> Chair { get; set; }

    }


    public class InfoChair
    {

        public List<Radif> ShowChairInfo { get; set; }


    }
}