using Portal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;

public partial class Module_Onlinetheater : System.Web.UI.UserControl
{
    private static DataSet ds = null;
    private static DataSet dsArtist = null;
    public static string FilmAddress;
    public static string TizerAddress ;
    public static string FilmTitle;
    public string FilmAddressval
    {
        get
        {
            return (string)FilmAddress;
        }
    }
    public string TizerAddressval
    {
        get
        {
            return (string)TizerAddress;
        }
    }
    public string FilmTitleval
    {
        get
        {
            return (string)FilmTitle;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (!IsPostBack)
            {

                ds = Event.SelectForOnlinetheater(EventId);
                if (ds.Tables[1].Rows.Count > 0)
                {
                    // divGallery.Visible = true;
                    // rpSlider.DataSource = ds.Tables[1];
                    //rpSlider.DataBind();
                    //Module_SliderHorizontal Module_SliderHorizontal = (Module_SliderHorizontal)Page.LoadControl("~/Module/SliderHorizontal.ascx");
                    //Module_SliderHorizontal.HallId = EventId;
                    //Module_SliderHorizontal.PublicId = 69;
                    //Module_SliderHorizontal.Top = 4;
                    //Module_SliderHorizontal.DataBind();
                    Module_GalleryPopup GalleryPopup = (Module_GalleryPopup)Page.LoadControl("~/Module/GalleryPopup.ascx");
                    GalleryPopup.ParentId = 0;
                    GalleryPopup.PublicId = 69;
                    GalleryPopup.Type = 2;
                    GalleryPopup.FkId = EventId;
                    plcGallery.Controls.Add(GalleryPopup);
                    divSlider.Visible = true;
                }
                else
                    divSlider.Visible = false;

                DataTable dt = ds.Tables[0];
                imgBaner.ImageUrl = (dt.Rows[0]["BanerImage"].ToString().ToLower().StartsWith("http")) ? dt.Rows[0]["BanerImage"].ToString() : ("~/Upload/Image/Large/" + dt.Rows[0]["BanerImage"].ToString());
                imgEvent.ImageUrl = "../Upload/Image/Large/" + dt.Rows[0]["EventImage"].ToString();
                lblTitle.Text = dt.Rows[0]["EventName"].ToString();
                Page.Title = dt.Rows[0]["EventName"].ToString();
                Page.MetaKeywords = dt.Rows[0]["EventName"].ToString();
                Page.MetaDescription = dt.Rows[0]["EventName"].ToString();
                lblAccessTime.Text = dt.Rows[0]["AccessTime"].ToString() + " ساعت ";
                lblPrice.Text = dt.Rows[0]["ChairTypePrice"].ToString() + " " + dt.Rows[0]["PriceType"].ToString();
                lblDescription.Text = dt.Rows[0]["EventDes"].ToString();
                btnSubmit.PostBackUrl = "~/Concert/" + dt.Rows[0]["EventId"].ToString() + "/" + dt.Rows[0]["EventDayId"].ToString();
                FilmAddress= dt.Rows[0]["FilmVideoAddress"].ToString();
                TizerAddress= dt.Rows[0]["TizerViedoAddress"].ToString();
                FilmTitle = dt.Rows[0]["EventName"].ToString();
                if (dt.Rows[0]["TizerViedoAddress"].ToString().Length > 0)
                    btnShowTizer.Visible = true;
                else
                    btnShowTizer.Visible = false;
                long check = 0;
                #region baner timer
                if (dt.Rows[0]["BanerDate"].ToString().Length > 0)
                {
                    Int64 Nowdate = 0;
                    var st = new DateTime(1970, 1, 1);
                    TimeSpan t = (DateTime.Now.ToUniversalTime() - st);
                    Nowdate = (Int64)(t.TotalMilliseconds + 0.5);
                    Int64 Expiredate = 0;

                    TimeSpan tExpiredate = (Convert.ToDateTime(dt.Rows[0]["BanerDate"].ToString()).ToUniversalTime() - st);
                    Expiredate = (Int64)(tExpiredate.TotalMilliseconds + 0.5);

                     check = Expiredate / 1000 - Nowdate / 1000;
                    if (check > 0)
                    {
                        divCaptioncomming.Visible = true;
                        hdDate.Value = check.ToString();
                    }

                    else
                    {
                        hdDate.Visible = false;
                        divCaptioncomming.Visible = false;
                    }
                    if (check > 0)
                        btnSubmit.Visible = false;
                }
                #endregion baner timer
                if (Session["UserId"] != null && check <= 0)
                {
                    DataRow Dr_Save = Event.GetReserveDateForOnlineTheater(Int32.Parse(Session["UserId"].ToString()), EventId);
                    if (Dr_Save != null)//این کاربر برنامه را خرید کرده کرده است
                    {
                        if (Dr_Save[0].ToString().Length > 0)
                        {
                            divBuy.Visible = true;
                            btnSubmit.Visible = false;
                            Int64 NowdateAccessTime = 0;
                            var stAccessTime = new DateTime(1970, 1, 1);
                            TimeSpan tAccessTime = (DateTime.Now.ToUniversalTime() - stAccessTime);
                            NowdateAccessTime = (Int64)(tAccessTime.TotalMilliseconds + 0.5);
                            Int64 ExpireAccessTime = 0;

                            TimeSpan tExpireAcesstime = (Convert.ToDateTime(Dr_Save[0].ToString()).AddHours(double.Parse(dt.Rows[0]["AccessTime"].ToString())).ToUniversalTime() - stAccessTime);
                            ExpireAccessTime = (Int64)(tExpireAcesstime.TotalMilliseconds + 0.5);
                            long checkAccessTime = ExpireAccessTime / 1000 - NowdateAccessTime / 1000;

                            var stExpireDate = new DateTime(1970, 1, 1);
                            TimeSpan tExpireDate = (Convert.ToDateTime(Dr_Save[1].ToString()).ToUniversalTime() - stExpireDate);
                            Int64  ExpireDate = (Int64)(tExpireDate.TotalMilliseconds + 0.5);
                            long checkExpireDate = ExpireDate / 1000 - NowdateAccessTime / 1000;
                            if (checkExpireDate < 0) //زمان مجاز برای خرید به پایان رسیده است
                            {
                                btnSubmit.Visible = false;
                                btnShowVideo.Visible = false;
                            }
                            if (checkAccessTime > 0)//هنوز زمان دسترسی به فیلم تمام نشده
                            {
                                btnShowVideo.Visible = true;
                                divCaptionAccessTime.Visible = true;
                                hdDateAccessTime.Value = checkAccessTime.ToString();
                            }

                            else
                            {
                                divExpireTime.Visible = true;
                                divCaptionAccessTime.Visible = false;
                                btnShowVideo.Visible = false;
                            }
                        }
                    }
                }
                else
                {
                    btnShowVideo.Visible = false;
                   
                }

            }

        }
        catch (Exception ex)
        {

        }
    }
    public int EventId { get; set; }

