using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Xml;

public partial class Admin_Melk : System.Web.UI.Page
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
            try
        {
          //  DataTable Dt_Province = Function.AddFirstRow(Province.SelectAll(null, null), "Id", "انتخاب نشده");
            DataTable Dt_Province = Function.AddFirstRow(Province.SelectParent(0), "Id", "انتخاب نشده");
            //var ProvinceVar = Province.SelectParent();
            drpProvince.DataSource = Dt_Province;
            drpProvince.DataTextField = "Name";
            drpProvince.DataValueField = "Id";
            drpProvince.DataBind();
            drpProvince.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
            drpcity.Items.Insert(0, new ListItem("شهر", "0"));
            drpRegion.Items.Insert(0, new ListItem("همه مناطق", "0"));
    
           // chOtherFacilities.Items.Insert(0, new ListItem(null, null));
            BindDrp();
        }
        catch { }     
            if (Request.QueryString["Id"] != "")
                BindData();
        }
    }
    public void BindDrp()
    {
        DataSet ds = Portal.TbPublic.SelectList();
        //----------------
        drpMelkType.DataSource = ds.Tables[0];
        drpMelkType.DataTextField = "Name";
        drpMelkType.DataValueField = "Value";
        drpMelkType.DataBind();
        drpMelkType.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpPosition.DataSource = ds.Tables[1];
        drpPosition.DataTextField = "Name";
        drpPosition.DataValueField = "Value";
        drpPosition.DataBind();
        drpPosition.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        chAssignmentType.DataSource = ds.Tables[2];
        chAssignmentType.DataTextField = "Name";
        chAssignmentType.DataValueField = "Value";
        chAssignmentType.DataBind();
        
        //-----------------
        drpDensity.DataSource = ds.Tables[3];
        drpDensity.DataTextField = "Name";
        drpDensity.DataValueField = "Value";
        drpDensity.DataBind();
        drpDensity.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpMelkUse.DataSource = ds.Tables[4];
        drpMelkUse.DataTextField = "Name";
        drpMelkUse.DataValueField = "Value";
        drpMelkUse.DataBind();
        drpMelkUse.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpCrossing.DataSource = ds.Tables[5];
        drpCrossing.DataTextField = "Name";
        drpCrossing.DataValueField = "Value";
        drpCrossing.DataBind();
        drpCrossing.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpStatusDocument.DataSource = ds.Tables[6];
        drpStatusDocument.DataTextField = "Name";
        drpStatusDocument.DataValueField = "Value";
        drpStatusDocument.DataBind();
        drpStatusDocument.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpView.DataSource = ds.Tables[7];
        drpView.DataTextField = "Name";
        drpView.DataValueField = "Value";
        drpView.DataBind();
        drpView.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpFloors.DataSource = ds.Tables[8];
        drpFloors.DataTextField = "Name";
        drpFloors.DataValueField = "Value";
        drpFloors.DataBind();
        drpFloors.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------

        drpFlooring.DataSource = ds.Tables[9];
        drpFlooring.DataTextField = "Name";
        drpFlooring.DataValueField = "Value";
        drpFlooring.DataBind();
        drpFlooring.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpTell.DataSource = ds.Tables[10];
        drpTell.DataTextField = "Name";
        drpTell.DataValueField = "Value";
        drpTell.DataBind();
        drpTell.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpKitchenService.DataSource = ds.Tables[11];
        drpKitchenService.DataTextField = "Name";
        drpKitchenService.DataValueField = "Value";
        drpKitchenService.DataBind();
        drpKitchenService.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        drpWcService.DataSource = ds.Tables[12];
        drpWcService.DataTextField = "Name";
        drpWcService.DataValueField = "Value";
        drpWcService.DataBind();
        drpWcService.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //-----------------
        chStatusResidence.DataSource = ds.Tables[13];
        chStatusResidence.DataTextField = "Name";
        chStatusResidence.DataValueField = "Value";
        chStatusResidence.DataBind();
        
        //-----------------
        chFacilities.DataSource = ds.Tables[14];
        chFacilities.DataTextField = "Name";
        chFacilities.DataValueField = "Value";
        chFacilities.DataBind();
        //-----------------
        drpUnitPrice.DataSource = ds.Tables[15];
       drpUnitPrice.DataTextField = "Name";
       drpUnitPrice.DataValueField = "Value";
       drpUnitPrice.DataBind();
        //------------------
       drpUnitPricemortgage.DataSource = ds.Tables[15];
       drpUnitPricemortgage.DataTextField = "Name";
       drpUnitPricemortgage.DataValueField = "Value";
       drpUnitPricemortgage.DataBind();
        //-------------------
       drpUnitPriceRent.DataSource = ds.Tables[15];
       drpUnitPriceRent.DataTextField = "Name";
       drpUnitPriceRent.DataValueField = "Value";
       drpUnitPriceRent.DataBind();
        //-------------------
       drpUnitPriceLoan.DataSource = ds.Tables[15];
       drpUnitPriceLoan.DataTextField = "Name";
       drpUnitPriceLoan.DataValueField = "Value";
       drpUnitPriceLoan.DataBind();
        //-------------------
       drpUnitAllPrice.DataSource = ds.Tables[15];
       drpUnitAllPrice.DataTextField = "Name";
       drpUnitAllPrice.DataValueField = "Value";
       drpUnitAllPrice.DataBind();
        //-------------------
       drpAge.DataSource = ds.Tables[16];
       drpAge.DataTextField = "Name";
       drpAge.DataValueField = "Value";
       drpAge.DataBind();
        //--------
       drpFloors.DataSource = ds.Tables[17];
       drpFloors.DataTextField = "Name";
       drpFloors.DataValueField = "Value";
       drpFloors.DataBind();

        //------
       drpNumberFloors.DataSource = ds.Tables[18];
       drpNumberFloors.DataTextField = "Name";
       drpNumberFloors.DataValueField = "Value";
       drpNumberFloors.DataBind();

       //------
       drpNumberBedroom.DataSource = ds.Tables[19];
       drpNumberBedroom.DataTextField = "Name";
       drpNumberBedroom.DataValueField = "Value";
       drpNumberBedroom.DataBind();

       DataTable dt_otherFacilities = Portal.Facilities.SelectAll(null, null, new object[] { });
       chOtherFacilities.DataSource = dt_otherFacilities;
       chOtherFacilities.DataTextField = "NameFacilities";
       chOtherFacilities.DataValueField = "Id";
       chOtherFacilities.DataBind();


    }
    public void BindData()
    {
        DataSet DsAll = Melk.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        DataTable Dt_Melk = DsAll.Tables[0];
        DataTable Dt_Facility = DsAll.Tables[1];
        DataTable Dt_StatusResidence = DsAll.Tables[2];
        DataTable Dt_AssignmentType = DsAll.Tables[3];
        DataTable Dt_ExperienceId = DsAll.Tables[4];


        drpRegion.Visible = true;
      //  DataTable Dt_MelkAttributes = MelkAttributes.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Melk.Rows.Count > 0)
        {
            drpProvince.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["ProvinceId_fk"].ToString());
            drpcity.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["CityId"].ToString());
            drpProvince_SelectedIndexChanged(null, null);
            drpcity_SelectedIndexChanged(null, null);
            drpRegion.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["RegionId_fk"].ToString());
            txtAddress.Text = Function.GetNullString(Dt_Melk.Rows[0]["Address"]);
            drpPosition.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["PositionId_fk"].ToString());
            drpMelkType.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["MelkTypeId_fk"].ToString());
            drpMelkUse.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["MelkUseId_fk"].ToString());
            txtcode.Text = Function.GetNullString(Dt_Melk.Rows[0]["Code"].ToString());
            hfUsrID.Value = Function.GetNullString(Dt_Melk.Rows[0]["UserId"].ToString());
            chIsSpecial.Checked = Convert.ToBoolean(Dt_Melk.Rows[0]["IsSpecial"].ToString());

            //-------------------------------------
           // drpMelk.SelectedValue = Function.GetNullString(Dt_MelkAttributes.Rows[0]["MelkId_fk"]);
  
            txtArea.Text = Function.GetNullString(Dt_Melk.Rows[0]["Area"]);
            txtMeter.Text = Function.GetNullString(Dt_Melk.Rows[0]["Meter"]);
            txtInfrastructure.Text = Function.GetNullString(Dt_Melk.Rows[0]["Infrastructure"]);
            drpDensity.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["Density"].ToString());
            txtLength.Text = Function.GetNullString(Dt_Melk.Rows[0]["Length"]);
            drpCrossing.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["Crossing"]);
            txtCommercialAreas.Text = Function.GetNullString(Dt_Melk.Rows[0]["CommercialAreas"]);
            txtCorrective.Text = Function.GetNullString(Dt_Melk.Rows[0]["Corrective"]);
            drpView.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["ViewId_fk"].ToString());
            drpStatusDocument.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["StatusDocumentId_fk"].ToString());
         
          //  chStatusResidence.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["StatusResidenceId_fk"].ToString());
            drpAge.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["AgeId_fk"].ToString());
            drpFloors.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["FloorsId_fk"].ToString());
            drpNumberFloors.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["NumberFloorsId_fk"].ToString());
            txtNumberUnits.Text = Function.GetNullString(Dt_Melk.Rows[0]["NumberUnitsId_fk"]);
            drpNumberBedroom.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["NumberBedroomId_fk"].ToString());
            txtTerraceArea.Text = Function.GetNullString(Dt_Melk.Rows[0]["TerraceArea"]);
            drpFlooring.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["FlooringId_fk"].ToString());
            drpKitchenService.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["KitchenServiceId_fk"].ToString());
            drpWcService.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["WcServiceId_fk"].ToString());
            drpTell.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["TellId_fk"].ToString());
            txtPriceOnemeter.Text = Function.GetNullString(Dt_Melk.Rows[0]["PriceOnemeter"]);
            txtPricemortgage.Text = Function.GetNullString(Dt_Melk.Rows[0]["Pricemortgage"]);
            txtPriceRent.Text = Function.GetNullString(Dt_Melk.Rows[0]["PriceRent"]);
            txtPriceLoan.Text = Function.GetNullString(Dt_Melk.Rows[0]["PriceLoan"]);
            txtDescription.Text = Function.GetNullString(Dt_Melk.Rows[0]["Description"]);
            txtOtherFacilities.Text = Function.GetNullString(Dt_Melk.Rows[0]["OtherFacilities"]);
     
            //chFacilities.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["FacilitiesId_fk"]);
            txtAllprice.Text = Function.GetNullString(Dt_Melk.Rows[0]["PriceAll"]);
            drpUnitAllPrice.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["UnitPriceAll"]);
            drpUnitPrice.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["UnitPrice"]);
            drpUnitPricemortgage.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["UnitPricemortgage"]);
            drpUnitPriceRent.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["UnitPriceRent"]);
            drpUnitPriceLoan.SelectedValue = Function.GetNullString(Dt_Melk.Rows[0]["UnitPriceLoan"]);
            //-----------------------------
            if (!string.IsNullOrEmpty(txtPricemortgage.Text))
            {
                txtPricemortgage.Enabled = true;
            }
            if (!string.IsNullOrEmpty(txtPriceRent.Text))
            {
                txtPriceRent.Enabled = true;
            }
            if (!string.IsNullOrEmpty(txtAllprice.Text))
            {
                txtAllprice.Enabled = true;
            }
            //-----------------------------facility-------------------------------------
            //for (int i = 0; i < Dt_Facility.Rows.Count; i++)
            //{
            //    int facId = Convert.ToInt32(Dt_Facility.Rows[i]["FacilitiesId_fk"].ToString());
            //    chOtherFacilities.Items[facId-1].Selected = true;
            //}

            for (int i = 0; i < Dt_Facility.Rows.Count; i++)
            {
                ListItem currentCheckBox = chOtherFacilities.Items.FindByValue(Dt_Facility.Rows[i]["FacilitiesId_fk"].ToString());
                if (currentCheckBox != null)
                {
                    currentCheckBox.Selected = true;
                }
            }

            //-----------------------------Experience-------------------------------------
            for (int i = 0; i < Dt_ExperienceId.Rows.Count; i++)
            {
                ListItem currentCheckBoxFacilities = chFacilities.Items.FindByValue(Dt_ExperienceId.Rows[i]["ExperienceId_fk"].ToString());
                if (currentCheckBoxFacilities != null)
                {
                    currentCheckBoxFacilities.Selected = true;
                }
            }

            //-----------------------------StatusResidence-------------------------------------
            for (int i = 0; i < Dt_StatusResidence.Rows.Count; i++)
            {
                ListItem currentCheckBoxStatusResidence = chStatusResidence.Items.FindByValue(Dt_StatusResidence.Rows[i]["StatusResidenceId_fk"].ToString());
                if (currentCheckBoxStatusResidence != null)
                {
                    currentCheckBoxStatusResidence.Selected = true;
                }
            }

            //-----------------------------AssignmentType-------------------------------------
            for (int i = 0; i < Dt_AssignmentType.Rows.Count; i++)
            {
                ListItem currentCheckBoxAssignmentType = chAssignmentType.Items.FindByValue(Dt_AssignmentType.Rows[i]["AssignmentTypeId_fk"].ToString());
                if (currentCheckBoxAssignmentType != null)
                {
                    currentCheckBoxAssignmentType.Selected = true;
                }
            }
            
            //-------------------------MalekProfile----------------------------------
            txtName.Text = Function.GetNullString(Dt_Melk.Rows[0]["Name"]);
            txtFamily.Text = Function.GetNullString(Dt_Melk.Rows[0]["Family"]);
            txtEmail.Text = Function.GetNullString(Dt_Melk.Rows[0]["Email"]);
            txtTell.Text = Function.GetNullString(Dt_Melk.Rows[0]["Tell"]);
            txtMobile.Text = Function.GetNullString(Dt_Melk.Rows[0]["Mobile"]);
        }
        
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string area = "0";
        string Meter = "0";
        string lenght = "0";
       // string cross = "0";
        string comerarea = "0";
        string correct = "0";
        string infrastruct = "0";
        string numberunit = "0";
        string terrac = "0";
        string otherFacilities = null;
        string Experience = null;
        string Assign = null;
        string StatusResid = null;
        if (!string.IsNullOrEmpty(txtArea.Text))
        {
            area = txtArea.Text;
        }
        if (!string.IsNullOrEmpty(txtMeter.Text))
        {
            Meter = txtMeter.Text;
        }
        if (!string.IsNullOrEmpty(txtLength.Text))
        {
            lenght = txtLength.Text;
        }
        if (!string.IsNullOrEmpty(txtCommercialAreas.Text))
        {
            comerarea = txtCommercialAreas.Text;
        }
        if (!string.IsNullOrEmpty(txtCorrective.Text))
        {
            correct = txtCorrective.Text;
        }
        if (!string.IsNullOrEmpty(txtInfrastructure.Text))
        {
            infrastruct = txtInfrastructure.Text;
        }
        if (!string.IsNullOrEmpty(txtNumberUnits.Text))
        {
            numberunit = txtNumberUnits.Text;
        }
        if (!string.IsNullOrEmpty(txtTerraceArea.Text))
        {
            terrac = txtTerraceArea.Text;
        }
        //------------------------ChOther Facilities---------------
        XmlDocument xmldocument=new XmlDocument();
        XmlNode _xmlListExperience = xmldocument.DocumentElement;
        XmlNode _xmlRoot = xmldocument.CreateNode(XmlNodeType.Element, "root", null);
        
        for (int i = 0; i < chOtherFacilities.Items.Count; i++)
        {
            if (chOtherFacilities.Items[i].Selected == true)
            {
                XmlNode _xmlNewnode = xmldocument.CreateNode(XmlNodeType.Element, "item", null);
                XmlNode _xmlIdNode = xmldocument.CreateNode(XmlNodeType.Element, "Id", null);
                _xmlIdNode.InnerXml = chOtherFacilities.Items[i].Value;
                _xmlNewnode.AppendChild(_xmlIdNode); 
                _xmlRoot.AppendChild(_xmlNewnode);
                //_xmlIdAttr.Value =
                //_xmlListExperience.Attributes.Append(_xmlIdAttr);
               // otherFacilities+=chOtherFacilities.Items[i].Value+",";
            }
        }
        xmldocument.AppendChild(_xmlRoot);
         otherFacilities = xmldocument.OuterXml;
        //if (otherFacilities != null)
        //{
        //    otherFacilities = otherFacilities.Substring(0,otherFacilities.Length-1);
        //}
       
                    //}
        //-------------------------ChFacilities-----------------------
         Experience = "<root>";
         for (int i = 0; i < chFacilities.Items.Count; i++)
         {
             if (chFacilities.Items[i].Selected == true)
             {

                 Experience += "<item><Id>" + chFacilities.Items[i].Value + "</Id></item>";
             }
         }
         Experience+= "</root>";

 

        //----------------------ChAssignment----------------------
  


        Assign = "<root>";
        for (int i = 0; i < chAssignmentType.Items.Count; i++)
        {
            if (chAssignmentType.Items[i].Selected == true)
            {

                Assign += "<item><Id>" + chAssignmentType.Items[i].Value + "</Id></item>";
            }
        }
        Assign += "</root>";
        //------------------------ChStatusResid-------------------



        StatusResid = "<root>";
        for (int i = 0; i < chStatusResidence.Items.Count; i++)
        {
            if (chStatusResidence.Items[i].Selected == true)
            {

                StatusResid += "<item><Id>" + chAssignmentType.Items[i].Value + "</Id></item>";
            }
        }
        StatusResid += "</root>";

        //--------------------------------------
        string usrId="0";
        if (!string.IsNullOrEmpty(hfUsrID.Value))
            usrId = hfUsrID.Value;
        

        DataRow Dr_Save = Melk.InsertRow(Function.GetIntegerValue(drpcity.SelectedValue), Convert.ToInt32(drpRegion.SelectedValue), txtAddress.Text, Function.GetIntegerValue(drpPosition.SelectedValue), Function.GetIntegerValue(drpMelkType.SelectedValue), Function.GetIntegerValue(drpMelkUse.SelectedValue), DateTime.Now, Function.GetNullString(Assign), Convert.ToDecimal(area), Convert.ToDecimal(Meter), Function.GetIntegerValue(txtInfrastructure.Text), Function.GetIntegerValue(drpDensity.SelectedValue), Convert.ToDecimal(lenght), Function.GetIntegerValue(drpCrossing.SelectedValue), Convert.ToDecimal(comerarea), Convert.ToDecimal(correct), Function.GetIntegerValue(drpView.SelectedValue), Function.GetIntegerValue(drpStatusDocument.SelectedValue), Function.GetNullString(StatusResid), Function.GetIntegerValue(drpAge.SelectedValue), Function.GetIntegerValue(drpFloors.SelectedValue), Function.GetIntegerValue(drpNumberFloors.SelectedValue), Function.GetIntegerValue(txtNumberUnits.Text), Function.GetIntegerValue(drpNumberBedroom.SelectedValue), Convert.ToDecimal(terrac), Function.GetIntegerValue(drpFlooring.SelectedValue), Function.GetIntegerValue(drpKitchenService.SelectedValue), Function.GetIntegerValue(drpWcService.SelectedValue), Function.GetIntegerValue(drpTell.SelectedValue), Function.GetDoubleValue(txtAllprice.Text), Function.GetDoubleValue(txtPriceOnemeter.Text), Function.GetDoubleValue(txtPricemortgage.Text), Function.GetDoubleValue(txtPriceRent.Text), Function.GetDoubleValue(txtPriceLoan.Text), txtDescription.Text, txtOtherFacilities.Text, Function.GetNullString(Experience), Function.GetIntegerValue(drpUnitAllPrice.SelectedValue), Function.GetIntegerValue(drpUnitPrice.SelectedValue), Function.GetIntegerValue(drpUnitPricemortgage.SelectedValue), Function.GetIntegerValue(drpUnitPriceRent.SelectedValue), Function.GetIntegerValue(drpUnitPriceLoan.SelectedValue), Function.GetNullString(otherFacilities), Convert.ToInt32(usrId), 1, txtName.Text, txtFamily.Text, txtEmail.Text, txtTell.Text, txtMobile.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "Code", txtcode.Text , "IsSpecial" , chIsSpecial.Checked });
      //  DataRow Dr_Save = MelkAttributes.InsertRow(Function.GetNotNullIntegerValue(drpMelk.SelectedValue), Function.GetIntegerValue(txtAssignmentTypeId_fk.Text), txtArea.Text, Function.GetIntegerValue(txtInfrastructure.Text), Function.GetIntegerValue(txtDensity.Text), txtLength.Text, txtCrossing.Text, txtCommercialAreas.Text, txtCorrective.Text, Function.GetIntegerValue(txtViewId_fk.Text), Function.GetIntegerValue(txtStatusDocumentId_fk.Text), Function.GetIntegerValue(txtStatusResidenceId_fk.Text), Function.GetIntegerValue(txtAgeId_fk.Text), Function.GetIntegerValue(txtFloorsId_fk.Text), Function.GetIntegerValue(txtNumberFloorsId_fk.Text), Function.GetIntegerValue(txtNumberUnitsId_fk.Text), Function.GetIntegerValue(txtNumberBedroomId_fk.Text), txtTerraceArea.Text, Function.GetIntegerValue(txtFlooringId_fk.Text), Function.GetIntegerValue(txtKitchenServiceId_fk.Text), Function.GetIntegerValue(txtWcServiceId_fk.Text), Function.GetIntegerValue(txtTellId_fk.Text), Function.GetDoubleValue(txtPriceOnemeter.Text), Function.GetDoubleValue(txtPricemortgage.Text), Function.GetDoubleValue(txtPriceRent.Text), Function.GetDoubleValue(txtPriceLoan.Text), txtDescription.Html, txtOtherFacilities.Html, Function.GetIntegerValue(txtFacilitiesId_fk.Text), Function.GetIntegerValue(txtLicenseId_fk.Text), Function.GetIntegerValue(txtUnitPrice.Text), Function.GetIntegerValue(txtUnitPricemortgage.Text), Function.GetIntegerValue(txtUnitPriceRent.Text), Function.GetIntegerValue(txtUnitPriceLoan.Text), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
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
    protected void chAssignmentType_SelectedIndexChanged(object sender, EventArgs e)
    {
       // for (int i = 0; i < chAssignmentType.Items.Count; i++)
        {
            //-------------
            txtAllprice.Enabled = false;
            txtPriceRent.Enabled = false;
            txtPricemortgage.Enabled = false;
           //  txtAllprice.Enabled = false;
            //-------------
            if (chAssignmentType.Items[0].Selected == true)
            {
                txtPricemortgage.Enabled = true;
            }
            //if (chAssignmentType.SelectedValue == "2")
            if (chAssignmentType.Items[1].Selected == true)
            {
                txtPriceRent.Enabled = true;
            }
           // if (chAssignmentType.SelectedValue == "3")
            if (chAssignmentType.Items[2].Selected == true)
            {
                // txtPriceOnemeter.Enabled = true;
                txtAllprice.Enabled = true;
            }
           // if (chAssignmentType.SelectedValue == "5")
            //if (chAssignmentType.Items[3].Selected == true)
            //{
            //    //  txtPriceOnemeter.Enabled = true;
            //    txtAllprice.Enabled = true;
            //}
            if (chAssignmentType.Items[4].Selected == true)
            {
                //  txtPriceOnemeter.Enabled = true;
                txtAllprice.Enabled = true;
            }
        }
    }
    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        drpcity.Enabled = true;
        DataTable dtRegion = Portal.Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
        if (drpProvince.SelectedValue == "0")
        {
            drpcity.Enabled = false;
            drpRegion.Enabled = false;
        }
        drpcity.DataSource = dtRegion;
        drpcity.DataTextField = "Name";
        drpcity.DataValueField = "Id";
        drpcity.DataBind();
        drpcity.Items.Insert(0, new ListItem("شهر", "0"));
    }
    protected void drpcity_SelectedIndexChanged(object sender, EventArgs e)
    {
        drpRegion.Enabled = true;
        DataTable dtRegion = Portal.Province.Region_SelectRow(Convert.ToInt32(drpcity.SelectedValue));
        if (dtRegion.Rows.Count == 0)
        {
            drpRegion.Enabled = false;
        }
        drpRegion.DataSource = dtRegion;
        drpRegion.DataTextField = "RegionName";
        drpRegion.DataValueField = "Id";
        drpRegion.DataBind();
        drpRegion.Items.Insert(0, new ListItem("همه مناطق", "0"));
    }
}