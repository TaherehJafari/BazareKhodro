using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Module_Concert_Pool : System.Web.UI.UserControl
{
    private static DataSet ds = null;


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            int Id = EventId;
            //ImageBanerConcert.FkId = Id;
            //ImageBanerConcert.DataBind();

            if (!IsPostBack)
            {
                ds = Event.SelectForCinema(EventId);
                RpPlace.DataSource = ds.Tables[0];
                RpPlace.DataBind();
                lblDes.Text = ds.Tables[4].Rows[0]["EventDes"].ToString();
                string hallId = ds.Tables[0].Rows[0]["HallId"].ToString();
                literalHallMap.Text = ds.Tables[0].Rows[0]["HallMap"].ToString();
                Module_GallerySlidPool Module_GallerySlid = (Module_GallerySlidPool)Page.LoadControl("~/Module/GallerySlidPool.ascx");
                Module_GallerySlid.HallId = Int32.Parse(hallId);
                Module_GallerySlid.PositionId = 40;
                Module_GallerySlid.DataBind();
                plcGallery.Controls.Add(Module_GallerySlid);

                //DataTable dt= Portal.Image.SelectAllClient(56, EventId, 8, null, null);
                //if (dt.Rows.Count > 0)
                //{
                //    divCinemaGallery.Visible = true;
                //    rpImage.DataSource = dt;
                //    rpImage.DataBind();
                //}
                //else
                //    divCinemaGallery.Visible = false;
            }

        }
        catch(Exception ex)
        {

        }
    }
    public int EventId { get; set; }

    protected void RpPlace_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        Repeater RpDate = (Repeater)e.Item.FindControl("RpDate");
        Label lblPlaceId= (Label)e.Item.FindControl("lblPlaceId");
       
        //DataRow[] results = dtinfo.Select("PlacedId ="+lblPlaceId.Text);
        //DataTable dt1 = new DataTable();
        //dt1.Columns.Add("EventDayDate", typeof(DateTime));
        //dt1.Columns.Add("PlacedId", typeof(int));
        //foreach (DataRow dr in results)
        //{
        //    dt1.Rows.Add(dr[0], dr[1]);
        //}
        //RpDate.DataSource = dt1;
        //RpDate.DataBind();
        Repeater RpCategory = (Repeater)e.Item.FindControl("RpCategory");
        DataTable dtCategory = ds.Tables[3];


        //Label lblPlaceId = (Label)e.Item.FindControl("lblPlaceId");
        //Label lblDate = (Label)e.Item.FindControl("lblDate");
        DataTable dtinfo = ds.Tables[2];
        System.Web.UI.WebControls.Image ImgSoldOut = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgSoldOut");
        if (dtCategory.Rows.Count == 0)
        {

            Repeater RpSans = (Repeater)e.Item.FindControl("RpSans");

            RpSans.Visible = true;
            DataTable st = dtinfo.Clone();
            DataRow[] results = dtinfo.Select("PlacedId =" + lblPlaceId.Text );
            st = GetDataTable(results, st);
            RpSans.DataSource = st;
            RpSans.DataBind();
            foreach (RepeaterItem item in RpSans.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(st.Rows[item.ItemIndex]["Price"].ToString());

                    XmlNodeList nodes =
                     xmlDoc.SelectNodes("root/item");
                    Repeater rp = (Repeater)item.FindControl("RpPrice");
                    rp.DataSource = nodes;
                    rp.DataBind();
                }
            }

        }
        else
        {

            RpCategory.DataSource = dtCategory;
            RpCategory.DataBind();

            foreach (RepeaterItem itemEquipment in RpCategory.Items)
            {
                Repeater RpSans = new Repeater();
                HiddenField hiddenField = (HiddenField)itemEquipment.FindControl("hfValueValue");

                DataTable st = dtinfo.Clone();
                DataRow[] results = dtinfo.Select("PlacedId =" + lblPlaceId.Text + " and CategoryId=" + hiddenField.Value);
                if (results.Count() != 0)
                {
                    RpCategory.Visible = true;
                    RpSans = (Repeater)itemEquipment.FindControl("RpSans");
                    st = GetDataTable(results, st);
                    RpSans.DataSource = st;
                    RpSans.DataBind();
                }
                else
                {

                    itemEquipment.Visible = false;
                    RpSans = (Repeater)itemEquipment.FindControl("RpSans");
                    RpSans.Visible = true;
                    results = dtinfo.Select("PlacedId =" + lblPlaceId.Text + "and  CategoryId is null");
                    st = GetDataTable(results, st);
                    RpSans.DataSource = st;
                    RpSans.DataBind();
                }


                foreach (RepeaterItem item in RpSans.Items)
                {
                    if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                    {
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml(st.Rows[item.ItemIndex]["Price"].ToString());

                        XmlNodeList nodes = xmlDoc.SelectNodes("root/item");
                        Repeater rp = (Repeater)item.FindControl("RpPrice");
                        rp.DataSource = nodes;
                        rp.DataBind();
                    }
                }

            }

        }



    }

    public DataTable GetTableNames(XmlDocument Docs)
    {
        try
        {
            
            XmlElement root = Docs.DocumentElement;
            DataTable dt = new DataTable();
            dt.Columns.Add("ChairTypeId");
            dt.Columns.Add("chairPrice");
            dt.Columns.Add("ChairTypeName");
            dt.Columns.Add("AmountType");
            dt.Columns.Add("PriceType");
            XmlNodeList nodes = root.SelectNodes("//root/item");
            foreach (XmlNode node in nodes)
            {
                DataRow row = dt.Rows.Add();
                foreach (XmlAttribute att in node.Attributes)
                {
                    row[att.Name] = att.Value;


                    //if (att.Name== "ChairTypeId")

                    //DataColumn dtCol = new DataColumn();
                    //dtCol.ColumnName = att.Name;
                    //dt.Columns.Add(dtCol);
                }
                //dt.Rows.Add(node["ChairTypeId"].InnerText.ToString(),
                //            node["chairPrice"].InnerText.ToString(),
                //            node["PriceType"].InnerText.ToString()
                //           );
            }
            return dt;
        }
        catch (Exception es)
        {
            throw es;
        }
    }




    private DataTable GetDataTable(DataRow[] Dr, DataTable Dt)
    {


        foreach (DataRow thisRow in Dr)
        {
            Dt.Rows.Add(thisRow.ItemArray);
        }
        Dt.AcceptChanges();
        return Dt;
    }

    protected string GetDateInfo(string date,bool GetDayName,bool GetDay,bool GetMouth)
    {

        DateTime d = Convert.ToDateTime(date);
        if(GetDayName)
        return d.ToString("dddd");
        else if(GetDay)
        return d.ToString("dd");
        else
            return d.ToString("MMM");

    }

    protected void RpDate_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        Repeater RpCategory = (Repeater)e.Item.FindControl("RpCategory");
        DataTable dtCategory = ds.Tables[3];


        Label lblPlaceId = (Label)e.Item.FindControl("lblPlaceId");
        Label lblDate = (Label)e.Item.FindControl("lblDate");
        DataTable dtinfo = ds.Tables[2];
        System.Web.UI.WebControls.Image ImgSoldOut = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImgSoldOut");
        if (dtCategory.Rows.Count == 0)
        {
    
            Repeater RpSans = (Repeater)e.Item.FindControl("RpSans");

            RpSans.Visible = true;
            DataTable st = dtinfo.Clone();
            DataRow[] results = dtinfo.Select("PlacedId =" + lblPlaceId.Text + "and EventDayDate='" + lblDate.Text + "'");
            st = GetDataTable(results, st);
            RpSans.DataSource = st;
            RpSans.DataBind();
            foreach (RepeaterItem item in RpSans.Items)
            {
                if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(st.Rows[item.ItemIndex]["Price"].ToString());

                    XmlNodeList nodes =
                     xmlDoc.SelectNodes("root/item");
                    Repeater rp = (Repeater)item.FindControl("RpPrice");
                    rp.DataSource = nodes;
                    rp.DataBind();
                }
            }

        }
        else
        {

            RpCategory.DataSource = dtCategory;
            RpCategory.DataBind();
       
            foreach (RepeaterItem itemEquipment in RpCategory.Items)
            {
                Repeater RpSans = new Repeater();
               HiddenField hiddenField = (HiddenField)itemEquipment.FindControl("hfValueValue");
             
                DataTable st = dtinfo.Clone();
                DataRow[] results = dtinfo.Select("PlacedId =" + lblPlaceId.Text + "and EventDayDate='" + lblDate.Text + "'"+ " and CategoryId="+ hiddenField.Value);
                if (results.Count() != 0)
                {
                    RpCategory.Visible = true;
                    RpSans = (Repeater)itemEquipment.FindControl("RpSans");
                    st = GetDataTable(results, st);
                    RpSans.DataSource = st;
                    RpSans.DataBind();
                }
                else
                {

                    itemEquipment.Visible = false;
                     RpSans = (Repeater)e.Item.FindControl("RpSans");
                    RpSans.Visible = true;
                 results = dtinfo.Select("PlacedId =" + lblPlaceId.Text + "and EventDayDate='" + lblDate.Text + "'" + " and CategoryId is null");
                    st = GetDataTable(results, st);
                    RpSans.DataSource = st;
                    RpSans.DataBind();
                }


                foreach (RepeaterItem item in RpSans.Items)
                {
                    if (item.ItemType == ListItemType.Item || item.ItemType == ListItemType.AlternatingItem)
                    {
                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml(st.Rows[item.ItemIndex]["Price"].ToString());

                        XmlNodeList nodes =
                         xmlDoc.SelectNodes("root/item");
                        Repeater rp = (Repeater)item.FindControl("RpPrice");
                        rp.DataSource = nodes;
                        rp.DataBind();
                    }
                }

            }

        }

        //   Repeater RpSans = (Repeater)e.Item.FindControl("RpSans");




        //DataTable dt1 = new DataTable();
        //dt1.Columns.Add("EventDayId", typeof(int));
        //dt1.Columns.Add("EventDayDate", typeof(DateTime));
        //dt1.Columns.Add("EventDayStartTime", typeof(string));
        //dt1.Columns.Add("HallId", typeof(int));
        //dt1.Columns.Add("PlacecId", typeof(int));
        //dt1.Columns.Add("HallName", typeof(string));
        //dt1.Columns.Add("Price", typeof(string));
        //dt1.Columns.Add("IsSoldOut", typeof(bool));
        //dt1.Columns.Add("IsActive", typeof(bool));
        //dt1.Columns.Add("EventId", typeof(int));

        //foreach (DataRow dr in results)
        //{
        //    dt1.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4], dr[5], dr[6],dr[7],dr[8], dr[9]);
        //}
        //RpSans.DataSource = dt1;
        //RpSans.DataBind();









    }





    protected void RpPrice_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {
            PlaceHolder plcDiscount = (PlaceHolder)e.Item.FindControl("plcDiscount");


            if (((System.Xml.XmlNode)e.Item.DataItem).Attributes["AmountType"].Value != "0")
            {
                plcDiscount.Visible = true;

                Label LblType = (Label)e.Item.FindControl("LblType");
                Label LblDiscount = (Label)e.Item.FindControl("LblDiscount");
                //if (Convert.ToInt16(((System.Xml.XmlNode)e.Item.DataItem).Attributes["Type"].Value) == 1)
                //{
               
                    LblType.Text = ((System.Xml.XmlNode)e.Item.DataItem).Attributes["AmountType"].Value + "%";

                    LblDiscount.Text = (Convert.ToInt32(((System.Xml.XmlNode)e.Item.DataItem).Attributes["chairPrice"].Value) - (Convert.ToInt32(((System.Xml.XmlNode)e.Item.DataItem).Attributes["chairPrice"].Value) * (Convert.ToDouble(((System.Xml.XmlNode)e.Item.DataItem).Attributes["AmountType"].Value) / 100))).ToString();
              
             

                    
                    //}
                //else
                // if (Convert.ToInt16(((System.Xml.XmlNode)e.Item.DataItem).Attributes["Type"].Value) == 2)
                //{
                //    LblType.Text = ((System.Xml.XmlNode)e.Item.DataItem).Attributes["AmountType"].Value+" "+((System.Xml.XmlNode)e.Item.DataItem).Attributes["PriceType"].Value;

                //    LblDiscount.Text = (Convert.ToInt32(((System.Xml.XmlNode)e.Item.DataItem).Attributes["chairPrice"].Value) - (Convert.ToInt32((((System.Xml.XmlNode)e.Item.DataItem).Attributes["AmountType"].Value)))).ToString();
                //}

            }
        
        }
    }

    protected void RpSans_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        string msg = "";
        if ((e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem) && e.Item.DataItem != null)
        {

            LinkButton bt = (LinkButton)e.Item.FindControl("LinkButton1");


            if (Session["Admin"] == null)
            {

                msg = ((System.Data.DataRowView)(e.Item.DataItem)).Row["EventDayAlarm"].ToString();
                if (msg.Length > 1)
                    bt.Text = msg;
                else
                    bt.Text = "خرید بلیت";

            }

        }
    }

}

