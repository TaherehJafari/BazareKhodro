using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Text;

public partial class Admin_FileUpload : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 13))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 13);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }

            if (Request.QueryString["Id"] != "")
                BindData();

            if (Request["Type"].ToString() == "1")
            {

            }

            if (!string.IsNullOrEmpty(Request.QueryString["Categories"]) && !string.IsNullOrEmpty(Request.QueryString["Product"]))
            {
                DataTable dt = ProductDetail.SelectProductDetailParentResult(Convert.ToInt32(Request.QueryString["Categories"]));
                if (dt.Rows.Count > 0)
                {
                    rpParent.DataSource = dt;
                    rpParent.DataBind();
                }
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
        DataTable Dt_FileUpload = Portal.FileUpload.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_FileUpload.Rows.Count > 0)
        {
            rbType.SelectedValue = Dt_FileUpload.Rows[0]["AddressType"].ToString();
            rbType_SelectedIndexChanged(null, null);
            if (Dt_FileUpload.Rows[0]["FileName"] != DBNull.Value)
            {
                if (rbType.SelectedValue == "1")
                    hfImagename.Value = Dt_FileUpload.Rows[0]["FileName"].ToString();
                else
                    txtGetAddress.Text = Dt_FileUpload.Rows[0]["FileName"].ToString();
            }

            hfDefaultImage.Value = Dt_FileUpload.Rows[0]["DefaultImg"].ToString();
            txtTitle.Text = Function.GetNullString(Dt_FileUpload.Rows[0]["Title"]);
            txtDescription.Text = Function.GetNullString(Dt_FileUpload.Rows[0]["FileDescription"]);
            chbDefault.Checked = Function.GetNotNullBooleanValue(Dt_FileUpload.Rows[0]["IsDefault"]);
            chbVideo.Checked = Function.GetNotNullBooleanValue(Dt_FileUpload.Rows[0]["IsVideoFile"]);
            chbFree.Checked = Function.GetNotNullBooleanValue(Dt_FileUpload.Rows[0]["FreeDownload"]);
            chbDownload.Checked = Function.GetNotNullBooleanValue(Dt_FileUpload.Rows[0]["ForDownload"]);
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] != null)
        {
            string name = hfImagename.Value;
            if (ftpFilm.HasFile)
            {
                string extension = null;
                extension = System.IO.Path.GetExtension(ftpFilm.FileName).ToLower();
                if ((extension == ".exe") || (extension == ".bin") || (extension == ".config") || (extension == ".bat") || (extension == ".PIF") || (extension == ".APPLICATION") || (extension == ".GADGET") ||
                    (extension == ".MSI") || (extension == ".MSP") || (extension == ".COM") || (extension == ".SCR") || (extension == ".HTA") || (extension == ".CPL") || (extension == ".MSC") || (extension == ".JAR") || 
                    (extension == ".CMD") || (extension == ".VB") || (extension == ".VBS") || (extension == ".VBE") || (extension == ".JS") || (extension == ".JSE") || (extension == ".WS") || (extension == ".WSF") ||
                    (extension == ".WSC") || (extension == ".WHS") || (extension == ".PSC1") || (extension == ".PS2XML ") || (extension == ".PS2") || (extension == ".PS1XML") || (extension == ".PS1") || (extension == ".PSC2") )
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("ShowAlert('{0}')", "فایل ارسالی جزو فایل های ممنوع است"), true);
                    return;
                }
                else
                {
                    Guid gu = Guid.NewGuid();
                    if (hfImagename.Value == "")
                        name = gu.ToString() + extension;

                    string directory = Server.MapPath(@"~\Upload\FileUpload\\");
                    if (Function.GetNullString(Request.QueryString["Type"]) == "2")
                        directory = Server.MapPath(@"~\Upload\FileUpload\\Product\\");
                    ftpFilm.SaveAs(directory + name);
                }
            }
            string DefaultImg = hfDefaultImage.Value;
            if (flDefaultImage.HasFile)
            {
                string extension = null;
                extension = System.IO.Path.GetExtension(flDefaultImage.FileName).ToLower();
                if ((extension != ".png") && (extension != ".jpg") && (extension != ".jpeg") && (extension != ".BMP") && (extension != ".TIFF") && (extension != ".GIF"))
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "alert", string.Format("ShowAlert('{0}')", "تصویر پیشفرض با پسوند عکس باید انتخاب شود"), true);
                    return;
                }
                else
                {
                    Guid gu = Guid.NewGuid();
                    if (hfDefaultImage.Value == "")
                        DefaultImg = gu.ToString() + extension;

                    string directory = Server.MapPath(@"~\Upload\FileUpload\\");
                    if (Function.GetNullString(Request.QueryString["Type"]) == "2")
                        directory = Server.MapPath(@"~\Upload\FileUpload\\Product\\");
                    flDefaultImage.SaveAs(directory + DefaultImg);
                }
            }

            #region FileDetailResult
            StringBuilder DetailResualt = new StringBuilder("<root>");
            foreach (RepeaterItem item in rpParent.Items)
            {
                Repeater rp = (Repeater)item.FindControl("rpPChield");

                foreach (RepeaterItem itch in rp.Items)
                {
                    HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                    HiddenField hfType = (HiddenField)itch.FindControl("hfType");

                    switch (Convert.ToInt16(hfType.Value))
                    {
                        case 5:
                        case 3:
                            Repeater rep = (Repeater)itch.FindControl("rpValue");
                            foreach (RepeaterItem itemValue in rep.Items)
                            {
                                HiddenField hfIdDetail = (HiddenField)itemValue.FindControl("hfIdDetail");
                                CheckBox chbSelect = (CheckBox)itemValue.FindControl("chbSelect");
                                if (chbSelect.Checked)
                                {
                                    DetailResualt.Append("<it><PId>" + hfid.Value + "</PId><DId>" + hfIdDetail.Value + "</DId>");
                                    DetailResualt.Append("</it>");
                                }
                            }
                            break;
                    }
                }
            }
            DetailResualt.Append("</root>");
            #endregion FileDetailResult
                        
            string ValueTyp = "";
            if (rbType.SelectedValue == "1")
                ValueTyp = Function.GetNullString(name);
            else
                ValueTyp = txtGetAddress.Text;

            DataRow Dr_Save = Portal.FileUpload.InsertRow(ValueTyp, txtTitle.Text, DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString(), new object[] { "Id",
                Function.GetIntegerValue(Request.QueryString["Id"]), "Product", Function.GetNullString(Request.QueryString["Product"]), "Type", Function.GetNullString(Request.QueryString["Type"]),
                "FileDescription", txtDescription.Text, "ForDownload", chbDownload.Checked, "FreeDownload", chbFree.Checked, "AddressType", rbType.SelectedItem.Value, "IsVideoFile",
                chbVideo.Checked, "IsDefault", chbDefault.Checked, "DefaultImg", DefaultImg });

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
    }
    protected void rbType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbType.SelectedValue == "1")
        {
            divGetAddress.Visible = false;
            divFilm.Visible = true;
        }
        else if (rbType.SelectedValue == "2")
        {
            divGetAddress.Visible = true;
            divFilm.Visible = false;
        }
    }
    protected void btnDeleteImage_Click1(object sender, EventArgs e)
    {
        hfImagename.Value = "";
        Portal.FileUpload.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), new object[] { "ForImageDel", true });

        UpdatePanel.Update();
    }
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = Portal.FileUpload.FileUploadDetailResultSelect(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["Product"]));
            Repeater rp = (Repeater)e.Item.FindControl("rpPChield");
            rp.DataSource = dt;
            rp.DataBind();
        }
    }
    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DropDownList drpValueList = (DropDownList)e.Item.FindControl("drpValueList");
            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
            PlaceHolder plc = (PlaceHolder)e.Item.FindControl("plcType");
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsShow")))
            {
                switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
                {
                    case 3:
                    case 5:
                        Repeater rep = (Repeater)e.Item.FindControl("rpValue");
                        DataTable dt = Portal.FileUpload.FileUploadDetailResultSelectValue(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["Product"]), Function.GetIntegerValue(Request.QueryString["Id"]));
                        rep.DataSource = dt;
                        rep.DataBind();
                        break;
                }
                dvMain.Visible = true;
            }
        }
    }
    protected void rpValue_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            HiddenField ProductDetailId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            CheckBox chbSelect = (CheckBox)e.Item.FindControl("chbSelect");
            HiddenField hfId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            bool Id = false;

            if (chbSelectValue.Value != string.Empty)
                Id = (from i in chbSelectValue.Value.ToString().Split(';') where (i.Split('/')[1].ToString() == ProductDetailId.Value) && (i.Split('/')[2].ToString() == ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()) select new { i }).Any();

            if (Id == false)
            {
                chbSelectValue.Value += chbSelectValue.Value != "" ? ";" : "";
                chbSelectValue.Value += chbSelect.UniqueID.ToString() + "/" + ProductDetailId.Value + "/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString() + "/" + chbSelect.Checked;
            }
        }
    }
}