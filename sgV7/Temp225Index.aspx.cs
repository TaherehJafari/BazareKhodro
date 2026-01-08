using System;

public partial class Temp225Index : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (!IsPostBack)
        {
            Module_Galleryswiperslide Module_Galleryswiperslide = (Module_Galleryswiperslide)Page.LoadControl("~/Module/Galleryswiperslide.ascx");
            Module_Galleryswiperslide.HallId = null;
            Module_Galleryswiperslide.PositionId = 72;
            Module_Galleryswiperslide.DataBind();
            plcGallery.Controls.Add(Module_Galleryswiperslide);

        }


    }
}