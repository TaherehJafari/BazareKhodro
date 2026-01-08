using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using Portal;
using System.Configuration;
using System.Text;

public partial class Admin_ProductDetailSubGroupAdd : System.Web.UI.Page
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
            if (Request.QueryString["Id"] != "0")
            {
                BindData();
                SelectCheck(treeList.Nodes);
                SelectCheckForm(treeListForm.Nodes);
            }
            else
            {
                dvTextType.Visible = true;
                if (drpType.SelectedValue == "1")
                {
                    divShowSearch.Visible = false;
                    chShowSearch.Checked = false;

                }
                else
                {


                    if (drpType.SelectedValue == "3" || drpType.SelectedValue == "5")
                    {

                        divShowSearch.Visible = true;
                    }
                    else if (drpType.SelectedValue == "4")
                    {

                        divShowSearch.Visible = false;
                    }
                }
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


        treeListForm.DataSource = ProductDetail.SelectFormParam(publicId);
        treeListForm.DataBind();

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
                SelectCheck(item.ChildNodes);
            }

        }
    }

    public void bindType()
    {
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ProductDetail" });

        //foreach (ListItem i in ChbFormType.Items)
        //{
        //    if (i.Selected == true)
        //    {
        //        if (i.Value == "1")//agar shop ast fileupload lazem nis
        //        {
        //            dtPosition.Select(" Value <> 4 ");
        //        }
        //    }
        //}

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

            Boolean Shop = false;
            Boolean Order = false;
            string FormType = Dt_ProductDetail.Rows[0]["FormType"].ToString();
            if (!string.IsNullOrEmpty(Dt_ProductDetail.Rows[0]["FormType"].ToString()))
            {
                string[] Type = Dt_ProductDetail.Rows[0]["FormType"].ToString().Split(',');
                for (int i = 0; i < Type.Length; i++)
                {
                    if (Type[i] == "1")
                        Shop = true;
                    if (Type[i] == "2")
                        Order = true;
                    foreach (ListItem l in ChbFormType.Items)
                    {
                        if (l.Value == Type[i])
                            l.Selected = true;
                    }


                }
            }

            //if (!string.IsNullOrEmpty(Dt_ProductDetail.Rows[0]["FormType"].ToString()))
            //{
            //    foreach (ListItem i in ChbFormType.Items)
            //    {
            //        if (FormType.Contains("1"))
            //        {
            //            Shop = true;
            //            i.Selected = true;
            //        }
            //        if (FormType.Contains("2"))
            //        {
            //            i.Selected = true;
            //            Order = true;
            //        }
            //    }
            //}
            //else
            //{
            //    Shop = true;
            //}
            pnlOrder.Visible = Order;
            pnlShop.Visible = Shop;

            hfImagename.Value = Function.GetNullString(Dt_ProductDetail.Rows[0]["Image"]);
            ProductImage.ImageUrl = "~/Upload/Image/Small/" + Function.GetNullString(Dt_ProductDetail.Rows[0]["Image"]);
            ProductImage.Visible = true;
            txtTitle.Text = Function.GetNullString(Dt_ProductDetail.Rows[0]["Title"]);
            drpType.SelectedValue = Function.GetNullString(Dt_ProductDetail.Rows[0]["Type"]);
            chShowSearch.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["ShowSearch"]);
            ChbShowTopPage.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["ShowTopPage"]);
            //
            chbShowListProduct.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["ShowListProduct"]);
            //
            chbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["IsShow"]);
            chIsRequired.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["RequiredField"]);
            divShowSearch.Visible = true;
            dvTextType.Visible = false;
            if (drpType.SelectedValue == "3" || drpType.SelectedValue == "5")//از نوع گزینه ای
            {
                //divShowSearch.Style.Add("display", "block");                
                dvDependency.Visible = true;
                chbIsDependence.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["IsDependence"]);
                if (chbIsDependence.Checked)
                {
                    chbIsDependence_CheckedChanged(null, null);
                    drpFileds.SelectedValue = Dt_ProductDetail.Rows[0]["ShowTopPage"].ToString();
                    drpFileds.SelectedValue = Dt_ProductDetail.Rows[0]["TextType"].ToString();
                }
            }
            else
            {
                //divShowSearch.Style.Add("display", "none");
                chShowSearch.Checked = false;

                if (drpType.SelectedValue == "1")//text
                {
                    divShowSearch.Visible = false;
                    dvTextType.Visible = true;
                    DrpTextType.SelectedValue = Dt_ProductDetail.Rows[0]["TextType"].ToString();
                }
                else if (drpType.SelectedValue == "4")
                {
                    dvDependency.Visible = false;
                    divShowSearch.Visible = false;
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

        if (FileUpload.HasFile || hfFileUploadImage.Value != "")
        {
            if (hfImagename.Value != "")
                Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
            int Save = 0;

            #region SmallImage
            int? Width = null;
            int? Height = null;
            DataTable dt = Portal.Setting.SelectRow(38, ConfigurationManager.AppSettings["Master"].ToString(), "Image");
            if (dt.Rows.Count > 0)
            {
                Width = Convert.ToInt32(dt.Rows[0]["ImageSmallW"]);
                Height = Convert.ToInt32(dt.Rows[0]["ImageSmallH"]);
                lblSizeImageSmall.Text = dt.Rows[0]["ImageSmallW"].ToString() + "*" + dt.Rows[0]["ImageSmallH"].ToString();

                if (!string.IsNullOrEmpty(dt.Rows[0]["Color"].ToString()))
                    hfColor.Value = dt.Rows[0]["Color"].ToString();
            }
            else
            {
                Width = 30;
                Height = 30;
                lblSizeImageSmall.Text = "30*30";
            }
            string directory = Server.MapPath(@"~\Upload\Image\Small\\");
            Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, hfColor.Value, ChekRsize.Checked);
            if (Save != 0)
                throw (new Exception(Save.ToString()));
            #endregion SmallImage
        }
        else
        {
            if (hfImagename.Value != "")
                Name = hfImagename.Value;
        }

        StringBuilder category = new StringBuilder("<root>");
        SelectNode(treeList.Nodes, category);
        category.Append("</root>");

        StringBuilder Formxml = new StringBuilder("<root>");
        SelectNodeForm(treeListForm.Nodes, Formxml);
        Formxml.Append("</root>");

        int TextType = 0;
        if (drpType.SelectedValue == "3" || drpType.SelectedValue == "5")//checkBox or dropdown
        {
            if (chbIsDependence.Checked)
                if (drpFileds.SelectedValue != "")
                    TextType = Convert.ToInt32(drpFileds.SelectedValue);
        }
        else if (drpType.SelectedValue == "1")//textbox
        {
            TextType = Convert.ToInt32(DrpTextType.SelectedValue);
        }

        string items = "";
        foreach (ListItem i in ChbFormType.Items)
        {
            if (i.Selected == true)
            {
                items += i.Value + ",";
            }
        }

        if (items == "")
        {
            lblFormTypeErr.Text = "*";
            return;
        }
        else
            lblFormTypeErr.Text = "";

        DataRow Dr_Save = ProductDetail.InsertRow(txtTitle.Text, Convert.ToInt16(drpType.SelectedValue), Function.GetNotNullIntegerValue(Session["Admin"]), 
            DateTime.Now, category.ToString(), chShowSearch.Checked, ChbShowTopPage.Checked, chbShowListProduct.Checked, Convert.ToInt32(Request.QueryString["ParentId"]), 
            new object[] { "Id", Function.GetIntegerValue(Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]), "IsShow", chbIsShow.Checked, "IsDependence",
                chbIsDependence.Checked, "TextType", TextType, "FormType", items, "RequiredField", chIsRequired.Checked, "Formxml", Formxml.ToString(), "Image", Name });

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
            //else if (drpType.SelectedValue == "4" )
            else if (drpType.SelectedValue == "4" || drpType.SelectedValue == "2") //4 تک گزینه ای  //2 آپلود فایل
            {
                dvDependency.Visible = false;
                divShowSearch.Visible = false;
            }
        }
    }

    protected void ChbFormType_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindType();
        Boolean Shop = false;
        Boolean Order = false;
        foreach (ListItem i in ChbFormType.Items)
        {
            if (i.Selected == true)
            {
                if (i.Value == "1")
                {
                    Shop = true;
                }
                if (i.Value == "2")
                {
                    Order = true;
                }
            }
        }
        pnlOrder.Visible = Order;
        pnlShop.Visible = Shop;
    }

    protected void chbIsDependence_CheckedChanged(object sender, EventArgs e)
    {
        if (chbIsDependence.Checked)
        {
            dvFields.Visible = true;
            try
            {
                drpFileds.DataSource = ProductDetail.SelectAllWithType();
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
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Small\\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Small\\" + hfImagename.Value));
        }

        hfImagename.Value = "";
        Portal.ProductDetail.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), true);
        ProductImage.ImageUrl = "";
        UpdatePanel.Update();
        btnDelete.Visible = false;
        ProductImage.Visible = false;
    }
}