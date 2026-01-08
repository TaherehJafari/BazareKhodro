using ConnLibrary;
using Portal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_Concert_AddUserInGroup : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
            return;

        }
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != null)
            {
                if (Request.QueryString["Id"] != "0")
                {
                    divchActive.Visible = true;
                    BindData();

                }
                else
                    divchActive.Visible = false;
                
            }
            else
                Response.Redirect("UserCategoryManage.aspx");
            lblTitle.Text = " ثبت کد ملی کاربران در " + Request.QueryString["Title"].ToString();
        }
    }


    public void BindData()
    {

        DataTable dt = UserGroups.UserInGroupSelectRow(Convert.ToInt32(Request.QueryString["Id"]));
        txtNationCode.Text = dt.Rows[0]["NationCode"].ToString();
        chActive.Checked = bool.Parse(dt.Rows[0]["IsActive"].ToString());
    }

    private ImageCodecInfo GetEncoder(ImageFormat format)
    {
        ImageCodecInfo[] codecs = ImageCodecInfo.GetImageDecoders();

        foreach (ImageCodecInfo codec in codecs)
        {
            if (codec.FormatID == format.Guid)
            {
                return codec;
            }
        }
        return null;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["Id"] == "0")
        {
            List<UserInGroup> UserInGroupList = new List<UserInGroup>();

            string[] lines = txtNationCode.Text.Split
            (
                   new string[] { Environment.NewLine },
                    StringSplitOptions.RemoveEmptyEntries
            );
            lines = lines.ToList().Distinct().ToArray();
            StringBuilder UserInGroups = new StringBuilder();
            UserInGroups.Append("<root>");
            for (int i = 0; i < lines.Count(); i++)
            {
                UserInGroups.Append("<Item><NationCode>" + lines[i] + "</NationCode>" + "<UserGroupId>" + Convert.ToInt32(Request.QueryString["IdParent"]) + "</UserGroupId>" + "<IsActive>1</IsActive></Item>");


                UserInGroupList.Add(new UserInGroup()
                {
                    Id = i + 1,
                    NationCode = lines[i],
                    UserGroupId = Convert.ToInt32(Request.QueryString["IdParent"]),
                    IsActive = true
                });


            }
           

           


            UserInGroups.Append("</root>");
            DataRow Dr_Save = UserGroups.UserInGroup_Insert(new object[] { "Data", UserInGroups.ToString()  });
            if (Dr_Save != null)
            {
                if (Convert.ToBoolean(Dr_Save[0]))
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ثبت رکورد با موفقیت انجام شد"), true);
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
            }
            //DBConnectionManager connManager = new DBConnectionManager();


            //bool result = connManager.Connection.ExecuteSqlBulkCopyGeneral("Concert.UserInGroups", UserInGroupList);
            //if (result)
            //{
            //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit('{0}')", "ثبت رکورد با موفقیت انجام شد"), true);
            //}
        }
        else
        {
            try
            {
                DataRow Dr_Save = UserGroups.InsertRow_User(txtNationCode.Text, Convert.ToInt32(Request.QueryString["IdParent"]), chActive.Checked, new object[] { "Id", (Request.QueryString["Id"] == "0" ? null : Request.QueryString["Id"]) });
                if (Dr_Save != null)
                {
                    if (Convert.ToBoolean(Dr_Save[0]))
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "SuccessSubmit", string.Format("SuccessSubmit()"), true);
                    else
                        ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", Dr_Save[1].ToString()), true);
                }
                else
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "fail", string.Format("fail('{0}')", "  ثبت رکورد با مشکل مواجه شده است"), true);

                return;
            }
        }
    }


    }