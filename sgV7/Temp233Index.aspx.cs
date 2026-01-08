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


public partial class Temp233Index : System.Web.UI.Page
{
    public static string Edmiladidate = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            this.Master.FindControl("PanelRightMenu").Visible = false;
            DataTable dt = GetDays(0);
            RpEvents.DataSource = dt;
            RpEvents.DataBind();
            DateTime dteventday = (DateTime)Function.ConvertToMiladi(dt.Rows[0]["MiladiDate"].ToString());
            DataTable data = Event.SelectAllClientByEventDayId(new object[] { "EventDayDate", dteventday });
            RpEventday.DataSource = data;
            RpEventday.DataBind();

        }


    }
    public DataTable GetDays(int activeitem = 0)
    {
        DataTable dt = new DataTable();
        dt.Clear();
        dt.Columns.Add("NameOFDay");
        dt.Columns.Add("NumberOFDay");
        dt.Columns.Add("MonthOFDay");
        dt.Columns.Add("ActiveDay");
        dt.Columns.Add("MiladiDate");
        dt.Columns.Add("EventId");
        DateTime startOfWeek = DateTime.Today;
        string result = string.Join("," + Environment.NewLine, Enumerable
          .Range(0, 7)
          .Select(i => startOfWeek
             .AddDays(i)
             .ToString("ddd-dd-MMMM-yyyy")));
        string resultmiladi = string.Join(",", Enumerable
          .Range(0, 7)
          .Select(i => startOfWeek
             .AddDays(i)
             .ToString("yyyy-MM-dd")));
        int index = 0;
        foreach (var item in result.Split(','))
        {
            string[] dayitem = item.Split('-');
            string[] miladidate = resultmiladi.Split(',');
            DataRow _day = dt.NewRow();
            _day["NameOFDay"] = dayitem[0];
            _day["NumberOFDay"] = dayitem[1];
            _day["MonthOFDay"] = dayitem[2];
            _day["MiladiDate"] = miladidate[index].Replace("-", "/").Substring(0, 10);
            var today = DateTime.Today;
            //if (item.Replace("\r\n", "") == today.ToString("ddd-dd-MMMM-yyyy"))
            if (activeitem == index)
            {
                _day["ActiveDay"] = "active-card";
                Edmiladidate = miladidate[index].Substring(0, 10);
            }
            else
                _day["ActiveDay"] = "";

            dt.Rows.Add(_day);
            index++;
        }

        return dt;
    }
    protected void RpEventday_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HyperLink hfLink = (HyperLink)e.Item.FindControl("hfLink");
            hfLink.NavigateUrl = "~/Event/" + DataBinder.Eval(e.Item.DataItem, "EventId").ToString()+"/"+ Edmiladidate;

        }
        else
            if (e.Item.ItemType == ListItemType.Footer)
        {
            if (RpEventday != null && RpEventday.Items.Count < 1)
            {
                Label lblErrorMsg = e.Item.FindControl("lblErrorMsg") as Label;
                if (lblErrorMsg != null)
                {
                    lblErrorMsg.Visible = true;
                    lblErrorMsg.Text = Resources.Resource.Norecords;
                }

            }

        }


    }
    protected void btnSelect_Click(object sender, CommandEventArgs e)
    {
        // LinkButton btn = (LinkButton)sender;
        //btn.Attributes.Add("class", "days-card active-card");

        string index = e.CommandArgument.ToString().Split('~')[1];

        RpEvents.DataSource = GetDays(Int32.Parse(index));
        RpEvents.DataBind();
        string date = e.CommandArgument.ToString().Split('~')[0];
        DateTime dt = (DateTime)Function.ConvertToMiladi(date);
        DataTable data = Event.SelectAllClientByEventDayId(new object[] { "EventDayDate", dt });
        RpEventday.DataSource = data;
        RpEventday.DataBind();

        if (data.Rows.Count == 0)
            lblErrorMsg.Visible = true;
        else
            lblErrorMsg.Visible = false;


    }




}