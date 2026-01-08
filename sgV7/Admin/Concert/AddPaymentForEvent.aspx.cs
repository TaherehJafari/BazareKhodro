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


public partial class Admin_Concert_AddPaymentForEvent : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 94))
                    Response.Redirect("../NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 94);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(27))
                        Response.Redirect("../NoAccess.aspx");
                    

                }

            }
            if (Request.QueryString["EventId"] != null)
                btnBack.Visible = true;
            else
                btnBack.Visible = false;
          if(Request.QueryString["EventId"]!=null)
            Bindgrid(false);
          else
                Response.Redirect("EventManage.aspx");

        }
      
       
    }
   
    public void Bindgrid(bool Paging = true)
    {
        DataTable dtinfo = Event.SelectAllBankInfo(Int32.Parse(Request.QueryString["EventId"]));
        grdEvent.DataSource = dtinfo;
        grdEvent.DataBind();
        Panel1.GroupingText = "تخصیص روش های پرداخت برای برنامه " + Request.QueryString["Name"];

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

  
    
   
    
    protected void btnChangeAccess_Click(object sender, EventArgs e)
    {
        
        StringBuilder product = new StringBuilder();
        product.Append("<root>");
       
        for (int i = 0; i < grdEvent.Rows.Count; i++)
        {
            CheckBox ch = (CheckBox)grdEvent.Rows[i].FindControl("chbselect"); 
            Label lblID = (Label)grdEvent.Rows[i].FindControl("lblID"); 
            if (ch.Checked)
            {
                product.Append("<Item><PaymentId>" + lblID.Text+ "</PaymentId></Item>");
            }


        }
        product.Append("</root>");
        DataRow Dr_Save = Event.InsertRowPaymentForEvent(Int32.Parse(Request.QueryString["EventId"]), product.ToString());
       
    }
    
  
}