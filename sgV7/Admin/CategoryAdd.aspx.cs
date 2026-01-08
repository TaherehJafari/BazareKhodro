using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_CategoryAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }

        Wizard1.PreRender += new EventHandler(Wizard1_PreRender);     

        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 43))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 43);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            
            if (Request.QueryString["Id"] != "0")
                BindData();
            else
                GetSizeImage();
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
        DataTable Dt_Category = Category.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Category.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_Category.Rows[0]["Title"]);
            txtTagTitle.Text = Function.GetNullString(Dt_Category.Rows[0]["TagTitle"]);
            txtKeyword.Text = Function.GetNullString(Dt_Category.Rows[0]["Keyword"]);

            ChbShowSubCategories.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["ShowSubCategories"]);
            chCompare.Checked= Convert.ToBoolean(Dt_Category.Rows[0]["ShowCompareForProducts"]);
            if (ChbShowSubCategories.Checked)
            {
                PlcShowProduct.Visible = true;

                ChbShowProduct.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["ShowSubCategories"]);
                txtProduct.Text =Function.GetNullString(Dt_Category.Rows[0]["MaxProduct"]);
                ChbShowProduct.Checked = Function.GetNotNullBooleanValue(Dt_Category.Rows[0]["ShowProduct"]);

                if (ChbShowProduct.Checked)
                    Product.Visible = true;
                else
                    Product.Visible = false;
            }

            chFavoritProduct.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["FavoritProduct"]);
            txtFavoritProductOrder.Text = Function.GetNullString(Dt_Category.Rows[0]["FavoritProductOrder"]);
            txtFavoritProductCnt.Text = Function.GetNullString(Dt_Category.Rows[0]["FavoritProductCnt"]);

            chMaxSeller.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["MaxSeller"]);
            txtMaxSellerOrder.Text = Function.GetNullString(Dt_Category.Rows[0]["MaxSellerOrder"]);
            txtMaxSellerCnt.Text = Function.GetNullString(Dt_Category.Rows[0]["MaxSellerCnt"]);

            chNewer.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["Newer"]);
            txtNewerOrder.Text = Function.GetNullString(Dt_Category.Rows[0]["NewerOrder"]);
            txtNewerCnt.Text = Function.GetNullString(Dt_Category.Rows[0]["NewerCnt"]);
            rblType.SelectedValue = Dt_Category.Rows[0]["RedirectLink"].ToString();

            if (Dt_Category.Rows[0]["RedirectLink"].ToString() == "1")
            {
                pnlCategory.Visible = true;
            }
            else
            {
                pnlCategory.Visible = false;
            }

            if (Dt_Category.Rows[0]["Image"] != DBNull.Value)
            {
                hfImagename.Value = Dt_Category.Rows[0]["Image"].ToString();
                btnDeleteImage.Visible = true;
                ProductImage.ImageUrl = "~/Upload/Category/Small/" + Dt_Category.Rows[0]["Image"].ToString();
                ProductImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                ProductImage.Visible = false;
            }

            txtDescription.Text = Function.GetNullString(Dt_Category.Rows[0]["Description"]);
            txtMetaDescription.Text = Function.GetNullString(Dt_Category.Rows[0]["MetaDescription"]);
            GetSizeImage();
        }
    }

    public void GetSizeImage()
    {
        try
        {
            DataTable dt = Portal.Setting.SelectRow(14, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
            if (dt.Rows.Count > 0)
            {
                lblSizeImageW.Text = dt.Rows[0]["ImageLargeW"].ToString();
                lblSizeImageH.Text = dt.Rows[0]["ImageLargeH"].ToString();
                lblSizeImageSmall.Value = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();
                if (!string.IsNullOrEmpty(dt.Rows[0]["Color"].ToString()))
                    hfColor.Value = dt.Rows[0]["Color"].ToString();
            }
        }
        catch
        { }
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
    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Category\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Category\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Category\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Category\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        Category.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });
        ProductImage.ImageUrl = "";
        UpdatePanel1.Update();
        btnDeleteImage.Visible = false;
    }
    protected string GetClassForWizardStep(object wizardStep)
    {
        WizardStep step = wizardStep as WizardStep;

        if (step == null)
        {
            return "";
        }
        int stepIndex = Wizard1.WizardSteps.IndexOf(step);

        if (stepIndex < Wizard1.ActiveStepIndex)
        {
            return "prevStep";
        }
        else if (stepIndex > Wizard1.ActiveStepIndex)
        {
            return "nextStep";
        }
        else
        {
            return "currentStep";
        }
    }
    protected void Wizard1_PreRender(object sender, EventArgs e)
    {
        Repeater SideBarList = Wizard1.FindControl("HeaderContainer").FindControl("SideBarList") as Repeater;
        SideBarList.DataSource = Wizard1.WizardSteps;
        SideBarList.DataBind();
    }
    protected void Wizard1_NextButtonClick(object sender, WizardNavigationEventArgs e)
    {
        if (FileUpload.HasFile)
            Session["FileUpload1"] = FileUpload;
    }
    protected void Wizard1_PreviousButtonClick(object sender, WizardNavigationEventArgs e)
    {        
    }
    protected void Wizard1_FinishButtonClick(object sender, WizardNavigationEventArgs e)
    {
        try
        {
            if (Session["Admin"] != null)
            {
                string Name = null;

                if (FileUpload.HasFile || Session["FileUpload1"] != null)
                {
                    FileUpload = (System.Web.UI.WebControls.FileUpload)Session["FileUpload1"];
                    if (hfImagename.Value != "")
                        Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
                    int Save = 0;

                    #region SmallImage
                    int? Width = null;
                    int? Height = null;
                    if (lblSizeImageSmall.Value != "")
                    {
                        Width = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[0]);
                        Height = Convert.ToInt32(lblSizeImageSmall.Value.Split('*')[1]);
                    }
                    string directory = Server.MapPath(@"~\Upload\Category\Small\\");
                    Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, hfColor.Value, ChekRsize.Checked);
                    if (Save != 0)
                        throw (new Exception(Save.ToString()));
                    #endregion SmallImage

                    #region LargeImage
                    int? WidthLarge = null;
                    int? HeightLarge = null;
                    if (lblSizeImageW.Text != "")
                        WidthLarge = Convert.ToInt32(lblSizeImageW.Text);
                    if (lblSizeImageH.Text != "")
                        HeightLarge = Convert.ToInt32(lblSizeImageH.Text);

                    string directoryLarge = Server.MapPath(@"~\Upload\Category\Large\\");
                    Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directoryLarge, WidthLarge, HeightLarge, hfColor.Value, ChekRsize.Checked, false);
                    if (Save != 0)
                        throw (new Exception(Save.ToString()));
                    #endregion LargeImage
                }
                else
                {
                    if (hfImagename.Value != "")
                        Name = hfImagename.Value;
                }

                DataRow Dr_Save = Category.InsertRow(Convert.ToInt32(Request.QueryString["IdParent"]), txtTitle.Text, !string.IsNullOrEmpty(txtKeyword.Text) ? txtKeyword.Text : txtTitle.Text, 
                    Function.GetNullString(Name), txtDescription.Text, DateTime.Now, Convert.ToInt32(Session["Admin"])
                    , ChbShowSubCategories.Checked, chFavoritProduct.Checked, Function.GetInteger16Value(txtFavoritProductOrder.Text), Function.GetInteger16Value(txtFavoritProductCnt.Text)
                    , chMaxSeller.Checked, Function.GetInteger16Value(txtMaxSellerOrder.Text), Function.GetInteger16Value(txtMaxSellerCnt.Text)
                    , chNewer.Checked, Function.GetInteger16Value(txtNewerOrder.Text), Function.GetInteger16Value(txtNewerCnt.Text), chCompare.Checked
                    , new object[] { "MetaDescription", txtMetaDescription.Text, "Id", (Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "RedirectLink",
                        rblType.SelectedValue, "MaxProduct", Function.GetNullString(txtProduct.Text) == null ? "4" : txtProduct.Text, "ShowProduct", ChbShowProduct.Checked,
                        "TagTitle", txtTagTitle.Text});

                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                    {
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                        Session.Remove("FileUpload1");
                    }
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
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
    protected void rblType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblType.SelectedValue == "1")
        {
            pnlCategory.Visible = true;
        }
        else
        {
            pnlCategory.Visible = false;
        }
    }

    protected void ChbShowSubCategories_CheckedChanged(object sender, EventArgs e)
    {
        if (ChbShowSubCategories.Checked == true)
        {
            PlcShowProduct.Visible = true;

        }
        else
        {
            PlcShowProduct.Visible = false;
            txtProduct.Text = "";
            ChbShowProduct.Checked = false;
        
        }
    }
    protected void ChbShowProduct_CheckedChanged(object sender, EventArgs e)
    {
        if (ChbShowProduct.Checked == true)
            Product.Visible = true;
        else
            Product.Visible = false;

    }
}