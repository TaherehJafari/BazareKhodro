using System;
using System.Web;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;


namespace DAL
{
  public class ShoppingCartAccess : DALDataAccess
    {
        private static string shoppingCartId
        {
            get
            {
                // get the current HttpContext
                HttpContext context = HttpContext.Current;
                  string cartId="";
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

        public object AddNew(int EventID, int EventDayId, int Quantity, double price, string ChairCode, int UserCode, Int64 orderId, int typu)
        {
            return ExecuteNoneQuery(System.Data.CommandType.StoredProcedure, "ShoppingCartAddItem2", false, "", new SqlParameter[] { 
                
              new SqlParameter("@CartID",shoppingCartId ),
              new SqlParameter("@EventID",EventID),
             new SqlParameter("@EventDayID",EventDayId ),
              new SqlParameter("@Quantity",Quantity ),
                new SqlParameter("@Price",price),
                new SqlParameter("@ChairCode",ChairCode ),
                  new SqlParameter("@UserCode",UserCode ),
                   new SqlParameter("@OrderId",orderId ),
                    new SqlParameter("@typu",typu ),
                 
                  
            

            
         

            });
        }
        public object AddNew2(int EventID, int EventDayId, string TicketId, int Quantity, double price, string ChairCode, int UserCode, Int64 orderId,int typu)
        {
            return ExecuteNoneQuery(System.Data.CommandType.StoredProcedure, "ShoppingCartAddItem2", false, "", new SqlParameter[] { 
                
              new SqlParameter("@CartID",shoppingCartId ),
              new SqlParameter("@EventID",EventID),
             new SqlParameter("@EventDayID",EventDayId ),
              new SqlParameter("@TicketID",TicketId),
               new SqlParameter("@Quantity",Quantity ),
                new SqlParameter("@Price",price),
                new SqlParameter("@ChairCode",ChairCode ),
                  new SqlParameter("@UserCode",UserCode ),
                   new SqlParameter("@OrderId",orderId ),   
                   new SqlParameter("@typu",typu ),
                 
                  
            

            
         

            });
        }
        public object UpdateItem(int eventdayid,int eventid,string ticketid, int quantity,string chaircode)
        {
            return ExecuteNoneQuery(System.Data.CommandType.StoredProcedure, "ShoppingCartUpdateItem", false, "", new SqlParameter[] { 
                
              new SqlParameter("@CartID",shoppingCartId),
             new SqlParameter("@EventDayID",eventdayid ),
             new SqlParameter("@EventID",eventid ),
             new SqlParameter("@TicketID",ticketid ),
              new SqlParameter("@Quantity",quantity ),
               new SqlParameter("@ChairCode",chaircode ),
             

            });
            
        }

        public object UpdateLastUpdateTime()
        {
            return ExecuteNoneQuery(System.Data.CommandType.StoredProcedure, "tbshopppingCart_SetTime", false, "", new SqlParameter[] { 
                
              new SqlParameter("@CartID",shoppingCartId),
            
             

            });

        }
        public object RemoveItem(string CartID,int EventID, int EventDayId, string TicketId)
        { 
            return ExecuteNoneQuery(System.Data.CommandType.StoredProcedure, "ShoppingCartRemoveItem", false, "", new SqlParameter[] { 
           new SqlParameter("@CartID", CartID),
           new SqlParameter("@EventID",EventID ),
           new SqlParameter("@EventDayID",EventDayId ),
           new SqlParameter("@TicketID",TicketId ),
        
         });
        }

        public DataTable GetItems()
        { 
        return ExecuteDataTable(System.Data.CommandType.StoredProcedure, "ShoppingCartGetItems",  new SqlParameter[] { 
        new SqlParameter("@CartID", shoppingCartId),
          
         });
        }

        public SqlDataReader GetItemsForGetTotal()
        {
            return ExecuteReader(System.Data.CommandType.StoredProcedure, "ShoppingCartGetItems", new SqlParameter[] { 
        new SqlParameter("@CartID", shoppingCartId),
          
         });
        }
        public string GetCartId()
        {
            return shoppingCartId;
        }

        public double GetTotalAmount()
        {
            return double.Parse(ExecuteScaler(System.Data.CommandType.StoredProcedure, "ShoppingCartGetTotalAmount",false,"", new SqlParameter[] { 
              new SqlParameter("@CartID", shoppingCartId),
         
         }));
        }
        public int CountOldCarts(byte days)
        {
            return Int32.Parse(ExecuteScaler(System.Data.CommandType.StoredProcedure, "ShoppingCartCountOldCarts",false,"", new SqlParameter[] { 
        new SqlParameter("@Days", days),
          
         }));
        }
        public object DeleteOldCarts(byte days)
        {
            return ExecuteNoneQuery(System.Data.CommandType.StoredProcedure, "ShoppingCartDeleteOldCarts", false, "", new SqlParameter[] { 
        new SqlParameter("@Days", days),
         
         });
        }
        public string CreateOrder()
        {
            return ExecuteScaler(System.Data.CommandType.StoredProcedure, "CreateOrder",false,"", new SqlParameter[] { 
              new SqlParameter("@CartID", shoppingCartId),
            });
        }
        public object DeleteCart(string cartId)
        {
            return ExecuteNoneQuery(System.Data.CommandType.StoredProcedure, "ShoppingCart_ClearCart", false, "", new SqlParameter[] { 
        new SqlParameter("@CartId", cartId),
         
         });
        }

        public SqlDataReader ReturnTicketWhereExpireReserve()
        {
            return ExecuteReader(System.Data.CommandType.StoredProcedure, "ShoppingCart_checkExpire", new SqlParameter[] { 
        new SqlParameter("@ExpireTime", Int32.Parse(ConfigurationSettings.AppSettings["ExpireTime"].ToString())),
         
         });
        }
        public SqlDataReader ReturnExpireTicket(string cartId)
        {
            return ExecuteReader(System.Data.CommandType.StoredProcedure, "ShoppingCart_GetItemByCartID", new SqlParameter[] { 
        new SqlParameter("@CartID", cartId),
         
         });
        }
      
        public SqlDataReader GetItemByOrderId(Int64 orderId)
        {
            return ExecuteReader(System.Data.CommandType.StoredProcedure, "ShoppingCart_GetItemByOrderId", new SqlParameter[] { 
        new SqlParameter("@OrderId", orderId),
         
         });
        }
        public SqlDataReader GetUserIdByOrderId(Int64 orderId)
        {
            return ExecuteReader(System.Data.CommandType.StoredProcedure, "tbpayment_GetUserId", new SqlParameter[] { 
        new SqlParameter("@OrderId", orderId),
         
         });
        }
        public string GetOrderId()
        {
            return ExecuteScaler(System.Data.CommandType.StoredProcedure, "GetOrderId", false, "", new SqlParameter[] { 
              
            });
        }
        public SqlDataReader GetOrder(Int64 orderId)
        {
            return ExecuteReader(System.Data.CommandType.StoredProcedure, "shoppingCart_GetAllRecordForPrint", new SqlParameter[] { 
                
              new SqlParameter("@OrderId", orderId)  
            });

        }
        public SqlDataReader GetAllInfoForPrint(Int64 OrderId,int edId)
        {
            return ExecuteReader(System.Data.CommandType.StoredProcedure, "tbShoppingCart_GetPreviewPrint", new SqlParameter[] { 
                
              new SqlParameter("@OrderId", OrderId) ,
              new SqlParameter("@edId", edId) 
            });

        }
       
    }
}
