using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;


public partial class Temp229Index : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

       // if (!IsPostBack)
        //{
            DataTable dt = EventCategory.SelectAll("", null, null);
            if (dt != null)
            {
                rpGeneralCategory.DataSource = dt;
                rpGeneralCategory.DataBind();
                //Repeater1.DataBind();
                //Repeater2.DataBind();
                //rpTabfirst.DataSource = dt;
                //rpTabfirst.DataBind();
                DataTable dttabinfo = new DataTable();
                dttabinfo.Clear();
                dttabinfo.Columns.Add("Name");
                dttabinfo.Columns.Add("Id");
                foreach (DataRow item in dt.Rows)
                {
                    DataRow _ravi = dttabinfo.NewRow();
                    _ravi["Name"] = item["Title"].ToString();
                    _ravi["Id"] = item["EventCatID"].ToString();
                    dttabinfo.Rows.Add(_ravi);
                }
                rpTabItem.DataSource = dt;
                 rpTabItem.DataBind();





                //rpTabfirst.DataSource = dt;
                //rpTabfirst.DataBind();
                //DataTable dttabinfo = new DataTable();
                //dttabinfo.Clear();
                //dttabinfo.Columns.Add("Name");
                //dttabinfo.Columns.Add("Id");
                //foreach (DataRow item in dt.Rows)
                //{
                //    DataRow _ravi = dttabinfo.NewRow();
                //    _ravi["Name"] = item["Title"].ToString();
                //    _ravi["Id"] = item["EventCatID"].ToString();
                //    dttabinfo.Rows.Add(_ravi);
                //}
                //rpTabItem.DataSource = dttabinfo;
                //rpTabItem.DataBind();

           // }

        }

    }
    protected void rpGeneralCategory_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {

               // HyperLink hfCategiryLink = (HyperLink)e.Item.FindControl("hfCategiryLink");
                //hfCategiryLink.NavigateUrl = "";
                HyperLink hfCategiryLink = (HyperLink)e.Item.FindControl("hfCategiryLink");
                //hfCategiryLink.Attributes.Add("data-bs-target", "#tab-" + (DataBinder.Eval(e.Item.DataItem, "EventCatID")).ToString());
                hfCategiryLink.NavigateUrl = "#tab-" + (DataBinder.Eval(e.Item.DataItem, "EventCatID")).ToString();


            }
        }
    }

    protected void rpTabfirst_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {

                PlaceHolder plctabContent = (PlaceHolder)e.Item.FindControl("plcEvents");
                Literal ltrtitle = (Literal)e.Item.FindControl("ltrTitle");
                if (Int32.Parse(DataBinder.Eval(e.Item.DataItem, "CountEvent").ToString()) > 0)
                {
                    Module_Concert_Event_v3 Module_Concert_Event_v2 = (Module_Concert_Event_v3)Page.LoadControl("~/Module/Concert_Event_v3.ascx");
                    Module_Concert_Event_v2.ShowCategoryName = false;
                    Module_Concert_Event_v2.CategoryId = Int32.Parse(DataBinder.Eval(e.Item.DataItem, "EventCatID").ToString());
                    plctabContent.Controls.Add(Module_Concert_Event_v2);
                    Module_Concert_Event_v2.DataBind();
                    ltrtitle.Text = @"<h2 class='tab-content__header d-flex align-items-center mt-4'>
                                       <img src =  '/Upload/Concert/EventCat/" + DataBinder.Eval(e.Item.DataItem, "Pic").ToString() + @"' alt = '' class='me-2'  height='19.3px'>
                                            " + DataBinder.Eval(e.Item.DataItem, "Title").ToString() + "</h2>";
                }

                //Module_Concert_Event_v2 Concert_Event_v2 = (Module_Concert_Event_v2)Page.LoadControl("~/Module/Concert_Event_v2.ascx");

                //Concert_Event_v2.ShowCategoryName = false;
                //Concert_Event_v2.CategoryId = Int32.Parse((DataBinder.Eval(e.Item.DataItem, "EventCatID")).ToString());
                //Concert_Event_v2.EventName=

                //PlaceHolder plcEvents = (PlaceHolder)e.Item.FindControl("plcEvents");
                //plcEvents.Controls.Add(Concert_Event_v2);
                //Concert_Event_v2.DataBind();

            }
        }
    }

    protected void rpTabItem_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {

                PlaceHolder plctabContent = (PlaceHolder)e.Item.FindControl("PlcEvent");
                Module_Concert_Event_v3 Module_Concert_Event_v2 = (Module_Concert_Event_v3)Page.LoadControl("~/Module/Concert_Event_v3.ascx");
                Module_Concert_Event_v2.ShowCategoryName = false;
                Module_Concert_Event_v2.ShowMainPage = true;
                Module_Concert_Event_v2.CategoryId = Int32.Parse(DataBinder.Eval(e.Item.DataItem, "EventCatID").ToString());
                plctabContent.Controls.Add(Module_Concert_Event_v2);
                Module_Concert_Event_v2.DataBind();
                
               

            }
        }
    }


    protected void rpGeneralCategory_ItemCommand(object source, RepeaterCommandEventArgs e)
    {

    }
}