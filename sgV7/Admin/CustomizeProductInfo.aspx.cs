using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Admin_CustomizeProductInfo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 52))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                }
            }
            DataRow drPP = ProducerProducts.SelectRow(new object[] { "UserId", Session["Admin"], "ProductId", Request["Id"] });
            if (drPP != null)
            {
                txtCount.Text = drPP["Count"].ToString();
                txtPrice.Text = drPP["Price"].ToString();
                chbOrderIsActive.Checked = Convert.ToBoolean(drPP["OrderIsActive"]);
                txtprepareTime.Text = drPP["prepareTime"].ToString();
                txtMinOrder.Text = drPP["MinOrder"].ToString();
            }
            DataTable dt = ProductDetail.ProducerProductDetailParentResult(Convert.ToInt32(Request.QueryString["IdParent"]), Int32.Parse(Session["Admin"].ToString()), Convert.ToInt32(Request["Id"]));
            if (dt.Rows.Count > 0)
            {
                rpParent.DataSource = dt;
                rpParent.DataBind();
            }
        }
        ScriptManager.RegisterStartupScript(this, typeof(Page), "UpdateMsg", "CheckCheckBox();", true);
    }
    protected void rpParent_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataTable dt = ProductDetail.ProducerProductDetailResult(Convert.ToInt32(Request.QueryString["IdParent"]), Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), 
                Function.GetIntegerValue(Request.QueryString["Id"]), Int32.Parse(Session["Admin"].ToString()));
            Repeater rp = (Repeater)e.Item.FindControl("rpPChield");
            rp.DataSource = dt;
            rp.DataBind();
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

                            if (hfTextType.Value.ToString() != "0")
                            {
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
                                dt = ProductDetail.ProducerDetailValues_SelectAllDependence(Convert.ToInt32(hfid.Value), Function.GetIntegerValue(Request.QueryString["Id"]), Int32.Parse(depndenceValue), Convert.ToInt32(Session["Admin"]));
                            }
                            else
                                dt = ProductDetail.ProducerDetailValues_SelectAllDependence(Convert.ToInt32(hfid.Value), Function.GetIntegerValue(Request.QueryString["Id"]), null, Convert.ToInt32(Session["Admin"]));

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
                            
                            rep.DataSource = dt;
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
    protected void rpPChield_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Add")
        {
            //   Repeater row = (Repeater)((ImageButton)e.CommandSource).NamingContainer;
            ImageButton bt = (ImageButton)e.Item.FindControl("btnAdd");
            HiddenField hf = (HiddenField)e.Item.FindControl("hfTextType");
            hfProductDetailAddId.Value = e.CommandArgument.ToString();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenValue('{0}','{1}','{2}')", e.CommandArgument.ToString(), bt.ClientID, hf.Value), true);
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
                switch (Convert.ToInt16(DataBinder.Eval(e.Item.DataItem, "Type")))
                {
                    case 1:
                        TextBox txtValue = (TextBox)e.Item.FindControl("txtValue");
                        if (DataBinder.Eval(e.Item.DataItem, "TextType").ToString() == "5")
                        {
                            txtValue.TextMode = TextBoxMode.MultiLine;
                            txtValue.Rows = 3;
                        }

                        RequiredFieldValidator rqtxtValue = (RequiredFieldValidator)e.Item.FindControl("rqtxtValue");
                        rqtxtValue.ControlToValidate = txtValue.ID;
                        rqtxtValue.Visible = Convert.ToBoolean(DataBinder.Eval(e.Item.DataItem, "RequiredField"));

                        RegularExpressionValidator rqmob = (RegularExpressionValidator)e.Item.FindControl("rqmob");
                        rqmob.ControlToValidate = txtValue.ID;
                        rqmob.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "3");

                        RegularExpressionValidator rqEmail = (RegularExpressionValidator)e.Item.FindControl("rqEmail");
                        rqEmail.ControlToValidate = txtValue.ID;
                        rqEmail.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "4");

                        RegularExpressionValidator rqNumber = (RegularExpressionValidator)e.Item.FindControl("rqNumber");
                        rqNumber.ControlToValidate = txtValue.ID;
                        rqNumber.Visible = Convert.ToBoolean((DataBinder.Eval(e.Item.DataItem, "TextType")).ToString() == "1");
                        txtValue.Visible = true;
                        break;
                    case 2:
                        CheckBox chbValue = (CheckBox)e.Item.FindControl("chbValue");
                        chbValue.Visible = true;
                        break;
                    case 3:
                    case 5:
                        Repeater rep = (Repeater)e.Item.FindControl("rpValue");
                        DataTable dt = ProductDetail.ProducerDetailValues_SelectAllDependence(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Id")), Function.GetIntegerValue(Request.QueryString["Id"]), null, Convert.ToInt32(Session["Admin"]));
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
            bindDependence(chbSelectValue.Value, Convert.ToInt32(Id.Split('/')[1]), Id.Split('/')[2]);
        }
    }
    protected void bindDependence(string SelectControl, int productDetailId, string SelectedValue)
    {
        DataTable dtDependence = Portal.ProductDetail.ProductDetail_SelectDependence(productDetailId);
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
                            HtmlGenericControl dvMain = (HtmlGenericControl)item.FindControl("dvMain");
                            dvMain.Attributes.Remove("style");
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

                                DataColumn[] colKeys = new DataColumn[1];
                                colKeys[0] = colPrKey;
                                dtSelect.PrimaryKey = colKeys;

                                CheckBox chbImactPrice = (CheckBox)item.FindControl("chbImactPrice");
                                foreach (var select in selected)
                                {
                                    DataTable dt = ProductDetail.DetailValues_Dependence_Producer(Convert.ToInt32(select.ToString().Split('/')[2]), Convert.ToInt32(dr["Id"].ToString()), Function.GetIntegerValue(Request.QueryString["Id"]), Convert.ToInt32(Session["Admin"]));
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
    protected void rpValue_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            CheckBox chbSelect = (CheckBox)e.Item.FindControl("chbSelect");
            ScriptManager.GetCurrent(this).RegisterAsyncPostBackControl(chbSelect);

            CheckBox chbImactPrice = (CheckBox)e.Item.NamingContainer.NamingContainer.FindControl("chbImactPrice");
            HiddenField ProductDetailId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            HiddenField Dependence = (HiddenField)e.Item.FindControl("Dependence");
            HiddenField hfId = (HiddenField)e.Item.NamingContainer.NamingContainer.FindControl("hfId");
            bool Id = false;
            DropDownList ddlPrice = (DropDownList)e.Item.FindControl("ddlPriceChange");

            if (chbSelectValue.Value != string.Empty)
                Id = (from i in chbSelectValue.Value.ToString().Split(';') where (i.Split('/')[1].ToString() == ProductDetailId.Value) && (i.Split('/')[2].ToString() == ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString()) select new { i }).Any();

            if (Id == false)
            {
                chbSelectValue.Value += chbSelectValue.Value != "" ? ";" : "";
                chbSelectValue.Value += chbSelect.UniqueID.ToString() + "/" + ProductDetailId.Value + "/" + ((System.Data.DataRowView)(e.Item.DataItem)).Row["Id"].ToString() + "/" + chbSelect.Checked;
            }
            if (Dependence.Value == "True")
            {
                chbSelect.AutoPostBack = true;
            }

            TextBox txtcount = (TextBox)e.Item.FindControl("txtcount");
            TextBox txtPrice = (TextBox)e.Item.FindControl("txtPrice");

            if (!chbImactPrice.Checked)
            {
                if (txtcount != null)
                {
                    txtcount.Style.Add("display", "none");
                    txtPrice.Style.Add("display", "none");
                    ddlPrice.Style.Add("display", "none");
                }
            }
            else
            {
                Label lblPDId = (Label)e.Item.FindControl("lblPDId");
                if (lblPDId.Text.Length > 0)
                {
                    txtcount.Style.Add("display", "inline");
                    txtPrice.Style.Add("display", "inline");
                    ddlPrice.Style.Add("display", "inline");
                }
            }
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        StringBuilder DetailResualt = new StringBuilder("<root>");

        foreach (RepeaterItem item in rpParent.Items)
        {
            Repeater rp = (Repeater)item.FindControl("rpPChield");

            foreach (RepeaterItem itch in rp.Items)
            {
                HiddenField hfid = (HiddenField)itch.FindControl("hfId");
                HiddenField hfType = (HiddenField)itch.FindControl("hfType");
                CheckBox chbImactPrice = (CheckBox)itch.FindControl("chbImactPrice");
                CheckBox chbEffect = (CheckBox)itch.FindControl("chbEffect");

                switch (Convert.ToInt16(hfType.Value))
                {
                    case 1:
                        TextBox txtValue = (TextBox)itch.FindControl("txtValue");
                        if (txtValue.Text != "")
                        {
                            DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                            DetailResualt.Append("<UId>" + Session["Admin"] + "</UId>");
                            DetailResualt.Append("<T>" + txtValue.Text + "</T></it>");
                        }
                        break;
                    case 2:
                        CheckBox chbValue = (CheckBox)itch.FindControl("chbValue");
                        DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                        DetailResualt.Append("<UId>" + Session["Admin"] + "</UId>");
                        DetailResualt.Append("<Chb>" + chbValue.Checked + "</Chb></it>");
                        break;
                    case 5:
                    case 3:
                        DetailResualt.Append("<it><PId>" + hfid.Value + "</PId>");
                        DetailResualt.Append("<UId>" + Session["Admin"] + "</UId>");
                        DetailResualt.Append("<IP>" + chbImactPrice.Checked + "</IP></it>");
                        Repeater rep = (Repeater)itch.FindControl("rpValue");
                        foreach (RepeaterItem itemValue in rep.Items)
                        {
                            HiddenField hfIdDetail = (HiddenField)itemValue.FindControl("hfIdDetail");
                            CheckBox chbSelect = (CheckBox)itemValue.FindControl("chbSelect");
                            if (chbSelect.Checked)
                            {
                                DetailResualt.Append("<it><PId>" + hfid.Value + "</PId><DId>" + hfIdDetail.Value + "</DId>");
                                DetailResualt.Append("<UId>" + Session["Admin"] + "</UId>");
                                if (chbImactPrice.Checked)
                                {
                                    TextBox Price = (TextBox)itemValue.FindControl("txtPrice");
                                    DetailResualt.Append("<IP>" + chbImactPrice.Checked + "</IP>");

                                    DropDownList ddlPriceType = itemValue.FindControl("ddlPriceChange") as DropDownList;
                                    if (Price.Text != "" && Price.Text != "0")
                                    {
                                        string sign = string.Empty;
                                        if (Convert.ToInt32(ddlPriceType.SelectedItem.Value) == Convert.ToInt32(EnumHelper.EnumProductPriceChange.Increse))
                                        {
                                            sign = "-";
                                            if (Convert.ToInt32(Price.Text.Replace(",", "")) > Convert.ToInt32(txtPrice.Text.Replace(",", "")))
                                            {
                                                ScriptManager.RegisterStartupScript(Page, typeof(Page), "BoundryError", string.Format("fail('{0}')", "مبلغ کاهش قیمت کالا باید از مبلغ کالا کمتر باشد"), true);
                                                return;
                                            }
                                        }
                                        DetailResualt.Append("<P>" + sign + Price.Text.Replace(",", "") + "</P>");
                                    }
                                    TextBox txtcount = (TextBox)itemValue.FindControl("txtcount");
                                    if (txtcount.Text != "")
                                        DetailResualt.Append("<C>" + txtcount.Text + "</C>");
                                }
                                DetailResualt.Append("</it>");
                            }
                        }
                        break;
                }
            }
        }
        DetailResualt.Append("</root>");

        DataRow Dr_Save = ProducerProducts.SaveProducerProduct(Convert.ToBoolean(chbOrderIsActive.Checked), Convert.ToInt32(Request.QueryString["IdParent"]),
            txtPrice.Text.Trim() != "" ? Convert.ToInt64(txtPrice.Text.Replace(",", "")) : 0, Function.GetIntegerValue(txtCount.Text),
            DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString(), Convert.ToInt32(Request["Id"]), Convert.ToInt32(Session["Admin"]),
            new object[] { "MinOrder", txtMinOrder.Text, "prepareTime", txtprepareTime .Text});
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