using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Web.UI.DataVisualization.Charting;


public partial class Module_Poll : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            Int16 PublicIdBox = 0;
            if (BoxId==null)
               rpPoll.DataSource = Poll.SelectAllClient(null, null, new object[] { });
            else
               rpPoll.DataSource = BoxSettings.SelectAllTableClient( BoxId,null,ref PublicIdBox);
        
            rpPoll.DataBind();
           
        
        } 
    }
  public  void rpPoll_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
    {


        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            try
            {
                RadioButtonList rp = (RadioButtonList)e.Item.FindControl("rdDetail");
                rp.DataTextField = "Name";
                rp.DataValueField = "Id";
                HiddenField hf = (HiddenField)e.Item.FindControl("hf");
                rp.DataSource = PollDetail.SelectAll(Convert.ToInt32(hf.Value),null, null, new object[] { });
                rp.DataBind();
            }
            catch(Exception ex)
            {
            }
        }
    }

  #region Browser Refresh
  private bool refreshState;
  private bool isRefresh;

  protected override void LoadViewState(object savedState)
  {
      object[] AllStates = (object[])savedState;
      base.LoadViewState(AllStates[0]);
      refreshState = bool.Parse(AllStates[1].ToString());
      if (Session["ISREFRESH"] != null && Session["ISREFRESH"] != "")
          isRefresh = (refreshState == (bool)Session["ISREFRESH"]);
  }

  protected override object SaveViewState()
  {
      Session["ISREFRESH"] = refreshState;
      object[] AllStates = new object[3];
      AllStates[0] = base.SaveViewState();
      AllStates[1] = !(refreshState);
      return AllStates;
  }

  #endregion 

  public void rpPoll_ItemCommand(Object Sender, RepeaterCommandEventArgs e)
  {
      if (isRefresh == false)
      {
          try
          {
              if (e.CommandName == "Submit")
              {


                  Button btn = (Button)e.Item.FindControl("btn");
                  RadioButtonList rp = (RadioButtonList)e.Item.FindControl("rdDetail");
                  PollDetail.InsertRow(Convert.ToInt32(e.CommandArgument), null, new object[] { "Id", rp.SelectedValue, "Count", 1, "IP", GetUserIP() });
                  //   ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", "alert('ثبت با موفقیت انجام شد')", true);
                  Page.ClientScript.RegisterStartupScript(e.GetType(), "Meessage", string.Format("success('{0}','{1}')", Resources.Resource.RegistrationWasSuccessful, btn.ClientID), true);

                  //   btn.

              }
              if (e.CommandName == "ShowDetail")
              {
                  Response.Redirect("~/Voteresults.aspx?Id="+e.CommandArgument,false);
              }
          }
          catch
          {
          }
      }
  }

  public int? BoxId { get; set; }
  private string GetUserIP()
  {
      string ipList = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

      if (!string.IsNullOrEmpty(ipList))
      {
          return ipList.Split(',')[0];
      }

      return Request.ServerVariables["REMOTE_ADDR"];
  }
}