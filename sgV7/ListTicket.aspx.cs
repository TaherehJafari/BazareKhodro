using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Portal;
using System.Web.UI.HtmlControls;

public partial class ListTicket : System.Web.UI.Page 
{
    //------------------------صفحه مشاهده لیست تمامی تیکت های ردوبدل شده بین 2نفر--------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            if (Session["UserId"] != null)
            {
                //-----------------ravesh pajoohan
                //روش پژوهان کاربری ک بدون کد ثبت نام کرده نباید لیست تیکتها رو ببینه
              DataTable dt = PrivateCode.SelectAll(1, 2, new object[] { "UserId", Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]) });
                //if (dt.Rows.Count == 0)
                //{
                //    dvlist.Visible = false;
                //    lblmsg.Visible = true;
                //    lblmsg.Text = "کاربر گرامی شما به این بخش دسترسی ندارید ";
                //}
                //else
                //{
                   // Bindgrid(false);
                   // lblmsg.Visible = false;
                //}

                Bindgrid(false);
                lblmsg.Visible = false;
            }
            else
            {
                dvlist.Visible = false;
                lblmsg.Visible = true;
                lblmsg.Text =Resources.Resource.RegisterForm ;
            }
        }    
    }
    public void Bindgrid(bool Paging = true)
    {
        int totalPages = Portal.Ticket.GetCount(new object[] { "SenderUserId", Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]), "ReceiverUserId", Convert.ToInt32(Session["UserId"]), "ParentId", 0 });

        int Start = ((grdTicket.PageIndex == 0 ? 1 : grdTicket.PageIndex) * grdTicket.PageSize) - grdTicket.PageSize;
        int End = ((grdTicket.PageIndex == 0 ? 1 : grdTicket.PageIndex) * grdTicket.PageSize);
        int Pages = totalPages % grdTicket.PageSize == 0 ? totalPages / grdTicket.PageSize : totalPages / grdTicket.PageSize + 1;
        custPager.TotalPages = Pages;
        grdTicket.DataSource = Portal.Ticket.SelectAll(Start + 1, End, new object[] { "SenderUserId", Convert.ToInt32(Session["UserId"].ToString().Split('~')[0]), "ReceiverUserId", Convert.ToInt32(Session["UserId"]), "ParentId", 0 });
        grdTicket.DataBind();
        if (Paging)
        {
            Module_Pager p = (Module_Pager)Pg.FindControl("custPager"); p.BindPaging(Pages);
        }

        UpdatePanel1.Update();
        //if (Session["UserId"] != null)
        //{
        //    DataTable dt = Ticket.SelectUserTicket(Convert.ToInt32(Session["UserId"]));
        //    grdTicket.DataSource = dt;
        //    grdTicket.DataBind();
        //}
    }
   
    protected void btnsendTicket_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/TicketAdd.aspx");
    }

    #region Opretion
    protected void grdTicket_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteAllRow")
        {
            for (int i = 0; i < grdTicket.Rows.Count; i++)
            {
                CheckBox ch = (CheckBox)grdTicket.Rows[i].FindControl("chbDelete");
                if (ch.Checked)
                {

                    Portal.Ticket.DeleteRow(Convert.ToInt32(grdTicket.DataKeys[i].Values[0]));

                }
            }

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Resources.Resource.RemovalSuccessful), true);
            Bindgrid();
        }
        
        if (e.CommandName == "EditRow")
        {
          //  ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}')", e.CommandArgument), true);
            Response.Redirect("TicketDetail.aspx?Id=" + e.CommandArgument);

        }

        if (e.CommandName == "EditTicket")
        {
          //  ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("OpenAdd('{0}')", e.CommandArgument), true);
            Response.Redirect("TicketAdd.aspx?Id=" + e.CommandArgument);
        }

        if (e.CommandName == "DeleteRow")
        {
            GridViewRow row = (GridViewRow)((ImageButton)e.CommandSource).NamingContainer;

            DataRow Dr_Delete = Portal.Ticket.DeleteRow(Convert.ToInt32(grdTicket.DataKeys[row.RowIndex].Values[0]));
            string Message = Resources.Resource.RemovalSuccessful;
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = Resources.Resource.ErrorDelete;
                else
                {
                    Bindgrid();
                }
            }
            else
                Message =Resources.Resource.ErrorDelete ;

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);
        }
    }
    #endregion
    protected void grdTicket_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdTicket.PageIndex = e.NewPageIndex;
        Bindgrid();
    }
    protected void custPager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        grdTicket.PageSize = e.CurrentPageSize;
        grdTicket.PageIndex = e.CurrentPageNumber;
        Bindgrid(false);
    }

    protected void grdTicket_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        {
            //if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                try
                {
                    if (e.Row.FindControl("hdvisible") != null)
                    {
                        HiddenField hdvisible = (HiddenField)e.Row.FindControl("hdvisible");
                        //Label lbl = (Label)e.Row.FindControl("Label2");
                        if (hdvisible.Value == "0")
                        {

                            HiddenField hdSender = (HiddenField)e.Row.FindControl("hdSender");
                            if (hdSender.Value != Session["UserId"].ToString().Split('~')[0])
                            {


                                Label lbl1 = (Label)e.Row.FindControl("lblUser");
                                Label lblsubject = (Label)e.Row.FindControl("lblSubject");
                                e.Row.Attributes["style"] = "background-color:#cccccc;";

                            }
                        }
                        //----------------------child
                              HiddenField hdid = (HiddenField)e.Row.FindControl("hdId");
                             // DataTable dtchild = Ticket.SelectAll(null, null, new object[] { "ParentId", Convert.ToInt32(hdid.Value) });
                              DataTable dtchild = Portal.Ticket.SelectParentChild(Convert.ToInt32(hdid.Value), Function.GetIntegerValue(Session["UserId"].ToString().Split('~')[0]),null,null, null, new object[] { "OnlyChild", false });
                              if (dtchild != null)
                              {
                                  // if (dtchild.Rows.Count > 0)
                                  {
                                      for (int i = 0; i < dtchild.Rows.Count; i++)
                                      {
                                          if (dtchild.Rows[i]["SenderUserId"].ToString() != Session["UserId"].ToString().Split('~')[0])
                                          {
                                              if (dtchild.Rows[i]["TickStatus"].ToString() == "0")
                                              {
                                                  e.Row.Attributes["style"] = "background-color:#cccccc;";
                                              }
                                          }
                                      }
                                  }

                              }
                        
                       
                       
                    }
                }
                catch (Exception ex)
                {
                }
            }
        }
    }
}