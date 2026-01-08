using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Module_ProductComment : System.Web.UI.UserControl
{
    public string productId { get; set; }
    public int Showcomment { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        pageLoad();

    }
    public void pageLoad()
    {
        // if(Showcomment==1){
        DataTable Dt_Command = Comment.SelectAll(null, null, new object[] { "NewsId", Convert.ToInt32(productId), "IsShow", true });
        repProductCommand.DataSource = Dt_Command;
        repProductCommand.DataBind();
        // }
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        bool show = false;
        if (Showcomment == 1)
        {
            show = true;
        }
        // DataRow Dr_Save = Comment.InsertRow(txtContactModule.Text, Convert.ToInt32(productId), txtEmailModule.Text, txtNameModule.Text, show, new object[] { "TypeTable", (Int16)EnumHelper.EnumTableType.Product, "Title",txtTitleModule.Text });

        // DataRow Dr_Save = Portal.ProductComment.InsertRow(txtNameModule.Text,Convert.ToInt32(productId), txtEmailModule.Text, null, txtTitleModule.Text, txtContactModule.Text, new object[] { });
        //if (Dr_Save != null)
        //{
        //    if (Convert.ToBoolean(Dr_Save[0]))
        //    {
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", Resources.Resource.RegistrationWasSuccessful), true);
        //        txtContactModule.Text = "";
        //        txtEmailModule.Text = "";
        //        //txtFamily.Text = "";
        //        //txtMobile.Text = "";
        //        txtNameModule.Text = "";
        //        txtTitleModule.Text = "";
        //    }
        //    if (Showcomment == 1)
        //    {
        //        pageLoad();
        //    }
        //}
    }
}