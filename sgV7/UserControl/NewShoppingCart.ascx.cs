using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Concert.ShopingCart;


public partial class UserControls_NewShoppingCart : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["eId"] == null)
            Response.Redirect("ConcertIndex.aspx");
    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        
        grid.DataSource = ShoppingCart.GetShoppingCart().Items;
        grid.DataBind();
        //totalAmountLabel.Text = ShoppingCart.GetShoppingCart().Total.ToString();
       // PointTableAdapter point = new PointTableAdapter();
       // TypeTableAdapter DType=new TypeTableAdapter();
        double getpoint = 0;
        string caption = "";
        totalAmountLabel.Text = "";
        string eid = Request.QueryString["eId"].ToString();

        //foreach (var item in point.GetAllPoint(Int32.Parse(eid)))
        //{
        //    string s = point.FillBy1(item.PointID).ToString();
        //    if (point.FillBy1(item.PointID).ToString() != "0")
        //    {
        //        if ((ShoppingCart.GetShoppingCart().Items.Count >= Int32.Parse(item.CountStartOver.ToString())) && (ShoppingCart.GetShoppingCart().Items.Count <= Int32.Parse(item.CountEndOfPeriod.ToString())))
        //        {
        //            double dis = (item.Points * ShoppingCart.GetShoppingCart().Total) / 100;
        //            double result = ShoppingCart.GetShoppingCart().Total - ((item.Points * ShoppingCart.GetShoppingCart().Total) / 100);
        //            getpoint += dis;
        //            caption += " با احتساب تخفیف " + DType.ScalarQueryGetTypeName(item.PointTypeID) + "<br/>";
        //            //if (getpoint > 0)
        //                // {
        //                // totalAmountLabel.Text += string.Format("{0:#,#;#,#;0}", result) + "&rArr;" + string.Format("{0:#,#;#,#;0}", ShoppingCart.GetShoppingCart().Total) + " ریال<br/>" + " با احتساب تخفیف " + DType.ScalarQueryGetTypeName(item.PointTypeID) + "<br/>";
        //                // else
        //                //totalAmountLabel.Text = string.Format("{0:#,#;#,#;0}", result) + "&rArr;" + string.Format("{0:#,#;#,#;0}", ShoppingCart.GetShoppingCart().Total) + " ریال<br/>" + " با احتساب تخفیف " + DType.ScalarQueryGetTypeName(item.PointTypeID) + "<br/>";
        //        }
        //        //}
        //    }
        //    else if (point.FillBy1(item.PointID).ToString() == "0")
        //    {
        //        if ((DateTime.Now.Date >= (item.BeginDate)) && (DateTime.Now.Date <= item.EndDate))
        //        {
        //            double dis2 = (item.Points * ShoppingCart.GetShoppingCart().Total) / 100;
        //            double result = ShoppingCart.GetShoppingCart().Total - ((item.Points * ShoppingCart.GetShoppingCart().Total) / 100);
        //            getpoint += dis2;
        //            caption += " با احتساب تخفیف " + DType.ScalarQueryGetTypeName(item.PointTypeID) + "<br/>";
        //          // if (getpoint>0)
        //           // totalAmountLabel.Text += string.Format("{0:#,#;#,#;0}", result) + "&rArr;" + string.Format("{0:#,#;#,#;0}", ShoppingCart.GetShoppingCart().Total) + " ریال<br/>" + " با احتساب تخفیف " + DType.ScalarQueryGetTypeName(item.PointTypeID)+"<br/>";
                       
        //           //else
        //              // totalAmountLabel.Text = string.Format("{0:#,#;#,#;0}", result) + "&rArr;" + string.Format("{0:#,#;#,#;0}", ShoppingCart.GetShoppingCart().Total) + " ریال<br/>" + " با احتساب تخفیف " + DType.ScalarQueryGetTypeName(item.PointTypeID)+"<br/>";

        //        }
        //    }
       // }
        if (getpoint > 0)
       
        {
            totalAmountLabel.Text += string.Format("{0:#,#;#,#;0}", ShoppingCart.GetShoppingCart().Total - getpoint) + "&rArr;" + string.Format("{0:#,#;#,#;0}", ShoppingCart.GetShoppingCart().Total) + " ریال<br/>" + caption;
            Response.Cookies["DiscountPoint"].Expires = DateTime.Now.AddDays(-1);
            HttpCookie cookieSerial = new HttpCookie("DiscountPoint", (ShoppingCart.GetShoppingCart().Total - getpoint).ToString());
            cookieSerial.Expires = DateTime.Now.AddMinutes(Int32.Parse(ConfigurationSettings.AppSettings["ExpireTime"].ToString()));
            HttpContext.Current.Response.Cookies.Add(cookieSerial);
        }
        else
            totalAmountLabel.Text = string.Format("{0:#,#;#,#;0}", ShoppingCart.GetShoppingCart().Total) + " ریال ";
        
            
      
        
    }
    // fill shopping cart controls with data
    private void PopulateControls()
    {
        // get the items in the shopping cart
        DataTable dt = ShoppingCartAccess.GetItems();
        // if the shopping cart is empty...
        if (dt.Rows.Count == 0)
        {
            titleLabel.Text = "لیست بلیت های رزروی توسط شما خالی است.";
            grid.Visible = false;
            totalAmountLabel.Text = String.Format("{0:c}", 0);
        }
        else
        // if the shopping cart is not empty...
        {
            // populate the list with the shopping cart contents
            
            grid.DataSource = dt;
            grid.DataBind();
            // setup controls
            titleLabel.Text = "لیست بلیت های رزرو شده توسط شما:";
            grid.Visible = true;

            // display the total amount
            double amount = 0;
            foreach (var item in ShoppingCartAccess.GetItemsForGetTotal())
            {
                amount += (item.Price * item.Quantity);
            }
          //  double amount = ShoppingCartAccess.GetTotalAmount();
            totalAmountLabel.Text = String.Format("{0:c}", amount);
        }
    }

    public long GetTotal(object quantity, object price)
    {
        return (Int32.Parse(quantity.ToString()) * Int32.Parse(price.ToString()));
    }
    protected void grid_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
                
        int rowindex = e.RowIndex;
        Label lblChair = grid.Rows[rowindex].Cells[0].FindControl("lblChair") as Label;
        Label ChairCaption = grid.Rows[rowindex].Cells[0].FindControl("ChairCaption") as Label;
        ShoppingCart.GetShoppingCart().DeleteItem(rowindex);
        grid.DataSource = ShoppingCart.GetShoppingCart().Items;
        grid.DataBind();

        ((Label)this.Page.Master.FindControl("lblCartItem")).Text = ShoppingCart.GetShoppingCart().Items.Count.ToString();
        ((Label)this.Page.Master.FindControl("lblCartPrice")).Text = string.Format("{0:#,#;#,#;0}",ShoppingCart.GetShoppingCart().Total);
         
        string chairList = "";
        string RadifLst = "";
        string chairInradiLst = "";
        foreach (var item in ShoppingCart.GetShoppingCart().Items)
        {
            chairList += item.ChairCode.ToString()+ ",";
            RadifLst += item.ChairCaption + ",";
            chairInradiLst += item.ChairCodeCaption+",";
        }
        Session["RadifList"]=RadifLst.Split(',');
        Session["ChairInRadifList"] = chairInradiLst.Split(',');
        Session["ChairList"] = chairList.Split(',');
     
    }
}