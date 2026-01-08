using ConnLibrary;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AddInfoForHallSport : System.Web.UI.Page
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("~/Admin/Concert/HallManage.aspx");

        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 135))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 135);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");

                }
            }
            hfHasSans.Value = "0";
            lblPageTitle.Text = "مدیریت اطلاعات  "+ Request.QueryString["HallName"];
            DataTable dt= TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Price","Active","true" });
            BindDropDownPrice();
            if (Request.QueryString["HallType"] == "5" || Request.QueryString["HallType"] == "6" || Request.QueryString["HallType"] == "8")
                divPurchasableNumber.Visible = true;
            else
                divPurchasableNumber.Visible = false;

            if (Request.QueryString["HallType"] == "5")
                divshowtime.Visible = true;
            else
                divshowtime.Visible = false;

            if (Request.QueryString["Id"] != "" && Request.QueryString["Id"] != null)
            {
                BindData();
               
                //StartDate.Enabled = EndDate.Enabled = false;
                //StartDate.Attributes.Add("disabled", "true");
                //StartDate.ReadOnly = true;
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "clickon();", true);

            }

        }
    }
    public void BindData()
    {
        
        DataTable dt = Hall.HallSport_Select(Convert.ToInt32(Request.QueryString["Id"]));
        txtTimeSans.Text = dt.Rows[0]["Time"].ToString();
        txtManager.Text = dt.Rows[0]["ManagerName"].ToString();
        drpPrice.SelectedValue = dt.Rows[0]["ChairTypeId"].ToString();
        StartDate.Text = Function.ConvertToShamsi((DateTime)dt.Rows[0]["StartDate"]);
        EndDate.Text = Function.ConvertToShamsi((DateTime)dt.Rows[0]["EndDate"]);
        txtDefaultCaption.Text= dt.Rows[0]["DefaultCaption"].ToString();
        txtManagerMobile.Text = dt.Rows[0]["ManagerMobile"].ToString();
        ChForNewYear.Checked = bool.Parse(dt.Rows[0]["ForNewYear"].ToString());
        chshowDiscount.Checked = bool.Parse(dt.Rows[0]["ShowDiscount"].ToString());
        txtPurchasableNumber.Text= dt.Rows[0]["PurchasableNumber"].ToString();
        txtShowTime.Text= dt.Rows[0]["ShowTime"].ToString();
        txtDisableSansCaption.Text= dt.Rows[0]["CaptionForDisableSans"].ToString();
        if (bool.Parse(dt.Rows[0]["HasRecordForSans"].ToString()))
        {
            lblmsg.Visible = true;
            lblmsg.Text = "[ کاربر گرامی : به علت تعریف شدن سانس برای بازه فوق ،امکان ویرایش بازه ی تاریخی را ندارید. ] ";
            StartDate.Enabled = EndDate.Enabled = false;
            hfHasSans.Value = "1";
        }
        else
        {
            lblmsg.Visible = false;
            StartDate.Enabled = EndDate.Enabled = true;
            hfHasSans.Value = "0";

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
     


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string dddd = StartDate.Text;
        string message = "";
        int  result = DateTime.Compare(DateTime.Now.Date, ((DateTime)Function.ConvertToMiladi(EndDate.Text)).Date);
        if (result > 0)
            message += "تاریخ اتمام قرارداد نباید از تاریخ جاری کوچکتر باشد .";
        result = DateTime.Compare(((DateTime)Function.ConvertToMiladi(StartDate.Text)).Date, ((DateTime)Function.ConvertToMiladi(EndDate.Text)).Date);
        if(result>=0)
            message += "تاریخ اتمام قرارداد صحیح نمی باشد .";
        if (message.Length > 0)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", message), true);
        }
        else
        {
            DataRow Dr_Save = Hall.InsertRowHallSport(Int32.Parse(Request.QueryString["HallId"]), Int16.Parse(txtTimeSans.Text), Int64.Parse(drpPrice.SelectedValue), (DateTime)PublicMethod.ConvertToMiladi(StartDate.Text), (DateTime)PublicMethod.ConvertToMiladi(EndDate.Text), txtManager.Text,txtDefaultCaption.Text,(bool)Function.GetBooleanValue(hfHasSans.Value),txtManagerMobile.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]),"ForNewYear",ChForNewYear.Checked, "PurchasableNumber", txtPurchasableNumber.Text, "ShowTime",txtShowTime.Text , "CaptionForDisableSans",txtDisableSansCaption.Text,"ShowDiscount",chshowDiscount.Checked });

            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت اطلاعات با موفقیت انجام شد"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت اطلاعات با مشکل مواجه شده است"), true);


        }
    }


    public void BindDropDownPrice()
    {
        DataSet dsinfo = ChairType.SelectAll(null, null, new object[] { "HallId", Int32.Parse(Request.QueryString["HallId"]) });
        DataTable dt = dsinfo.Tables[0];
        drpPrice.DataSource = dt;
        drpPrice.DataTextField = "ChairTypeName";
        drpPrice.DataValueField = "ChairTypeId";
        drpPrice.DataBind();

    }







    //protected void chMethod_SelectedIndexChanged(object sender, EventArgs e)
    //{

    //    if (chMethod.Items[0].Selected)//رزرو به صورت جلسه ای
    //        pnlReserveBySession.Visible = true;
    //    if (chMethod.Items[1].Selected)// رزرو به صورت دوره ای

    //    {
    //        DataTable dt = HallSansDate.GetInfoForHallSportReserveMethod(2, Convert.ToInt32(Request.QueryString["Id"]));//type=2 دوره ای
    //        grvHallSportInfo.DataSource = dt;
    //        grvHallSportInfo.DataBind();
    //        pnlReserveByTerm.Visible = true;
    //    }
    //}
}