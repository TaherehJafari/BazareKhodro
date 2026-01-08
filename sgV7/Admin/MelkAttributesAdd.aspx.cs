using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;

public partial class Admin_MelkAttributes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            txtDescription.SettingsHtmlEditing.AllowFormElements = true;
            txtOtherFacilities.SettingsHtmlEditing.AllowFormElements = true;
            try
            {
                DataTable Dt_Melk = Function.AddFirstRow(Melk.SelectAll(null, null), "Id", "انتخاب نشده");
                drpMelk.DataSource = Dt_Melk;
                drpMelk.DataTextField = "Id";
                drpMelk.DataValueField = "Id";
                drpMelk.DataBind();
            }
            catch { }
            if (Request.QueryString["Id"] != "")
                BindData();
        }
    }

    public void BindData()
    {
        DataTable Dt_MelkAttributes = MelkAttributes.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_MelkAttributes.Rows.Count > 0)
        {
            drpMelk.SelectedValue = Function.GetNullString(Dt_MelkAttributes.Rows[0]["MelkId_fk"]);
            txtAssignmentTypeId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["AssignmentTypeId_fk"]);
            txtArea.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["Area"]);
            txtInfrastructure.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["Infrastructure"]);
            txtDensity.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["Density"]);
            txtLength.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["Length"]);
            txtCrossing.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["Crossing"]);
            txtCommercialAreas.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["CommercialAreas"]);
            txtCorrective.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["Corrective"]);
            txtViewId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["ViewId_fk"]);
            txtStatusDocumentId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["StatusDocumentId_fk"]);
            txtStatusResidenceId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["StatusResidenceId_fk"]);
            txtAgeId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["AgeId_fk"]);
            txtFloorsId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["FloorsId_fk"]);
            txtNumberFloorsId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["NumberFloorsId_fk"]);
            txtNumberUnitsId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["NumberUnitsId_fk"]);
            txtNumberBedroomId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["NumberBedroomId_fk"]);
            txtTerraceArea.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["TerraceArea"]);
            txtFlooringId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["FlooringId_fk"]);
            txtKitchenServiceId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["KitchenServiceId_fk"]);
            txtWcServiceId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["WcServiceId_fk"]);
            txtTellId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["TellId_fk"]);
            txtPriceOnemeter.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["PriceOnemeter"]);
            txtPricemortgage.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["Pricemortgage"]);
            txtPriceRent.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["PriceRent"]);
            txtPriceLoan.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["PriceLoan"]);
            txtDescription.Html = Function.GetNullString(Dt_MelkAttributes.Rows[0]["Description"]);
            txtOtherFacilities.Html = Function.GetNullString(Dt_MelkAttributes.Rows[0]["OtherFacilities"]);
            txtFacilitiesId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["FacilitiesId_fk"]);
            txtLicenseId_fk.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["LicenseId_fk"]);
            txtUnitPrice.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["UnitPrice"]);
            txtUnitPricemortgage.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["UnitPricemortgage"]);
            txtUnitPriceRent.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["UnitPriceRent"]);
            txtUnitPriceLoan.Text = Function.GetNullString(Dt_MelkAttributes.Rows[0]["UnitPriceLoan"]);
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = MelkAttributes.InsertRow(Function.GetNotNullIntegerValue(drpMelk.SelectedValue), Function.GetIntegerValue(txtAssignmentTypeId_fk.Text), txtArea.Text, Function.GetIntegerValue(txtInfrastructure.Text), Function.GetIntegerValue(txtDensity.Text), txtLength.Text, txtCrossing.Text, txtCommercialAreas.Text, txtCorrective.Text, Function.GetIntegerValue(txtViewId_fk.Text), Function.GetIntegerValue(txtStatusDocumentId_fk.Text), Function.GetIntegerValue(txtStatusResidenceId_fk.Text), Function.GetIntegerValue(txtAgeId_fk.Text), Function.GetIntegerValue(txtFloorsId_fk.Text), Function.GetIntegerValue(txtNumberFloorsId_fk.Text), Function.GetIntegerValue(txtNumberUnitsId_fk.Text), Function.GetIntegerValue(txtNumberBedroomId_fk.Text), txtTerraceArea.Text, Function.GetIntegerValue(txtFlooringId_fk.Text), Function.GetIntegerValue(txtKitchenServiceId_fk.Text), Function.GetIntegerValue(txtWcServiceId_fk.Text), Function.GetIntegerValue(txtTellId_fk.Text), Function.GetDoubleValue(txtPriceOnemeter.Text), Function.GetDoubleValue(txtPricemortgage.Text), Function.GetDoubleValue(txtPriceRent.Text), Function.GetDoubleValue(txtPriceLoan.Text), txtDescription.Html, txtOtherFacilities.Html, Function.GetIntegerValue(txtFacilitiesId_fk.Text), Function.GetIntegerValue(txtLicenseId_fk.Text), Function.GetIntegerValue(txtUnitPrice.Text), Function.GetIntegerValue(txtUnitPricemortgage.Text), Function.GetIntegerValue(txtUnitPriceRent.Text), Function.GetIntegerValue(txtUnitPriceLoan.Text), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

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