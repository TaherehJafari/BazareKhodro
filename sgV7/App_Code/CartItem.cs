using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for CartItem
/// </summary>
public class CartItem : IEquatable<CartItem>
{
    public CartItem(int _ProductID)
    {
        this.ProductID = _ProductID;
    }

    private int _ProductID;
    public int ProductID
    {
        get { return _ProductID; }
        set { _ProductID = value; }
    }

    private int _Quantity;
    public int Quantity
    {
        get { return _Quantity; }
        set { _Quantity = value; }
    }

    //private Product _Product = null;
    //public Product Product
    //{
    //    get
    //    {
    //        if (_Product == null)
    //        {
    //            _Product = new Product(ProductID);
    //        }
    //        return _Product;
    //    }
    //}

    //private string _ProductName;
    //public string ProductName
    //{
    //    get { return Product.ProductName; }
    //}

    //private int _UnitPrice;
    //public int UnitPrice
    //{
    //    get { return Product.UnitPrice; }
    //}

    //private int _TotalPrice;
    //public int TotalPrice
    //{
    //    get { return Product.UnitPrice * Quantity; }
    //}

    public bool Equals(CartItem item)
    {
        return item.ProductID == this.ProductID;
    }
}
