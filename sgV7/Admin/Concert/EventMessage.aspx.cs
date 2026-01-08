using DevExpress.Web.ASPxTreeList;
using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;


public partial class Admin_Concert_EventMessage : System.Web.UI.Page
{
    
    private static int pageindex = 0;

    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("../Login.aspx");
           
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = "../"+Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
              
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;

        }
        MessageBox.Visible = false;
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 148))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 148);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(131))
                        Response.Redirect("../NoAccess.aspx");
                    

                }

            }
            BindRadio();
            string messagge = Event.SelectEventMessage(Int32.Parse(Request.QueryString["EventId"]), Int16.Parse(Request.QueryString["PaymentId"]));
            txtEventDes.Html = messagge;
            rdPeymentType.SelectedValue = Request.QueryString["PaymentId"];
            Panel1.GroupingText = "مدیریت متن پیام بعد از خرید بلیت ";
            if (Request.QueryString["EventId"] != null)
                btnBack.Visible = true;
            else
                btnBack.Visible = false;
            if(Request.QueryString["EventId"]==null)
                 Response.Redirect("EventManage.aspx");

        }


    }
   
    public void BindRadio()
    {
        rdPeymentType.DataSource = Portal.TbPublic.SelectAll(null, null, null, null, "ConcertPayment", true);
        rdPeymentType.DataValueField = "Value";
        rdPeymentType.DataTextField = "Name";
        rdPeymentType.DataBind();
    }
    
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        if (ViewState["Permission"] != null)
        {
            DataTable dtpermisson = (DataTable)ViewState["Permission"];

            IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
            if (query.Any())
            {
                ret = true;
            }
        }
        return ret;
    }


    protected void txtEventDes_HtmlCorrecting(object sender, DevExpress.Web.ASPxHtmlEditor.HtmlCorrectingEventArgs e)
    {
        e.Handled = false;
    }


  


    protected void rdPeymentType_SelectedIndexChanged1(object sender, EventArgs e)
    {
        string messagge = Event.SelectEventMessage(Int32.Parse(Request.QueryString["EventId"]), Int16.Parse(rdPeymentType.SelectedValue));
        txtEventDes.Html = messagge;
    }

    protected void btnInsertMessage2_Click(object sender, EventArgs e)
    {
        Event.UpdateMessageAfterBuyTicket(Int32.Parse(Request.QueryString["EventId"]), txtEventDes.Html,Int16.Parse(rdPeymentType.SelectedValue));
        MessageBox.Visible = true;
        MessageBox.Message = "متن پیام با موفقیت ثبت گردید ";
        MessageBox.MessageType = HRaz.MessageBox.MessageType.Submit;
    }
}