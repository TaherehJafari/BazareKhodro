using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Text;
using DevExpress.Web.ASPxHtmlEditor;
using System.Linq;
using System.Collections.Generic;
using System.Web;
using System.Collections.Specialized;
using System.Net;
using System.Text.RegularExpressions;

public partial class Admin_Concert_ShopProductAdd : System.Web.UI.Page
{
    static DataTable sdt = new DataTable();
  
    protected void Page_Load(object sender, EventArgs e)
    {
       
        txtDescriptin.SettingsHtmlEditing.AllowFormElements = true;
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
       
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 52))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectProviderPermission(Int32.Parse(Session["Admin"].ToString()), 52);
                   
                }
            }
            

         
            PageDrop();
            
            if (Request["Id"] != "")
            {
                
                btnConfirm.Visible = true;
                BindData();
            }
           

            if (Request["Id"] == "")
                hfCat.Value = Request["IdParent"].ToString() + "-" + Request["CIndex"].ToString() + "-" + Request["dIndex"].ToString();

            //if (ViewState["Detail"].ToString() == "0")
            //{
            //    DataTable dt = ProductDetail.SelectProductDetailParentResult(Convert.ToInt32(Request.QueryString["IdParent"]));
            //    if (dt.Rows.Count > 0)
            //    {
            //        ViewState["PrDetail"] = dt;
            //    }
            //    else
            //    {
            //        ViewState["DeletStep"] = true;
            //    }
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, typeof(Page), "UpdateMsg", "CheckCheckBox();", true);
            //}
            
        }
       
    }
    protected bool Check(DataTable dtpermisson, int ButtonId)
    {
        if (bool.Parse(Session["IsSysAdmin"].ToString()))
            return true;
        bool ret = false;
        string CategoryID = Request["IdParent"].ToString();
        IEnumerable<DataRow> query = from t in dtpermisson.AsEnumerable().Where(x => ((Int64)x["ButtonId"]).ToString() == ButtonId.ToString() && ((Int32)x["CategoryId"]).ToString() == CategoryID) select t;
        if (query.Any())
        {
            ret = true;
        }
        return ret;
    }
  
    
    public DataTable Split(string Value)
    {
        DataTable table = new DataTable();
        table.Columns.Add("Value", typeof(string));
        char[] charecter = new char[] { ',', '،' };

        string[] items = Value.Split(charecter);
        for (int i = 0; i < items.Length; i++)
        {
            table.Rows.Add(items[i]);
        }
        return table;
    }
    public void PageDrop()
    {
        try
        {
            DataTable Dt_Category = ShopCategory.SelectField(Convert.ToInt32(Request.QueryString["IdParent"]));
            lblGroup.Text = Dt_Category.Rows[0]["Title"].ToString();
        }
        catch { }

    }
    public void BindData()
    {
        DataTable Dt_Product = ShopProduct.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_Product.Rows.Count > 0)
        {
            
            txtTitle.Text = Function.GetNullString(Dt_Product.Rows[0]["Title"]);
            txtDescriptin.Html = Function.GetNullString(Dt_Product.Rows[0]["Descriptin"]);
            chActive.Checked = Function.GetNotNullBooleanValue(Dt_Product.Rows[0]["IsActive"]);
           
                      
           
        }
    }
    protected void drpCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Detail.Controls.Clear();
        //// createComponetPgeLoad(Function.GetIntegerValue(Request.QueryString["Id"]));
        //   createComponetPgeLoad(Function.GetNotNullIntegerValue(Request.QueryString["Id"]), drpCategory.SelectedValue);
    }
  
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = ProductDetail.SelectProductDetailResult(Convert.ToInt32(Request.QueryString["IdParent"]), Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["Id"]));
            Repeater rp = (Repeater)e.Item.FindControl("rpPChield");
            rp.DataSource = dt;
            rp.DataBind();
        }
    }
    protected void rpPChield_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            //DropDownList drpValueList = (DropDownList)e.Item.FindControl("drpValueList");
            HtmlGenericControl dvMain = (HtmlGenericControl)e.Item.FindControl("dvMain");
            PlaceHolder plc = (PlaceHolder)e.Item.FindControl("plcType");
            if (Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "IsShow")))
            {
                switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
                {
                    case 1:
                        TextBox txtValue = (TextBox)e.Item.FindControl("txtValue");
                        //txtValue.ID = "txtValue_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        if (DataBinder.Eval(e.Item.DataItem, "TextType").ToString() == "5")
                        {
                            txtValue.TextMode = TextBoxMode.MultiLine;
                            txtValue.Rows = 3;
                        }

                        RequiredFieldValidator rqtxtValue = (RequiredFieldValidator)e.Item.FindControl("rqtxtValue");
                        // rqtxtValue.ID = "rqtxtValue_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqtxtValue.ControlToValidate = txtValue.ID;
                        rqtxtValue.Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "RequiredField"));

                        RegularExpressionValidator rqmob = (RegularExpressionValidator)e.Item.FindControl("rqmob");
                        //rqmob.ID = "rqmob_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqmob.ControlToValidate = txtValue.ID;
                        rqmob.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "3");

                        RegularExpressionValidator rqEmail = (RegularExpressionValidator)e.Item.FindControl("rqEmail");
                        //rqEmail.ID = "rqEmail_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqEmail.ControlToValidate = txtValue.ID;
                        rqEmail.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "4");

                        RegularExpressionValidator rqNumber = (RegularExpressionValidator)e.Item.FindControl("rqNumber");
                        //rqNumber.ID = "rqNumber_" + DataBinder.Eval(e.Item.DataItem, "Id");
                        rqNumber.ControlToValidate = txtValue.ID;
                        rqNumber.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "1");
                        txtValue.Visible = true;
                        break;
                    case 2:
                        DropDownList drpValue = (DropDownList)e.Item.FindControl("drpValue");
                        drpValue.Visible = true;
                        HiddenField hfChbValue = (HiddenField)e.Item.FindControl("hfChbValue");
                        if (hfChbValue.Value != string.Empty)
                            drpValue.SelectedValue = Convert.ToInt32(Convert.ToBoolean(hfChbValue.Value)).ToString();
                        break;
                    case 3:
                    case 5:
                        Repeater rep = (Repeater)e.Item.FindControl("rpValue");
                        DataTable dt = ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["Id"]), null);
                        dt.Columns.Add("Dependece", typeof(System.String));
                        foreach (DataRow dr in dt.Rows)
                        {
                            dr["Dependece"] = ((System.Data.DataRowView)(e.Item.DataItem)).Row["Dependece"].ToString();
                        }
                        rep.DataSource = dt;
                        rep.DataBind();
                        break;
                        
                }
                dvMain.Visible = true;
            }
        }
    }
     
    public void SaveInfo()
    {
        //StringBuilder DetailResualt = new StringBuilder("<root>");
        //foreach (RepeaterItem item in rpParent.Items)
        //{
        //    Repeater rp = (Repeater)item.FindControl("rpPChield");

        //    foreach (RepeaterItem itch in rp.Items)
        //    {
        //        HiddenField hfid = (HiddenField)itch.FindControl("hfId");
        //        HiddenField hfType = (HiddenField)itch.FindControl("hfType");
        //        CheckBox chbImactPrice = (CheckBox)itch.FindControl("chbImactPrice");
        //        CheckBox chbEffect = (CheckBox)itch.FindControl("chbEffect");

        //        switch (Convert.ToInt16(hfType.Value))
        //        {
        //            case 1:
        //                TextBox txtValue = (TextBox)itch.FindControl("txtValue");
        //               // if (txtValue.Text != "")
        //                //{
        //                    DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
        //                    DetailResualt.Append("<T>" + txtValue.Text + "</T></it>");
        //               // }
        //                break;
        //            case 2:
        //                DropDownList drpValue = (DropDownList)itch.FindControl("drpValue");
        //                DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
        //                DetailResualt.Append("<Chb>" + drpValue.SelectedItem.Value + "</Chb></it>");
        //                break;
        //            case 5:
        //            case 3:
        //                DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
        //                DetailResualt.Append("<IP>" + chbImactPrice.Checked + "</IP></it>");
        //                Repeater rep = (Repeater)itch.FindControl("rpValue");
        //                foreach (RepeaterItem itemValue in rep.Items)
        //                {
        //                    HiddenField hfIdDetail = (HiddenField)itemValue.FindControl("hfIdDetail");
        //                    CheckBox chbSelect = (CheckBox)itemValue.FindControl("chbSelect");
        //                    if (chbSelect.Checked)
        //                    {
        //                        DetailResualt.Append("<it><PId>" + hfid.Value + "</PId><DId>" + hfIdDetail.Value + "</DId>");
        //                        if (chbImactPrice.Checked)
        //                        {
        //                            TextBox Price = (TextBox)itemValue.FindControl("txtPrice");
        //                            DetailResualt.Append("<IP>" + chbImactPrice.Checked + "</IP>");

        //                            DropDownList ddlPriceType = itemValue.FindControl("ddlPriceChange") as DropDownList;
        //                            if (Price.Text != "" && Price.Text != "0")
        //                            {
        //                                string sign = string.Empty;
        //                                if (Convert.ToInt32(ddlPriceType.SelectedItem.Value) == Convert.ToInt32(EnumHelper.EnumProductPriceChange.Increse))
        //                                {
        //                                    sign = "-";
        //                                    if (Convert.ToInt32(Price.Text.Replace(",", "")) > Convert.ToInt32(txtPrice.Text.Replace(",", "")))
        //                                    {
        //                                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "BoundryError", string.Format("fail('{0}')", "مبلغ کاهش قیمت کالا باید از مبلغ کالا کمتر باشد"), true);
        //                                        return;
        //                                    }
        //                                }
        //                                DetailResualt.Append("<P>" + sign + Price.Text.Replace(",", "") + "</P>");
        //                            }
        //                            TextBox txtcount = (TextBox)itemValue.FindControl("txtcount");
        //                            if (txtcount.Text != "")
        //                                DetailResualt.Append("<C>" + txtcount.Text + "</C>");
        //                        }
        //                        DetailResualt.Append("</it>");
        //                    }
        //                }
        //                break;
        //        }
        //    }
        //}
        //DetailResualt.Append("</root>");
        //int? ProductCount;
        //ProductCount = (txtProductCount.Text == "0" && lblOrderCountMsg.Text != "") ? Function.GetIntegerValue(HfOrderCountMsg.Value) : Function.GetIntegerValue(txtProductCount.Text);
        //string LevelIds = string.Empty;
        //if (!chkAll.Checked)
        //    for (int i = 0; i < lstLevels.Items.Count; i++)
        //    {
        //        if (lstLevels.Items[i].Selected)
        //            LevelIds += lstLevels.Items[i].Value + ",";
        //    }
        //string Id = Function.GetNullString(Request["Id"]);
        //if (Request["opr"] != null && Request["opr"] != string.Empty && Request["opr"].ToString() == "Copy")
        //    Id = null;
        //DataRow Dr_Save = Product.InsertRow(chkLogIn.Checked, ChbActivebuy.Checked, txtTitle.Text, Convert.ToInt32(Request.QueryString["IdParent"]), txtSummery.Text,
        //    txtKeyword.Text, txtPrice.Text != "" ? Convert.ToInt64(txtPrice.Text.Replace(",", "")) : 0, ChbIsActive.Checked, Convert.ToInt16(drpComment.SelectedValue),
        //    Convert.ToInt32(Session["Admin"]), DateTime.Now, ProductCount, ChbSpecial.Checked, ChbIsgild.Checked, ChbIsServices.Checked, txtDescriptin.Html,
        //    DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString(), chbOrderIsActive.Checked, Function.GetInteger16Value(txtprepareTime.Text),
        //    ChbComingSoon.Checked, LevelIds, Function.GetIntegerValue(drpUnitOfProduct.SelectedValue), new object[] { "Id", Id, "MinOrder", 
        //    Function.GetNotNullIntegerValue(txtMinOrder.Text), "InsertByUser", InsertByUser, "AdminDescription", txtAdminDesc.Text,
        //    "Status", rdbStatus.SelectedItem.Value, "EditFieldSuggestion", txtEditSugg.Text, "FileMode", ChbFileMode.Checked });
        //if (Dr_Save != null)
        //{
        //    if (Convert.ToBoolean(Dr_Save[0]))
        //    {
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
        //        SendSms(Id);
        //    }
        //    else
        //        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        //}
        //else
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    public string getText(string html)
    {
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
    }
   
   
    protected void rpPChield_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Add")
        {
            //   Repeater row = (Repeater)((ImageButton)e.CommandSource).NamingContainer;
            ImageButton bt = (ImageButton)e.Item.FindControl("btnAdd");
            HiddenField hf = (HiddenField)e.Item.FindControl("hfTextType");
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenValue('{0}','{1}','{2}')", e.CommandArgument.ToString(), bt.ClientID, hf.Value), true);
        }
    }
    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {
        //try
        //{
        //    foreach (RepeaterItem item in rpParent.Items)
        //    {
        //        Repeater rp = (Repeater)item.FindControl("rpPChield");
        //        foreach (RepeaterItem itch in rp.Items)
        //        {
        //            HiddenField hfType = (HiddenField)itch.FindControl("hfType");
        //            DropDownList drpValueList = (DropDownList)itch.FindControl("drpValueList");
        //            HtmlGenericControl dvMain = (HtmlGenericControl)itch.FindControl("dvMain");
        //            PlaceHolder plc = (PlaceHolder)itch.FindControl("plcType");

        //            switch (Convert.ToInt32(hfType.Value))
        //            {
        //                case 3:
        //                case 5:
        //                    HiddenField hfid = (HiddenField)itch.FindControl("hfId");
        //                    HiddenField hfTextType = (HiddenField)itch.FindControl("hfTextType");
        //                    HiddenField Dependence = (HiddenField)itch.FindControl("hfDependeci");
        //                    CheckBox chbImactPrice = (CheckBox)itch.FindControl("chbImactPrice");
        //                    string depndenceValue = "";
        //                    Repeater rep = (Repeater)itch.FindControl("rpValue");
        //                    DataTable dt = null;
        //                    dt = new DataTable();

        //                    if (hfTextType.Value.ToString() != "0")
        //                    {
        //                        foreach (RepeaterItem itch2 in rp.Items)
        //                        {
        //                            Repeater rep2 = (Repeater)itch2.FindControl("rpValue");
        //                            HiddenField hfid2 = (HiddenField)itch2.FindControl("hfId");
        //                            bool ret = false;
        //                            if (hfTextType.Value == hfid2.Value)
        //                            {
        //                                foreach (RepeaterItem rpValue in rep2.Items)
        //                                {
        //                                    CheckBox chselect = (CheckBox)rpValue.FindControl("chbSelect");
        //                                    HiddenField hfid0 = (HiddenField)rpValue.FindControl("hfIdDetail");
        //                                    if (chselect.Checked)
        //                                    {
        //                                        depndenceValue = hfid0.Value;
        //                                        ret = true;
        //                                        break;
        //                                    }
        //                                }
        //                                if (ret)
        //                                    break;
        //                            }
        //                        }
        //                        dt = ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(hfid.Value), Function.GetIntegerValue(Request.QueryString["Id"]), Int32.Parse(depndenceValue));
        //                    }
        //                    else
        //                        dt = ProductDetail.DetailValues_SelectAllDependence(Convert.ToInt32(hfid.Value), Function.GetIntegerValue(Request.QueryString["Id"]), null);

        //                    dt.Columns.Add("Dependece", typeof(System.String));
        //                    foreach (RepeaterItem rpValue in rep.Items)
        //                    {
        //                        CheckBox chselect = (CheckBox)rpValue.FindControl("chbSelect");
        //                        HiddenField hfid0 = (HiddenField)rpValue.FindControl("hfIdDetail");

        //                        foreach (DataRow dr in dt.Rows)
        //                        {
        //                            if (hfid0.Value.ToString() == dr["Id"].ToString())
        //                            {
        //                                if (chselect.Checked)
        //                                    dr["PDId"] = "1";
        //                                dr["Dependece"] = Dependence.Value;
        //                                dr[3] = chselect.Checked == true ? 1 : 0;
        //                                break;
        //                            }
        //                        }
        //                    }

        //                    sdt = dt;
        //                    rep.DataSource = sdt;
        //                    rep.DataBind();
        //                    break;
        //            }
        //            dvMain.Visible = true;
        //        }
        //    }
        //}
        //catch (Exception ex)
        //{
        //}
    }
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
       string Id = Function.GetNullString(Request.QueryString["Id"].ToString());
       
        DataRow Dr_Save = ShopProduct.InsertRow(txtTitle.Text, Convert.ToInt32(Request.QueryString["IdParent"]),chActive.Checked, Convert.ToInt32(Session["Admin"]),txtDescriptin.Html, new object[] { "Id", Id });
        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
              
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }
    
    
   
   
   
}