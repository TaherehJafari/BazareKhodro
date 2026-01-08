using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class PurchasedSenfList : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {
                Bindgrid();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
    protected void rpDownload_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int strArguments = Convert.ToInt32(e.CommandArgument.ToString());
        if (e.CommandName == "Download")
        {
            DataTable dt = SenfOrder.SelectOrderExport(strArguments, Convert.ToInt32(Session["UserId"])); 
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        dt = dt.AsEnumerable().OrderByDescending(r => r["Type"]).CopyToDataTable();
                        dt.Columns.Remove("Type");
                        dt.Columns["Title"].ColumnName = "نام صنف";
                        dt.Columns["Phone"].ColumnName = "تلفن";
                        dt.Columns["Mobile"].ColumnName = "موبایل";
                        dt.Columns["Manager"].ColumnName = "مدیریت";
                        dt.Columns["Adress"].ColumnName = "آدرس";
                        dt.Columns["EMail"].ColumnName = "ایمیل";
                        dt.Columns["WebSite"].ColumnName = "وب سایت";
                        dt.Columns["Province"].ColumnName = "استان";
                        dt.Columns["City"].ColumnName = "شهر";
                        dt.Columns["Group"].ColumnName = "گروه";
                        dt.Columns["SubGroup"].ColumnName = "زیر گروه";
                        dt.Columns["Description"].ColumnName = "درصد صحیح بودن اطلاعات";
                        string filename = "bankAsnaf_" + strArguments.ToString() + ".xls";

                        string directory = Server.MapPath(@"~\Upload\Excel\\") + strArguments.ToString() + ".xls";


                        if (!System.IO.File.Exists(directory))
                        {
                            System.IO.StringWriter tw = new System.IO.StringWriter();
                            System.Web.UI.HtmlTextWriter hw = new System.Web.UI.HtmlTextWriter(tw);
                            DataGrid dgGrid = new DataGrid();
                            dgGrid.DataSource = dt;
                            dgGrid.DataBind();
                            dgGrid.RenderControl(hw);
                            string renderedGridView = tw.ToString();
                            System.IO.File.WriteAllText(directory, renderedGridView);
                        }
                        using (ZipFile zip = new ZipFile())
                        {
                            zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                            zip.AddDirectoryByName("asnaf");
                            zip.AddFile(directory, "asnaf");
                            Response.Clear();
                            Response.BufferOutput = false;
                            string zipName = String.Format("Zip_{0}.zip", DateTime.Now.ToString("yyyy-MMM-dd-HHmmss"));
                            Response.ContentType = "application/zip";
                            Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                            zip.Save(Response.OutputStream);
                            Response.End();
                        }
                    }
                    catch (Exception ex) { }
                    finally
                    {
                        HttpContext.Current.Response.Flush(); // Sends all currently buffered output to the client.
                        HttpContext.Current.Response.SuppressContent = true;  // Gets or sets a value indicating whether to send HTTP content to the client.
                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                    }
                }
            }
        }
        //else if (e.CommandName == "Update")
        //{
        //    DataTable dt = Portal.ProductOrder.GetNewItemsCount(strArguments);
        //    if (dt != null && dt.Rows.Count > 0)
        //    {
        //        GridView grd = e.Item.NamingContainer.Controls[e.Item.ItemIndex].FindControl("grdProductPrice") as GridView;
        //        grd.CssClass = grd.CssClass.ToLower().Replace("hiddenitem", "");
        //        grd.DataSource = dt;
        //        grd.DataBind();

        //        HiddenField hfCityId = e.Item.FindControl("hfCityId") as HiddenField;
        //        hfCityId.Value = dt.Rows[0]["CityId"].ToString() + "_" + dt.Rows[0]["CityTitle"].ToString();

        //        HiddenField hfProvienceId = e.Item.FindControl("hfProvienceId") as HiddenField;
        //        hfProvienceId.Value = dt.Rows[0]["ProvinceId"].ToString() + "_" + dt.Rows[0]["ProvinceTitle"].ToString();

        //        HiddenField hfSupGroupId = e.Item.FindControl("hfSupGroupId") as HiddenField;
        //        hfSupGroupId.Value = dt.Rows[0]["SupGroupId"].ToString() + "_" + dt.Rows[0]["SupGroupTitle"].ToString();

        //        HiddenField hfGroupId = e.Item.FindControl("hfGroupId") as HiddenField;
        //        hfGroupId.Value = dt.Rows[0]["GroupId"].ToString() + "_" + dt.Rows[0]["GroupTitle"].ToString();

        //        Button btnAdd = e.Item.NamingContainer.Controls[e.Item.ItemIndex].FindControl("btnAdd") as Button;
        //        btnAdd.Visible = true;
        //    }
        //    else
        //    {
        //        HtmlContainerControl divInfo = e.Item.NamingContainer.Controls[e.Item.ItemIndex].FindControl("divInfo") as HtmlGenericControl;
        //        divInfo.Visible = true;
        //    }
        //}
    }
    public string getText(string html)
    {
        //Regex r = new Regex(@"/<[^>]*>/g", RegexOptions.IgnoreCase); return r.Replace(html, " ");
        return Regex.Replace(html, "<(.|\\n)*?>", string.Empty);
        //[\?\!\:\؟\;\,\،\-\.\\\/\)\(\@\~\|\^\*\&\%\#]
    }
    #region splitMoney
    /// <summary>
    /// جدا کردن سه رقمی قیمت
    /// </summary>
    /// <param name="Money"></param>
    /// <returns></returns>
    public static string SplitMoney(string Money)
    {
        string Value = "";
        while (Money.Length > 3)
        {
            Value = Money.Substring(Money.Length - 3, 3) + Value;
            Value = ',' + Value;

            Money = Money.Substring(0, Money.Length - 3);
        }
        if (Money.Length != 0)
            Value = Money + Value;
        return Value;

    }
    #endregion splitMoney
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        //DataTable dt;
        //if (ViewState["Basket"] == null)
        //{
        //    dt = new DataTable();
        //    dt.Columns.Add("OrderId");
        //    dt.Columns.Add("Price");
        //    dt.Columns.Add("Count");
        //    dt.Columns.Add("Row");
        //    dt.Columns.Add("ProvinceId");
        //    dt.Columns.Add("CityId");
        //    dt.Columns.Add("CategoryId");
        //    dt.Columns.Add("SubCategoryId");
        //    dt.Columns.Add("ProviceTitle");
        //    dt.Columns.Add("CityTitle");
        //    dt.Columns.Add("CategoryTitle");
        //    dt.Columns.Add("SubCategoryTitle");
        //}
        //else
        //    dt = (DataTable)ViewState["Basket"];

        //Button btnAdd = sender as Button;
        //RepeaterItem rpDownloadItem = btnAdd.NamingContainer as RepeaterItem;
        ////int indx = Convert.ToInt32(btnAdd.CommandArgument);
        //HiddenField hfCityId = rpDownloadItem.FindControl("hfCityId") as HiddenField;
        //HiddenField hfProvienceId = rpDownloadItem.FindControl("hfProvienceId") as HiddenField;
        //HiddenField hfSupGroupId = rpDownloadItem.FindControl("hfSupGroupId") as HiddenField;
        //HiddenField hfGroupId = rpDownloadItem.FindControl("hfGroupId") as HiddenField;

        //DataRow[] Rd = dt.Select("OrderId=" + btnAdd.CommandArgument); //dt.Select("CityId=" + (hfCityId.Value != "" ? hfCityId.Value : "''") + " and ProvinceId=" + (hfProvienceId.Value != "" ? hfProvienceId.Value : "''") +  " and SubCategoryId = " + (hfSupGroupId.Value != "" ? hfSupGroupId.Value : "''") + "  and CategoryId = " + (hfGroupId.Value != "" ? hfGroupId.Value : "''"));

        //if (Rd == null || Rd.Length == 0)
        //{
        //    DataRow row = dt.NewRow();
        //    row["Row"] = dt.Rows.Count + 1;
        //    row["OrderId"] = btnAdd.CommandArgument;
        //    row["ProvinceId"] = hfProvienceId.Value.Split('_')[0];
        //    row["CityId"] = hfCityId.Value.Split('_')[0];
        //    row["CategoryId"] = hfGroupId.Value.Split('_')[0];
        //    row["SubCategoryId"] = hfSupGroupId.Value.Split('_')[0];

        //    row["ProviceTitle"] = hfProvienceId.Value.Split('_')[1];
        //    row["CategoryTitle"] = hfGroupId.Value.Split('_')[1];
        //    row["SubCategoryTitle"] = hfSupGroupId.Value.Split('_')[1];
        //    row["CityTitle"] = hfCityId.Value.Split('_')[1];
        //    //// Determine the average UnitPrice

        //    GridView grdProductPrice = rpDownloadItem.FindControl("grdProductPrice") as GridView;
        //    Label lbSumP = (Label)grdProductPrice.FooterRow.FindControl("LblSumPrice");
        //    Label lbCn = (Label)grdProductPrice.FooterRow.FindControl("LblSumcn");
        //    row["Count"] = lbCn.Text;
        //    row["Price"] = lbSumP.Text;
        //    dt.Rows.Add(row);
        //    GridBasket(dt);
        //}
    }
    //int _totalUnitPrice = 0;
    //int _totalUnitCount = 0;
    protected void grdProductPrice_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    Label lb = (Label)e.Row.FindControl("LblPrice");
        //    _totalUnitPrice += Convert.ToInt32(lb.Text.Replace(",", ""));

        //    Label lbCn = (Label)e.Row.FindControl("Lblcn");
        //    _totalUnitCount += Convert.ToInt32(lbCn.Text);
        //}

        //else if (e.Row.RowType == DataControlRowType.Footer)
        //{
        //    Label lbCn = (Label)e.Row.FindControl("LblSumcn");
        //    lbCn.Text = _totalUnitCount.ToString();
        //    // Determine the average UnitPrice
        //    Label lbSumP = (Label)e.Row.FindControl("LblSumPrice");
        //    lbSumP.Text = SplitMoney(_totalUnitPrice.ToString());
        //}
    }
    protected void OnPaging(object sender, GridViewPageEventArgs e)
    {
        grSenf.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    public void Bindgrid()
    {
        grSenf.DataSource = SenfOrderPayment.SelectRowPayment(-1, Convert.ToInt32(Session["UserId"])); 
        grSenf.DataBind();
    }
    protected void grSenf_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Repeater rpPayment = (Repeater)e.Row.FindControl("RpPayment");
            rpPayment.DataSource = SenfOrderPayment.SelectRowPayment(Convert.ToInt32(grSenf.DataKeys[e.Row.RowIndex].Values[0].ToString()), Convert.ToInt32(Session["UserId"]));
            rpPayment.DataBind();

            Repeater rpDownload = (Repeater)e.Row.FindControl("rpDownload");
            DataTable dt = SenfOrder.SelectOrderDetailByOrderId(Convert.ToInt32(grSenf.DataKeys[e.Row.RowIndex].Values[0].ToString()), Convert.ToInt32(Session["UserId"])); 
            rpDownload.DataSource = dt;
            rpDownload.DataBind();

            if (grSenf.DataKeys[e.Row.RowIndex].Values[1].ToString() == "1")
            {
                foreach (RepeaterItem ri in rpDownload.Items)
                {
                    Button bt = (Button)ri.FindControl("btnDownload");
                    bt.Enabled = true;
                    bt.CssClass = "btn btn-success";

                    //Button btnU = (Button)ri.FindControl("btnUpdate");
                    //btnU.Enabled = true;
                    //btnU.CssClass = "btn btn-info";
                }
            }
            else
            {
                foreach (RepeaterItem ri in rpDownload.Items)
                {
                    Button bt = (Button)ri.FindControl("btnDownload");
                    bt.Visible = false;

                    //Button btnU = (Button)ri.FindControl("btnUpdate");
                    //btnU.Visible = false;
                }
            }
        }
    }
}