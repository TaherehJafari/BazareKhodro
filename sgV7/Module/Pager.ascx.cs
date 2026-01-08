using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class Module_Pager : System.Web.UI.UserControl
{
    public event CustomDelegateClass.PageChangedEventHandler PageChanged;

    private int _currentPageNumber;
    public int CurrentPageNumber
    {
        get { return _currentPageNumber; }
        set { _currentPageNumber = value; }
    }

    private int _totalPages;
    public int TotalPages
    {
        get { return _totalPages; }
        set { _totalPages = value; }
    }

    private int _currentPageSize;
    public int CurrentPageSize
    {
        get { return _currentPageSize; }
        set { _currentPageSize = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
       if (!Page.IsPostBack)
      {
            for (int count = 1; count <= this.TotalPages; ++count)            
                ddlPageNumber.Items.Add(count.ToString());

            if (ddlPageNumber.Items.Count > 0)
                ddlPageNumber.Items[0].Selected = true;

            lblShowRecords.Text = string.Format(" {0} ", this.TotalPages.ToString());
       }
    }

    public void BindPaging(int Total)
    {
        ddlPageNumber.Items.Clear();
        for (int count = 1; count <= Total; ++count)
            ddlPageNumber.Items.Add(count.ToString());

        if (ddlPageNumber.Items.Count > 0)
            ddlPageNumber.Items[0].Selected = true;

        lblShowRecords.Text = string.Format(" {0} ", Total.ToString());
    }
    public void BindPaging2(int Total, int selectItem)
    {
        {
            ddlPageNumber.Items.Clear();
            for (int count = 1; count <= Total; ++count)

                ddlPageNumber.Items.Add(count.ToString());

            if (ddlPageNumber.Items.Count > 0)
                ddlPageNumber.Items[selectItem].Selected = true;

            lblShowRecords.Text = string.Format(" {0} ", Total.ToString());
        }
    }

    protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        CustomPageChangeArgs args = new CustomPageChangeArgs();
        args.CurrentPageSize = Convert.ToInt32(this.ddlPageSize.SelectedItem.Value);
        args.CurrentPageNumber = 1;
        args.TotalPages = Convert.ToInt32(this.lblShowRecords.Text);
        Pager_PageChanged(this, args);

        ddlPageNumber.Items.Clear();
        for (int count = 1; count <= this.TotalPages; ++count)
            ddlPageNumber.Items.Add(count.ToString());
        ddlPageNumber.Items[0].Selected = true;
        lblShowRecords.Text = string.Format(" {0} ", this.TotalPages.ToString());
    }

    void Pager_PageChanged(object sender, CustomPageChangeArgs e)
    {
        PageChanged(this, e);
        //throw new Exception("The method or operation is not implemented.");
    }

    public void ddlPageNumber_SelectedIndexChanged(object sender, EventArgs e)
    {
        CustomPageChangeArgs args = new CustomPageChangeArgs();
        args.CurrentPageSize = Convert.ToInt32(this.ddlPageSize.SelectedItem.Value);
        args.CurrentPageNumber = Convert.ToInt32(this.ddlPageNumber.SelectedItem.Text);
        args.TotalPages = Convert.ToInt32(this.lblShowRecords.Text);
        Pager_PageChanged(this, args);

        lblShowRecords.Text = string.Format(" {0} ", args.TotalPages.ToString());
    }
}
