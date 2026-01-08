using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_AdminMarketer : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            Response.End();
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillItems();
            string thisYear = PublicMethod.getDate().Split('/')[0];
            string currMonthDate = thisYear + "/" + PublicMethod.getDate().Split('/')[1] + "/" + "01";

            drpMonths.SelectedValue = PublicMethod.getDate().Split('/')[1];

            for (int i = 1397; i <= Convert.ToInt32(thisYear); i++)
            {
                drpYears.Items.Add(new ListItem(i.ToString(), i.ToString()));
                drpYears.DataBind();
            }
            drpYears.SelectedValue = thisYear;

            GetPrice();

            SetVariables();
        }
    }
    private void SetVariables()
    {
        DataTable dtInfo = Portal.User.SelectAll(null, null, new object[] { "Id", Convert.ToInt32(Session["Admin"]) });
        lblLink.Text = Request.Url.Host + "/Register.aspx?mc=" + dtInfo.Rows[0]["MarketerCode"].ToString();
        lblHomeLink.Text = Request.Url.Host + "/Default.aspx?mc=" + dtInfo.Rows[0]["MarketerCode"].ToString();
        lblCode.Text = dtInfo.Rows[0]["MarketerCode"].ToString();
        if (dtInfo.Rows[0]["MarketerBaner"].ToString() != string.Empty)
        {
            hfImageName.Value = dtInfo.Rows[0]["MarketerBaner"].ToString();
            txtCode.Text = "<a href='http://www." + Request.Url.Host + "/Register.aspx?mc=" + dtInfo.Rows[0]["MarketerCode"].ToString() +
                "'><image id='imgBanner' runat='server' src='http://www." + Request.Url.Host + "/Upload/Baner/" + dtInfo.Rows[0]["MarketerBaner"].ToString() + 
                "' height='" + dtInfo.Rows[0]["BanerSize"].ToString() + "px' width='" + dtInfo.Rows[0]["BanerSize"].ToString() + "px' /></a>";
            rdbList.SelectedValue = dtInfo.Rows[0]["BanerSize"].ToString();
        }
    }
    private void GetPrice()
    {
        DateTime? fromDate = PublicMethod.ConvertToMiladi(drpYears.SelectedItem.Value + "/" + drpMonths.SelectedItem.Value + "/01");
        DateTime? toDate = PublicMethod.ConvertToMiladi(drpYears.SelectedItem.Value + "/" + drpMonths.SelectedItem.Value +
            (Convert.ToInt32(drpMonths.SelectedItem.Value) < 7 ? "/31" : "/30"));
        DataTable dtBenefit = Marketer.MonthlyBenefit(Convert.ToInt32(Session["Admin"]), fromDate, toDate,
            Convert.ToInt32(drpYears.SelectedItem.Value), Convert.ToInt32(drpMonths.SelectedItem.Value));
        lblCurrentMonth.Text = lblCurrentYear.Text = "0";
        if (dtBenefit!=null && dtBenefit.Rows.Count > 0)
        {
            foreach (DataRow dr in dtBenefit.Rows)
                if (Convert.ToInt32(dr["Month"].ToString()) == Convert.ToInt32(drpMonths.SelectedItem.Value))
                    lblCurrentMonth.Text = dr["SumPrice"].ToString();
            lblCurrentYear.Text = dtBenefit.Rows[0]["WholePrice"].ToString();
        }
    }
    private void FillItems()
    {
        DataTable dtMenu = new DataTable();
        dtMenu = Pages.SelectRow(null, null, null, Convert.ToInt32(Session["Admin"]), new object[] { "ShowInMainPage", 1 });
        int i = 1;

        foreach (DataRow dr in dtMenu.Rows)
        {
            string[] cssClassarr = dr.ItemArray[5].ToString().Split(',');
            string cssClass = cssClassarr.Count() > 1 ? cssClassarr[1] : cssClassarr[0];
            LiteralItems.Text += @"<li>
                            <a class='normal icon" + i.ToString() + @"' href='" + dr["Url"].ToString() + @"'>
                           <img src='" + Request.Url.GetLeftPart(UriPartial.Authority).Replace("https", "http") + "/Themes/Admintheme/Image/" + cssClass + @"' />
                           <p class='imdc'>" + dr["Title"].ToString() + @"</p>
                	       </a>
	                      <div class='info'>
	        <h5>" + dr["Title"].ToString() + @"</h5>
	        <p>جهت اضافه و حذف و ویرایش " + dr["Title"].ToString() + @" در سایت اینجا کلیک نمایید.</p>
	      </div>
	    </li>";
            i++;
        }
    }
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;

    }
    #endregion splitMoney
    protected void drpMonths_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetPrice();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["Admin"] != null)
            {
                string Name = null;
                string Url = null;

                if (FileUpload.HasFile)
                {
                    if (hfImageName.Value != "")
                        Name = System.IO.Path.GetFileNameWithoutExtension(hfImageName.Value);
                    else
                        Name = DateTime.Now.Ticks.ToString();
                    int Save = 0;

                    int? Width = Convert.ToInt32(rdbList.SelectedItem.Value); ;
                    int? Height = Convert.ToInt32(rdbList.SelectedItem.Value);

                    string directory = Server.MapPath(@"~\Upload\Baner\\");
                    Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, string.Empty, true);
                    if (Save != 0)
                        throw (new Exception(Save.ToString()));

                    DataRow Dr_Save = Portal.User.SaveBaner(Convert.ToInt32(Session["Admin"]), Convert.ToInt32(rdbList.SelectedItem.Value), Name);
                    if (Dr_Save != null)
                    {
                        if (Convert.ToBoolean(Dr_Save[0]))
                            SetVariables();
                        else
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                }
            }
        }
        catch (Exception ex)
        {
            if (ex.Message.ToString() == "-1")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "حجم  عکس زیاد می باشد"), true);
            if (ex.Message.ToString() == "-2")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
            if (ex.Message.ToString() == "-3")
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "عکس را انتخاب کنید"), true);

            return;
        }
    }
}