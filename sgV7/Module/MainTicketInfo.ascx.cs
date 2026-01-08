using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Module_MainTicketInfo : System.Web.UI.UserControl
{
    public bool? IsFrequently { get; set; }
    public int? TitleId { get; set; }
    public int? UserId { get; set; }
    public int Cont { get; set; }
    public int? Start { get; set; }
    public bool? AllAndUser { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            PageLoad();
        }
    }

    public void PageLoad()
    {
        ddlSubject.DataSource = Section.SelectActive();
        ddlSubject.DataValueField = "Id";
        ddlSubject.DataTextField = "Title";
        ddlSubject.DataBind();
        ddlSubject.Items.Insert(0, new ListItem("-----", "-1"));
        if (TitleId != null && TitleId > 0)
            ddlSubject.SelectedValue = TitleId.ToString();

        BindData();
    }

    private void BindData()
    {
        DataTable dt = Ticket.ListparentInfo(Function.GetNullString(txtTrackCod.Text), Convert.ToInt32(ddlSubject.SelectedItem.Value), Start, 
            Start + Cont - 1, null, Function.GetNullString(TxtText.Text), new object[] { "UserId", UserId, "AllAndUser", AllAndUser });
        rptTicketInfo.DataSource = dt;
        rptTicketInfo.DataBind();
    }

    protected string ShortContent(string Content)
    {
        if (Content != string.Empty && Content.Length > 181)
            return Content.Remove(180, (Content.Trim().Length - 180)) + " .... ";
        else
            return Content;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindData();
    }

    protected void rptTicketInfo_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Label lblInsertTime = e.Item.FindControl("lblCalcCreatDate") as Label;
            lblInsertTime.Text = SetInsertTime(((System.Data.DataRowView)(e.Item.DataItem)).Row["CrDate"].ToString());
        }
    }
    public string SetInsertTime(string crDate)
    {
        var CDate = (DateTime.Now - DateTime.Parse(crDate)).ToString();
        try
        {
            var days = Convert.ToInt32(CDate.Split('.')[0]);
            return days + " روز پیش";
        }
        catch
        {
            var time = CDate.Split('.')[0].ToString();
            if (Convert.ToInt32(time.Split(':')[0]) > 1)
                return time.Split(':')[0] + " ساعت پیش";
            else if (Convert.ToInt32(time.Split(':')[1]) >= 5)
                return time.Split(':')[1] + " دقیقه پیش";
            else if (Convert.ToInt32(time.Split(':')[1]) >= 1 && Convert.ToInt32(time.Split(':')[1]) < 5)
                return " دقایقی پیش";
            else if (Convert.ToInt32(time.Split(':')[1]) < 1)
                return " لحظاتی پیش";
        }
        return "";
    }
}