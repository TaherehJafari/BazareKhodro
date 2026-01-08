using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Compare : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (RouteData.Values.Count > 0)
        {
            if (RouteData.Values["PId"] != null)
            {
                string[] productList = RouteData.Values["PId"].ToString().Split(',');
                string Xml = "<root>";
                foreach (string s in productList)
                {
                    if (s.Length > 0)
                        Xml += "<item><p>" + s + "</p></item>";
                }
                Xml += "</root>";
                string Result = "";
                if (Xml.Length > 14) //<root></root>
                {
                    int? UserID = null;

                    if (Session["UserId"] != null && Function.GetNullString(Session["UserId"]) != string.Empty)
                        UserID = Function.GetNotNullIntegerValue(Session["UserId"]);
                    DataSet dtinfo = Portal.Product.GetProductForCompare(Xml);

                    DataTable dt = dtinfo.Tables[0];
                    DataTable dtCategory = dtinfo.Tables[1];

                    string titleText = "تفاوت ";
                    string txtDesc = string.Empty;

                    foreach (DataRow row in dt.Rows)
                    {
                        Result += @"<div class='col-md-3 col-sm-3 col-xs-3 list-compare-product'>
                                <a class='div-compare-img' href='#'>
                    <img class='img-responsive-compare' src='../Upload/Image/Small/" + row["image"].ToString() + @"' />
                </a>
                <div class='div-compare-text'>
                    <p>" + row.ItemArray[1].ToString() + @"</p>
                    <p class='c-price'>" + ((Int64)row["price"]).ToString("N0") + " " + row["priceType"].ToString() + @"</p>
                </div>
                 <a class='btn btn-info w-100' href='/Product/" + row["ProductId"].ToString() + "/" + row["Title"].ToString() + @"'>" + Resources.Resource.ViewAndBuyProduct + @"</a>";
                        if (productList.Count() > 1)
                            Result += @"<i class='product-remove fa fa-window-close' name='IdProduct' data-url='" + row["ProductId"].ToString() + @"' ></i>";
                        else
                            Result += @"<i class='product-remove ' name='IdProduct' data-url='" + row["ProductId"].ToString() + @"' ></i>";
                        Result +=  "</div>";
                        titleText += row["Title"] + " و ";
                        txtDesc += "مشخصات " + row["Title"] + " ، ";
                    }
                    if (dt != null && dt.Rows.Count == 1)
                    {
                        Page.Title = "مشخصات " + dt.Rows[0]["Title"].ToString();
                        Page.MetaKeywords = "مشخصات " + dt.Rows[0]["Title"].ToString();
                        Page.MetaDescription = "مشخصات " + dt.Rows[0]["Title"].ToString() + " ، "+ "بررسی و تحلیل " + dt.Rows[0]["Title"].ToString();
                    }
                    else
                    {
                        Page.Title = titleText.Remove(titleText.Length - 2, 2);
                        Page.MetaKeywords = titleText.Remove(titleText.Length - 2, 2);
                        Page.MetaDescription = txtDesc + titleText.Remove(titleText.Length - 2, 2);
                    }
                    divProductItem.InnerHtml = Result;
                    if (dt.Rows.Count < 4)
                        divProductItem.InnerHtml += @"<div class='col-md-3 col-sm-3 col-xs-3 list-compare-product'>
                                <div class='div-compare-img' onClick=AddToCompareList(" + dtCategory.Rows[0][0].ToString() + ",'" + RouteData.Values["PId"].ToString() + @"')    data-toggle='modal' data-target='#myModal'>
                     <img class='img-responsive-compareAdd' src='../Themes/Public/img/compare-add.png' />
                    <button type = 'button'  class='btn btn-gray w-100' >" + Resources.Resource.AddToCompare + @"</button>
                </div>                               
            </div>";
                    string DetailValue = "";
                    //DataTable dtDetailList = Portal.Product.ProductDetail_Select(Int32.Parse(dtCategory.Rows[0][0].ToString()));
                    DataTable dtDetailValue = Portal.Product.Product_DetailValue(Xml);

                    var dtproduct = (from DataRow dRow in dtDetailValue.Rows
                                     select dRow["Id"]).Distinct().ToList();

                    var dtDetailList =  dtDetailValue.AsEnumerable().GroupBy(a => new {
                        ProductDetailId_fk = a.Field<int>("ProductDetailId_fk"),
                        Title = a.Field<string>("Title")}).Select(g => g.First())
                                                          .ToList();


                    foreach (DataRow row in dtDetailList)
                    {
                        DetailValue += @"<div class='row'>
                                        <div class='col-md-12 col-sm-12 col-xs-12 compare-list-title'>
                                        " + row["Title"].ToString() + @"  
                                        </div>";
                        DetailValue += @"<div class='col-md-12 col-sm-12 col-xs-12 row-eq-height'>";

                        foreach (int s in dtproduct)
                        {
                            try
                            {
                                DataTable dtgetproduct = dtDetailValue.Select("Id=" + s.ToString() + " and ProductDetailId_fk=" + row["ProductDetailId_fk"].ToString()).CopyToDataTable();
                                string dv = "";
                                foreach (DataRow rowd in dtgetproduct.Rows)
                                {
                                    dv += @"<div class='col-md-3 col-sm-3 col-xs-3 compare-list-value'>
                                              <span class='block-compare'>
                                                   " + rowd.ItemArray[2].ToString() + @"
                                                 </span>
                                             </div>";
                                }
                                DetailValue += dv;
                            }
                            catch (Exception ex)
                            {
                                DetailValue += @"<div class='col-md-3 col-sm-3 col-xs-3 compare-list-value'>
                                              <span class='block-compare'> ---
                                                 </span>
                                             </div>";
                            }
                            
                        }
                        DetailValue += @" </div>
                       </div> ";
                    }
                    DivProductDetail.InnerHtml = DetailValue;
                }
            }
        }
    }
    

}