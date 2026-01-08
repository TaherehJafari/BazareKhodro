using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Text;

public partial class Admin_PageIndex : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;
        }
        BindTree();
        if (!IsPostBack)
        {
            BindType();
            if (Request.QueryString["Id"] != "")
                BindData();
        }

    }

    public void BindTree()
    {
        if (rdType.SelectedValue == "4" || Request.QueryString["Type"] == "4")
        {
            int? Id = null;
            if (Request.QueryString["Id"] != "")
                Id = Convert.ToInt32(Request.QueryString["Id"]);

            treeList.DataSource = PageIndex.SelectProduct(Id);
            treeList.DataBind();

            if (Id != null)
                SelectCheck(treeList.Nodes);

        }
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

    public void BindType()
    {
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "MainPage" });
        rdType.DataSource = dtPosition;
        rdType.DataTextField = "Name";
        rdType.DataValueField = "Value";
        rdType.DataBind();

    }

    public StringBuilder SelectNode(DevExpress.Web.ASPxTreeList.TreeListNodeCollection nodes, StringBuilder category)
    {

        foreach (DevExpress.Web.ASPxTreeList.TreeListNode item in nodes)
        {

            if (item.HasChildren)
            {

                category = SelectNode(item.ChildNodes, category);

            }
            else
                if (item.Selected)
                {
                    if (item["ProductId"] != null)
                        category.Append("<Item><Id>" + item["ProductId"] + "</Id></Item>");

                }


        }
        return category;
    }


    public void BindData()
    {
        DataTable Dt_PageIndex = PageIndex.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        if (Dt_PageIndex.Rows.Count > 0)
        {
            txtTitle.Text = Function.GetNullString(Dt_PageIndex.Rows[0]["Title"]);
            txtCountProduct.Text = Function.GetNullString(Dt_PageIndex.Rows[0]["CountProduct"]);
            rdType.SelectedValue = Function.GetNullString(Dt_PageIndex.Rows[0]["TypeId"]);
            ChbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_PageIndex.Rows[0]["IsShow"]);
            Setting(Function.GetNullString(Dt_PageIndex.Rows[0]["TypeId"]));
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        DataRow Dr_Save = PageIndex.InsertRow(txtTitle.Text, Function.GetInteger16Value(txtCountProduct.Text), Convert.ToInt16(rdType.SelectedValue), Convert.ToBoolean(ChbIsShow.Checked), DateTime.Now, Function.GetNotNullIntegerValue(Session["Admin"]), new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"]) });

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
            {
                if (rdType.SelectedValue == "4")
                {
                    StringBuilder product = new StringBuilder();
                    product.Append("<root>");
                    SelectNode(treeList.Nodes, product);
                    product.Append("</root>");
                    BoxSettings.InsertTable(Convert.ToInt32(Dr_Save[2]), product.ToString(), Request.QueryString["Id"] == "" ? false : true, -1);
                }
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            }
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);
    }

    protected void rdType_SelectedIndexChanged(object sender, EventArgs e)
    {
        Setting(rdType.SelectedValue);
    }

    public void Setting(string Id)
    {
        switch (rdType.SelectedValue)
        {
            case "3"://دسته بندی محصولات
                Count.Visible = false;
                break;
            case "4"://سفارشی
                PlcProduct.Style.Add("display", "none");
                BindTree();
                Count.Visible = false;

                PlcProduct.Style.Add("display", "inline");
                break;
            case "8"://دسته بندی محصولات
                PlcProduct.Style.Add("display", "none");

                break;
            default:
                PlcProduct.Style.Add("display", "none");
                Count.Visible = true;

                break;
        }
    }
}