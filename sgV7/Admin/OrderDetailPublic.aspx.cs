using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_OrderDetailPublic : System.Web.UI.Page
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
               drpBind();
            if (Request.QueryString["Id"] != "")
                BindData();
        }
    }
    public void BindData()
    {

        DataTable dt = Portal.Order.SelectRow(Convert.ToInt32(Request["Id"]));
        lblRegId.Text = dt.Rows[0]["AllName"].ToString();
        hfRegId.Value = dt.Rows[0]["RegisterId"].ToString();
        lblCode.Text = dt.Rows[0]["Code"].ToString();
        lblDate.Text = dt.Rows[0]["CreateDate"].ToString();
        lblOrderType.Text = dt.Rows[0]["OrderType"].ToString();
        lblUserId.Text = dt.Rows[0]["AllName"].ToString();
        lblCartType.Text = dt.Rows[0]["CartType"].ToString();
        lblTitle.Text = dt.Rows[0]["TitleOrder"].ToString();
        lblCount.Text = dt.Rows[0]["Count"].ToString();
        lblDimensions.Text = dt.Rows[0]["Dimensions"].ToString();
        lblPrice.Text = dt.Rows[0]["AllPrice"].ToString();
        lblTime.Text = dt.Rows[0]["DateOkDelivery"].ToString();
        lblDescription.Text = dt.Rows[0]["Description"].ToString();
        btnDownload.CommandArgument = dt.Rows[0]["FileName"].ToString();
        btnDownload.CommandName = dt.Rows[0]["TitleOrder"].ToString();
        drpChangeStatus.SelectedValue = dt.Rows[0]["StatusId"].ToString();
        if (dt.Rows[0]["FileName"].ToString() != "")
        {
            divFile.Visible = true;
        }
    }
    public void drpBind()
    {
        //-----------------------status---------------
        DataTable dtStatus = Portal.TbPublic.SelectAllValue(null, null, new object[] { "KeyWord", "OrderStatus" });
        drpChangeStatus.DataSource = dtStatus;
        drpChangeStatus.DataTextField = "Name";
        drpChangeStatus.DataValueField = "Value";
        drpChangeStatus.DataBind();
      //  drpChangeStatus.Items.Insert(0, new ListItem("انتخاب کنید", "0"));
      //  drpChangeStatus.SelectedValue = "1";
    }

    protected void btnchangeStatus_Click(object sender, EventArgs e)
    { 
        DataRow dtcredit = Credit.SelectRow(Convert.ToInt32(hfRegId.Value));
        string allcredit = "";
        if (dtcredit["Allcredit"].ToString() == "")
        {
            allcredit = "0";
        }
        else
            allcredit = dtcredit["Allcredit"].ToString();
        if (Convert.ToDouble(allcredit) >= (Convert.ToDouble(lblPrice.Text)))
        {
            DataRow Dr_Save = Order.UpdateStatus(Convert.ToInt32(Request["Id"]),Convert.ToInt32(drpChangeStatus.SelectedValue), new object[] { });
       
       
        if (drpChangeStatus.SelectedValue == "5")
        {
            DataRow Dr_Credit = Credit.InsertRow(Convert.ToInt32(hfRegId.Value), lblPrice.Text, DateTime.Now, new object[] { "CreditType", 2, "Status",1 });
        }
      
        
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
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  اعتبار این کاربر برای سفارش کافی نمی باشد."), true);
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            string strURL = btn.CommandArgument;
            string _exeption = Path.GetExtension(strURL);
            string fileName = btn.CommandName;
            // string strURL = hfImagename.Value;
            if (strURL != "")
            {
                WebClient req = new WebClient();
                HttpResponse response = HttpContext.Current.Response;
                response.Clear();
                response.ClearContent();
                response.ClearHeaders();
                response.Buffer = true;
                //  response.AddHeader("Content-Disposition", "attachment;filename=\"" + Server.MapPath(strURL) + "\"");
                response.AddHeader("Content-Disposition", "attachment;filename=" + fileName + _exeption + ";");
                byte[] data = req.DownloadData(Server.MapPath(@"~\Upload\FileUpload\PublicOrder\\" + strURL));
                response.BinaryWrite(data);
                response.End();
            }
       else{
                lblMessage.Visible=true;
                lblMessage.Text = "فایل مورد نظر موجود نمی باشد.";
            } 
        }
            
        catch (Exception ex)
        {
        }
    }

}