    protected void rpImage_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {
                if (DataBinder.Eval(e.Item.DataItem, "ExpireDate").ToString() != "")
                {
                    HiddenField LblComingSoon = (HiddenField)e.Item.FindControl("hdDate");

                    // DateTime Expiredate = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "Expiredate"));


                    Int64 Nowdate = 0;
                    var st = new DateTime(1970, 1, 1);
                    TimeSpan t = (DateTime.Now.ToUniversalTime() - st);
                    Nowdate = (Int64)(t.TotalMilliseconds + 0.5);


                    Int64 Expiredate = 0;

                    TimeSpan tExpiredate = (Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "ExpireDate")).ToUniversalTime() - st);
                    Expiredate = (Int64)(tExpiredate.TotalMilliseconds + 0.5);

                    long check = Expiredate / 1000 - Nowdate / 1000;
                    if (check > 0)
                        LblComingSoon.Value = check.ToString();
                    else
                        LblComingSoon.Visible = false;
                }
            }

        }
    }








    protected void btnShowVideo_Click(object sender, EventArgs e)
    {
        Page.ClientScript.RegisterStartupScript(
        this.GetType(), "OpenWindow", "window.open('"+FilmAddress+"','_newtab');", true);
    }

    protected void btnShowTizer_Click(object sender, EventArgs e)
    {
        HtmlGenericControl divPlay = new HtmlGenericControl("div");
        string info = @"<script type='text/javascript'>
                                jwplayer('mediaplayer').setup({
            flashplayer: '/Themes/Clips/JwPlayer/newJwPlayer/jwplayer.flash.swf',
                                    file: '" + TizerAddress + @"',
                                    title: '" + "تماشای آنلاین " + @"',
                                    autostart: 'False',
                                    repeat: 'False'
                                });
                            </script>";
        info = "<div id='mediaplayer'>" + info + "</div>";
        divPlay.InnerHtml = info;
    }
}