using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Text.RegularExpressions;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Module_Concert_CounselingCenters : System.Web.UI.UserControl
{
    //لیست سالن های ورزشی
    protected void Page_Load(object sender, EventArgs e)
    {
      

            ListTitle.Text = " مراکز مشاوره";

            if (dtinfo != null && dtinfo.Rows.Count > 0)
            {
               
                 if (dtinfo.Rows[0]["ConsultName"].ToString().Length > 0)
                RpCounselingCenters.DataSource = dtinfo;
                else
                    RpCounselingCenters.DataSource = null;

                RpCounselingCenters.DataBind();
               

                if (SearchType == "0")
                {

                    lblDescription.Text = @"<div class='Center'> نشانی مرکز : " + dtinfo.Rows[0]["HallAddress"].ToString() + "</div><h2 style='color:#e25822;'>لیست مشاورین مرکز" + dtinfo.Rows[0]["HallName"].ToString() + "</h2>";
                }

                else if (SearchType == "1")
                {

                    lblDescription.Text = @"<div class='Center'> " + dtinfo.Rows[0]["Description"].ToString() + "</div><h2 style='color:#e25822;'>لیست مشاورین با تخصص " + dtinfo.Rows[0]["SpecialityName"].ToString() + "</h2>";
                }

                else if (SearchType == "2")
                {

                    lblDescription.Text = @"<div class='Center'> " + dtinfo.Rows[0]["Resume"].ToString() + "</div><h2 style='color:#e25822;'>لیست مراکز محل حضور مشاور " + "</h2>"; ;
                }



            }
            if (SearchType == "0")
            {
                if (dtinfo != null)
                    ltrTitle.Visible = false;
                else
                {
                    ltrTitle.Visible = true;
                    lblDescription.Text = "";
                }
                ltrTitle.Text = "<h2 style = 'color:#e25822;' > لیست مشاورین مرکز " + SearchParam + "</h2>";
                ltrTh.Text = @"
                          <th style='text-align: center;'>ردیف</th>";
                ltrTh.Text += "<th style='text-align: center;display:none;'>نام مرکز</th>";
                ltrTh.Text += @"<th style='text-align: center;'> نام مشاور </th>  
                         <th style='text-align: center;'> تخصص </th>
                         <th style='text-align: center;'>رزومه </th> 
                        
                        <th style='text-align: center;' > سوابق </th>
                        <th style='text-align: center;display:none;' > نشانی </th>
                        <th style='text-align: center;display:none;' > تلفن </th>
                        <th style='text-align: center;display:none;' > تلفن </th>
                        <th style='text-align: center;' > نظرات </th> 
                        <th style='text-align: center;' > روزهای حضور مشاور </th> ";
            }
            else if (SearchType == "1")
            {
                if (dtinfo != null)
                    ltrTitle.Visible = false;
                else
                {
                    ltrTitle.Visible = true;
                    lblDescription.Text = "";
                }
                ltrTitle.Text = "<h2 style = 'color:#e25822;' > لیست مشاورین با تخصص " + SearchParam + "</h2>";
                ltrTh.Text = @"
                          <th style='text-align: center;'>ردیف</th>
                          <th style='text-align: center;'>نام مرکز</th>
                          <th style='text-align: center;'> نام مشاور </th>
                         <th style='text-align: center;display:none;'> تخصص </th>
                         <th style='text-align: center;'> رزومه </th> ";
                ltrTh.Text += @"<th style='text-align: center;'> سوابق </th>
                        <th style='text-align: center;display:none;'> نشانی </th>
                        <th style='text-align: center;display:none;' > تلفن </th>
                        <th style='text-align: center;' > نظرات </th> 
                        <th style='text-align: center;'> روزهای حضور مشاور </th> ";

            }
            else
            {
                if (dtinfo != null)
                    ltrTitle.Visible = false;
                else
                {
                    ltrTitle.Visible = true;
                    lblDescription.Text = "";
                }
                ltrTitle.Text = "<h2 style = 'color:#e25822;' > لیست مراکز محل حضور مشاور" + SearchParam + "</h2>";
                ltrTh.Text = @"
                          <th style='text-align: center;'>ردیف</th>
                          <th style='text-align: center;'>نام مرکز</th>
                          <th style='text-align: center;display:none;'> نام مشاور </th>
                         <th style='text-align: center;'> تخصص </th>
                         <th style='text-align: center;display:none;'> مدرک تحصیلی </th> 
                         <th style='text-align: center;display:none;'> رزومه </th>";

                ltrTh.Text += @"<th style='text-align: center;' > نشانی </th>
                               <th style='text-align: center;' > تلفن </th>
                                <th style='text-align: center;' > نظرات </th> 
                               <th style='text-align: center;' > روزهای حضور مشاور </th> ";

            }
   



    }
   

    protected void RpHalls_ItemCreated(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (e.Item.DataItem != null)
            {
                HyperLink hfLink = (HyperLink)e.Item.FindControl("hfLink");
                hfLink.NavigateUrl = "~/HallReserve/" + DataBinder.Eval(e.Item.DataItem, "HallId").ToString();
                HtmlGenericControl divHall = e.Item.FindControl("divHall") as HtmlGenericControl;
                divHall.Attributes["class"] = "col-md-" + ColumCss.ToString() + " col-sm-4 col-xs-6 f-13 concertListHall";
            }
        }
    }

    protected  void RpCounselingCenters_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
    {

        // This event is raised for the header, the footer, separators, and items.

        // Execute the following logic for Items and Alternating Items.
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            Label lblCommentstatus = (Label)e.Item.FindControl("lblCommentstatus");
            HyperLink hylComment = (HyperLink)e.Item.FindControl("hylComment");

            
            string s = lblCommentstatus.Text;
            if (s == "1") //غیرفعال
            {
                hylComment.Visible = false;
            }
            
            


        }
    }

    public int? Top { get; set; }
    public string SearchType { get; set; }
    public string SearchParam { set; get; }
    public int? Start { get; set; }
    public bool? IsActive { get; set; }
    public int? BoxId { get; set; }
    public DataTable dtinfo { get; set; }

    private Int16 columcount = 4;
    public Int16 ColumCount
    {
        get
        {
            return columcount;
        }
        set
        {
            columcount = value;
        }
    }

    private Int16 columcss = 3;
    public Int16 ColumCss
    {
        get
        {
            return columcss;
        }
        set
        {
            columcss = value;
        }
    }




    protected void RpHalls_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        //if (e.CommandName == "Reseve")
        //{
        //    Response.Redirect("~/HallReserve/" + e.CommandArgument.ToString());


        //}
    }

    protected void RpHalls_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {


            Label lblHallId = (Label)e.Item.FindControl("lblHallId");
            PlaceHolder plcRating = (PlaceHolder)e.Item.FindControl("plcRating");
            Module_Rating Rating = (Module_Rating)Page.LoadControl("~/Module/Rating.ascx");
            Rating.TableId = Int32.Parse(lblHallId.Text);
            Rating.TableType = (Int16)Portal.EnumHelper.EnumTableType.Hall;
            Rating.IdPrefix = "id_";
            if (e.Item.ItemIndex == 0)
                Rating.CheckAddscript = true;
            else
                Rating.CheckAddscript = false;
            Rating.DataBind();
            plcRating.Controls.Add(Rating);





        }

    }
}