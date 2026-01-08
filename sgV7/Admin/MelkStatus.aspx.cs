using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_MelkStatus : System.Web.UI.Page
{
    //--------------------صفحه مشاهده جزییات ملک ایجاد شده و تغییر وضعیت ملک(تایید،عدم تایید و...) در مدیریت
    protected void Page_Load(object sender, EventArgs e)
    {
        //Button btn = (Button)sender;
        //string melkId = btn.CommandArgument;
        if (!IsPostBack)
        {
            DataSet ds = Portal.Melk.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
            DataTable dtdetail = ds.Tables[0];
            DataTable dtFacility = ds.Tables[1];
            lblmelkType.Text = dtdetail.Rows[0]["MelkTypeName"].ToString();
            lblMelkAssin.Text = dtdetail.Rows[0]["AssignmentTypeName"].ToString();
            lblCode.Text = dtdetail.Rows[0]["Code"].ToString();
            //-----------------قیمت فروش-------------------------
            if (dtdetail.Rows[0]["AssignmentTypeId_fk"].ToString() == "3" || dtdetail.Rows[0]["AssignmentTypeId_fk"].ToString() == "5")
            {
                if (dtdetail.Rows[0]["PriceOnemeter"] != null)
                {
                    lblpriceTitle.Text = "قیمت هر واحد: ";
                    lblPriceValue1.Text = dtdetail.Rows[0]["PriceOnemeter"].ToString() + dtdetail.Rows[0]["UnitPriceName"].ToString() + " - ";

                }
                if (dtdetail.Rows[0]["PriceAll"] != null)
                {
                    lblpriceTitle.Text = "قیمت کل: ";
                    lblPriceValue1.Text = dtdetail.Rows[0]["PriceAll"].ToString() + dtdetail.Rows[0]["UnitPriceAllName"].ToString();

                }

            }
            //----------------------قیمت رهن---------------------------
            if (dtdetail.Rows[0]["AssignmentTypeId_fk"].ToString() == "1" || dtdetail.Rows[0]["AssignmentTypeId_fk"].ToString() == "2")
            {
                if (dtdetail.Rows[0]["Pricemortgage"] != null)
                {
                    lblpriceTitle.Text = "قیمت رهن: ";
                    lblPriceValue1.Text = dtdetail.Rows[0]["Pricemortgage"].ToString() + dtdetail.Rows[0]["UnitPricemortgageName"].ToString() + " - ";

                }
                if (dtdetail.Rows[0]["PriceRent"] != null)
                {
                    lblpriceTitle.Text = "قیمت اجاره: ";
                    lblPriceValue1.Text = dtdetail.Rows[0]["PriceRent"].ToString() + dtdetail.Rows[0]["UnitPriceRentName"].ToString();

                }

            }
            if (dtdetail.Rows[0]["ProvinceName"] != null)
                lblRange.Text += "استان: " + dtdetail.Rows[0]["ProvinceName"].ToString();//-----------province
            if (dtdetail.Rows[0]["RegionName"] != null)
                lblRange.Text += "  منطقه :" + dtdetail.Rows[0]["RegionName"].ToString();

            lblConfig.Text = "مساحت :" + dtdetail.Rows[0]["Area"].ToString() + "متراژ :" + dtdetail.Rows[0]["Meter"].ToString() + " -نوع کاربری :" + dtdetail.Rows[0]["MelkUseName"].ToString() + " - طول بر :" + dtdetail.Rows[0]["Length"].ToString();
            lblInfrastructure.Text = "موقعیت :" + dtdetail.Rows[0]["PositionName"].ToString() + " -تعداد طبقات :" + dtdetail.Rows[0]["NumberFloorsId_fk"].ToString() + " - طبقه :" + dtdetail.Rows[0]["FloorsId_fk"].ToString() + " - واحد :" + dtdetail.Rows[0]["NumberUnitsId_fk"].ToString() + " - سن بنا :" + dtdetail.Rows[0]["AgeId_fk"].ToString() + " سال - خواب :" + dtdetail.Rows[0]["NumberBedroomId_fk"].ToString();
            lblstatusdoc.Text = dtdetail.Rows[0]["StatusDocumentName"].ToString();
            lblotherFacility.Text = dtdetail.Rows[0]["OtherFacilities"].ToString();
            lblDesc.Text = dtdetail.Rows[0]["Description"].ToString();
            lblAddress.Text = dtdetail.Rows[0]["Address"].ToString();
            //------------------------امتیازات---------------
            string[] rate = dtdetail.Rows[0]["FacilitiesId_fk"].ToString().Split(',');
            string Allrate = null;
            //for (int r = 0; r < rate.ToList[].; r++)
            foreach (string id in rate)
            {
                if (id == "1")
                {
                    Allrate += "آب" + "-";
                }
                if (id == "2")
                {
                    Allrate += "گاز" + "-";
                }
                if (id == "3")
                {
                    Allrate += "برق" + "-";
                }
                if (id == "4")
                {
                    Allrate += "تلفن" + "-";
                }

            }
            if (Allrate != null)
            {
                Allrate = Allrate.Substring(0, Allrate.Length - 1);
            }
            lblFacility.Text = Allrate;
            //---------------امکانات-------------------------
            string Allfacility = null;
            for (int i = 0; i < dtFacility.Rows.Count; i++)
            {
                Allfacility += dtFacility.Rows[i]["NameFacilities"].ToString() + "-";

            }
            if (Allfacility != null)
            {
                Allfacility = Allfacility.Substring(0, Allfacility.Length - 1);
            }
            lblAllFacility.Text = Allfacility;

            chIsSpecial.Checked = Convert.ToBoolean(dtdetail.Rows[0]["IsSpecial"].ToString());

            //-----------------------------status------------------------
            //  if (dtdetail.Rows[0]["Show"].ToString() == "0")
            {
                drpStatus.SelectedValue = dtdetail.Rows[0]["Show"].ToString();
            }
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Melk.UpdateShow(Convert.ToInt32(drpStatus.SelectedValue), Convert.ToInt32(Request.QueryString["Id"]) , chIsSpecial.Checked);
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
    }
}