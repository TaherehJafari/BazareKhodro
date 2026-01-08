using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.Common;



namespace Concert.ShopingCart
{
  public class ShoppingCartAccess
    {
      public static string shoppingCartId
      {
          get
          {
              // get the current HttpContext
              HttpContext context = HttpContext.Current;
              string cartId = "";
              // try to retrieve the cart ID from the user cookie
              if (context.Request.Cookies["CartID"] != null)

              // if the cart ID isn't in the cookie...
              {
                  // check if the cart ID exists as a cookie


                  // return the id
                  cartId = context.Request.Cookies["CartID"].Value;
                  return cartId;
              }
              else
              // if the cart ID doesn't exist in the cookie as well, generate a new ID
              {
                  // generate a new GUID
                  cartId = Guid.NewGuid().ToString();
                  // create the cookie object and set its value
                  HttpCookie cookie = new HttpCookie("CartID", cartId);
                  cookie.Expires = DateTime.Now.AddMinutes(Int32.Parse(ConfigurationSettings.AppSettings["ExpireTime"].ToString()));
                  // set the cookie on the client's browser
                  context.Response.Cookies.Add(cookie);
                  // return the CartID
                  return cartId.ToString();
              }
          }
      }
       public ShoppingCartAccess(int usercode,Int64 orderId)
        {
            Items = new List<CartItem>();
            DateCreated = DateTime.UtcNow.AddHours(3.5);
            CartID = shoppingCartId;
            UserCode = usercode;
            OrderId = orderId;
           
          
        }
       public ShoppingCartAccess() { }
      public string CartID{ get; set; }
      public int UserCode { get; set; } 
      public Int64 OrderId { get; set; }
      public int EventDayId { get; set; }
      public int UserId { get; set; }
    
     
     
       /// <summary>
        /// تاریخ ایجاد کارت خرید
        /// </summary>
        public DateTime DateCreated{ get; set;}

        /// <summary>
        /// لیست آیتم های سبد خرید
        /// </summary>
        public List<CartItem> Items{ get; set;}

        /// <summary>
        /// تاریخ آخرین تغییرات کارت خرید
        /// </summary>
        public DateTime LastUpdate { get; set; }

        /// <summary>
        /// قیمت کل خرید
        /// </summary>
        public  Double Total
        {
            get
            {
                Double t = 0;

                if (Items == null)
                {
                    return 0;
                }

                foreach (CartItem item in Items)
                {
                    t += item.LineTotal;
                }

                return t;
            }
        }

        public  int Insert(Int32 eventid, Int32 eventdayid, Int32 quantity,Int64 price, string chaircode, int userId,int typId )
        {
            Int32 itemIndex = ItemIndexOfId(eventdayid,eventid,chaircode);

            if (itemIndex == -1)
            {
                CartItem newItem = new CartItem();

                newItem.EventId = eventid;
                newItem.EventDayId = eventdayid;
                newItem.Quantity = quantity;
                newItem.ChairCode = chaircode;
                newItem.Price = price;
                newItem.UserCode = userId.ToString();
                newItem.typuser = typId;
                Items.Add(newItem);

            }
            else
            {
                //string[] s = Items[itemIndex].ChairCode.Split(',');
                //string[] s2 = chaircode.Split(',');
                //for (int j = 0; j < s2.Count(); j++)
                //    if (!s.Contains(s2[j]))
                //        Items[itemIndex].ChairCode += "," + s2[j];
                //string[] c = Items[itemIndex].ChairCode.Split(',');
                //Items[itemIndex].Quantity = c.Count();
                //Items[itemIndex].TicketId += ticketId;
            }

            LastUpdate = DateTime.UtcNow.AddHours(3.5);
            return itemIndex;
        }

       private Int32 ItemIndexOfId(Int32 eventdayId,Int32 eventId,string chaircode)
        {
            Int32 index = 0;

            foreach (CartItem item in Items)
            {
                if ((item.EventDayId == eventdayId) && (item.EventId == eventId) && (item.ChairCode == chaircode))
                {
                    return index;
                }
                index += 1;
            }
            return -1;
        }



       public static int AddNew(int EventID, int EventDayId, int Quantity, double price, string ChairCode, int UserCode, Int64 orderId, int typu)

      {
          
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          int Retval=-1;
          //foreach (CartItem item in Items)
         /// {
          Retval = Int32.Parse(shoppingcart.AddNew(EventID, EventDayId, Quantity,price, ChairCode, UserCode,orderId,typu).ToString());
         // }
         
          return Retval;

         


      }
       public static int AddNew2(int EventID, int EventDayId, string TicketId, int Quantity, double price, string ChairCode, int UserCode, Int64 orderId,int typu)
       {
           //Insert(EventID,EventDayId,TicketId,Quantity,ChairCode,UserCode);
           DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
           int Retval = -1;
           //foreach (CartItem item in Items)
           /// {
           Retval = Int32.Parse(shoppingcart.AddNew2(EventID, EventDayId, TicketId, Quantity, price, ChairCode, UserCode, orderId,typu).ToString());
           // }

           return Retval;

      }
       public static int RemoveItem(string CartID,int EventID, int EventDayId, string TicketId)
      {
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          int Retval =Int32.Parse( shoppingcart.RemoveItem(CartID,EventID,EventDayId,TicketId).ToString());
          return Retval;

      }
      public static int UpdateItem(Int32 eventid, Int32 eventdayid, string ticketId, Int32 quantity, string chaircode)
      {
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          int Retval =Int32.Parse(shoppingcart.UpdateItem(eventdayid,eventid,ticketId, quantity,chaircode).ToString());
          return Retval;
      }

