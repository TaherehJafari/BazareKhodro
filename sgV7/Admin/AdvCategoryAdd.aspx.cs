using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
 
public partial class Admin_AdvCategoryAdd : System.Web.UI.Page
{
    static DataTable sdt = new DataTable();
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 129))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 129);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }
            ViewState["Detail"] = "0";
            if (Request.QueryString["Id"] != "0")
                BindData();
            else
                GetSizeImage();
            DataRow[] drp = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "Price" }).Select("Value1=True");
            if (drp.Length > 0)
                lblPrice.Text = drp[0]["Name"].ToString();

            if (ViewState["Detail"].ToString() == "0")
            {
                DataTable dt = AdvSpecialField.SelectSpecialFieldParentResult(Convert.ToInt32(Request.QueryString["IdParent"]), Convert.ToInt32(Request.QueryString["Id"]));
                if (dt.Rows.Count > 0)
                {
                    ViewState["PrDetail"] = dt;
                }
                else
                {
                    ViewState["DeletStep"] = true;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "UpdateMsg", "CheckCheckBox();", true);
            }
        }
        if (Request["IdParent"].ToString() == string.Empty || Request["IdParent"].ToString() == "0")
            Wizard1.WizardSteps.Remove(this.WizardStep3);
    }
    protected void chbSelect_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox control = (CheckBox)sender;

        var Value = (from i in chbSelectValue.Value.ToString().Split(';') where i.Split('/')[0].ToString() == control.UniqueID.ToString() select new { i }).SingleOrDefault();
        if (Value != null)
        {
            string Id = Value.i;
            string newId = string.Empty;
            if (control.Checked)
            {
                newId = Id.Replace("False", "True");
            }
            else
            {
                newId = Id.Replace("True", "False");
            }
            chbSelectValue.Value = chbSelectValue.Value.ToString().Replace(Id, newId);
            //bindDependence(chbSelectValue.Value, Convert.ToInt32(Id.Split('/')[1]), Id.Split('/')[2]);
        }
    }
    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
            PlaceHolder plc = (PlaceHolder)e.Item.FindControl("plcType");
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsShow")))
            {
                dvMain.Visible = true;
            }

            HiddenField SpecialFieldId = (HiddenField)e.Item.FindControl("hfId");
            HiddenField Dependence = (HiddenField)e.Item.FindControl("Dependence");
            HiddenField hfId = (HiddenField)e.Item.FindControl("hfId");
            CheckBox chbSelect = (CheckBox)e.Item.FindControl("chbSelect");
            bool Id = false;

            if (chbSelectValue.Value != string.Empty)
                Id = (from i in chbSelectValue.Value.ToString().Split(';') where (i.Split('/')[1].ToString() == SpecialFieldId.Value) && (i.Split('/')[2].ToString() == ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()) select new { i }).Any();

            if (Id == false)
            {
                chbSelectValue.Value += chbSelectValue.Value != "" ? ";" : "";
                chbSelectValue.Value += chbSelect.UniqueID.ToString() + "/" + SpecialFieldId.Value + "/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString() + "/" + chbSelect.Checked;
            }
            if (Dependence.Value == "True")
            {
                chbSelect.AutoPostBack = true;
            }
        }
    }
    protected void rpPChield_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Add")
        {
            ImageButton bt = (ImageButton)e.Item.FindControl("btnAdd");
            HiddenField hf = (HiddenField)e.Item.FindControl("hfTextType");
            hfSpecialFieldAddId.Value = e.CommandArgument.ToString();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenValue('{0}','{1}','{2}')", e.CommandArgument.ToString(), bt.ClientID, hf.Value), true);
        }
    }
    protected void bindDependence(string SelectControl, int SpecialFieldId, string SelectedValue)
    {
        DataTable dtDependence = AdvSpecialField.SpecialField_SelectDependence(SpecialFieldId);
        foreach (RepeaterItem itemParent in rpParent.Items)
        {
            Repeater rp = (Repeater)itemParent.FindControl("rpPChield");

            foreach (RepeaterItem item in rp.Items)
            {
                if (item.ItemType == ListItemType.AlternatingItem || item.ItemType == ListItemType.Item)
                {
                    foreach (DataRow dr in dtDependence.Rows)
                    {
                        var Id = (from i in SelectControl.ToString().Split(';') where i.Split('/')[1].ToString() == dr["Id"].ToString() select new { i }).ToList();
                        if (Id[0].ToString().Split('/')[0].Contains(item.UniqueID))
                        {
                            HiddenField hfType = (HiddenField)item.FindControl("hfType");
                            if (hfType.Value == "3" || hfType.Value == "5")
                            {
                                Repeater rep = (Repeater)item.FindControl("rpValue");
                                HiddenField Dependece = new HiddenField();

                                var selected = (from i in chbSelectValue.Value.ToString().Split(';') where i.Split('/')[3].ToString() == "True" select new { i });
                                DataTable dtSelect = new DataTable();

                                DataColumn colPrKey = new DataColumn();
                                colPrKey.DataType = typeof(System.String);
                                colPrKey.ColumnName = "Id";
                                dtSelect.Columns.Add(colPrKey);

                                dtSelect.Columns.Add("valueName", typeof(System.String));
                                dtSelect.Columns.Add("PDId", typeof(System.String));
                                dtSelect.Columns.Add("Price", typeof(System.String));
                                dtSelect.Columns.Add("ChangeType", typeof(System.Int32));
                                dtSelect.Columns.Add("Count", typeof(System.String));
                                dtSelect.Columns.Add("Dependece", typeof(System.String));
                                CheckBox chbImactPrice = (CheckBox)item.FindControl("chbImactPrice");

                                DataColumn[] colKeys = new DataColumn[1];
                                colKeys[0] = colPrKey;
                                dtSelect.PrimaryKey = colKeys;

                                foreach (var select in selected)
                                {
                                    DataTable dt = AdvSpecialField.SpecialValues_Dependence_Admin(Convert.ToInt32(select.ToString().Split('/')[2]), Convert.ToInt32(dr["Id"].ToString()), Function.GetIntegerValue(Request.QueryString["Id"]));
                                    dt.Columns.Add("Dependece", typeof(System.String));
                                    foreach (DataRow drDependence in dt.Rows)
                                    {
                                        foreach (RepeaterItem rpValue in rep.Items)
                                        {
                                            Dependece = (HiddenField)rpValue.FindControl("Dependence");
                                            TextBox txtPrice = (TextBox)rpValue.FindControl("txtPrice");
                                            TextBox txtcount = (TextBox)rpValue.FindControl("txtcount");
                                            DropDownList ddlPriceType = rpValue.FindControl("ddlPriceChange") as DropDownList;
                                            txtPrice.Visible = chbImactPrice.Checked;
                                            txtcount.Visible = chbImactPrice.Checked;
                                            ddlPriceType.Visible = chbImactPrice.Checked;
                                        }
                                        drDependence["Dependece"] = Dependece.Value.ToString();
                                        try
                                        {
                                            dtSelect.Rows.Add(drDependence.ItemArray);
                                        }
                                        catch (Exception ex) { }
                                    }
                                }
                                rep.DataSource = dtSelect;
                                rep.DataBind();
                            }
                        }
                    }
                }
            }
        }
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            foreach (RepeaterItem item in rpParent.Items)
            {
                Repeater rp = (Repeater)item.FindControl("rpPChield");
                foreach (RepeaterItem itch in rp.Items)
                {
                    HiddenField hfType = (HiddenField)itch.FindControl("hfType");
                    DropDownList drpValueList = (DropDownList)itch.FindControl("drpValueList");
                    HtmlGenericControl dvMain = (HtmlGenericControl)itch.FindControl("dvMain");
                    PlaceHolder plc = (PlaceHolder)itch.FindControl("plcType");

                    switch (Convert.ToInt32(hfType.Value))
                    {
                        case 3:
                        case 5:
                            HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                            HiddenField hfTextType = (HiddenField)itch.FindControl("hfTextType");

                            HiddenField Dependence = (HiddenField)itch.FindControl("hfDependeci");
                            CheckBox chbImactPrice = (CheckBox)itch.FindControl("chbImactPrice");
                            string depndenceValue = "";
                            Repeater rep = (Repeater)itch.FindControl("rpValue");

                            DataTable dt = null;
                            dt = new DataTable();

                            foreach (RepeaterItem itch2 in rp.Items)
                            {
                                Repeater rep2 = (Repeater)itch2.FindControl("rpValue");
                                HiddenField hfid2 = (HiddenField)itch2.FindControl("hfId");
                                bool ret = false;
                                if (hfTextType.Value == hfid2.Value)
                                {
                                    foreach (RepeaterItem rpValue in rep2.Items)
                                    {
                                        CheckBox chselect = (CheckBox)rpValue.FindControl("chbSelect");
                                        HiddenField hfid0 = (HiddenField)rpValue.FindControl("hfIdDetail");
                                        if (chselect.Checked)
                                        {
                                            depndenceValue = hfid0.Value;
                                            ret = true;
                                            break;
                                        }
                                    }
                                    if (ret)
                                        break;
                                }
                            }
                            dt = AdvSpecialField.SpecialField_Result(Convert.ToInt32(hfid.Value), Function.GetIntegerValue(Request["Id"]));

                            dt.Columns.Add("Dependece", typeof(System.String));
                            foreach (RepeaterItem rpValue in rep.Items)
                            {
                                CheckBox chselect = (CheckBox)rpValue.FindControl("chbSelect");
                                HiddenField hfid0 = (HiddenField)rpValue.FindControl("hfIdDetail");

                                foreach (DataRow dr in dt.Rows)
                                {
                                    if (hfid0.Value.ToString() == dr[4].ToString())
                                    {
                                        if (chselect.Checked)
                                            dr["PDId"] = "1";
                                        dr["Dependece"] = Dependence.Value;
                                        dr[3] = chselect.Checked == true ? 1 : 0;
                                        break;
                                    }
                                }
                            }

                            sdt = dt;
                            rep.DataSource = sdt;
                            rep.DataBind();
                            break;
                    }
                    dvMain.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField hfId = e.Item.FindControl("hfFieldId") as HiddenField;
            DataTable dt = AdvSpecialField.SelectSpecialFieldResult(Function.GetIntegerValue(Request["Id"]), Convert.ToInt32(Request.QueryString["IdParent"]), Convert.ToInt32(hfId.Value));
            Repeater rp = (Repeater)e.Item.FindControl("rpPChield");
            rp.DataSource = dt;
            rp.DataBind();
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
        DataTable Dt_Category = AdvCategory.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Category.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_Category.Rows[0]["Title"]);
            txtKeyword.Text = Function.GetNullString(Dt_Category.Rows[0]["Keyword"]);

            ChbShowSubCategories.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["ShowSubCategories"]);
            //chCompare.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["ShowCompareForAdvertises"]);
            if (ChbShowSubCategories.Checked)
            {
                PlcShowAdvertise.Visible = true;

                ChbShowAdvertise.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["ShowSubCategories"]);
                txtAdvertise.Text = Function.GetNullString(Dt_Category.Rows[0]["MaxAdvertise"]);
                ChbShowAdvertise.Checked = Function.GetNotNullBooleanValue(Dt_Category.Rows[0]["ShowAdvertise"]);

                if (ChbShowAdvertise.Checked)
                    Advertise.Visible = true;
                else
                    Advertise.Visible = false;
            }

            chFavoritAdvertise.Checked = Convert.ToBoolean(Dt_Category.Rows[0]["FavoritAdvertise"]);
            txtFavoritAdvertiseOrder.Text = Function.GetNullString(Dt_Category.Rows[0]["FavoritAdvertiseOrder"]);
            txtFavoritAdvertiseCnt.Text = Function.GetNullString(Dt_Category.Rows[0]["FavoritAdvertiseCnt"]);
            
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
                AdvertiseImage.ImageUrl = "~/Upload/Category/Small/" + Dt_Category.Rows[0]["Image"].ToString();
                AdvertiseImage.Visible = true;
            }
            else
            {
                btnDeleteImage.Visible = false;
                AdvertiseImage.Visible = false;
            }

            txtDescription.Text = Function.GetNullString(Dt_Category.Rows[0]["Description"]);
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
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\AdvCategory\\Small\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\AdvCategory\\Small\" + hfImagename.Value));
        }
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\AdvCategory\\Large\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\AdvCategory\\Large\" + hfImagename.Value));
        }
        hfImagename.Value = "";
        Category.DeleteRow(Convert.ToInt32(Request["Id"]), new object[] { "ForImageDel", true });
        AdvertiseImage.ImageUrl = "";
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

        if (e.NextStepIndex == 2)
        {
            if (ViewState["Detail"].ToString() == "0")
            {
                rpParent.DataSource = (DataTable)ViewState["PrDetail"];
                rpParent.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(Page), "UpdateMsg", "CheckCheckBox();", true);
            }
        }
    }
    protected void Wizard1_PreviousButtonClick(object sender, WizardNavigationEventArgs e)
    {
        ViewState["Detail"] = rpParent.Items.Count;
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
                    string directory = Server.MapPath(@"~\Upload\AdvCategory\Small\\");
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

                    string directoryLarge = Server.MapPath(@"~\Upload\AdvCategory\Large\\");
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

                StringBuilder DetailResualt = new StringBuilder("<root>");
                foreach (RepeaterItem item in rpParent.Items)
                {
                    Repeater rp = (Repeater)item.FindControl("rpPChield");

                    foreach (RepeaterItem itch in rp.Items)
                    {
                        HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                        HiddenField hfType = (HiddenField)itch.FindControl("hfType");
                        CheckBox chbImactPrice = (CheckBox)itch.FindControl("chbImactPrice");
                        CheckBox chbSelect = (CheckBox)itch.FindControl("chbSelect");
                        TextBox txtStyle = (TextBox)itch.FindControl("txtStyle");
                        TextBox txtCssClass = (TextBox)itch.FindControl("txtCssClass");
                        TextBox txtDisplayOrder = (TextBox)itch.FindControl("txtDisplayOrder");
                        CheckBox chkRequired = (CheckBox)itch.FindControl("chkRequired");

                        if (chbSelect.Checked)
                        {
                            DetailResualt.Append("<it><SId>" + hfid.Value + "</SId>");
                            DetailResualt.Append("<C>" + txtCssClass.Text + "</C>");
                            DetailResualt.Append("<D>" + txtDisplayOrder.Text + "</D>");
                            DetailResualt.Append("<R>" + chkRequired.Checked + "</R>");
                            DetailResualt.Append("<S>" + txtStyle.Text + "</S></it>");
                        }
                    }
                }
                DetailResualt.Append("</root>");
                
                string Id = Function.GetNullString(Request["Id"].ToString());
                if (Request["opr"] != null && Request["opr"] != string.Empty && Request["opr"].ToString() == "Copy")
                    Id = null;

                DataRow Dr_Save = AdvCategory.InsertRow(Convert.ToInt32(Request.QueryString["IdParent"]), txtTitle.Text,
                    !string.IsNullOrEmpty(txtKeyword.Text) ? txtKeyword.Text : txtTitle.Text, Function.GetNullString(Name),
                    txtDescription.Text, DateTime.Now, Convert.ToInt32(Session["Admin"]), ChbShowSubCategories.Checked,
                    chFavoritAdvertise.Checked, Function.GetInteger16Value(txtFavoritAdvertiseOrder.Text),
                    Function.GetInteger16Value(txtFavoritAdvertiseCnt.Text), chNewer.Checked, Function.GetInteger16Value(txtNewerOrder.Text),
                    Function.GetInteger16Value(txtNewerCnt.Text), false,//chCompare.Checked,
                    new object[] { "Id", (Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "RedirectLink", rblType.SelectedValue,
                    "MaxAdvertise", Function.GetNullString(txtAdvertise.Text) == null ? "4" : txtAdvertise.Text, "ShowAdvertise", ChbShowAdvertise.Checked,
                    "DetailResualt", DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString()});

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
            PlcShowAdvertise.Visible = true;
        }
        else
        {
            PlcShowAdvertise.Visible = false;
            txtAdvertise.Text = "";
            ChbShowAdvertise.Checked = false;
        }
    }
    protected void ChbShowAdvertise_CheckedChanged(object sender, EventArgs e)
    {
        if (ChbShowAdvertise.Checked == true)
            Advertise.Visible = true;
        else
            Advertise.Visible = false;
    }
}