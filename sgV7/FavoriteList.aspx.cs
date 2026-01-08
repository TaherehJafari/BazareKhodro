using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

using Portal;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Configuration;

public partial class FavoriteList : System.Web.UI.Page
{
    
    protected void Page_Load(object sender, EventArgs e)
    {
     
        if (!IsPostBack)
        {
            if (Session["UserId"] != null)
            {

                //rpFavoriteList.DataSource = Favorite.SelectAll(null, null, Int32.Parse(Session["UserId"].ToString()));
                // rpFavoriteList.DataBind();
                BindDropType();
                BindRepeater();
                plcLoginUser.Visible = false;
            }
            else
            {
                plcLoginUser.Visible = true;
                PlaceHolderMain.Visible = false;
                //if (Request.Cookies["RefererBackCookie"] == null)
                //{
                    HttpCookie MyCookie = new HttpCookie("RefererBackCookie", Server.UrlEncode(Request.RawUrl.ToString()));
                    MyCookie.Expires = DateTime.Now.AddHours(1);
                    Response.Cookies.Add(MyCookie);
                //}

                
            }
        }
        
    }

    public void BindDropType()
    {
        ddlType.DataSource = Portal.EnumHelper.EnumToDataTableByResource(typeof(Portal.EnumHelper.EnumFavoriteType));
        ddlType.DataValueField = "Id";
        ddlType.DataTextField = "Desc";
        ddlType.DataBind();
        ddlType.Items.Insert(0, new ListItem("همه موارد", "0"));

    }

    private void BindRepeater()
    {
        if (Session["UserId"] != null)
        {
            int totalCount = 0;
            DataTable dt = new DataTable();
            string UserId = "";
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "4")//کنسرت
            {
                string[] info = Session["UserId"].ToString().Split('~');//در کنسرت به علت نبار به کد ملی در سشن علاوه بر ککد کاربر کد ملی هم ذخیره شده است
                UserId = info[0];
            }
            else
                UserId = Session["UserId"] != null ? Session["UserId"].ToString() : null;

            totalCount = Portal.Favorite.GetCount(new object[] { "UserId", UserId, "Type", ddlType.SelectedValue == "0" ? null : ddlType.SelectedValue });
            dt = Favorite.SelectAll(((PagingControl1.CurrentPage * PagingControl1.PageSize) - PagingControl1.PageSize), PagingControl1.PageSize, Int32.Parse(UserId), ddlType.SelectedValue == "0" ? Function.GetIntegerValue(null) : Int32.Parse(ddlType.SelectedValue));

            if (totalCount > 0)
            {
                rpFavoriteList.DataSource = dt;
                rpFavoriteList.DataBind();
                PagingControl1.TotalRecordsCount = totalCount;
                PagingControl1.BuildPages();
            }
            else
                PagingControl1.Visible = false;
        }
      //  UpdatePanel.Update();
    }
    protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindRepeater();
    }

    protected void rpFavoriteListitemcommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "DeleteRow")
        {
            int id =Int32.Parse( e.CommandArgument.ToString());
            DataRow Dr_Delete = Favorite.DeleteRow(id);
            string Message = "عملیات با موفقیت انجام شد";
            if (Dr_Delete != null)
            {
                if (!Convert.ToBoolean(Dr_Delete[0]))
                    Message = Dr_Delete[1].ToString();
                else
                    BindRepeater();
            }
            else
                Message = "خطا : حذف انجام نشد";

            ScriptManager.RegisterStartupScript(Page, typeof(Page), "aa", string.Format("success('{0}')", Message), true);


        }

    }
    }