      public static int UpdateLastUpdateTime()
      {
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          int Retval = Int32.Parse(shoppingcart.UpdateLastUpdateTime().ToString());
          return Retval;
      }
      public static string GetCartId()
      {
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          return shoppingcart.GetCartId();
      }
     

      public static DataTable GetItems()
      {
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          return shoppingcart.GetItems();
      }
      public static List<CartItem> GetItemsForGetTotal()
      {
          DAL.ShoppingCartAccess item = new DAL.ShoppingCartAccess();
          IDataReader dr = item.GetItemsForGetTotal();

          List<CartItem> OrderList = new List<CartItem>();


          while (dr.Read())
          {

              CartItem o = new CartItem();
              o.Price = Int32.Parse(dr["Price"].ToString());
              o.Quantity = Int32.Parse(dr["Quantity"].ToString());
              OrderList.Add(o);


          }
          dr.Close();
          return OrderList;
      }
      public static double GetTotalAmount()
      {
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          double Retval = shoppingcart.GetTotalAmount();
          return Retval;
      }
      public static int CountOldCarts(byte days)
      {
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          int Retval = shoppingcart.CountOldCarts(days);
          return Retval;
      }
      public static  int DeleteOldCarts(byte days)
      {
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          int Retval =Int32.Parse(shoppingcart.DeleteOldCarts(days).ToString());
          return Retval;
      }
      public static string CreateOrder()
      {
          DAL.ShoppingCartAccess order = new DAL.ShoppingCartAccess();
          string Retval = order.CreateOrder();
          return Retval;
      }

      public static int DeleteCart(string cartId)
      {
          DAL.ShoppingCartAccess shoppingcart = new DAL.ShoppingCartAccess();
          int Retval = Int32.Parse(shoppingcart.DeleteCart(cartId).ToString());
          return Retval;
      }
      public static DataTable ReturnTicketWhereExpireReserve()
      {
          DataTable dt = new DataTable();
          DAL.ShoppingCartAccess m = new DAL.ShoppingCartAccess();
          dt.Load(m.ReturnTicketWhereExpireReserve());
          return dt;
      }
      public static DataTable ReturnExpireTicket(string cartId)
      {
          DataTable dt = new DataTable();
          DAL.ShoppingCartAccess m = new DAL.ShoppingCartAccess();
          dt.Load(m.ReturnExpireTicket(cartId));
          return dt;
      }
      public static List<CartItem> GetItemByOrderId(Int64 userId)
      {
          DAL.ShoppingCartAccess item = new DAL.ShoppingCartAccess();
          IDataReader dr = item.GetItemByOrderId(userId);

          List<CartItem> OrderList = new List<CartItem>();


          while (dr.Read())
          {

              CartItem o = new CartItem();
             // o.TicketId = dr["TicketID"].ToString();
              o.ChairCode = dr["ChairCode"].ToString();
              //o.Price = Int32.Parse(dr["Price"].ToString());
              o.Quantity = Int32.Parse(dr["Quantity"].ToString());
             // o.ConcertName = dr["Name"].ToString();
              //o.ConcertDate = DateTime.Parse(dr["StartDate"].ToString());
              o.EventId = Int32.Parse(dr["EventID"].ToString());
              o.EventDayId = Int32.Parse(dr["EventDayID"].ToString());
              o.typuser = Int32.Parse(dr["typu"].ToString());
             // o.ConcertTime = dr["StartTime"].ToString();
              o.UserCode =dr["UserCode"].ToString();
              OrderList.Add(o);


          }
          dr.Close();
          return OrderList;
      }
      public static List<CartItem> GetUserIdByOrderId(Int64 orderId)
      {
          DAL.ShoppingCartAccess item = new DAL.ShoppingCartAccess();
          IDataReader dr = item.GetUserIdByOrderId(orderId);

          List<CartItem> OrderList = new List<CartItem>();


          while (dr.Read())
          {

              CartItem o = new CartItem();
              o.UserCode = dr["userId"].ToString();
              o.SellerId = dr["SellerId"].ToString()==""?"0":dr["SellerId"].ToString();
              o.GuestId = dr["GuestId"].ToString();
              
              OrderList.Add(o);


          }
          dr.Close();
          return OrderList;
      }
      public static Int64 GetOrderId()
      {
          DAL.ShoppingCartAccess order = new DAL.ShoppingCartAccess();
          return Int64.Parse(order.GetOrderId());
      }

      public static List<ShoppingCartAccess> GetOrder(Int64 orderId)
      {
          DAL.ShoppingCartAccess item = new DAL.ShoppingCartAccess();
          IDataReader dr = item.GetOrder(orderId);

          List<ShoppingCartAccess> OrderList = new List<ShoppingCartAccess>();


          while (dr.Read())
          {

              ShoppingCartAccess o = new ShoppingCartAccess();
              o.OrderId = Int32.Parse(dr["pOrderId"].ToString());
              o.EventDayId = Int32.Parse(dr["edId"].ToString());
              OrderList.Add(o);


          }
          dr.Close();
          return OrderList;
      }

      public static CartItem GetAllInfoForPrint(Int64 OrderId,int edId)
      {
          DAL.ShoppingCartAccess item = new DAL.ShoppingCartAccess();
          IDataReader dr = item.GetAllInfoForPrint(OrderId,edId);
          CartItem OrderList = new CartItem();
          while (dr.Read())
          {
              OrderList.SalonName = dr["hName"].ToString();
             // OrderList.Price = Int32.Parse(dr["Price"].ToString());
             // OrderList.Quantity = Int32.Parse(dr["Quantity"].ToString());
              OrderList.ConcertDate = dr["StartDate"].ToString();
              
          }
          dr.Close();
          return OrderList;
      }

      
  }


}
