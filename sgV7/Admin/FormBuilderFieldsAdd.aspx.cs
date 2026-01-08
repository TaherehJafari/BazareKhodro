using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_FormBuilderFieldsAdd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }

        Bindgrid();

        if (!IsPostBack)
        {
            if (!bool.Parse(Session["IsSysAdmin"].ToString()))
            {
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 82))
                    Response.Redirect("NoAccess.aspx");
                else
                {
                    DataTable dtpermisson = Permission.SelectPermission(Int32.Parse(Session["Admin"].ToString()), 82);
                    ViewState.Add("Permission", dtpermisson);
                    if (!Check(3))
                        Response.Redirect("NoAccess.aspx");
                }
            }

            txtHtmlDes.SettingsHtmlEditing.AllowFormElements = true;
            if (Request["Form"] != null)
                pnlOrder.Visible = false;

            BindDrp();
            bindType();

            //BindGroup();
            if (Request.QueryString["Id"] != "0")
            {
                BindData();
                SelectCheckForm(treeListForm.Nodes);
            }
            else
            {
                dvTextType.Visible = true;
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
    private void BindGroup()
    {

    }

    public void Bindgrid()
    {
        Int32? publicId = null;

        if (Request.QueryString["Id"] != "")
            publicId = Convert.ToInt32(Request.QueryString["Id"]);
        else
            publicId = null;
        treeListForm.DataSource = FormBuilderFields.SelectFormParam(publicId);
        treeListForm.DataBind();

    }
    //public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
    //{

    //    foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
    //    {
    //        //  CheckBox chk1 = treeList.FindDataCellTemplateControl(item.Key, null, "ChbCheck") as CheckBox;

    //        if (Convert.ToBoolean(item.GetValue("Check").ToString()) == true)
    //        {
    //            item.Selected = true;
    //        }

    //        if (item.HasChildren)
    //        {
    //            SelectCheck(item.ChildNodes);
    //        }

    //    }
    //}

    public void SelectCheckForm(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            //  CheckBox chk1 = treeList.FindDataCellTemplateControl(item.Key, null, "ChbCheck") as CheckBox;

            if (Convert.ToBoolean(item.GetValue("Check").ToString()) == true)
            {
                item.Selected = true;
            }

            if (item.HasChildren)
            {
                SelectCheckForm(item.ChildNodes);
            }
        }
    }

    public void bindType()
    {
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FormBuilderFields", "Value1", "0" });

        rblType.DataSource = dtPosition;
        rblType.DataTextField = "Name";
        rblType.DataValueField = "Value";
        rblType.DataBind();

        if (Request["Id"] == "0")
        {
            rblType.SelectedIndex = 0;
        }

        rblType_SelectedIndexChanged(null, null);
    }

    public void BindData()
    {
        DataTable Dt_Fields = FormBuilderFields.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));

        if (Dt_Fields.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_Fields.Rows[0]["Label"]);
            txtClassNam.Text = Function.GetNullString(Dt_Fields.Rows[0]["Class"]);
            txtStyle.Text = Function.GetNullString(Dt_Fields.Rows[0]["Style"]);

            txtPlaceHolder.Text = Function.GetNullString(Dt_Fields.Rows[0]["PlaceHolder"]);

            drpDescPlace.SelectedValue = Function.GetNullString(Dt_Fields.Rows[0]["DescPlace"]);
            drpLabelPlace.SelectedValue = Function.GetNullString(Dt_Fields.Rows[0]["LabelPlace"]);

            rblType.SelectedValue = Function.GetNullString(Dt_Fields.Rows[0]["ParentType"]);
            rblType_SelectedIndexChanged(null, null);

            rblFields.SelectedValue = Function.GetNullString(Dt_Fields.Rows[0]["Type"]);
            rblFields_SelectedIndexChanged(null, null);
            ChbRepeatColumn.SelectedValue = Dt_Fields.Rows[0]["RepeatColumn"].ToString();
           
            chbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_Fields.Rows[0]["IsShow"]);
            chShowInBrief.Checked= Function.GetNotNullBooleanValue(Dt_Fields.Rows[0]["ShowInBrief"]);
            chIsRequired.Checked = Function.GetNotNullBooleanValue(Dt_Fields.Rows[0]["IsRequired"]);
            ChIsHidden.Checked = Function.GetNotNullBooleanValue(Dt_Fields.Rows[0]["IsHidden"]);
            chIsUniq.Checked = Function.GetNotNullBooleanValue(Dt_Fields.Rows[0]["IsUniq"]);
            ChShowmod.Checked = Function.GetNotNullBooleanValue(Dt_Fields.Rows[0]["Showmod"]);
            ChbShowAdminSearch.Checked = Function.GetNotNullBooleanValue(Dt_Fields.Rows[0]["ShowAdminSearch"]);
            dvTextType.Visible = true;

            rblType.Enabled = false;
            rblFields.Enabled = false;

            string type = rblFields.SelectedValue;

            if (type == "18")
            {
                txtHtmlDes.Html = Function.GetNullString(Dt_Fields.Rows[0]["Description"]);
            }
            else
                txtDesc.Text = Function.GetNullString(Dt_Fields.Rows[0]["Description"]);

            if (type == "16")
            {
                txtFileExtention.Text = Function.GetNullString(Dt_Fields.Rows[0]["Value1"]);
                txtFileLengh.Text = Function.GetNullString(Dt_Fields.Rows[0]["Value2"]);
            }
            else if (type == "19")
            {
                txtMinValue.Text = Function.GetNullString(Dt_Fields.Rows[0]["Value1"]);
                txtMaxValue.Text = Function.GetNullString(Dt_Fields.Rows[0]["Value2"]);
            }
            else if (type == "10" || type == "11")
            {
                txtMaxChar.Text = Function.GetNullString(Dt_Fields.Rows[0]["Value1"]);
            }
            else if (type == "14" || type == "15")
            {
                txtcount.Text = Function.GetNullString(Dt_Fields.Rows[0]["Value1"]);
            }
            else if (type == "30" || type == "31")
            {
                if (!string.IsNullOrEmpty(Dt_Fields.Rows[0]["Value2"].ToString()))
                {
                    string[] level = Dt_Fields.Rows[0]["Value2"].ToString().Split(',');
                    for (int i = 0; i < level.Length; i++)
                    {
                        foreach (ListItem li in chbLevels.Items)
                        {
                            if (Array.IndexOf(level,li.Value)>-1)
                                li.Selected = true;
                        }
                    }
                }
            }

            string[] TypeArray = { "12", "14", "13", "15" ,"17","30","31"};
            if (Array.IndexOf(TypeArray, rblFields.SelectedValue) > -1)//از نوع گزینه ای
            {
                //divShowSearch.Style.Add("display", "block");                
                dvDependency.Visible = true;
                chbIsDependence.Checked = Function.GetNotNullBooleanValue(Dt_Fields.Rows[0]["IsDependence"]);
                if (chbIsDependence.Checked)
                {
                    chbIsDependence_CheckedChanged(null, null);
                    drpFileds.SelectedValue = Dt_Fields.Rows[0]["Value1"].ToString();
                }
            }
            else
            {
                dvDependency.Visible = false;
            }
        }
    }

    //public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    //{

    //    foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
    //    {

    //        if (item.HasChildren)
    //        {
    //            if (item.Selected)
    //            {
    //                category.Append("<Item><CategoryId>" + item.Key + "</CategoryId></Item>");

    //            }
    //            category = SelectNode(item.ChildNodes, category);

    //        }
    //        else
    //            if (item.Selected)
    //            {
    //                category.Append("<Item><CategoryId>" + item.Key + "</CategoryId></Item>");

    //            }

    //    }
    //    return category;
    //}

    public StringBuilder SelectNodeForm(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder Formxml)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

            if (item.HasChildren)
            {
                if (item.Selected)
                {
                    Formxml.Append("<Item><FormId>" + item.Key + "</FormId></Item>");
                }
                Formxml = SelectNodeForm(item.ChildNodes, Formxml);
            }
            else
                if (item.Selected)
                {
                    Formxml.Append("<Item><FormId>" + item.Key + "</FormId></Item>");
                }

        }
        return Formxml;
    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        StringBuilder Formxml = new StringBuilder("<root>");

        if(Request["Form"] != null)
            Formxml.Append("<Item><FormId>" + Request["Form"].ToString() + "</FormId></Item>");
        else
          SelectNodeForm(treeListForm.Nodes, Formxml);
        Formxml.Append("</root>");

        int TextType = 0;
        if (rblType.SelectedValue == "3")//dropdown
        {
            if (chbIsDependence.Checked)
                if (drpFileds.SelectedValue != "")
                    TextType = Convert.ToInt32(drpFileds.SelectedValue);
        }

        string Value1 = "";
        string Value2 = "";
        string type = rblFields.SelectedValue;

        if (type == "30" || type == "31")
        {
            foreach (ListItem li in chbLevels.Items)
            {
                if (li.Selected)
                    Value2 += "," + li.Value;
            }
        }
        else
        if (type == "16")
        {
            Value1 = txtFileExtention.Text;
            Value2 = txtFileLengh.Text;
        }
        else if (type == "19")
        {
            Value1 = txtMinValue.Text;
            Value2 = txtMaxValue.Text;
        }
        else if (type == "10" || type == "11")
        {
            Value1 = txtMaxChar.Text;
        }
     else if (type == "14" || type == "15")
        {
            Value1 = txtcount.Text;
        }

        if (chbIsDependence.Checked)
            Value1 = drpFileds.SelectedValue;

        string DESC = (type == "18") ? Function.GetNullString(txtHtmlDes.Html) : Function.GetNullString(txtDesc.Text);

        DataRow Dr_Save = FormBuilderFields.InsertRow(Function.GetNullString(txtTitle.Text), DESC, Function.GetNullString(txtPlaceHolder.Text), Function.GetNullString(txtClassNam.Text),
           Function.GetInteger16Value(drpLabelPlace.SelectedValue), Function.GetInteger16Value(drpDescPlace.SelectedValue), chbIsDependence.Checked,// Function.GetIntegerValue(drpGroup.SelectedValue), 
           Convert.ToInt16(rblFields.SelectedValue), chbIsShow.Checked, ChIsHidden.Checked, chIsRequired.Checked, chIsUniq.Checked, ChShowmod.Checked, Function.GetNotNullIntegerValue(Session["Admin"]),
           DateTime.Now, Convert.ToInt32(Request.QueryString["ParentId"]), Function.GetInteger16Value(ChbRepeatColumn.SelectedValue), chShowInBrief.Checked, new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "Formxml", Formxml.ToString(), "Value1", Value1, "Value2", Value2, "Style", Function.GetNullString(txtStyle.Text), "ShowAdminSearch", ChbShowAdminSearch.Checked });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
            {
                if (!string.IsNullOrEmpty(Dr_Save[1].ToString()))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", Dr_Save[1].ToString()), true);
                else
                     ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
            }
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "showmsg", string.Format("showmsg('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

    }

    //protected void rblType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (rblType.SelectedValue == "1")
    //    {
    //        divShowSearch.Visible = false;
    //        chShowSearch.Checked = false;
    //        dvTextType.Visible = true;
    //        dvDependency.Visible = false;
    //    }
    //    else
    //    {
    //        dvTextType.Visible = false;

    //        if (rblType.SelectedValue == "3")
    //        {
    //            dvDependency.Visible = true;
    //            divShowSearch.Visible = true;
    //        }
    //        else if (rblType.SelectedValue == "4")
    //        {
    //            dvDependency.Visible = false;
    //            divShowSearch.Visible = false;
    //        }
    //    }
    //}

    protected void chbIsDependence_CheckedChanged(object sender, EventArgs e)
    {
        if (chbIsDependence.Checked)
        {
            dvFields.Visible = true;
            try
            {
                
                int? Form = Function.GetIntegerValue(Request["Form"]);
                
                DataTable dt = FormBuilderFields.SelectAllWithType(Form);

                if (Request["Id"] != null)
                    dt = dt.Select("Id <> " + Request["Id"].ToString()).CopyToDataTable();

                drpFileds.DataSource = dt;
                drpFileds.DataTextField = "Title";
                drpFileds.DataValueField = "Id";
                drpFileds.DataBind();
                drpFileds.SelectedIndex = 0;
                // drpFileds.Items.Add(new ListItem("انتخاب کنید",""));
            }
            catch { }
        }
        else
            dvFields.Visible = false;
    }

    private void BindDrp()
    {
        DataTable dtLabelPlace = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FormBuilderLabelPlace" });
        drpLabelPlace.DataSource = dtLabelPlace;
        drpLabelPlace.DataTextField = "Name";
        drpLabelPlace.DataValueField = "Value";
        drpLabelPlace.DataBind();
        drpLabelPlace.SelectedValue = dtLabelPlace.Select("Value1 is null")[0]["Value"].ToString();

        DataTable dtDescPlace = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FormBuilderDescPlace" });
        drpDescPlace.DataSource = dtDescPlace;
        drpDescPlace.DataTextField = "Name";
        drpDescPlace.DataValueField = "Value";
        drpDescPlace.DataBind();
        drpDescPlace.SelectedValue = dtDescPlace.Select("Value1 is null")[0]["Value"].ToString();


        DataTable dtRepeatColum = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FormBuilderRepeatColumn" });
        ChbRepeatColumn.DataSource = dtRepeatColum;
        ChbRepeatColumn.DataTextField = "Name";
        ChbRepeatColumn.DataValueField = "Value";
        ChbRepeatColumn.DataBind();
        ChbRepeatColumn.SelectedValue = dtRepeatColum.Select("Value1 is null")[0]["Value"].ToString();
    }

    protected void rblType_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "FormBuilderFields", "Value1", rblType.SelectedValue });

        
        
        //if(Request["Form"] != null)
        //   dtPosition = dtPosition.Select("Value<>17").CopyToDataTable();
        
        rblFields.DataSource = dtPosition;
        rblFields.DataTextField = "Name";
        rblFields.DataValueField = "Value";
        rblFields.DataBind();

        if (Request["Id"] == "0")
        {
            //if (Request["Form"] != null)
            //{
            //    rblFields.SelectedValue = "17";
            //}
            //else
            rblFields.SelectedIndex = 0;
            rblFields_SelectedIndexChanged(null, null);
        }
    }

    private void InitialComponent()
    {
        if (rblFields.SelectedValue == "30" || rblFields.SelectedValue == "31")//product or province
        {
            int Level = 0;
            if(rblFields.SelectedValue=="30")
               Level = FormBuilderFields.GetLevelcategory(0);
            else
                Level = FormBuilderFields.GetLevelProvinc(0);

            chbLevels.Items.Clear();
            for (int i = 1; i <= Level; i++)
            {  chbLevels.Items.Add(new ListItem(" سطح " + i.ToString(), i.ToString())); }
           
            if(rblFields.SelectedValue == "30")
                chbLevels.Items.Add(new ListItem("محصولات " , "-1"));
        }

        string Type = rblFields.SelectedValue;
        if (Type == "17")
        {
            lblDependensDesc.InnerText = "نمایش وابسته به فیلد دیگر ";
            dvIsHidenDesc.InnerText = "پیش فرض نمایش در لود اولیه صفحه ";
        }
        dvNumbercolum.Visible = (Type == "14") || (Type == "15");
        dvLevels.Visible = (Type == "30") || (Type == "31");
        dvHtmlDes.Visible = (Type == "18");
        dvTextChar.Visible = (Type == "10") || (Type == "11");
        // dvGroup.Visible = (Type != "17") ;
       // dvIsHidden.Visible = (Type == "10") || (Type == "11");
        dvNumber.Visible = (Type == "19");
        dvIsHidden.Visible = (Type != "16")  && (Type != "25") && (Type != "27") && (Type != "29");//&& (Type != "17")
        dvFileUpload.Visible = (Type == "16");
        dvDependency.Visible = (Type == "13") || (Type == "15") || (Type == "12") || (Type == "14") || (Type == "17") || (Type == "30") || (Type == "31");
        dvIsRequired.Visible = (Type != "17") && (Type != "18") && (Type != "25") && (Type != "27") && (Type != "29") && (Type != "14");
        dvIsUniq.Visible = (Type == "10") || (Type == "13") || (Type == "15") || (Type == "19") || (Type == "23") || (Type == "24") || (Type == "26") || (Type == "28");
        dvDesc.Visible = (Type != "25") && (Type != "17") && (Type != "18");
        dvPlaceHolder.Visible = (Type == "10") || (Type == "11") || (Type == "13") || (Type == "19") || (Type == "20") || (Type == "21") || (Type == "22") || (Type == "23") || (Type == "24") || (Type == "26");
        dvShowmod.Visible = (Type != "29");
    }

    protected void rblFields_SelectedIndexChanged(object sender, EventArgs e)
    {
        InitialComponent();
    }

}