using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;

public partial class Admin_Concert_EventDayParentAdd : System.Web.UI.Page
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
            lblSizeImageSmall.Text = "50*50";
            if (Request.QueryString["Id"] != "")
                BindData();
        }
    }

    public void BindData()
    {
        DataTable Dt_EventDayParent = EventDayParent.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_EventDayParent.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_EventDayParent.Rows[0]["Title"]);
            if (Dt_EventDayParent.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_EventDayParent.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/Concert/Event/" + Dt_EventDayParent.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string Name = null;
        if (FileUpload.HasFile || hfFileUploadImage.Value != "")
        {
            if (hfImagename.Value != "")
                Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
            else
                Name = DateTime.Now.Ticks.ToString();
            int Save = 0;

            #region SmallImage
            int? Width = null;
            int? Height = null;
            if (lblSizeImageSmall.Text != "")
            {
                Width = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                Height = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
            }
            string directory = Server.MapPath(@"~\Upload\Concert\Event\\");
            Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, null, false);
            if (Save != 0)
                throw (new Exception(Save.ToString()));
            #endregion SmallImage




        }
        else
        {
            if (hfImagename.Value != "")
                Name = hfImagename.Value;
         
        }

        DataRow Dr_Save = EventDayParent.InsertRow(txtTitle.Text,Function.GetNullString(Name), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]),"EventId", Function.GetIntegerValue(Request.QueryString["EventId"]) });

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

    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Concert\\Event\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Concert\\Event\" + hfImagename.Value));
        }
             hfImagename.Value = "";
        EventDayParent.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDeleteImage.Visible = false;
    }
}