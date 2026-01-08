using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_InstallmentPaymentInfoEdit : System.Web.UI.Page
{
     public static string  hallId = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["Admin"] == null)
        //{
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
        //    return;

        //}
        if (!IsPostBack)
        {
            //if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            //{
            //    if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 86))
            //        Response.Redirect("NoAccess.aspx");
            //    else
            //    {
            //        DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 86);
            //        ViewState.Add("Permission", dtpermisson);
            //        if (!Check(3))
            //            Response.Redirect("NoAccess.aspx");
            //    }
            //}
           
            if (Request.QueryString["Id"] != null)
            {
                BindData();
                
            }
           

            
        }
    }
    protected bool Check(int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        DataTable dtpermisson = (DataTable)ViewState["Permission"];
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
   
    
    
    public void BindData()
    {

        DataTable dt = InstallmentPayment.InstallmentPaymentInfo_SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        txtcheckNumber.Text = dt.Rows[0]["CheckNumber"].ToString();
        CheckDate.Text = dt.Rows[0]["CheckDate"] !=null && dt.Rows[0]["CheckDate"].ToString().Length>0 ? Function.ConvertToShamsi((DateTime)dt.Rows[0]["CheckDate"]):""; 
        txtPrice.Text = dt.Rows[0]["CheckPrice"].ToString();
        txtBank.Text = dt.Rows[0]["CheckBank"].ToString();
        



    }
   
   
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
       
                
            DataRow Dr_Save = InstallmentPayment.InstallmentPaymentInfoSave( new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]), "CheckNumber",txtcheckNumber.Text, "CheckDate", (DateTime)PublicMethod.ConvertToMiladi(CheckDate.Text), "CheckPrice",txtPrice.Text, "CheckBank" ,txtBank.Text });
            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ویرایش رکورد با مشکل مواجه شده است"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ویرایش رکورد با مشکل مواجه شده است"), true);

        
        
    }

  
}