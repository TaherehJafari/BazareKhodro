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

public partial class Admin_Concert_AddUserCategory : System.Web.UI.Page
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
           
           if (Request.QueryString["Id"] != "0")
           {
               BindData();
             
           }
                
          
        }
    }
    //protected bool Check(int ButtonId)
    //{
    //    if (bool.Parse(Session["IsSysAdmin"].ToString()))
    //        return true;
    //    bool ret = false;
    //    DataTable dtpermisson = (DataTable)ViewState["Permission"];
    //    IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString()) select t;
    //    if (query.Any())
    //    {
    //        ret = true;
    //    }
    //    return ret;
    //}
    
    
    
    public void BindData()
    {
       
        DataTable dt = UserGroups.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        txtName.Text = dt.Rows[0]["Title"].ToString();
        chActive.Checked =bool.Parse(dt.Rows[0]["Active"].ToString() );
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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
           


            DataRow Dr_Save = UserGroups.InsertRow(txtName.Text, Convert.ToInt32(Request.QueryString["IdParent"]),  chActive.Checked, new object[] { "Id", (Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"])});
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
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

            return;
        }
    }

  
}