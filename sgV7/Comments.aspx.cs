using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Portal;

public partial class Comments : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        
    }
    protected void Page_Init(object sender, EventArgs e)
    {
                    DataTable Dt_Product = null;

        //  ----------------------------comment------------------
        if (Function.GetNullString(Request.QueryString["CommentStatusId"]) == "3" || Function.GetNullString(Request.QueryString["CommentStatusId"]) == "2")
        {
            Boolean? IsShow = true;
            if (Function.GetNullString(Request.QueryString["CommentStatusId"]) == "2")//نظر سنجی یدون تائید فعال باشد
                IsShow = null;
            Module_Comments Comments = (Module_Comments)Page.LoadControl("~/Module/Comments.ascx");
            Comments.TableId =Int32.Parse(Request.QueryString["TableIdForComment"]);
            Comments.TypeTable = (Int16)Portal.EnumHelper.EnumTableType.CounselingCenters;
            Int32? UserId = null;
            if (Session["UserId"] != null)
            {
                string[] info = HttpContext.Current.Session["UserId"].ToString().Split('~');
                UserId = Int32.Parse(info[0]);
            }
            Comments.UserId = (UserId != null )? (Int32)UserId : 0;
            Comments.AdminId = Session["Admin"] != null ? Int32.Parse(Session["Admin"].ToString()) : 0;
            Comments.IsShow = IsShow;
          //  Comments.IsShowDescription = true;برای سیستم مشاوره باید فعال باشد تا وارد کردن نام وایمیل اجباری نباشد 
            plcComment.Controls.Add(Comments);

        }



    }

}