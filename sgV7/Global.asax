<%@ Application Language="C#" %>
<%@ Import Namespace="System.Globalization" %>
<%@ Import Namespace="System.Threading" %>
<script RunAt="server">

    void Application_Start(object sender, EventArgs e)
    {
        Application["UserCount"] = 0;

        RegisterRoutes(System.Web.Routing.RouteTable.Routes);
    }

    void Application_BeginRequest(object sender, EventArgs e)
    {
        //Thread.CurrentThread.CurrentUICulture = new CultureInfo("fa");
        //Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("fa");

        if (!Request.Url.ToString().Contains("/Themes/") || !Request.Url.ToString().Contains("/WebService/") ||
            !Request.Url.ToString().Contains("/FileUpload/") || !Request.Url.ToString().Contains("/Image/"))
        {
            var shortUrl = Request.Url.ToString().Replace(Request.Url.GetLeftPart(UriPartial.Authority), "");
            if (shortUrl.StartsWith("/"))
                shortUrl = shortUrl.Remove(0, 1);
            System.Data.DataRow drUrl = RandomURL.GetUrlString(shortUrl);
            if (drUrl != null)
            {
                Response.Redirect(Request.Url.GetLeftPart(UriPartial.Authority) + drUrl["UrlString"]);
            }
        }
        //string fullOrigionalpath = Request.Url.ToString();        
        //if (fullOrigionalpath.Contains("/Products/Books.aspx")) {
        //    Context.RewritePath("/Products.aspx?Category=Books");
        //}
        //else if (fullOrigionalpath.Contains("/Products/DVDs.aspx")) {
        //    Context.RewritePath("/Products.aspx?Category=DVDs");
        //}
    }
    //public void AnonymousIdentification_Creating(Object sender, AnonymousIdentificationEventArgs e)
    //{
    //// Change the anonymous id
    //e.AnonymousID = "mysite.com_Anonymous_User_" + DateTime.Now.Ticks;

    //// Increment count of unique anonymous users
    //Application["UserCount"] = Int32.Parse(Application["UserCount"].ToString()) + 1;
    //}

    void Application_End(object sender, EventArgs e)
    {
        // Session.Abandon();
    }

    void Application_Error(object sender, EventArgs e)
    {
        Exception ex = Server.GetLastError();

        //ErrorLogService.LogError(ex);
        // Code that runs when an unhandled error occurs
    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started
        Session.Timeout = 20;
        Application.Lock();
        Application["UserCount"] = (int)Application["UserCount"] + 1;
        Application.UnLock();



    }

    void Session_End(object sender, EventArgs e)
    {
        Application.Lock();
        Application["UserCount"] = ((int)Application["UserCount"] - 1) <= 0 ? 1 : (int)Application["UserCount"] - 1;
        Application.UnLock();




        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

    }
    public static void RegisterRoutes(System.Web.Routing.RouteCollection routes)
    {
        // routes.Ignore("{*filevista}", new { filevista = @"(.*/)?Send.asmx(/.*)?" });
        routes.Ignore("{*allaspx}", new { allaspx = @".*\.jpg(/.*)?" });
        routes.Ignore("{*allaspx}", new { allaspx = @".*\.png(/.*)?" });
        routes.Ignore("{*allaspx}", new { allaspx = @".*\.css(/.*)?" });
        routes.Ignore("{*allaspx}", new { allaspx = @".*\.js(/.*)?" });
        routes.Ignore("{*allaspx}", new { allaspx = @".*\.gif(/.*)?" });
        routes.Ignore("{*allaspx}", new { allaspx = @".*\.mp4(/.*)?" });
        routes.Ignore("{*allaspx}", new { allaspx = @".*\.flv(/.*)?" });
        routes.MapPageRoute(
           "SenfCompany",
           "SenfCompany/{IdCompany}/{TitleCompany}/{*IdParent}",
           "~/SenfCompany.aspx"
           );
        routes.MapPageRoute(
                    "ProductDetailTab",
                    "Product1/{ProductId}/{Name}",
                    "~/ProductDetailTab.aspx"
                );
        routes.MapPageRoute(
    "login",
    "login",
    "~/login.aspx"
);

        routes.MapPageRoute(
"register",
"register",
"~/register.aspx"
);
        routes.MapPageRoute(
      "favoritelist",
      "favoritelist",
      "~/favoritelist.aspx"
      );

        //  routes.Ignore("*.html|js|css|gif|jpg|jpeg|png|swf");
        routes.MapPageRoute(
        "Home",
        "Home",
        "~/Default.aspx"
    );
        routes.MapPageRoute(
        "formorderfollow",
        "formorderfollow",
        "~/formorderfollow.aspx"
    );

        routes.MapPageRoute(
      "TicketFrequently",
      "TicketFrequently",
      "~/TicketFrequently.aspx"
  );

        routes.MapPageRoute(
  "ProductOrder",
  "ProductOrder",
  "~/ProductOrder.aspx"
);

        routes.MapPageRoute(
"Category",
"Category/{*CategoryId}",
"~/Category.aspx"
);

        routes.MapPageRoute(
"Concert",
"Concert/{Event}/{*Evd}",
"~/Reservebelit.aspx"
);

        routes.MapPageRoute(
       "HallReserve",
       "HallReserve/{Hall}",
       "~/ReserveHall.aspx"
       );
        routes.MapPageRoute(
    "CounselingCenters",
    "CounselingCenters/{Hall}/",
    "~/CounselingCenters.aspx"
    );

        routes.MapPageRoute(
       "ReserveConferenceHall",
       "ReserveConferenceHall/{Hall}",
       "~/ReserveConferenceHall.aspx"
       );
        routes.MapPageRoute(
       "ReservePlace",
       "ReservePlace/{Hall}",
       "~/ReservePlace.aspx"
       );
        routes.MapPageRoute(
        "ReserveGarden",
        "ReserveGarden/{Hall}",
        "~/ReserveGarden.aspx"
        );

        routes.MapPageRoute(
       "ReserveMead",
       "ReserveMead/{Hall}",
       "~/ReserveMead.aspx"
       );

         routes.MapPageRoute(
       "ReserveCreativeHouse",
       "ReserveCreativeHouse/{Hall}",
       "~/ReserveCreativeHouse.aspx"
       );
        routes.MapPageRoute(
"Event",
"Event/{Event}/{*Evd}",
"~/EventPage.aspx"
);

        routes.MapPageRoute(
        "TicketStatus",
        "TicketStatus",
        "~/TicketStatus.aspx"
        );

        routes.MapPageRoute(
                "AdvertiseList",
                "AdvertiseList/{*CId}",
                "~/AdvertiseList.aspx"
            );
        routes.MapPageRoute(
                   "AdvertiseDetail",
                   "Advertise/{AdvertiseId}/{Name}",
                   "~/AdvertiseDetail.aspx"
               );

        routes.MapPageRoute(
                   "ProductDetail",
                   "Product/{ProductId}/{Name}",
                   "~/ProductDetail.aspx"
               );
        //routes.MapPageRoute(
        //        "ListProduct3",
        //        "ListProduct/{ListProductId}/{searchdy}/{cndy}",
        //        "~/ListProduct.aspx",
        //        false,
        //        new System.Web.Routing.RouteValueDictionary { { "ListProductId", string.Empty },{ "searchdy", string.Empty },{ "cndy", string.Empty } }
        //    );
        //routes.MapPageRoute(
        //          "ListProduct4",
        //          "ListProduct/{ListProductId}/{*searchdy}/{*cndy}",
        //          "~/ListProduct.aspx",
        //          false,
        //          new System.Web.Routing.RouteValueDictionary { { "ListProductId", string.Empty } ,{ "searchdy", string.Empty },{ "cndy", string.Empty }}
        //      );

        routes.MapPageRoute(
                "ListProduct",
                "ListProduct/{ListProductId}/{*ProvienceId}",//{searchp}
                "~/ListProduct.aspx",
                false,
                new System.Web.Routing.RouteValueDictionary { { "ListProductId", string.Empty }, { "ProvienceId", string.Empty }}//,{"searchp","searchp" } 
            );
        routes.MapPageRoute(
                  "ListProducts",
                  "ListProducts/{ListProductId}/{DyanamicId}/{SearchDyanamicName}/{cnDyanamic}",
                  "~/ListProduct.aspx",
                  false,
                  new System.Web.Routing.RouteValueDictionary { { "ListProductId", string.Empty },{ "DyanamicId",string.Empty}, { "SearchDyanamicName", string.Empty },{ "cnDyanamic", string.Empty } }
              );


        routes.MapPageRoute(
              "ListProductnew",
              "ListProductnew/{ListProductId}/{*ProvienceId}",//{searchp}
              "~/ListProductnew.aspx",
              false,
              new System.Web.Routing.RouteValueDictionary { { "ListProductId", string.Empty }, { "ProvienceId", string.Empty }}//,{"searchp","searchp" } 
          );
        routes.MapPageRoute(
             "ListProductnews",
             "ListProductnews/{ListProductId}/{DyanamicId}/{SearchDyanamicName}/{cnDyanamic}",
             "~/ListProductnew.aspx",
             false,
             new System.Web.Routing.RouteValueDictionary { { "ListProductId", string.Empty },{ "DyanamicId",string.Empty}, { "SearchDyanamicName", string.Empty },{ "cnDyanamic", string.Empty } }
         );
        //routes.MapPageRoute(
        //       "ListProduct2",
        //       "ListProduct/{ListProductId}",
        //       "~/ListProduct.aspx",
        //       false,
        //       new System.Web.Routing.RouteValueDictionary { { "ListProductId", string.Empty } }
        //   );
        //routes.MapPageRoute("ListProduct1", "{ListProductId}/{search44}/{Lot}", "~/ListProduct.aspx");
        // routes.MapPageRoute("ListProduct2", "{ListProductId}/{search}/", "~/ListProduct.aspx");
        // routes.MapPageRoute("ListProduct3", "{ListProductId}/", "~/ListProduct.aspx");
        //      routes.MapPageRoute(

        //    "ListProductnew",
        //    "ListProduct/{ListProductId}/{Searchdy}/{cndy}",
        //    "~/ListProduct.aspx",
        //    false,
        //    new System.Web.Routing.RouteValueDictionary { { "ListProductId", string.Empty },  { "Search", string.Empty }, { "cn", string.Empty } }
        //);
        routes.MapPageRoute(
    "Menu",
    "Menu/{Id}/{Title}",
    "~/Menu.aspx"
);
        routes.MapPageRoute(
                "BlogPosts",
                "BlogPosts/{Id}/{Title}",
                "~/BlogPosts.aspx"
            );
        routes.MapPageRoute(
         "Gallery",
         "Gallery",
         "~/Gallery.aspx"
     );
        routes.MapPageRoute(
        "Faq",
        "Faq/{*Type}",
        "~/Faq.aspx"
    );
        routes.MapPageRoute(
        "TicketList",
        "TicketList/{*TitleId}",
        "~/TicketList.aspx"
    );


        routes.MapPageRoute(
        "ListNews",
        "ListNews/{*Page}",
        "~/ListNews.aspx"
    );

        routes.MapPageRoute(
"Keyword",
"Keyword/{Id}/{Title}",
"~/Keyword.aspx"
);


        routes.MapPageRoute(
"ListTicket",
"ListTicket",
"~/ListTicket.aspx"
);



        routes.MapPageRoute(
"TicketAdd",
"TicketAdd",
"~/TicketAdd.aspx"
);
        routes.MapPageRoute(
"CodewarrantyCheck",
"CodewarrantyCheck",
"~/CodewarrantyCheck.aspx"
);




        routes.MapPageRoute(
"ListGallery",
"ListGallery/{*ListGalleryId}",
"~/ListGallery.aspx"
);

        routes.MapPageRoute(
"LevelUpgrade",
"LevelUpgrade/{ProductId}",
"~/LevelUpgrade.aspx"
);



        routes.MapPageRoute(
       "ListFilm",
        "ListFilm/{*Page}",
        "~/ListFilm.aspx"
);

        routes.MapPageRoute(
"Film",
"Film/{Id}",
"~/Film.aspx"

);


        routes.MapPageRoute(
"News",
"News/{Id}/{Title}",
"~/News.aspx"
);
        routes.MapPageRoute(
"ListLink",
"ListLink/{*Page}",
"~/ListLink.aspx"
);

        routes.MapPageRoute(
"RssNews",
"RssNews",
"~/RssNews.aspx"
);

        routes.MapPageRoute(
"Rss",
"Rss/{*Id}",
"~/Rss.aspx"
);

        routes.MapPageRoute(
"Info",
"Info/{Id}/{Title}",
"~/Info.aspx"
);

        routes.MapPageRoute(
"ContactUs",
"ContactUs",
"~/ContactUs.aspx"
);

        routes.MapPageRoute(
"ListPoll",
"ListPoll/{*Page}",
"~/ListPoll.aspx"
);

        routes.MapPageRoute(
"Post",
"Post/{*Page}",
"~/Post.aspx"
);

        routes.MapPageRoute(
 "OnlinePayment",
 "OnlinePayment",
 "~/OnlinePayment.aspx"
 );

        routes.MapPageRoute(
"LoanPayments",
"LoanPayments",
"~/LoanPayments.aspx"
);

        routes.MapPageRoute(
"SiteMap",
"SiteMap",
"~/SiteMap.aspx"
);
        routes.MapPageRoute(
"RequestAgent",
"RequestAgent",
"~/RequestAgent.aspx"
);
        routes.MapPageRoute(
   "OrderAdd",
   "OrderAdd",
   "~/OrderAdd.aspx"
   );
        routes.MapPageRoute(
"MelkAdd",
"MelkAdd",
"~/MelkAdd.aspx"
);
        routes.MapPageRoute(
    "MelkRequest",
    "MelkRequest",
    "~/MelkRequest.aspx"
    );
        routes.MapPageRoute(
"MelkFavorites",
"MelkFavorites",
"~/MelkFavorites.aspx"
);

        routes.MapPageRoute(
"MelkDetail",
"MelkDetail/{IdMelk}",
"~/MelkDetail.aspx"
);

        routes.MapPageRoute(
"ListConcert",
"ListConcert/{EventCatId}",
"~/ListConcert.aspx"
);

        routes.MapPageRoute(
   "ListCinema",
   "ListCinema/{*EventCatId}",
   "~/ListCinema.aspx"
   );


        routes.MapPageRoute(
"ListSearch",
"AmlakSearch/{pr}/{prCity}/{rg}/{ty}/{assign}/{lp}/{fa}/{Up}/{me}/{*Page}",
"~/ListSearch.aspx"
);
        routes.MapPageRoute(
  "AccessDeny",
  "AccessDeny",
  "~/AccessDeny.aspx"
  );

        routes.MapPageRoute(
"newDescription",
"newDescription/Menu/{TitleSepahan}/{*KeywordSepahan}",
"~/SepahanGostarMenu.aspx"
);


        routes.MapPageRoute(
"freeConsultation",
"freeConsultation",
"~/freeConsultation.aspx"
);


        routes.MapPageRoute(
"Dashbord",
"Dashbord",
"~/Dashbord.aspx"
);
        routes.MapPageRoute(
      "Compare",
      "Compare/{PId}",
      "~/Compare.aspx"
      );
    }


</script>
