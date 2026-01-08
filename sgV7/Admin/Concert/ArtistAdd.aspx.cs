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


public partial class Admin_Concert_ArtistAdd : System.Web.UI.Page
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
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 88))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 88);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            divSelect.Visible = true;
            if (Request.QueryString["Id"] != null)//ویرایش اطلاعات نوازنده
            {
                BindData();
                divSelect.Visible = false;
            }
            if (Request.QueryString["Param"] != null)// ویرایش نوازنده استفاده شده در کنسرت
            {
                divRole.Visible = true;//نمایش دیو نقش های نوازنده
                DataTable Dt_Artist = EventArtists.SelectRow(Convert.ToInt32(Request.QueryString["Param"]));
                BindDropDownArtistRole();
                drpRoleArtist.SelectedValue = Function.GetNullString(Dt_Artist.Rows[0]["ArtistRoleId"]);

            }
            else
            {
                if (Request.QueryString["EventId"] != null)
                {
                    divRole.Visible = true;
                    BindDropDownArtistRole();
                }
                else
                    divRole.Visible = false;
            }
            GetSizeImage();
            divExist.Visible = false;
        }

    }
    public void GetSizeImage()
    {
        DataTable dt = Portal.Setting.SelectRow(45, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
        if (dt.Rows.Count > 0)
        {
            lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
            lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
            lblSizeImageSmall.Text = (dt.Rows[0]["ImageSmallW"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallW"].ToString()) + "*" + (dt.Rows[0]["ImageSmallH"].ToString() == "" ? "50" : dt.Rows[0]["ImageSmallH"].ToString());

            if (!string.IsNullOrEmpty(dt.Rows[0]["Color"].ToString()))
                hfColor.Value = dt.Rows[0]["Color"].ToString();

            SizeImage.Visible = true;
        }
        else
        {

            SizeImage.Visible = false;
            lblSizeImageW.Text = "";
            lblSizeImageH.Text = "";
            lblSizeImageSmall.Text = "";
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
        DataTable Dt_Artist = Artist.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Artist.Rows.Count > 0)
        {
            txtName.Text = Function.GetNullString(Dt_Artist.Rows[0]["Name"]);
            txtFamily.Text = Function.GetNullString(Dt_Artist.Rows[0]["Family"]);
            txtWebAddress.Text = Function.GetNullString(Dt_Artist.Rows[0]["WebSite"]);
            txtDescription.Text = Function.GetNullString(Dt_Artist.Rows[0]["Description"]);

            if (Dt_Artist.Rows[0]["Pic"] != "")
            {
                hfImagename.Value = Dt_Artist.Rows[0]["Pic"].ToString();
                btnDeleteImage.Visible = true;
                ArtistImage.ImageUrl = "~/Upload/Concert/Artist/" + Dt_Artist.Rows[0]["Pic"].ToString();
                ArtistImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ArtistImage.Visible = false;
            }
           
        }
    }
    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Concert\Artist\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Concert\Artist" + hfImagename.Value));
        }

        hfImagename.Value = "";
        Artist.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ArtistImage.ImageUrl = "";
        UpdatePanel.Update();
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
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (rdKind.SelectedValue == "0")
        {
            try
            {


                string Name = null;
                if (FileUpload.HasFile)
                {
                    if (hfImagename.Value != "")
                        Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);

                    int Save = 0;
                    #region SmallImage
                    int? Width = null;
                    int? Height = null;
                    if (lblSizeImageSmall.Text != "")
                    {
                        Width = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[0]);
                        Height = Convert.ToInt32(lblSizeImageSmall.Text.Split('*')[1]);
                    }
                    string directory = Server.MapPath(@"~\Upload\Concert\Artist\");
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
                int eventId = 0;

                if (Request.QueryString["EventId"] != null)
                    eventId = Int32.Parse(Request.QueryString["EventId"]);
                //ثبت اطلاعات نوازنده
                DataRow Dr_Save = Artist.InsertRow(txtName.Text, txtFamily.Text, txtWebAddress.Text, txtDescription.Text, Name, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]) });
                //ثبت نوازنده برای کنسرت
                if (Request.QueryString["EventId"] != null)
                    EventArtists.InsertRow(eventId, Convert.ToInt32(Dr_Save[0]), Int32.Parse(drpRoleArtist.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Param"] == "0" ? null : Request.QueryString["Param"]) });

                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
            catch (Exception ex)
            {
                if (ex.Message.ToString() == "-1")
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "حجم  عکس زیاد می باشد"), true);
                if (ex.Message.ToString() == "-2")
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("fail('{0}')", "فایل ارسالی باید به یکی از فرمت های jpg,png,jpeg,ico باشد"), true);
                return;
            }
        }
        else
        {
            int eventId = 0;

            if (Request.QueryString["EventId"] != null)
                eventId = Int32.Parse(Request.QueryString["EventId"]);
            for (int i = 0; i < grvExistArtist.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grvExistArtist.Rows[i].FindControl("chbDelete");
                Label lblArtistId = (Label)grvExistArtist.Rows[i].FindControl("lblArtistId");
                DropDownList drpRole = (DropDownList)grvExistArtist.Rows[i].FindControl("drpRole");
                
                if (ch.Checked)
                {
                    EventArtists.InsertRow(eventId, Convert.ToInt32(lblArtistId.Text), Int32.Parse(drpRole.SelectedValue), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Param"] == "0" ? null : Request.QueryString["Param"]) });
                    
                }
            }
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", " ثبت رکورد با موفقیت انجام شد"), true);
        }
    }
    public void BindDropDownArtistRole()
    {
        DataTable dt = ArtistRole.SelectAll(null, null);
        drpRoleArtist.DataSource = dt;
        drpRoleArtist.DataTextField = "Title";
        drpRoleArtist.DataValueField = "ArtistRoleId";
        drpRoleArtist.DataBind();
    }
    public void BindgridArtist(bool Paging = true)
    {
        int totalPages = Artist.GetCount(new object[] { });

        int Start = ((grvExistArtist.PageIndex == 0 ? 1 : grvExistArtist.PageIndex) * grvExistArtist.PageSize) - grvExistArtist.PageSize;
        int End = ((grvExistArtist.PageIndex == 0 ? 1 : grvExistArtist.PageIndex) * grvExistArtist.PageSize);
        int Pages = totalPages % grvExistArtist.PageSize == 0 ? totalPages / grvExistArtist.PageSize : totalPages / grvExistArtist.PageSize + 1;
        custPager.TotalPages = Pages;
        grvExistArtist.DataSource = Artist.SelectAll(Start + 1, End, new object[] {});
        grvExistArtist.DataBind();
        if (Paging)
        {
            Pager p = (Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel.Update();
    }
    protected void rdKind_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rdKind.SelectedValue == "0")
        {
            divNew.Visible = true;
            divExist.Visible = false;
        }
            
        else
        {
            divExist.Visible = true;
            divNew.Visible = false;
            BindgridArtist();
        }
            
    }
    protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList drpRole = (e.Row.FindControl("drpRole") as DropDownList);
            drpRole.DataSource = ArtistRole.SelectAll(null, null, new object[] {});
            drpRole.DataTextField = "Title";
            drpRole.DataValueField = "ArtistRoleId";
            drpRole.DataBind();
           
        }
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grvExistArtist.PageSize = e.CurrentPageSize;
        grvExistArtist.PageIndex = e.CurrentPageNumber;
        BindgridArtist();

    }
}