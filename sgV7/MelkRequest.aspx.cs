using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class MelkRequest : System.Web.UI.Page
{
    //-----------------------------وقتی کسی درخواست ملکی را داشته باشددر این قسمت ملک مورد نظر را درخواست میدهد تا ملک هایی که متناسب با خواسته او هستند را نشان دهد------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            pnlMain.Visible = false;
            divMessage.Visible = true;
            lblMessage.Text = @"کاربر گرامی  جهت ثبت ملک جدید ابتدا باید در سیستم عضو شوید.
   <br/>  1. در صورتی که قبلا عضو شده اید به صفحه ورود به سایت مراجعه فرمائید.
  <br/>  2. در صورت عدم عضویت به صفحه عضویت مراجعه فرمائید.";
            return;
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
                drpcity.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
                BindDrp();
                DataTable dt = UserRegister.SelectRow(Convert.ToInt32(Session["UserId"].ToString()));
                txtName.Text=dt.Rows[0]["Name"].ToString();
                txtFamily.Text = dt.Rows[0]["LastName"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtTell.Text = dt.Rows[0]["Tell"].ToString();
                txtMobile.Text = dt.Rows[0]["Mobile"].ToString();
            }
            catch { }
           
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
        chAssignmentType.DataSource = ds.Tables[2];
        chAssignmentType.DataTextField = "Name";
        chAssignmentType.DataValueField = "Value";
        chAssignmentType.DataBind();
        //------------------
        drpUnitPriceMortgage.DataSource = ds.Tables[15];
        drpUnitPriceMortgage.DataTextField = "Name";
        drpUnitPriceMortgage.DataValueField = "Value";
        drpUnitPriceMortgage.DataBind();
       
        drpUnitPriceRent.DataSource = ds.Tables[15];
        drpUnitPriceRent.DataTextField = "Name";
        drpUnitPriceRent.DataValueField = "Value";
        drpUnitPriceRent.DataBind();
        //-------------------
 
        drpUnitPrice.DataSource = ds.Tables[15];
        drpUnitPrice.DataTextField = "Name";
        drpUnitPrice.DataValueField = "Value";
        drpUnitPrice.DataBind();
        //-------------------
      

    }
    protected void drpProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        drpcity.Enabled = true;
        DataTable dtRegion = Portal.Province.SelectParent(Convert.ToInt32(drpProvince.SelectedValue));
        drpcity.DataSource = dtRegion;
        drpcity.DataTextField = "Name";
        drpcity.DataValueField = "Id";
        drpcity.DataBind();
        drpcity.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
    }

    protected void drpcity_SelectedIndexChanged(object sender, EventArgs e)
    {
        divRegion.Visible = true;
        chRegion.Enabled  = true;
        DataTable dtRegion = Portal.Province.Region_SelectRow(Convert.ToInt32(drpcity.SelectedValue));
        if (dtRegion.Rows.Count== 0)
        {
            divRegion.Visible = false; 
        }
      
        chRegion.DataSource = dtRegion;
        chRegion.DataTextField = "RegionName";
        chRegion.DataValueField = "Id";
        chRegion.DataBind();
       
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string Meter = "0";
        string Assign = null;
        string Region = null;
        int? unitPrice = null;
        int? UnitPriceMortage = null;
        int? unitPriceRent = null;
      
        if (!string.IsNullOrEmpty(txtMeter.Text))
        {
            Meter = txtMeter.Text;
        }  
        //----------------------ChAssignment----------------------
        for (int i = 0; i < chAssignmentType.Items.Count; i++)
        {
            if (chAssignmentType.Items[i].Selected == true)
            {
                Assign += chAssignmentType.Items[i].Value + ",";
            }
        }
        if (Assign != null)
        {
            Assign = Assign.Substring(0, Assign.Length - 1);
        }
        //----------------------ChRegion----------------------
        for (int i = 0; i < chRegion.Items.Count; i++)
        {
            if (chRegion.Items[i].Selected == true)
            {
                Region += chRegion.Items[i].Value + ",";
            }
        }
        if (Region != null)
        {
            Region = Region.Substring(0, Region.Length - 1);
        }
        if (!string.IsNullOrEmpty(txtLowPrice.Text) || !string.IsNullOrEmpty(txthighPrice.Text))
        {
            unitPrice =Convert.ToInt32(drpUnitPrice.SelectedValue);
        }
        if (!string.IsNullOrEmpty(txtLowPricemortage.Text) || !string.IsNullOrEmpty(txthighPricemortage.Text))
        {
            UnitPriceMortage = Convert.ToInt32(drpUnitPriceMortgage.SelectedValue);
        }
        if (!string.IsNullOrEmpty(txtLowPriceRent.Text) || !string.IsNullOrEmpty(txthighPriceRent.Text))
        {
            unitPriceRent = Convert.ToInt32(drpUnitPriceRent.SelectedValue);
        }
        if (Session["UserId"] == null)
        {
            pnlMain.Visible = false;
            divMessage.Visible = true;
            lblMessage.Text = @"کاربر گرامی  جهت درخواست ملک جدید ابتدا باید در سیستم عضو شوید.
          <br/>   1. در صورتی که قبلا عضو شده اید به صفحه ورود به سایت مراجعه فرمائید.
           <br/> 2. در صورت عدم عضویت به صفحه عضویت مراجعه فرمائید.";
        }
        else
        {
            DataRow Dr_Save =Portal.MelkRequest.InsertRow(Convert.ToInt32(Session["UserId"]), Function.GetIntegerValue(drpcity.SelectedValue), Region, Function.GetIntegerValue(drpMelkType.SelectedValue), Function.GetNullString(Assign), Function.GetIntegerValue(drpAge.SelectedValue), Function.GetIntegerValue(drpNumberBedroom.SelectedValue), Convert.ToDecimal(Meter), Function.GetDoubleValue(txtLowPricemortage.Text), Function.GetDoubleValue(txthighPricemortage.Text), Function.GetDoubleValue(txtLowPriceRent.Text), Function.GetDoubleValue(txthighPriceRent.Text), Function.GetDoubleValue(txtLowPrice.Text), Function.GetDoubleValue(txthighPrice.Text), UnitPriceMortage, unitPriceRent,unitPrice,DateTime.Now,0, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });
            int totalCount = 0;
            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                  divMessage.Visible = true;
                  pnlMain.Visible = false;
                    lblMessage.Text = "ثبت اطلاعات با موفقیت انجام شد";
                    totalCount = Portal.Melk.GetCountRequest(new object[] { "ProvinceId_fk", Function.GetIntegerValue(drpcity.SelectedValue), "Region", Region, "MelkTypeId_fk", Function.GetIntegerValue(drpMelkType.SelectedValue), "AssignmentTypeId_fk", Function.GetNullString(Assign), "AgeId_fk", (drpAge.SelectedValue) != "0" ? Function.GetIntegerValue(drpAge.SelectedValue) : null, "NumberBedroomId_fk", (drpNumberBedroom.SelectedValue) != "0" ? Function.GetIntegerValue(drpNumberBedroom.SelectedValue) : null, "Meter", (Meter)!="0" ? (Meter) : null, "LowPriceAll", (txtLowPrice.Text) != "" ? Function.GetDoubleValue(txtLowPrice.Text) : null, "highPriceAll", (txthighPrice.Text) != "" ? Function.GetDoubleValue(txthighPrice.Text) : null, "LowPricemortgage", (txtLowPricemortage.Text) != "" ? Function.GetDoubleValue(txtLowPricemortage.Text) : null, "highPricemortgage", (txthighPricemortage.Text) != "" ? Function.GetDoubleValue(txthighPricemortage.Text) : null, "LowPriceRent", (txtLowPriceRent.Text) != "" ? Function.GetDoubleValue(txtLowPriceRent.Text) : null, "highPriceRent", (txthighPriceRent.Text) != "" ? Function.GetDoubleValue(txthighPriceRent.Text) : null, "UnitPriceAll", unitPrice, "UnitPricemortgage",UnitPriceMortage, "UnitPriceRent",unitPriceRent, "Show", 1 });
                    if(totalCount!=0)
                    lblMessage.Text +=totalCount+ " مورد ملک مطابق با درخواست شما به لیست علاقه مندی های شما اضافه شد. ";
                   
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
    }

   
}