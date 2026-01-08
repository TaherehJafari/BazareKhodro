using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_SpecialFieldSubGroupAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 132))
                    Response.Redirect("NoAccess.aspx");
            }

            bindType();
            if (Request.QueryString["Id"] != "0")
            {
                BindData();
                SelectCheck(treeList.Nodes);
            }
            else
            {
                dvTextType.Visible = true;
            }
        }
    }

    protected void chbIsDependence_CheckedChanged(object sender, EventArgs e)
    {
        if (chbIsDependence.Checked)
        {
            dvFields.Visible = true;
            try
            {
                drpFileds.DataSource = AdvSpecialField.SelectAllWithType();
                drpFileds.DataTextField = "Title";
                drpFileds.DataValueField = "Id";
                drpFileds.DataBind();
                drpFileds.SelectedIndex = 0;
            }
            catch { }
        }
        else
            dvFields.Visible = false;
    }
    public void Bindgrid()
    {
        Int32? publicId = null;
        if (Request.QueryString["Id"] != "")
            publicId = Convert.ToInt32(Request.QueryString["Id"]);

        treeList.DataSource = AdvSpecialField.SelectCategoryParam(publicId);
        treeList.DataBind();
    }
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (Convert.ToBoolean(item.GetValue("Check").ToString()) == true)
            {
                item.Selected = true;
            }
            else
                item.Selected = false;

            if (item.HasChildren)
            {
                SelectCheck(item.ChildNodes);
            }

        }
    }
    public void bindType()
    {
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ProductDetail" });
        drpType.DataSource = dtPosition;
        drpType.DataTextField = "Name";
        drpType.DataValueField = "Value";
        drpType.DataBind();
        drpType.SelectedIndex = 0;


        DataTable dtAdvType = AdvType.SelectAll();
        lstChkAdvType.DataSource = dtAdvType;
        lstChkAdvType.DataTextField = "TypeName";
        lstChkAdvType.DataValueField = "Id";
        lstChkAdvType.DataBind();
    }
    public void BindData()
    {
        DataSet dsSField = AdvSpecialField.SelectRow(new object[] { "Id", Convert.ToInt32(Request["Id"]) });
        if (dsSField.Tables[0].Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(dsSField.Tables[0].Rows[0]["Title"]);
            drpType.SelectedValue = Function.GetNullString(dsSField.Tables[0].Rows[0]["Type"]);
            chShowSearch.Checked = Function.GetNotNullBooleanValue(dsSField.Tables[0].Rows[0]["ShowSearch"]);
            ChbShowTopPage.Checked = Function.GetNotNullBooleanValue(dsSField.Tables[0].Rows[0]["ShowTopPage"]);
            chbShowListAdvertise.Checked = Function.GetNotNullBooleanValue(dsSField.Tables[0].Rows[0]["ShowListAdvertise"]);
            chbIsShow.Checked = Function.GetNotNullBooleanValue(dsSField.Tables[0].Rows[0]["IsShow"]);
            chIsRequired.Checked = Function.GetNotNullBooleanValue(dsSField.Tables[0].Rows[0]["RequiredField"]);
            if (dsSField.Tables[0].Rows[0]["HasSearchRange"] != null)
                chbHasRange.Checked = Function.GetNotNullBooleanValue(dsSField.Tables[0].Rows[0]["HasSearchRange"]);
            dvTextType.Visible = false;
            if (drpType.SelectedValue == "3" || drpType.SelectedValue == "5")//از نوع گزینه ای
            {              
                dvDependency.Visible = true;
                chbIsDependence.Checked = Function.GetNotNullBooleanValue(dsSField.Tables[0].Rows[0]["IsDependence"]);
                if (chbIsDependence.Checked)
                {
                    chbIsDependence_CheckedChanged(null, null);
                    drpFileds.SelectedValue = dsSField.Tables[0].Rows[0]["ShowTopPage"].ToString();
                    drpFileds.SelectedValue = dsSField.Tables[0].Rows[0]["TextType"].ToString();
                }
            }
            else
            {
                chShowSearch.Checked = false;

                if (drpType.SelectedValue == "1")//text
                {
                    divShowSearch.Visible = false;
                    dvTextType.Visible = true;
                    DrpTextType.SelectedValue = dsSField.Tables[0].Rows[0]["TextType"].ToString();
                }
                else if (drpType.SelectedValue == "4")
                {
                    dvDependency.Visible = false;
                    divShowSearch.Visible = false;
                }
            }

            if (drpType.SelectedValue == "7")
            {
                divType.Visible = true;
                if (dsSField.Tables[1] != null && dsSField.Tables[1].Rows.Count > 0)
                {
                    foreach (ListItem chk in lstChkAdvType.Items)
                    {
                        chk.Selected = Convert.ToBoolean(dsSField.Tables[1].AsEnumerable().Where(f => f["ATypeId"].ToString() == chk.Value).Count() > 0);
                    }
                }
            }
        }
    }
    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    {
        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {
            if (item.HasChildren)
            {
                if (item.Selected)
                {
                    category.Append("<Item><CategoryId>" + item.Key + "</CategoryId></Item>");
                }
                category = SelectNode(item.ChildNodes, category);
            }
            else
                if (item.Selected)
            {
                category.Append("<Item><CategoryId>" + item.Key + "</CategoryId></Item>");
            }
        }
        return category;
    }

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
        string Name = null;
        StringBuilder category = new StringBuilder("<root>");
        SelectNode(treeList.Nodes, category);
        category.Append("</root>");

        StringBuilder advType = new StringBuilder("<root>");
        foreach(ListItem chk in lstChkAdvType.Items)
        {
            if (chk.Selected)
                advType.Append("<item><ATypeId>" + chk.Value + "</ATypeId></item>");
        }
        advType.Append("</root>");

        int TextType = 0;
        if (drpType.SelectedValue == "3" || drpType.SelectedValue == "5")//checkBox or dropdown
        {
            if (chbIsDependence.Checked)
                if (drpFileds.SelectedValue != "")
                    TextType = Convert.ToInt32(drpFileds.SelectedValue);
        }
        if (drpType.SelectedValue == "1")//textbox
        {
            TextType = Convert.ToInt32(DrpTextType.SelectedValue);
        }

        bool? hasRange = null;
        if (drpType.SelectedItem.Value == "1" && DrpTextType.SelectedItem.Value == "1")
            hasRange = chbHasRange.Checked;

        DataRow Dr_Save = AdvSpecialField.InsertRow(txtTitle.Text, Convert.ToInt16(drpType.SelectedValue), Function.GetNotNullIntegerValue(Session["Admin"]), 
            DateTime.Now, category.ToString(), chShowSearch.Checked, ChbShowTopPage.Checked, chbShowListAdvertise.Checked, Convert.ToInt32(Request.QueryString["ParentId"]), 
            new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "IsShow", chbIsShow.Checked, "IsDependence",
                chbIsDependence.Checked, "TextType", TextType, "RequiredField", chIsRequired.Checked, "Image", Name, "HasSearchRange", hasRange, "TypeXml", advType.ToString()});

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

    protected void drpType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpType.SelectedValue == "1") //متنی
        {
            divShowSearch.Visible = false;
            chShowSearch.Checked = false;
            dvTextType.Visible = true;
            dvDependency.Visible = false;
        }
        else
        {
            dvTextType.Visible = false;

            if (drpType.SelectedValue == "3" || drpType.SelectedValue == "5")
            {
                dvDependency.Visible = true;
                divShowSearch.Visible = true;
            }
            else if (drpType.SelectedValue == "4" || drpType.SelectedValue == "2") //4 تک گزینه ای  //2 آپلود فایل
            {
                dvDependency.Visible = false;
                divShowSearch.Visible = false;
            }
            if(drpType.SelectedValue == "7")
                divType.Visible = true;
        }
    }
}