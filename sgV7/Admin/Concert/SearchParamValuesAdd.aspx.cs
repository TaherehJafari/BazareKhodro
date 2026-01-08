using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;
using System.Configuration;
using System.Text;


public partial class Admin_Concert_SearchParamValuesAdd : System.Web.UI.Page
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
                if (!Role_Page.SelectRow(Int32.Parse(Session["Admin"].ToString()), 45))
                    Response.Redirect("NoAccess.aspx");
            }

            bindType();
            if (Request.QueryString["Id"] != "0")
            {
                BindData();
               
            }
            //else
            //{
            //    dvTextType.Visible = true;
             
            //}
        }


    }
   
    public void BindData()
    {
        //DataTable Dt_ProductDetail = ProductDetail.SelectRow(Convert.ToInt32(Request.QueryString["Id"]));

        //if (Dt_ProductDetail.Rows.Count > 0)
        //{

        //    Boolean Shop = false;
        //    Boolean Order = false;
        //    string FormType = Dt_ProductDetail.Rows[0]["FormType"].ToString();
        //    if (!string.IsNullOrEmpty(Dt_ProductDetail.Rows[0]["FormType"].ToString()))
        //    {
        //        string[] Type = Dt_ProductDetail.Rows[0]["FormType"].ToString().Split(',');
        //        for (int i = 0; i < Type.Length; i++)
        //        {
        //            if (Type[i] == "1")
        //                Shop = true;
        //            if (Type[i] == "2")
        //                Order = true;
        //            foreach (ListItem l in ChbFormType.Items)
        //            {
        //                if (l.Value == Type[i])
        //                    l.Selected = true;
        //            }


        //        }
        //    }

        //    pnlOrder.Visible = Order;
        //    pnlShop.Visible = Shop;

        //    hfImagename.Value = Function.GetNullString(Dt_ProductDetail.Rows[0]["Image"]);
        //    ProductImage.ImageUrl = "~/Upload/Image/Small/" + Function.GetNullString(Dt_ProductDetail.Rows[0]["Image"]);
        //    ProductImage.Visible = true;
        //    txtTitle.Text = Function.GetNullString(Dt_ProductDetail.Rows[0]["Title"]);
        //    drpType.SelectedValue = Function.GetNullString(Dt_ProductDetail.Rows[0]["Type"]);
        //    chShowSearch.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["ShowSearch"]);
        //    ChbShowTopPage.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["ShowTopPage"]);
        //    //
        //    chbShowListProduct.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["ShowListProduct"]);
        //    //
        //    chbIsShow.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["IsShow"]);
        //    chIsRequired.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["RequiredField"]);
        //    divShowSearch.Visible = true;
        //    dvTextType.Visible = false;
        //    if (drpType.SelectedValue == "3" || drpType.SelectedValue == "5")//از نوع گزینه ای
        //    {
               
        //        dvDependency.Visible = true;
        //        chbIsDependence.Checked = Function.GetNotNullBooleanValue(Dt_ProductDetail.Rows[0]["IsDependence"]);
        //        if (chbIsDependence.Checked)
        //        {
        //            chbIsDependence_CheckedChanged(null, null);
        //            drpFileds.SelectedValue = Dt_ProductDetail.Rows[0]["ShowTopPage"].ToString();
        //            drpFileds.SelectedValue = Dt_ProductDetail.Rows[0]["TextType"].ToString();
        //        }
        //    }
        //    else
        //    {
                
        //        chShowSearch.Checked = false;

        //        if (drpType.SelectedValue == "1")//text
        //        {
        //            divShowSearch.Visible = false;
        //            dvTextType.Visible = true;
        //            DrpTextType.SelectedValue = Dt_ProductDetail.Rows[0]["TextType"].ToString();
        //        }
        //        else if (drpType.SelectedValue == "4")
        //        {
        //            dvDependency.Visible = false;
        //            divShowSearch.Visible = false;
        //        }
        //    }
        //}
    }

    protected void btnAddValue_Click(object sender, EventArgs e)
    {
        string Name = null;

        if (FileUpload.HasFile)
        {
            if (hfImagename.Value != "")
                Name = System.IO.Path.GetFileNameWithoutExtension(hfImagename.Value);
            int Save = 0;
            #region SmallImage
            int? Width = null;
            int? Height = null;
            DataTable dt = Portal.Setting.SelectRow(64, ConfigurationManager.AppSettings["Master"].ToString(), "Image");//64= تصویر دسته بندی پارامترهای جستجو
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
            Save = ImgeFixSize.SaveImage(ref Name, FileUpload, directory, Width, Height, hfColor.Value);
            if (Save != 0)
                throw (new Exception(Save.ToString()));
            #endregion SmallImage
        }
        else if (hfFileUploadImage.Value != "")
        {
            Name = hfFileUploadImage.Value;
        }
      
        DataRow Dr_Save = SearchParams.SearchParamSubGroup_Save(txtValues.Text, Convert.ToInt16(drpType.SelectedValue), Function.GetNotNullIntegerValue(Session["Admin"]), Convert.ToInt32(Request.QueryString["ParentId"]), Function.GetIntegerValue((Request.QueryString["Id"]=="0")?null:Request.QueryString["Id"]),Name, chbIsShow.Checked);

        if (Dr_Save != null)
        {
            if (Convert.ToBoolean(Dr_Save[0]))
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            else
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
        }
        else
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);







        //DataRow dr = ProductDetail.DetailValue_Save(txtValues.Text, Convert.ToInt32((Request.QueryString["Id"])), Function.GetIntegerValue(hfId.Value), (chbField.Visible) ? chbField.SelectedValue : null, Name, DetailResualt);
        //if (dr != null)
        //{
        //    StringBuilder DetailResualt = new StringBuilder("<root>");
        //    /// <it><DVId>1</DVId><DependId>3</DependId></it>
        //    foreach (ListItem item in chbField.Items)
        //    {
        //        if (item.Selected)
        //        {
        //            DetailResualt.Append("<it><DVId>" + Function.GetIntegerValue(dr["Id"]) + "</DVId><DependId>" + item.Value + "</DependId></it>");
        //        }
        //    }
        //    DetailResualt.Append("</root>");
        //    ProductDetail.DetailValueDependence_Save(null, DetailResualt.ToString() == "<root></root>" ? null : DetailResualt.ToString());
        //}
        txtValues.Text = "";
        
        //txtLink.Text = "";
        hfId.Value = "";
    }
    protected void drpType_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (drpType.SelectedValue == "1") //متنی
                 
        //    dvTextType.Visible = true;
        //else    
        //        dvTextType.Visible = false;

    }

    protected void imgBtnDelete_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.QueryString["Id"]))
        {
            ImageButton btn = (ImageButton)sender;
            string delId = btn.CommandArgument;
            // RepeaterItem ritem = (RepeaterItem)btn.NamingContainer;
            ProductDetail.DetailValue_delete(Convert.ToInt32(delId));
            // pageload(Convert.ToInt32((Request.QueryString["Id"])));
           
        }
    }
    public void bindType()
    {
        DataTable dtPosition = Portal.TbPublic.SelectAllValue(null, null, new object[] { "Keyword", "ProductDetail" });
        if (dtPosition.Rows.Count > 0)
        {
            DataView dv = new DataView(dtPosition);
            dv.RowFilter = "(Value = 3 or Value = 5" + " )";
            drpType.DataSource = dv;//3 5
            drpType.DataTextField = "Name";
            drpType.DataValueField = "Value";
            drpType.DataBind();
            drpType.SelectedIndex = 0;
          
        }
       

    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (System.IO.File.Exists(Server.MapPath(@"~\Upload\Image\Small\\" + hfImagename.Value)))
        {
            System.IO.File.Delete(Server.MapPath(@"~\Upload\Image\Small\\" + hfImagename.Value));
        }

        hfImagename.Value = "";
        SearchParams.DeleteRow(Convert.ToInt32(Request.QueryString["Id"]), true);
        SearchParamImage.ImageUrl = "";
        UpdatePanel1.Update();
        btnDelete.Visible = false;
        SearchParamImage.Visible = false;
    }



}