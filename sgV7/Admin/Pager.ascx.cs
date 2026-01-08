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

public partial class Pager : System.Web.UI.UserControl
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


    private int _newPageSize;
    public int NewPageSize
    {
        get { return _newPageSize==0?0 : _newPageSize;  }
        //get { return _newPageSize ; }

        set { _newPageSize = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
       if (!IsPostBack)
      {
          ddlPageNumber.Items.Clear(); 
           for (int count = 1; count <= this.TotalPages; ++count)
            
                ddlPageNumber.Items.Add(count.ToString());

            if(ddlPageNumber.Items.Count>0)
            ddlPageNumber.Items[0].Selected = true;

            lblShowRecords.Text = string.Format(" {0} ", this.TotalPages.ToString());
            string Type = ConfigurationManager.AppSettings["Type"].ToString();
            if (Type == "4" && (NewPageSize == 1))
            {
                ddlPageSize.Items[2].Selected = false;
                ddlPageSize.Items[7].Selected = true;
            }
            else
            {
                ddlPageSize.ClearSelection();
                
                if (NewPageSize > 0)
                //{
                    ////int i = 0;
                    ////for (i = 0; i < ddlPageSize.Items.Count - 1; i++)
                    ////{
                    ////    if (ddlPageSize.Items[i].Text == NewPageSize.ToString())
                    ////        break;
                    ////}
                    //ddlPageSize.Items[0].Selected = true;
                //}
                //else
                    ddlPageSize.Items[NewPageSize].Selected = true;
                else
                    ddlPageSize.Items[2].Selected = true;//پیش فرض روی 10 است 
            }
       }
    }

    public   void BindPaging(int Total)
    {
        {
            if ((ddlPageNumber.Items.Count == 0)||(ddlPageNumber.Items.Count != Total))
            {
                ddlPageNumber.Items.Clear();
                for (int count = 1; count <= Total; ++count)

                    ddlPageNumber.Items.Add(count.ToString());

                // if (ddlPageNumber.Items.Count > 0)
                // ddlPageNumber.Items[0].Selected = true;
            }
            string ddd = this.CurrentPageNumber.ToString();
            lblShowRecords.Text = string.Format(" {0} ", Total.ToString());
        }
    }
    public void BindPaging2(int Total,int index)
    {
        try
        {

            int i = 0;
            if (index - 1 == -1)
                i = index;
            else
                i = index - 1;

            {
                ddlPageNumber.Items.Clear();
                for (int count = 1; count <= Total; ++count)

                    ddlPageNumber.Items.Add(count.ToString());

                if (ddlPageNumber.Items.Count > 0)
                    ddlPageNumber.Items[i].Selected = true;

                lblShowRecords.Text = string.Format(" {0} ", Total.ToString());
            }
        }
        catch { }
    }
    public void BindPaging3(int Total, int index)
    {
        int i = 0;
        if (index - 1 == -1)
            i = index;
        else
            i = index - 1;

        {
            ddlPageNumber.Items.Clear();
            for (int count = 1; count <= Total; ++count)

                ddlPageNumber.Items.Add(count.ToString());

            if (ddlPageNumber.Items.Count > 0)
                ddlPageNumber.Items[i].Selected = true;

            lblShowRecords.Text = string.Format(" {0} ", Total.ToString());
        }
    }
    public void BindPaging4(int Total, int index)
    {
        int i = 0;
        if (index - 1 == -1)
            i = index;
        else
            i = index - 1;

        {
            ddlPageNumber.Items.Clear();
            for (int count = 1; count <= Total; ++count)

                ddlPageNumber.Items.Add(count.ToString());

            if (ddlPageNumber.Items.Count > 0)
                ddlPageNumber.Items[i].Selected = true;

            lblShowRecords.Text = string.Format(" {0} ", Total.ToString());
        }
    }
    public void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        CustomPageChangeArgs args = new CustomPageChangeArgs();
        args.CurrentPageSize = Convert.ToInt32(this.ddlPageSize.SelectedItem.Value);
        args.CurrentPageNumber = 1;
        args.TotalPages = Convert.ToInt32(this.lblShowRecords.Text);
        Pager_PageChanged(this, args);

        ddlPageNumber.Items.Clear();
        for (int count = 1; count <= this.TotalPages; ++count)
            ddlPageNumber.Items.Add(count.ToString());
       // ddlPageNumber.Items[0].Selected = true;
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
       // ddlPageNumber.SelectedIndex = ddlPageNumber.SelectedIndex;
        lblShowRecords.Text = string.Format(" {0} ", args.TotalPages.ToString());
    }
}
