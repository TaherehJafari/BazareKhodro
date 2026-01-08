using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_AdminConcertSale : System.Web.UI.Page
{
    public void ChecKUser()
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("Login.aspx", false);
            Response.End();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FillItems();
            string currMonthDate = PublicMethod.getDate().Split('/')[0] + "/" + PublicMethod.getDate().Split('/')[1] + "/" + "01";
            DataRow drCount = ProducerProducts.SellTotalCount(Convert.ToInt32(Session["Admin"]), PublicMethod.ConvertToMiladi(currMonthDate));
            if (drCount != null)
            {
                //txtTotalPrices.InnerText = SplitMoney(drCount["TotalPrice"].ToString());
                //txtTotalCount.InnerText = drCount["cntAll"].ToString();
                //txtTotalPricesInMonth.InnerText = SplitMoney(drCount["MonthPrice"].ToString());
            }
        }
    }
    protected void Page_PreInit(object sender, EventArgs e)
    {
        ChecKUser();
        this.MasterPageFile = Session["Theme"].ToString();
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
                            <a class='normal icon"+i.ToString()+@"' href='" + dr["Url"].ToString() + @"'>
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
}