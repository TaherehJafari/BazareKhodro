using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Portal;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class Module_Comments : System.Web.UI.UserControl
{
    protected void Page_Init(object sender, EventArgs e)
    {
        if (IsShowDescription != null && (bool)IsShowDescription)
            divmessage.Visible = true;

        BindRepeater();
    }

    protected void Page_Load(object sender, EventArgs e)
    { }
    protected void BindRepeater()
    {
        int fff = UserId;
        DataTable dt = Comment.SelectAllClient(new object[] { "ParentId", null, "TableId", TableId, "TypeTable", TypeTable, "IsShow", IsShow });
        if (dt != null && dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                {
                    if (Function.GetNotNullBooleanValue(row.ItemArray[11]) == true && ((UserId != 0 && Function.GetNotNullIntegerValue(row.ItemArray[10]) != UserId) || (UserId == 0)))
                    {
                        row.Delete();
                    }
                }
            }
            dt.AcceptChanges();
            if (dt != null && dt.Rows.Count > 0)
            {
                // dt.Rows.Cast<DataRow>().Where( r =>Function.GetNotNullBooleanValue(r.ItemArray[11]) == true && ((UserId!=0 && Function.GetNotNullIntegerValue(r.ItemArray[10])!=UserId))||(UserId==0)).ToList().ForEach(r => r.Delete());
                lblTitle.Text = " نظرات کاربران در رابطه با " + dt.Rows[0]["Title"].ToString();
                RepeaterMaseter.DataSource = dt;
            }
            else
            {
                lblTitle.Text = " نظرات کاربران در رابطه با " + Request.QueryString["Name"];
                RepeaterMaseter.DataSource = null;
            }
        }
        else
        {
            lblTitle.Text = " نظرات کاربران در رابطه با " + Request.QueryString["Name"];
            RepeaterMaseter.DataSource = null;
        }
        RepeaterMaseter.DataBind();
    }
    protected void RepeaterMaseter_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            Label lblAdminId = (Label)e.Item.FindControl("lblAdminId");
            if (lblAdminId.Text.Length > 0)
            {
                HtmlGenericControl divHeader = (HtmlGenericControl)e.Item.FindControl("divHeader");
                divHeader.Style.Add("background", "rgba(0, 0, 0, 0.09)");
                HtmlGenericControl divBody = (HtmlGenericControl)e.Item.FindControl("divBody");
                divBody.Style.Add("background", "#f2f2f2");
            }


            Label lblId = (Label)e.Item.FindControl("lblId");
            Repeater RepeaterSlave = (Repeater)e.Item.FindControl("RepeaterSlave");
            RepeaterSlave.DataSource = Comment.SelectAllClient(new object[] { "ParentId", lblId.Text, "IsShow", IsShow });
            RepeaterSlave.DataBind();
            PlaceHolder plcLike = (PlaceHolder)e.Item.FindControl("plcLike");
            Module_Like like = (Module_Like)Page.LoadControl("~/Module/Like.ascx");
            Label tb = (Label)like.FindControl("lblDown");
            like.TableId = Int32.Parse(lblId.Text);
            like.TableType = (Int16)Portal.EnumHelper.EnumTableType.Comments;
            if (e.Item.ItemIndex == 0)
                like.CheckAddscript = true;
            else
                like.CheckAddscript = false;
            like.DataBind();
            plcLike.Controls.Add(like);




        }
    }

    public int TableId { get; set; }
    public int TypeTable { get; set; }

    public int UserId { get; set; }
    public int AdminId { get; set; }
    public bool? IsShow { get; set; }
    public bool? IsShowDescription { get; set; }

    protected void RepeaterSlave_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {

            Label lblAdminId = (Label)e.Item.FindControl("lblAdminId");
            if (lblAdminId.Text.Length > 0)
            {
                HtmlGenericControl divHeader = (HtmlGenericControl)e.Item.FindControl("divHeader");
                divHeader.Style.Add("background", "rgba(0, 0, 0, 0.09)");
                HtmlGenericControl divBody = (HtmlGenericControl)e.Item.FindControl("divBody");
                divBody.Style.Add("background", "#f2f2f2");
            }





            Label lblId = (Label)e.Item.FindControl("lblId");
            PlaceHolder plcLike = (PlaceHolder)e.Item.FindControl("plcLike");
            Module_Like like = (Module_Like)Page.LoadControl("~/Module/Like.ascx");
            like.TableId = Int32.Parse(lblId.Text);
            like.TableType = (Int16)Portal.EnumHelper.EnumTableType.Comments;
            if (e.Item.ItemIndex == 0)
                like.CheckAddscript = true;
            else
                like.CheckAddscript = false;
            like.DataBind();
            plcLike.Controls.Add(like);





        }
    }
}