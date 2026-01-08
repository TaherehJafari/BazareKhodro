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
using System.Drawing.Imaging;
using System.Configuration;

public partial class Admin_Melk : System.Web.UI.Page
{
    //  //version ba sabte nam az 1ta 3 baraye version ghabl bode k sabtenam dashte

    //------------------------------وقتی کسی بخواهد ملکی را برای فروش یا رهن یا اجاره در سایت بسپارد------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        //version ba sabte nam 1
////////////        if (Session["UserId"] == null)
////////////        {
////////////            pnlMain.Visible = false;
////////////            lblMessage.Visible = true;
////////////            lblMessage.Text = @"کاربر گرامی  جهت ثبت ملک جدید ابتدا باید در سیستم عضو شوید.
////////////   <br/>  1. در صورتی که قبلا عضو شده اید به صفحه ورود به سایت مراجعه فرمائید.
////////////   <br/> 2. در صورت عدم عضویت به صفحه عضویت مراجعه فرمائید.";
////////////            return;
////////////        }

          //version ba sabte nam -----end 1
        if (FileUpload.PostedFile != null)
        {
            Response.Write("<p>" + FileUpload.PostedFile.FileName + "</p>");
        }
        if (!IsPostBack)
        {
            try
        {
            DataTable Dt_Province = Function.AddFirstRow(Province.SelectParent(0), "Id", "انتخاب نشده");
            //var ProvinceVar = Province.SelectParent();
            drpProvince.DataSource = Dt_Province;
            drpProvince.DataTextField = "Name";
            drpProvince.DataValueField = "Id";
            drpProvince.DataBind();
            drpProvince.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
            drpcity.Items.Insert(0, new ListItem("شهر", "0"));
            drpRegion.Items.Insert(0, new ListItem("همه مناطق", "0"));
            DataTable dt_otherFacilities = Portal.Facilities.SelectAll(null, null, new object[] { });
            //emkanat
            chOtherFacilities.DataSource = dt_otherFacilities;
            chOtherFacilities.DataTextField = "NameFacilities";
            chOtherFacilities.DataValueField = "Id";
            chOtherFacilities.DataBind();

            // //version ba sabte nam 2
            //////DataTable dt = UserRegister.SelectRow(Convert.ToInt32(Session["UserId"].ToString()));
            //////txtName.Text = dt.Rows[0]["Name"].ToString();
            //////txtFamily.Text = dt.Rows[0]["LastName"].ToString();
            //////txtEmail.Text = dt.Rows[0]["Email"].ToString();
            //////txtTell.Text = dt.Rows[0]["Tell"].ToString();
            //////txtMobile.Text = dt.Rows[0]["Mobile"].ToString();
           // chOtherFacilities.Items.Insert(0, new ListItem(null, null));

            //--------------------- //version ba sabte nam end 2
            BindDrp();
           // PageDrop();
        }
        catch { }
            if (Request.QueryString["Id"] != "")
                BindData();
            GetSizeImage();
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

    }
    public void BindData()
    {
        DataSet DsAll = Melk.SelectRow(Convert.ToInt32(Request["Id"]));
        DataTable Dt_Melk = DsAll.Tables[0];
        DataTable Dt_Facility = DsAll.Tables[1];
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
            chIsSpecial.Checked = Convert.ToBoolean(Dt_Melk.Rows[0]["IsSpecial"].ToString());
            //-------------------------------------
            // drpMelk.SelectedValue = Function.GetNullString(Dt_MelkAttributes.Rows[0]["MelkId_fk"]);
           // string[] a = Dt_Melk.Rows[0]["AssignmentTypeId_fk"].ToString().Split(',');
            //for (int i = 0; i <a. ;i++ )
            if (Dt_Melk.Rows[0]["AssignmentTypeId_fk"].ToString() != "")
            {
                foreach (string value in Dt_Melk.Rows[0]["AssignmentTypeId_fk"].ToString().Split(','))
                {
                    int val = Convert.ToInt32(value);
                    chAssignmentType.Items[val - 1].Selected = true;
                }
            }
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
            
            if (Dt_Melk.Rows[0]["StatusResidenceId_fk"].ToString() != "")
            {
                foreach (string value in Dt_Melk.Rows[0]["StatusResidenceId_fk"].ToString().Split(','))
                {
                    int val = Convert.ToInt32(value);
                    chStatusResidence.Items[val - 1].Selected = true;
                }
            }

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
            if (Dt_Melk.Rows[0]["FacilitiesId_fk"].ToString() != "")
            {
                foreach (string value in Dt_Melk.Rows[0]["FacilitiesId_fk"].ToString().Split(','))
                {
                    int val = Convert.ToInt32(value);
                    chFacilities.Items[val - 1].Selected = true;
                }
            }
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
            for (int i = 0; i < Dt_Facility.Rows.Count; i++)
            {
                int facId = Convert.ToInt32(Dt_Facility.Rows[i]["FacilitiesId_fk"].ToString());
                chOtherFacilities.Items[facId - 1].Selected = true;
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
        string numberunit = null;
        string terrac = "0";
        string otherFacilities = null;
        string Experience = null;
        string Facility = null;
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
        //XmlDocument xmldocument=new XmlDocument();
        //XmlNode _xmlListFacility = xmldocument.DocumentElement;
        //XmlNode _xmlRoot = xmldocument.CreateNode(XmlNodeType.Element, "root", null);

        //for (int i = 0; i < chOtherFacilities.Items.Count; i++)
        //{
        //    if (chOtherFacilities.Items[i].Selected == true)
        //    {
        //        XmlNode _xmlNewnode = xmldocument.CreateNode(XmlNodeType.Element, "Item", null);
        //        XmlNode _xmlIdNode = xmldocument.CreateNode(XmlNodeType.Element, "Id", null);
        //        _xmlIdNode.InnerXml = chOtherFacilities.Items[i].Value;
        //        _xmlNewnode.AppendChild(_xmlIdNode); 
        //        _xmlRoot.AppendChild(_xmlNewnode);
        //    }
        //}
        //xmldocument.AppendChild(_xmlRoot);
        // otherFacilities = xmldocument.OuterXml;
        ////-------------------------ChFacilities-----------------------
        //for (int i = 0; i < chFacilities.Items.Count; i++)
        //{
        //    if (chFacilities.Items[i].Selected == true)
        //    {

        //        Facility += chFacilities.Items[i].Value + ",";
        //    }
        //}
        //if (Facility !=null)
        //{
        //    Facility = Facility.Substring(0,Facility.Length-1);
        //}
        ////----------------------ChAssignment----------------------
        //for (int i = 0; i < chAssignmentType.Items.Count; i++)
        //{
        //    if (chAssignmentType.Items[i].Selected == true)
        //    {
        //        Assign += chAssignmentType.Items[i].Value + ",";
        //    }
        //}
        //if (Assign != null)
        //{
        //    Assign = Assign.Substring(0,Assign.Length-1);
        //}
        //if (Assign == null)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('نوع واگذاری را مشخص نمایید');", true);  
        //  //  ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "نوع واگذاری را مشخص نمایید"), true);
        //    return;
        //}
        ////------------------------ChStatusResid-------------------
        //for (int i = 0; i < chStatusResidence.Items.Count; i++)
        //{
        //    if (chStatusResidence.Items[i].Selected == true)
        //    {
        //        StatusResid += chStatusResidence.Items[i].Value + ",";
        //    }
        //}
        //if (StatusResid !=null)
        //{
        //    StatusResid = StatusResid.Substring(0,StatusResid.Length- 1);
        //}


        XmlDocument xmldocument = new XmlDocument();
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
        Facility = "<root>";
        for (int i = 0; i < chFacilities.Items.Count; i++)
        {
            if (chFacilities.Items[i].Selected == true)
            {

                Facility += "<item><Id>" + chFacilities.Items[i].Value + "</Id></item>";
            }
        }
        Facility += "</root>";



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
        //--------------------------------------
        // //version ba sabte nam 
        ////////        if (Session["UserId"] == null)
        ////////        {
        ////////            pnlMain.Visible = false;
        ////////            lblMessage.Visible = true;
        ////////            lblMessage.Text = @"کاربر گرامی  جهت ثبت ملک جدید ابتدا باید در سیستم عضو شوید.
        ////////     1. در صورتی که قبلا عضو شده اید به صفحه ورود به سایت مراجعه فرمائید.
        ////////    2. در صورت عدم عضویت به صفحه عضویت مراجعه فرمائید.";
        ////////        }
        ////////        else        
        ////////if (Session["UserId"] != null)
        ////////{
        ////////  DataRow Dr_Save = Melk.InsertRow(Function.GetIntegerValue(drpcity.SelectedValue), Convert.ToInt32(drpRegion.SelectedValue), txtAddress.Text, Function.GetIntegerValue(drpPosition.SelectedValue), Function.GetIntegerValue(drpMelkType.SelectedValue), Function.GetIntegerValue(drpMelkUse.SelectedValue), DateTime.Now, Function.GetNullString(Assign), Convert.ToDecimal(area), Convert.ToDecimal(Meter), Function.GetIntegerValue(infrastruct), Function.GetIntegerValue(drpDensity.SelectedValue), Convert.ToDecimal(lenght), Function.GetIntegerValue(drpCrossing.SelectedValue), Convert.ToDecimal(comerarea), Convert.ToDecimal(correct), Function.GetIntegerValue(drpView.SelectedValue), Function.GetIntegerValue(drpStatusDocument.SelectedValue), Function.GetNullString(StatusResid), Function.GetIntegerValue(drpAge.SelectedValue), Function.GetIntegerValue(drpFloors.SelectedValue), Function.GetIntegerValue(drpNumberFloors.SelectedValue), Function.GetIntegerValue(numberunit), Function.GetIntegerValue(drpNumberBedroom.SelectedValue), Convert.ToDecimal(terrac), Function.GetIntegerValue(drpFlooring.SelectedValue), Function.GetIntegerValue(drpKitchenService.SelectedValue), Function.GetIntegerValue(drpWcService.SelectedValue), Function.GetIntegerValue(drpTell.SelectedValue), Function.GetDoubleValue(txtAllprice.Text), Function.GetDoubleValue(txtPriceOnemeter.Text), Function.GetDoubleValue(txtPricemortgage.Text), Function.GetDoubleValue(txtPriceRent.Text), Function.GetDoubleValue(txtPriceLoan.Text), txtDescription.Text, txtOtherFacilities.Text, Function.GetNullString(Facility), Function.GetIntegerValue(drpUnitPriceLoan.SelectedValue), Function.GetIntegerValue(drpUnitPrice.SelectedValue), Function.GetIntegerValue(drpUnitPricemortgage.SelectedValue), Function.GetIntegerValue(drpUnitPriceRent.SelectedValue), Function.GetIntegerValue(drpUnitPriceLoan.SelectedValue), Function.GetNullString(otherFacilities), Convert.ToInt32(Session["UserId"].ToString()), 0, txtName.Text, txtFamily.Text, txtTell.Text, txtEmail.Text, txtMobile.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "Code", txtcode.Text });

        //  //version ba sabte nam end 
        DataRow Dr_Save = Melk.InsertRow(Function.GetIntegerValue(drpcity.SelectedValue), Convert.ToInt32(drpRegion.SelectedValue), txtAddress.Text, Function.GetIntegerValue(drpPosition.SelectedValue), Function.GetIntegerValue(drpMelkType.SelectedValue), Function.GetIntegerValue(drpMelkUse.SelectedValue), DateTime.Now, Function.GetNullString(Assign), Convert.ToDecimal(area), Convert.ToDecimal(Meter), Function.GetIntegerValue(infrastruct), Function.GetIntegerValue(drpDensity.SelectedValue), Convert.ToDecimal(lenght), Function.GetIntegerValue(drpCrossing.SelectedValue), Convert.ToDecimal(comerarea), Convert.ToDecimal(correct), Function.GetIntegerValue(drpView.SelectedValue), Function.GetIntegerValue(drpStatusDocument.SelectedValue), Function.GetNullString(StatusResid), Function.GetIntegerValue(drpAge.SelectedValue), Function.GetIntegerValue(drpFloors.SelectedValue), Function.GetIntegerValue(drpNumberFloors.SelectedValue), Function.GetIntegerValue(numberunit), Function.GetIntegerValue(drpNumberBedroom.SelectedValue), Convert.ToDecimal(terrac), Function.GetIntegerValue(drpFlooring.SelectedValue), Function.GetIntegerValue(drpKitchenService.SelectedValue), Function.GetIntegerValue(drpWcService.SelectedValue), Function.GetIntegerValue(drpTell.SelectedValue), Function.GetDoubleValue(txtAllprice.Text), Function.GetDoubleValue(txtPriceOnemeter.Text), Function.GetDoubleValue(txtPricemortgage.Text), Function.GetDoubleValue(txtPriceRent.Text), Function.GetDoubleValue(txtPriceLoan.Text), txtDescription.Text, txtOtherFacilities.Text, Function.GetNullString(Facility), Function.GetIntegerValue(drpUnitAllPrice.SelectedValue), Function.GetIntegerValue(drpUnitPrice.SelectedValue), Function.GetIntegerValue(drpUnitPricemortgage.SelectedValue), Function.GetIntegerValue(drpUnitPriceRent.SelectedValue), Function.GetIntegerValue(drpUnitPriceLoan.SelectedValue), Function.GetNullString(otherFacilities), 1, 0, txtName.Text, txtFamily.Text, txtEmail.Text, txtTell.Text, txtMobile.Text, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "Code", txtcode.Text, "IsSpecial", chIsSpecial.Checked });

        // DataRow Dr_Save = Melk.InsertRow(Function.GetIntegerValue(drpcity.SelectedValue), Convert.ToInt32(drpRegion.SelectedValue), txtAddress.Text, Function.GetIntegerValue(drpPosition.SelectedValue), Function.GetIntegerValue(drpMelkType.SelectedValue), Function.GetIntegerValue(drpMelkUse.SelectedValue), DateTime.Now, Function.GetNullString(Assign), Convert.ToDecimal(area), Convert.ToDecimal(Meter), Function.GetIntegerValue(infrastruct), Function.GetIntegerValue(drpDensity.SelectedValue), Convert.ToDecimal(lenght), Function.GetIntegerValue(drpCrossing.SelectedValue), Convert.ToDecimal(comerarea), Convert.ToDecimal(correct), Function.GetIntegerValue(drpView.SelectedValue), Function.GetIntegerValue(drpStatusDocument.SelectedValue), Function.GetNullString(StatusResid), Function.GetIntegerValue(drpAge.SelectedValue), Function.GetIntegerValue(drpFloors.SelectedValue), Function.GetIntegerValue(drpNumberFloors.SelectedValue), Function.GetIntegerValue(numberunit), Function.GetIntegerValue(drpNumberBedroom.SelectedValue), Convert.ToDecimal(terrac), Function.GetIntegerValue(drpFlooring.SelectedValue), Function.GetIntegerValue(drpKitchenService.SelectedValue), Function.GetIntegerValue(drpWcService.SelectedValue), Function.GetIntegerValue(drpTell.SelectedValue), Function.GetDoubleValue(txtAllprice.Text), Function.GetDoubleValue(txtPriceOnemeter.Text), Function.GetDoubleValue(txtPricemortgage.Text), Function.GetDoubleValue(txtPriceRent.Text), Function.GetDoubleValue(txtPriceLoan.Text), txtDescription.Text, txtOtherFacilities.Text, Function.GetNullString(Facility), Function.GetIntegerValue(drpUnitPrice.SelectedValue), Function.GetIntegerValue(drpUnitPricemortgage.SelectedValue), Function.GetIntegerValue(drpUnitAllPrice.SelectedValue), Function.GetIntegerValue(drpUnitPriceRent.SelectedValue), Function.GetIntegerValue(drpUnitPriceLoan.SelectedValue), Function.GetNullString(otherFacilities),1,0, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]),"Code",txtcode.Text });
        //=============================================================Insert Image==================================
        string name = hfImagename.Value;

        if (FileUpload.HasFile)
        {
            string extension = null;
            extension = System.IO.Path.GetExtension(FileUpload.FileName).ToLower();
            if ((extension != ".jpg") && (extension != ".gif") && (extension != ".bmp") && (extension != ".png") && (extension != ".dib") && (extension != ".jpeg") && (extension != ".jpe") && (extension != ".jfif") && (extension != ".tif") && (extension != ".tiff"))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("ShowAlert('{0}')", "فایل ارسالی باید تصویر باشد"), true);
                return;
            }
            else
            {

                if (hfImagename.Value == "")
                    name = FileUpload.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;

                int newWidth = 50;
                int newHeight = 50;//newWidth / sngRatio;
                int LargWidth = 200;
                int LargHeight = 200;
                //  DataTable dt = Portal.Setting.SelectRow(Convert.ToInt32(drpPublic.SelectedValue), ConfigurationManager.AppSettings["Master"].ToString(), "Image");
                //if (dt.Rows.Count > 0)
                //{
                if (lblSizeImageSmall.Value != "")
                {
                    newWidth = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[0]);
                    newHeight = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[1]);
                }
                if (lblSizeImageW.Text != "")
                {
                    LargWidth = Convert.ToInt32(lblSizeImageW.Text);
                    LargHeight = Convert.ToInt32(lblSizeImageH.Text);
                }
                //}


                Bitmap bmp1 = new Bitmap(FileUpload.FileContent);
                ImageCodecInfo PngEncoder = GetEncoder(ImageFormat.Jpeg);
                switch (extension)
                {
                    case ".gif":
                        PngEncoder = GetEncoder(ImageFormat.Gif);
                        break;
                    case ".png":
                        PngEncoder = GetEncoder(ImageFormat.Png);
                        break;
                }


                System.Drawing.Imaging.Encoder myEncoder = System.Drawing.Imaging.Encoder.Quality;
                EncoderParameters myEncoderParameters = new EncoderParameters(1);
                EncoderParameter myEncoderParameter = new EncoderParameter(myEncoder, 80L);
                myEncoderParameters.Param[0] = myEncoderParameter;

                #region small

                string directory = Server.MapPath(@"~\Upload\Image\Small\\");
                if (extension == ".gif")
                    bmp1.Save(directory + name);
                else
                {
                    Bitmap lBMPS = new Bitmap(bmp1, newWidth, newHeight);
                    Graphics oGraphicsS = Graphics.FromImage(lBMPS);
                    oGraphicsS.SmoothingMode = SmoothingMode.HighQuality;
                    oGraphicsS.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    oGraphicsS.DrawImage(bmp1, 0, 0, newWidth, newHeight);
                    ImageConverter small = new ImageConverter();
                    byte[] byS = (byte[])small.ConvertTo(lBMPS, typeof(byte[]));
                    if (byS.Length >= 150000 || extension == ".jpg")
                    {
                        lBMPS.Save(directory + name, GetEncoder(ImageFormat.Jpeg), myEncoderParameters);

                    }
                    else
                    {
                        if (extension == ".png")
                            lBMPS.Save(directory + name, PngEncoder, myEncoderParameters);

                    }
                }
                #endregion small

                #region Large


                string directoryNortmal = Server.MapPath(@"~\Upload\Image\Large\\");


                if (bmp1.Size.Height == LargHeight && bmp1.Size.Width == LargWidth)
                {
                    FileUpload.SaveAs(directoryNortmal + name);
                }
                else
                {
                    Bitmap lBMP = new Bitmap(bmp1, LargWidth, LargHeight);
                    if (extension == ".gif")
                        lBMP.Save(directoryNortmal + name);
                    else
                    {
                        Graphics oGraphicsl = Graphics.FromImage(lBMP);
                        oGraphicsl.SmoothingMode = SmoothingMode.AntiAlias;
                        oGraphicsl.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        oGraphicsl.DrawImage(bmp1, 0, 0, LargWidth, LargHeight);
                        ImageConverter ss = new ImageConverter();
                        byte[] by = (byte[])ss.ConvertTo(lBMP, typeof(byte[]));



                        if (by.Length >= 150000 || extension == ".jpg")
                        {

                            lBMP.Save(directoryNortmal + name, GetEncoder(ImageFormat.Jpeg), myEncoderParameters);

                        }
                        else
                        {
                            if (extension == ".png")
                                lBMP.Save(directoryNortmal + name, PngEncoder, myEncoderParameters);

                        }
                    }
                }
                #endregion


            }
        }
        string Url = null;
        if (Function.GetNullString(txtAdress.Text) != null)
            if (txtAdress.Text.ToString().StartsWith("http"))
                Url = txtAdress.Text;
            else
                Url = "http://" + txtAdress.Text;

        DataRow Dr_SaveImage = Portal.Image.InsertRow(Function.GetNullString(name), 13, Url, txttitle.Text, Function.GetNotNullIntegerValue(Session["UserId"]), DateTime.Now, string.Empty,null, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "MasterPage", ConfigurationManager.AppSettings["Master"].ToString(), "Melk", Function.GetNullString(Dr_Save["melkId"].ToString()), "IsShow", 1 });

        //=====================================================================================================
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('ثبت اطلاعات با موفقیت انجام شد');location.href='Temp73Index.aspx';", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                lblMessage.Text = "ثبت رکورد با مشکل مواجه شده است";
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            lblMessage.Text = "ثبت رکورد با مشکل مواجه شده است";
        }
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

    //public void PageDrop()
    //{
    //    DataTable dt = Portal.TbPublic.SelectAll(null, null, new object[] { "Keyword", "Image", "MasterName", ConfigurationManager.AppSettings["Master"].ToString() });
    //    drpPublic.DataSource = dt;
    //    drpPublic.DataTextField = "Name";
    //    drpPublic.DataValueField = "Value";
    //    drpPublic.DataBind();
    //    if (Request.QueryString["Melk"] != "")
    //    {
    //        drpPublic.SelectedValue = "13";
    //        drpPublic.Enabled = false;
    //        //txtShow.InnerHtml = "نمایش به عنوان پیش فرض";
    //        //chbShow.Checked = true;
    //        //chbShow.Enabled = false;
    //    }
    //}

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        Portal.Image.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        //    UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }

    private ImageCodecInfo GetEncoder(ImageFormat format)
    {

        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();

        foreach (ImageCodecInfo codec in codecs)
        {
            if (codec.FormatID == format.Guid)
            {
                return codec;
            }
        }
        return null;
    }


    protected void drpPublic_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetSizeImage();
    }

    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(13, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
            lblSizeImageSmall.Value = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();
        }
    }
}