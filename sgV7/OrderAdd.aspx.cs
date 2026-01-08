using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class OrderAdd : System.Web.UI.Page
{
    //----------------------صفحه ایجاد سفارش جدید--------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                DataTable dt = Portal.Register.SelectRow(Convert.ToInt32(Session["UserId"].ToString()));

                if (dt != null && dt.Rows.Count > 0)
                    txtName.Text = dt.Rows[0]["Name"].ToString() + " " + dt.Rows[0]["LastName"].ToString();

                DataRow dr = Order.CreateCode();
                txtCode.Text = dr[0].ToString();
                PersianCalendar _calender = new PersianCalendar();
                string datenow = _calender.GetYear(DateTime.Now).ToString("0000") + "/" + _calender.GetMonth(DateTime.Now).ToString("00") + "/" + _calender.GetDayOfMonth(DateTime.Now).ToString("00");
                txtDate.Text = datenow;

            }
            else
            {
                divFirstInformation.Visible = false;
                lblLogin.Visible = true;
                lblLogin.Text = "کاربر گرامی برای استفاده از این بخش ابتدا عضو شوید.";
            }
        }
    }
    public void BindDrp()
    {
        //---------------------------------Method---------------------------------
        DataTable dtorderCart = Portal.OrderCart.SelectAll(null, null, new object[] {  });
        drpPublicOrderType.DataSource = dtorderCart;
        drpPublicOrderType.DataTextField = "CartType";
        drpPublicOrderType.DataValueField = "Id";
        drpPublicOrderType.DataBind();
        drpPublicOrderType.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
        //---------------------------------spetial---------------------------------
        DataTable dtAllSpecial = Portal.OrderSpecialService.SelectAllSpecial(new object[] { });
        chboxSpecialService.DataSource = dtAllSpecial;
        chboxSpecialService.DataTextField = "Title";
        chboxSpecialService.DataValueField = "Id";
        chboxSpecialService.DataBind();
       
        for (int i = 0; i < dtAllSpecial.Rows.Count;i++ )
        {
            chboxSpecialService.Items[i].Enabled = false;
        }
        //----------------------------------price---------------------------------
        DataTable dtPrice = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Price", "Value1", "True" });
        lblPriceType.Text = dtPrice.Rows[0]["Name"].ToString();

        drpPublicDimension.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
       
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (drpTypeOrder.SelectedValue == "1")
        {
            pnlPublicOrder.Visible = true;
            divOk.Visible = false;
            pnlPrivateOrder.Visible = false;
            BindDrp();
        }
        if (drpTypeOrder.SelectedValue == "2")
        {
            pnlPrivateOrder.Visible = true;
            divOk.Visible = false;
            pnlPublicOrder.Visible = false;
        }
    }
    protected void btnPrivateSubmit_Click(object sender, EventArgs e)
    {
        //------------------
        string name = hfImagenamePrivate.Value;
        string uploadId = null;
        if (hfImagenamePrivate.Value != "")
        {
            name = hfImagenamePrivate.Value;
        }

        if (FileUploadPrivate.HasFile || hfImagenamePrivate.Value != "")
        {
            string extension = null;
            extension = System.IO.Path.GetExtension(FileUploadPrivate.FileName).ToLower();
            if (hfImagename.Value != "")
            {
                extension = System.IO.Path.GetExtension(hfImagenamePrivate.Value).ToLower();
            }
            if (hfImagenamePrivate.Value == "")
                name = FileUploadPrivate.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;
            if (FileUploadPrivate.FileName != "" && hfImagenamePrivate.Value != "")
                name = hfImagenamePrivate.Value.Split('.')[0] + extension;

            string directory = Server.MapPath(@"~\Upload\FileUpload\PublicOrder\\");
            hfImagenamePrivate.Value = name;

            name = name.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;
            hfImagenamePrivate.Value = name;

            FileUploadPrivate.SaveAs(directory + name);
        }
        //-------------------
        //------------------insert------------------------------
        DataRow Dr_Save = Portal.Order.InsertRow(Convert.ToInt32(drpTypeOrder.SelectedValue), txtCode.Text, txtDate.Text, Convert.ToInt32(Session["UserId"]), new object[] { "TitleOrder", txtPrivateOrderName.Text, "TypePrivateOrder", txtPrivateOrderType.Text, "FileName", hfImagenamePrivate.Value, "description", txtDescription.Text, "Status",1 });


        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                register_message.Visible = true;
                lblMassage.Visible = true;
               // lblMassage.Text = "ثبت اطلاعات با موفقیت انجام شد";

                // ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('ثبت اطلاعات با موفقیت انجام شد');location.href='ListReportOrder.aspx';", true);
                // Response.Redirect("~/AIndex.aspx");
                // Response.Redirect(Page.GetRouteUrl("Home"));
            }

            else
            {
                register_message.Visible = true;
                lblMassage.Visible = true;
              //  lblMassage.Text = "ثبت اطلاعات با موفقیت انجام شد";
                //ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('ثبت اطلاعات با موفقیت انجام شد');location.href='ListReportOrder.aspx';", true);
                //Response.Redirect("~/AIndex.aspx");
                Response.Redirect(Page.GetRouteUrl("Home"));
            }
        }
    }
    protected void btnPublicSubmit_Click(object sender, EventArgs e)
    {
        //------------------
        string name = hfImagename.Value;
        string uploadId = null;
        if (hfImagename.Value != "")
        {
            name = hfImagename.Value;
        }

        if (FileUploadPublic.HasFile || hfImagename.Value != "")
        {
            string extension = null;
            extension = System.IO.Path.GetExtension(FileUploadPublic.FileName).ToLower();
            if (hfImagename.Value != "")
            {
                extension = System.IO.Path.GetExtension(hfImagename.Value).ToLower();
            }
            if (hfImagename.Value == "")
                name = FileUploadPublic.FileName.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;
            if (FileUploadPublic.FileName != "" && hfImagename.Value != "")
                name = hfImagename.Value.Split('.')[0] + extension;

            string directory = Server.MapPath(@"~\Upload\FileUpload\PublicOrder\\");
            hfImagename.Value = name;

            name = name.Split('.')[0] + DateTime.Now.Year.ToString() + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Millisecond + extension;
            hfImagename.Value = name;

            FileUploadPublic.SaveAs(directory + name);
            //}

            //----------------------check Credit-----------------------
            DataRow dtcredit = Credit.SelectRow(Convert.ToInt32(Session["UserId"]));
            string allcredit = "";

            if (dtcredit["credit"].ToString() == "")
            {
                allcredit = "0";
            }
            else
                allcredit = dtcredit["credit"].ToString();
            if (Convert.ToDouble(allcredit) >= (Convert.ToDouble(txtPublicPrice.Text)))
            {
                //------------------insert------------------------------
                DataRow Dr_Save = Portal.Order.InsertRow(Convert.ToInt32(drpTypeOrder.SelectedValue), txtCode.Text, txtDate.Text, Convert.ToInt32(Session["UserId"]), new object[] { "cartId", Convert.ToInt32(drpPublicOrderType.SelectedValue), "TitleOrder", txtPublicTitle.Text, "Count", Convert.ToInt32(drpPublicCount.SelectedItem.ToString()), "OrderDimensionsId", Convert.ToInt32(drpPublicDimension.SelectedValue), "Width", txtWidth.Text, "height", txtHeight.Text, "AllPrice", Convert.ToDouble(txtPublicPrice.Text), "DateOkDelivery", Convert.ToInt32(txtpublicDateOk.Text), "FileName", hfImagename.Value, "description", txtDescriptionPublic.Text, "Status", 1 });


                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                    {
                        register_message.Visible = true;
                        lblMassage.Visible = true;
                        lblMassage.Text = "ثبت اطلاعات با موفقیت انجام شد";

                        // ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('ثبت اطلاعات با موفقیت انجام شد');location.href='ListReportOrder.aspx';", true);
                        // Response.Redirect("~/AIndex.aspx");
                        // Response.Redirect(Page.GetRouteUrl("Home"));
                    }

                    else
                    {
                        register_message.Visible = true;
                        lblMassage.Visible = true;
                        lblMassage.Text = "ثبت اطلاعات با موفقیت انجام شد";
                        //ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "message", "alert('ثبت اطلاعات با موفقیت انجام شد');location.href='ListReportOrder.aspx';", true);
                        //Response.Redirect("~/AIndex.aspx");
                        Response.Redirect(Page.GetRouteUrl("Home"));
                    }
                }
            }
            else
            {
                register_message.Visible = true;
                lblMassage.Visible = true;
                lblMassage.Text = "کاربر گرامی اعتبار شما کافی نیست.";
            }
        }
        else
        {
            register_message.Visible = true;
            lblMassage.Visible = true;
            lblMassage.Text = "فایل سفارش خود را انتخاب کنید.";
        }

    }
    protected void drpPublicOrderType_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtorder = Portal.OrderDimension.SelectCart(Convert.ToInt32(drpPublicOrderType.SelectedValue));
        if (dtorder.Rows.Count > 0)
        {
            txtPublicPrice.Text =Convert.ToDouble(dtorder.Rows[0]["Price"]).ToString();
            txtpublicDateOk.Text = dtorder.Rows[0]["DateDelivery"].ToString();
            hfPrice.Value = txtPublicPrice.Text;
            hfDateOk.Value = txtpublicDateOk.Text;
            drpPublicDimension.DataSource = dtorder;
            drpPublicDimension.DataTextField = "Dimensions";
            drpPublicDimension.DataValueField = "Id";
            drpPublicDimension.DataBind();
            drpPublicDimension.SelectedValue = dtorder.Rows[0]["Id"].ToString();
           // drpPublicDimension.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
            hfDimension.Value = dtorder.Rows[0]["Price"].ToString();
            hfDimensionDate.Value = dtorder.Rows[0]["DateDelivery"].ToString();

            txtWidth.Text = dtorder.Rows[0]["Width"].ToString();
            txtHeight.Text = dtorder.Rows[0]["height"].ToString();
        }
        //----------------------------------------------
        DataTable dtSpecial = Portal.OrderSpecialService.SelectAll(null, null, new object[] { "CartId", Convert.ToInt32(drpPublicOrderType.SelectedValue) });
        for (int j = 0; j < chboxSpecialService.Items.Count;j++ )
        {
            for (int i = 0; i < dtSpecial.Rows.Count; i++)
            {
                chboxSpecialService.Items[j].Selected = false;
                if (chboxSpecialService.Items[j].Value == dtSpecial.Rows[i]["SpecialServiceId"].ToString())
                {
                    chboxSpecialService.Items[j].Enabled = true;
                }
            }
        }
        UpdatePanel1.Update();
     
    }

    protected void drpPublicDimension_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtorder = Portal.OrderDimension.SelectRow(Convert.ToInt32(drpPublicDimension.SelectedValue));
        hfPrice.Value = dtorder.Rows[0]["Price"].ToString();
        hfDateOk.Value = dtorder.Rows[0]["DateDelivery"].ToString();

        txtWidth.Text = dtorder.Rows[0]["Width"].ToString();
        txtHeight.Text = dtorder.Rows[0]["height"].ToString();

        txtPublicPrice.Text = (Convert.ToInt32(drpPublicCount.SelectedValue) * Convert.ToDouble(hfPrice.Value)).ToString() ;
        txtpublicDateOk.Text = (Convert.ToInt32(drpPublicCount.SelectedValue) * Convert.ToInt32(hfDateOk.Value)).ToString();
        hfDimension.Value = dtorder.Rows[0]["Price"].ToString();
        hfDimensionDate.Value = dtorder.Rows[0]["DateDelivery"].ToString();
        //hfDateOk.Value = txtpublicDateOk.Text;
        //drpPublicDimension.DataSource = dtorder;
        //drpPublicDimension.DataTextField = "Dimensions";
        //drpPublicDimension.DataValueField = "Id";
        //drpPublicDimension.DataBind();
        drpPublicDimension.SelectedValue = dtorder.Rows[0]["Id"].ToString();
        chboxSpecialService_SelectedIndexChanged(null,null);
        UpdatePanel1.Update();
    }

    protected void chboxSpecialService_SelectedIndexChanged(object sender, EventArgs e)
    {
        double chBoxPrice = 0;
        int chBoxDate = 0;
        if (chboxSpecialService.SelectedValue != "")
        {
            for (int i = 0; i < chboxSpecialService.Items.Count; i++)
            {
                if (chboxSpecialService.Items[i].Selected == true)
                {
                    DataTable dtSpecial = Portal.OrderSpecialService.SelectAll(null, null, new object[] { "SpecialServiceId", Convert.ToInt32(chboxSpecialService.Items[i].Value), "CartId", Convert.ToInt32(drpPublicOrderType.SelectedValue) });
                    chBoxPrice += Convert.ToDouble(dtSpecial.Rows[0]["Price"].ToString());
                    chBoxDate += Convert.ToInt32(dtSpecial.Rows[0]["DateDelivery"].ToString());

                }
            }
            txtPublicPrice.Text = (Convert.ToInt32(drpPublicCount.SelectedValue) * Convert.ToDouble(hfPrice.Value) + chBoxPrice).ToString();
            txtpublicDateOk.Text = (Convert.ToInt32(drpPublicCount.SelectedValue) * Convert.ToInt32(hfDateOk.Value) + chBoxDate).ToString();
            UpdatePanel1.Update();
        }
        else
        {
            txtPublicPrice.Text = (Convert.ToInt32(drpPublicCount.SelectedValue) * Convert.ToDouble(hfPrice.Value)).ToString();
            txtpublicDateOk.Text = (Convert.ToInt32(drpPublicCount.SelectedValue) * Convert.ToInt32(hfDateOk.Value)).ToString();
            UpdatePanel1.Update();
        }

    }
    protected void drpPublicCount_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpPublicOrderType.SelectedValue != "0")
        {
            txtPublicPrice.Text = (Convert.ToInt32(drpPublicCount.SelectedValue) * Convert.ToDouble(hfPrice.Value)).ToString();
            txtpublicDateOk.Text = (Convert.ToInt32(drpPublicCount.SelectedValue) * Convert.ToInt32(hfDateOk.Value)).ToString();
            // hfPrice.Value = txtPublicPrice.Text;
            //hfDateOk.Value = txtpublicDateOk.Text;
            UpdatePanel1.Update();
        }
    }
    protected void drpTypeOrder_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTypeOrder.SelectedValue == "1")
        {
            pnlPrivateOrder.Visible = false;
            divFirstInformation.Visible = true; 
            divOk.Visible = true;
        }
        if (drpTypeOrder.SelectedValue == "2")
        {
            pnlPublicOrder.Visible = false;
            divFirstInformation.Visible = true;
            divOk.Visible = true;
        }
    }
}