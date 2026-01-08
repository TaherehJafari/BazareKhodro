using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class Admin_ProductOffAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<script language='javascript'>window.parent.location='Login.aspx'</script>");
            if (!Page.ClientScript.IsClientScriptBlockRegistered(Page.GetType(), "redirect"))
                ClientScript.RegisterClientScriptBlock(Page.GetType(), "redirect", sb.ToString());
            return;
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 47))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 47);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            if (Request.QueryString["Id"] != "")
                BindData();
            PageDrop();            
        }
    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
    public void PageDrop()
    {
        DataTable dt = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "PriceDetailValue"});
        drpType.DataSource = dt;
        drpType.DataTextField = "Name";
        drpType.DataValueField = "Value";
        drpType.DataBind();
    }

    public void BindData()
    {
        DataTable Dt_ProductOff = ProductOff.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_ProductOff.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_ProductOff.Rows[0]["Title"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_ProductOff.Rows[0]["IsShow"]);
            chShowIndex.Checked = Function.GetNotNullBooleanValue(Dt_ProductOff.Rows[0]["ShowIndex"]);
            drpType.SelectedValue = Function.GetNullString(Dt_ProductOff.Rows[0]["Type"]);
            txtvalue.Text = Function.GetNullString(Dt_ProductOff.Rows[0]["Value"]);
            txtStartDate.Text = Function.GetNullString(Dt_ProductOff.Rows[0]["StartDate"]);
            txtEndDate.Text = Function.GetNullString(Dt_ProductOff.Rows[0]["EndDate"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DateTime NowDate=DateTime.Now;

        PersianCalendar _PersianCalendar=new PersianCalendar();
        string Now = string.Format("{0}/{1}/{2}", _PersianCalendar.GetYear(NowDate).ToString("0000"), _PersianCalendar.GetMonth(NowDate).ToString("00"), _PersianCalendar.GetDayOfMonth(NowDate).ToString("00"));

        if ( txtEndDate.Text.CompareTo(Now) <0 )
        {
            lblMsg.Text = "زمان وارد شده غیرمجاز است";
            return;
        }
        if (drpType.SelectedValue == "2" && Convert.ToInt32(txtvalue.Text) > 100)
        {
            lblMsg.Text = "مقدار وارد شده غیرمجاز است";
            return;
        }

        DataRow Dr_Save = ProductOff.InsertRow(txtTitle.Text, ChbIsShow.Checked, chShowIndex.Checked, Convert.ToInt32(Session["Admin"]), DateTime.Now, txtvalue.Text, Function.GetInteger16Value(drpType.SelectedValue), (DateTime)Function.ConvertToMiladi(txtStartDate.Text), (DateTime)Function.ConvertToMiladi(txtEndDate.Text), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }

}