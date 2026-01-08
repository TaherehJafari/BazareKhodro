using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Module_AdvertiseSearchParam : System.Web.UI.UserControl
{
    public delegate void ParentLoadEvent();
    public ParentLoadEvent SetSearchParams;
     
    protected void Page_Load(object sender, EventArgs e)
    {
        if (CategoryId > 0)
        {
            DataTable dt = AdvCategory.GetCategoryFields(CategoryId, new object[] { "ShowSearch", true});
            if (dt.Rows.Count > 0)
            {
                btnSearch.Visible = true;
                foreach (DataRow dr in dt.Rows)
                {
                    HtmlGenericControl dvContainer = new HtmlGenericControl("div");
                    dvContainer.Attributes.Add("class", "form-group");

                    switch (Convert.ToInt16(dr["Type"]))
                    {
                        case 1:
                            Label lblTitle = new Label();
                            lblTitle.Text = dr["Title"].ToString();
                            dvContainer.Controls.Add(lblTitle);

                            TextBox txt = new TextBox();
                            txt.Attributes.Add("class", "form-control");
                            txt.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                            txt.ID = "txt_" + dr["SpecialFieldId_fk"].ToString();

                            if (dr["TextType"].ToString() == "1")
                            {
                                txt.Attributes.Add("onkeyup", "this.value=price(this.value);");

                                if (dr["HasSearchRange"] != null && dr["HasSearchRange"].ToString() != string.Empty && Convert.ToBoolean(dr["HasSearchRange"]))
                                {
                                    Label lblFr = new Label();
                                    lblFr.Text = " از :";
                                    dvContainer.Controls.Add(lblFr);                                    
                                    dvContainer.Controls.Add(txt);

                                    Label lblTo = new Label();
                                    lblTo.Text = "تا :";
                                    dvContainer.Controls.Add(lblTo);

                                    TextBox txtTo = new TextBox();
                                    txtTo.Attributes.Add("class", "form-control");
                                    txtTo.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                                    txtTo.ID = "txtT_" + dr["SpecialFieldId_fk"].ToString();
                                    txtTo.Attributes.Add("onkeyup", "this.value=price(this.value);");
                                    dvContainer.Controls.Add(txtTo);
                                }
                                else
                                    dvContainer.Controls.Add(txt);
                            }
                            else
                            {
                                if (dr["TextType"].ToString() == "5")
                                {
                                    txt.TextMode = TextBoxMode.MultiLine;
                                    txt.Rows = 3;
                                }
                                dvContainer.Controls.Add(txt);
                            }
                            break;
                        //case 2:
                        //    CheckBox chk = new CheckBox();
                        //    chk.Text = dr["Title"].ToString();
                        //    chk.ID = "chk_" + dr["SpecialFieldId_fk"].ToString();
                        //    chk.Attributes.Add("class", "checkbox");
                        //    chk.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                        //    dvContainer.Controls.Add(chk);
                        //    break;
                        case 3:
                            Label lblTitleL = new Label();
                            lblTitleL.Text = dr["Title"].ToString();
                            dvContainer.Controls.Add(lblTitleL);

                            CheckBoxList lstCheck = new CheckBoxList();
                            lstCheck.ID = "lstCheck_" + dr["SpecialFieldId_fk"].ToString();
                            lstCheck.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                            lstCheck.RepeatDirection = RepeatDirection.Horizontal;
                            lstCheck.RepeatLayout = RepeatLayout.Table;
                            lstCheck.CellPadding = 5;
                            lstCheck.DataSource = AdvSpecialField.SelectSpecialValues(new object[] { "SpecialIdFk", dr["SpecialFieldId_fk"].ToString() });
                            lstCheck.DataValueField = "Id";
                            lstCheck.DataTextField = "ValueName";
                            lstCheck.DataBind();
                            dvContainer.Controls.Add(lstCheck);
                            break;
                        case 4:
                            Label lblTitleF = new Label();
                            lblTitleF.Text = dr["Title"].ToString();
                            dvContainer.Controls.Add(lblTitleF);

                            System.Web.UI.WebControls.FileUpload fUpload = new System.Web.UI.WebControls.FileUpload();
                            fUpload.ID = "fUpload_" + dr["SpecialFieldId_fk"].ToString();
                            fUpload.Attributes.Add("class", "form-control");
                            fUpload.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                            dvContainer.Controls.Add(fUpload);
                            break;
                        case 5:
                            Label lblTitleD = new Label();
                            lblTitleD.Text = dr["Title"].ToString();
                            dvContainer.Controls.Add(lblTitleD);

                            DropDownList ddl = new DropDownList();
                            ddl.ID = "ddl_" + dr["SpecialFieldId_fk"].ToString();
                            ddl.Attributes.Add("class", "form-control");
                            ddl.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                            ddl.DataSource = AdvSpecialField.SelectSpecialValues(new object[] { "SpecialIdFk", dr["SpecialFieldId_fk"].ToString() });
                            ddl.DataValueField = "Id";
                            ddl.DataTextField = "ValueName";
                            ddl.DataBind();
                            ddl.Items.Insert(0, new ListItem("همه موارد", ""));
                            dvContainer.Controls.Add(ddl);
                            break;
                        case 6:
                            Label lblTitleP = new Label();
                            lblTitleP.Text = dr["Title"].ToString();
                            dvContainer.Controls.Add(lblTitleP);

                            Label lblF = new Label();
                            lblF.Text = " از :";
                            dvContainer.Controls.Add(lblF);

                            TextBox txtPF = new TextBox();
                            txtPF.Attributes.Add("class", "form-control");
                            txtPF.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                            txtPF.ID = "txtPF_" + dr["SpecialFieldId_fk"].ToString();
                            txtPF.Attributes.Add("onkeyup", "this.value=price(this.value);");
                            dvContainer.Controls.Add(txtPF);

                            Label lblT = new Label();
                            lblT.Text = "تا :";
                            dvContainer.Controls.Add(lblT);

                            TextBox txtPT = new TextBox();
                            txtPT.Attributes.Add("class", "form-control");
                            txtPT.Attributes.Add("style", dr["AllCSSStyles"].ToString());
                            txtPT.ID = "txtPT_" + dr["SpecialFieldId_fk"].ToString();
                            txtPT.Attributes.Add("onkeyup", "this.value=price(this.value);");
                            dvContainer.Controls.Add(txtPT);
                            break;
                    }

                    divFields.Controls.Add(dvContainer);

                }
                if (UrlParam != null && UrlParam.Trim() != string.Empty)
                    FillParams(UrlParam);
            }
            else
                btnSearch.Visible = false;
        }
    }
    public int CategoryId {
        get {
            if (ViewState["CatId"] != null)
                return  Convert.ToInt32(ViewState["CatId"]);
            else
                return 0;
        }
        set {
            ViewState["CatId"] = value;
        }
    }
    public string SearchParams { get; set; }
    public string UrlParam { get; set; }
    public void FillParams(string Params)
    {
        string[] Splited = Params.Split('/');
        foreach(string str in Splited)
        {
            string[] advFields = str.Split('_');
            DataSet dt = AdvSpecialField.SelectRow(new object[] { "Id", advFields[1] });
            if (dt != null && dt.Tables[0].Rows.Count > 0)
            {
                switch (Convert.ToInt16(dt.Tables[0].Rows[0]["Type"]))
                {
                    case 1:
                        TextBox txt = (TextBox)divFields.FindControl("txt_" + dt.Tables[0].Rows[0]["Id"].ToString().Replace("-", "_"));
                        TextBox txtTo = (TextBox)divFields.FindControl("txtT_" + dt.Tables[0].Rows[0]["Id"].ToString().Replace("-", "_"));
                        string[] innerText = advFields[0].Split('-')[1].Split(';');
                        if (innerText[0].Contains("از") && txt != null)
                            txt.Text = innerText[0].Replace("از:", "").Replace(",", "");
                        else if (innerText[0].Contains("تا") && txtTo != null)
                            txtTo.Text = innerText[0].Replace("تا:", "").Replace(",", "");
                        if (innerText.Length > 1 && innerText[1].Contains("تا") && txtTo != null)
                            txtTo.Text = innerText[1].Replace("تا:", "").Replace(",", "");
                        break;
                    case 3:
                        CheckBoxList lstCheck = divFields.FindControl("lstCheck_" + dt.Tables[0].Rows[0]["Id"].ToString()) as CheckBoxList;
                        if (lstCheck != null)
                        {
                            lstCheck.Items.FindByValue(advFields[0].Split(':')[1]).Selected = true;
                        }
                        break;
                    case 5:
                        DropDownList ddl = divFields.FindControl("ddl_" + dt.Tables[0].Rows[0]["Id"].ToString()) as DropDownList;
                        if (ddl != null)
                        {
                            ddl.SelectedValue = advFields[0].Split(':')[1];
                        }
                        break;
                    case 6:
                        TextBox txtPF = (TextBox)divFields.FindControl("txtPF_" + dt.Tables[0].Rows[0]["Id"].ToString().Replace("-", "_"));
                        TextBox txtPT = (TextBox)divFields.FindControl("txtPT_" + dt.Tables[0].Rows[0]["Id"].ToString().Replace("-", "_"));
                        string[] innerText6 = advFields[0].Split('-')[1].Split(';');
                        if (innerText6[0].Contains("از") && txtPF != null)
                            txtPF.Text = innerText6[0].Replace("از:", "").Replace(",", "");
                        else if (innerText6[0].Contains("تا") && txtPT != null)
                            txtPT.Text = innerText6[0].Replace("تا:", "").Replace(",", "");
                        if (innerText6.Length > 1 && innerText6[1].Contains("تا") && txtPT != null)
                            txtPT.Text = innerText6[1].Replace("تا:", "").Replace(",", "");
                        break;
                }
            }
        }
        FillSearchParam();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        FillSearchParam();
    }

    private void FillSearchParam()
    {
        SearchParams = "<root>";
        DataTable dt = AdvCategory.GetCategoryFields(Convert.ToInt32(CategoryId), new object[] { "ShowSearch", true });
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                switch (Convert.ToInt16(dr["Type"]))
                {
                    case 1:
                        TextBox txt = (TextBox)divFields.FindControl("txt_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        TextBox txtTo = (TextBox)divFields.FindControl("txtT_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        if (txtTo == null)
                            SearchParams += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + txt.Text + "</val><SV></SV></it>";
                        else
                            SearchParams += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><valF>" + txt.Text.Replace(",", "") + "</valF><valT>" +
                                txtTo.Text.Replace(",", "") + "</valT><SV></SV></it>";
                        break;
                    //case 2:
                    //    CheckBox chk = (CheckBox)divFields.FindControl("chk_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                    //    SearchParams += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + chk.Checked + "</val><SV></SV></it>";
                    //    break;
                    case 3:
                        CheckBoxList lstCheck = (CheckBoxList)divFields.FindControl("lstCheck_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        SearchParams += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val></val><SV>" +
                            (lstCheck.SelectedItem == null ? "" : lstCheck.SelectedItem.Value) + "</SV></it>";
                        break;
                    case 4:
                        System.Web.UI.WebControls.FileUpload fUpload = (System.Web.UI.WebControls.FileUpload)divFields.FindControl("fUpload_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        //xml += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val>" + txt.Text + "</val></it>";
                        break;
                    case 5:
                        DropDownList ddl = (DropDownList)divFields.FindControl("ddl_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        SearchParams += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><val></val><SV>" + ddl.SelectedItem.Value + "</SV></it>";
                        break;
                    case 6:
                        TextBox txtF = (TextBox)divFields.FindControl("txtPF_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));
                        TextBox txtT = (TextBox)divFields.FindControl("txtPT_" + dr["SpecialFieldId_fk"].ToString().Replace("-", "_"));

                        SearchParams += "<it><comId>" + dr["SpecialFieldId_fk"].ToString() + "</comId><valF>" + txtF.Text.Replace(",", "") + "</valF>";
                        SearchParams += "<valT>" + txtT.Text.Replace(",", "") + "</valT><SV></SV></it>";
                        break;
                }
            }
        }
        SearchParams += "</root>";
        SetSearchParams();
    }
}