using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;

public partial class MelkDetail : System.Web.UI.Page
{
    //----------------------مشاهده جزییات ملک----------------
    protected void Page_Load(object sender, EventArgs e)
    {
        //Button btn = (Button)sender;
        //string melkId = btn.CommandArgument;
        try
        {
            if (RouteData.Values["IdMelk"] != null)
            {
                DataSet ds = Portal.Melk.SelectRow(Convert.ToInt32(RouteData.Values["IdMelk"]));
                DataTable dtdetail = ds.Tables[0];
                DataTable dtFacility = ds.Tables[1];
             //   Page.Title = dtdetail.Rows[0]["AssignmentTypeName"].ToString() + " " + dtdetail.Rows[0]["MelkTypeName"].ToString()+" " + dtdetail.Rows[0]["MelkUseName"].ToString() + " در " + dtdetail.Rows[0]["ProvinceName"].ToString() + " | " + dtdetail.Rows[0]["City"].ToString(); ;
                lblmelkType.Text = dtdetail.Rows[0]["MelkTypeName"].ToString();
              
                lblCode.Text = dtdetail.Rows[0]["Code"].ToString();
                //-----------------قیمت فروش-------------------------
                string[] Assign = dtdetail.Rows[0]["AssignmentTypeId_fk"].ToString().Split(',');
                if (dtdetail.Rows[0]["PriceAll"].ToString() != "")
                {
                    lblprice.Text = "قیمت کل ";
                    lblprice.Text += dtdetail.Rows[0]["PriceAll"].ToString() + dtdetail.Rows[0]["UnitPriceAllName"].ToString() + " -";

                }

                if (dtdetail.Rows[0]["PriceLoan"].ToString() != "")
                {
                    lblprice.Text = "وام ";
                    lblprice.Text += dtdetail.Rows[0]["PriceLoan"].ToString() + dtdetail.Rows[0]["UnitPriceLoan"].ToString() + " -";

                }
            
                if (dtdetail.Rows[0]["ProvinceName"].ToString() != "")
                    lblRange.Text += "استان: " + dtdetail.Rows[0]["ProvinceName"].ToString();//-----------province
                if (dtdetail.Rows[0]["ProvinceName"].ToString() != "")
                    lblRange.Text += " شهر : " + dtdetail.Rows[0]["City"].ToString();//--------city
                if (dtdetail.Rows[0]["RegionName"].ToString() != "")
                    lblRange.Text += "  منطقه :" + dtdetail.Rows[0]["RegionName"].ToString();

                lblAddress.Text = dtdetail.Rows[0]["Address"].ToString();
                if (dtdetail.Rows[0]["Area"].ToString() != "")
                    lblConfig.Text = "مساحت :" + dtdetail.Rows[0]["Area"].ToString() + "متر";

                if (dtdetail.Rows[0]["Meter"].ToString() != "")
                    lblConfig.Text = lblConfig.Text+(lblConfig.Text != "" ? " - " : "") + "متراژ :" + dtdetail.Rows[0]["Meter"].ToString() + "متر";
                if(dtdetail.Rows[0]["MelkUseName"].ToString()!="")
                    lblConfig.Text = lblConfig.Text+(lblConfig.Text != "" ? " - " : "") + "نوع کاربری :" + dtdetail.Rows[0]["MelkUseName"].ToString();

                if (dtdetail.Rows[0]["Length"].ToString() != "")
                    lblConfig.Text = lblConfig.Text+(lblConfig.Text != "" ? " - " : "") + "طول بر :" + dtdetail.Rows[0]["Length"].ToString() + "متر";

                if (dtdetail.Rows[0]["CommercialAreas"].ToString() != "")
                    lblConfig.Text = lblConfig.Text+(lblConfig.Text != "" ? " - " : "") + "متراژ تجاری :" + dtdetail.Rows[0]["CommercialAreas"].ToString() + "متر";

                if (dtdetail.Rows[0]["PositionName"].ToString() != "")
                    lblInfrastructure.Text = "موقعیت :" + dtdetail.Rows[0]["PositionName"].ToString();

                if (dtdetail.Rows[0]["NumberFloorsId_fk"].ToString() != "")
                    lblInfrastructure.Text = lblInfrastructure.Text + (lblInfrastructure.Text != "" ? " - " : "") + "تعداد طبقات :" + dtdetail.Rows[0]["NumberFloorsId_fk"].ToString();

                if (dtdetail.Rows[0]["FloorsId_fk"].ToString() != "")
                    lblInfrastructure.Text = lblInfrastructure.Text + (lblInfrastructure.Text != "" ? " - " : "") + "طبقه :" + dtdetail.Rows[0]["FloorsId_fk"].ToString();

                if (dtdetail.Rows[0]["NumberUnitsId_fk"].ToString() != "")
                    lblInfrastructure.Text = lblInfrastructure.Text + (lblInfrastructure.Text != "" ? " - " : "") + "واحد :" + dtdetail.Rows[0]["NumberUnitsId_fk"].ToString();


                if (dtdetail.Rows[0]["NumberBedroomId_fk"].ToString() != "")
                    lblInfrastructure.Text = lblInfrastructure.Text + (lblInfrastructure.Text != "" ? " - " : "") + "تعداداتاق :" + dtdetail.Rows[0]["NumberBedroomId_fk"].ToString();

                if (dtdetail.Rows[0]["AgeId_fk"].ToString() != "")
                    lblInfrastructure.Text = lblInfrastructure.Text + (lblInfrastructure.Text != "" ? " - " : "") + "سن بنا :" + dtdetail.Rows[0]["AgeId_fk"].ToString()+" سال ";


              //  lblInfrastructure.Text = "موقعیت :" + dtdetail.Rows[0]["PositionName"].ToString() + " -تعداد طبقات :" + dtdetail.Rows[0]["NumberFloorsId_fk"].ToString() + " - طبقه :" + dtdetail.Rows[0]["FloorsId_fk"].ToString() + " - واحد :" + dtdetail.Rows[0]["NumberUnitsId_fk"].ToString() + " - سن بنا :" + dtdetail.Rows[0]["AgeId_fk"].ToString() + " سال - خواب :" + dtdetail.Rows[0]["NumberBedroomId_fk"].ToString();
                lblstatusdoc.Text = dtdetail.Rows[0]["StatusDocumentName"].ToString();

            


                lblotherFacility.Text = dtdetail.Rows[0]["OtherFacilities"].ToString();
                lblDesc.Text = dtdetail.Rows[0]["Description"].ToString();
                //------------------------امتیازات---------------
                DataTable dtfla = ds.Tables[4];
             
                string Allrate = null;
                foreach (DataRow data in dtfla.Rows)
                {
                    Allrate += data["Name"].ToString() + "-";
                }
                if (Allrate != null)
                {
                    Allrate = Allrate.Substring(0, Allrate.Length - 1);
                }
                lblFacility.Text = Allrate;

                //------------------------واگزاری---------------
                DataTable dtAssin = ds.Tables[3];

                string AllAssin = null;
                foreach (DataRow data in dtAssin.Rows)
                {
                    AllAssin += data["Name"].ToString() + "-";

                    if (data["AssignmentTypeId_fk"].ToString() == "3" || data["AssignmentTypeId_fk"].ToString() == "5")
                    {
                        if (dtdetail.Rows[0]["PriceOnemeter"].ToString() != "")
                        {
                            lblPriceOnMeter.Text = "قیمت هرمتر مربع  ";
                            lblPriceOnMeter.Text += dtdetail.Rows[0]["PriceOnemeter"].ToString() + dtdetail.Rows[0]["UnitPriceName"].ToString() + " - ";

                        }

                    }
                    //----------------------قیمت رهن---------------------------
                    if (data["AssignmentTypeId_fk"].ToString() == "1" || data["AssignmentTypeId_fk"].ToString() == "2")
                    {
                        if (data["AssignmentTypeId_fk"].ToString() == "1" & dtdetail.Rows[0]["Pricemortgage"].ToString() != "")
                        {
                            lblPrinceMortage.Text = "قیمت رهن ";
                            lblPrinceMortage.Text += dtdetail.Rows[0]["Pricemortgage"].ToString() + dtdetail.Rows[0]["UnitPricemortgageName"].ToString() + " -";

                        }
                        if (data["AssignmentTypeId_fk"].ToString() == "2" & dtdetail.Rows[0]["PriceRent"].ToString() != "")
                        {
                            lblPriceRent.Text = "قیمت اجاره ";
                            lblPriceRent.Text += dtdetail.Rows[0]["PriceRent"].ToString() + dtdetail.Rows[0]["UnitPriceRentName"].ToString() + " -";

                        }

                    }


                }
                if (AllAssin != null)
                {
                    AllAssin = AllAssin.Substring(0, AllAssin.Length - 1);
                }
                lblMelkAssin.Text = AllAssin;

                //------------------------وضعیت سکونت---------------
                DataTable dtResidence = ds.Tables[2];

                string AllResidence = null;
                foreach (DataRow data in dtResidence.Rows)
                {
                    AllResidence += data["Name"].ToString() + "-";
                }
                if (AllResidence != null)
                {
                    AllResidence = AllResidence.Substring(0, AllResidence.Length - 1);
                }
                lblStatusResidence.Text = AllResidence;
                //---------------امکانات-------------------------
                DataTable dtAllfacility = ds.Tables[1];
             
                string Allfacility = null;
                foreach (DataRow data in dtAllfacility.Rows)
                {
                    Allfacility += data["NameFacilities"].ToString() + "-";
                }
                if (Allfacility != null)
                {
                    Allfacility = Allfacility.Substring(0, Allfacility.Length - 1);
                }
                lblAllFacility.Text = Allfacility;
                //------------------------------Image---------------
                int IdMelk = Convert.ToInt32(RouteData.Values["IdMelk"]);
                DataTable dtImage = Portal.Image.SelectMelk(IdMelk);
                if (dtImage.Rows.Count != 0)
                {
                    if (Function.GetNullString(dtImage.Rows[0]["Image"].ToString()) == null)
                    {
                        divImg.Visible = false;
                    }
                    else
                    {
                        MainImg.ImageUrl = "~/Upload/Image/Large/" + Function.GetNullString(dtImage.Rows[0]["Image"]);
                        MainImg.AlternateText = Function.GetNullString(dtImage.Rows[0]["Title"]);
                    }
                }
                else
                    divImg.Visible = false;

                string Bedroom = dtdetail.Rows[0]["NumberBedroomId_fk"].ToString()!=""?dtdetail.Rows[0]["NumberBedroomId_fk"].ToString() + " خوابه ":"";
                

                this.Title = lblMelkAssin.Text + " " + lblmelkType.Text +" "+ dtdetail.Rows[0]["MelkUseName"].ToString() +" "+
                   Bedroom + " در " + dtdetail.Rows[0]["City"].ToString();

                BindInfo(IdMelk);
            }
        }
        catch (Exception ex)
        {
        }
    }


    #region
    /// <summary>
    /// پر کردن اطلاعات مشخصات مالک
    /// </summary>
    /// <param name="IdMelk"> ای ذی ملک</param>
    public void BindInfo(int IdMelk)
    {
      DataTable dt=  MalekProfile.SelectAll(null, null, new object[] { "MelkId_fk", IdMelk });
      FmView.DataSource = dt;
      FmView.DataBind();

    }
    #endregion
}