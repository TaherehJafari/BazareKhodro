
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;

public partial class Admin_ProductDetailShow : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 45))
                    Response.Redirect("NoAccess.aspx");
            }
            bindType();
            if (Request.QueryString["Id"] != "")
            {
                BindData();
                SelectCheck(treeList.Nodes);
            }
        }



    }



    public void Bindgrid()
    {
        Int32? publicId = null;
        if (Request.QueryString["Id"] != "")
            publicId = Convert.ToInt32(Request.QueryString["Id"]);
        treeList.DataSource = ProductDetail.SelectCategoryParam(publicId);
        treeList.DataBind();


    }
    public void SelectCheck(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes)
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

                SelectCheck(item.ChildNodes);

            }


        }
    }

    public void bindType()
    {


        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ProductDetail"});
        drpType.DataSource = dtPosition;
        drpType.DataTextField = "Name";
        drpType.DataValueField = "Value";
        drpType.DataBind();
        drpType.SelectedIndex = 0;

    }

    public void BindData()
    {
        DataTable Dt_ProductDetail = ProductDetail.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_ProductDetail.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_ProductDetail.Rows[0]["Title"]);
            txtValue.Text = Function.GetNullString(Dt_ProductDetail.Rows[0]["Id"]);
            drpType.SelectedValue = Function.GetNullString(Dt_ProductDetail.Rows[0]["Type"]);
            ChbRequiredField.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["RequiredField"]);
            chShowSearch.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["ShowSearch"]);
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
 
}