using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TestCombo : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void ButtonShow_Click(object sender, EventArgs e)
    {
        //Show ModalPopup               

        mpeThePopup.Show();
    }
    protected void ButtonClose_Click(object sender, EventArgs e)
    {
        //Hide ModalPopup

        mpeThePopup.Hide();
    }
    /// <summary>
    /// Set the Width of the CheckBoxList
    /// </summary>
    //public int WidthCheckListBox
    //{
    //    set
    //    {
    //        chkList.Width = value;
    //        pnlChkValues.Width = value + 20;
    //    }
    //}
    ///// <summary>
    ///// Set the Width of the Combo
    ///// </summary>
    //public int Width
    //{
    //    set { txtCombo.Width = value; }
    //    get { return (Int32)txtCombo.Width.Value; }
    //}
    //public bool Enabled
    //{
    //    set { txtCombo.Enabled = value; }
    //}
    ///// <summary>
    ///// Set the CheckBoxList font Size
    ///// </summary>
    //public FontUnit fontSizeCheckBoxList
    //{
    //    set { chkList.Font.Size = value; }
    //    get { return chkList.Font.Size; }
    //}
    ///// <summary>
    ///// Set the ComboBox font Size
    ///// </summary>
    //public FontUnit fontSizeTextBox
    //{
    //    set { txtCombo.Font.Size = value; }
    //}



    ///// <summary>
    ///// Add Items to the CheckBoxList.
    ///// </summary>
    ///// <param name="array">ArrayList to be added to the CheckBoxList</param>
    //public void AddItems(ArrayList array)
    //{
    //    for (int i = 0; i < array.Count; i++)
    //    {
    //        chkList.Items.Add(array[i].ToString());
    //    }
    //}


    ///// <summary>
    ///// Add Items to the CheckBoxList
    ///// </summary>
    ///// <param name="dr"></param>
    ///// <param name="nombreCampoTexto">Field Name of the OdbcDataReader to Show in the CheckBoxList</param>
    ///// <param name="nombreCampoValor">Value Field of the OdbcDataReader to be added to each Field Name (it can be the same string of the textField)</param>
    //public void AddItems(OdbcDataReader dr, string textField, string valueField)
    //{
    //    ClearAll();
    //    int i = 0;
    //    while (dr.Read())
    //    {
    //        chkList.Items.Add(dr[textField].ToString());
    //        chkList.Items[i].Value = i.ToString();
    //        i++;
    //    }
    //}


    ///// <summary>
    ///// Uncheck of the Items of the CheckBox
    ///// </summary>
    //public void unselectAllItems()
    //{
    //    for (int i = 0; i < chkList.Items.Count; i++)
    //    {
    //        chkList.Items[i].Selected = false;
    //    }
    //}

    ///// <summary>
    ///// Delete all the Items of the CheckBox;
    ///// </summary>
    //public void ClearAll()
    //{
    //    txtCombo.Text = "";
    //    chkList.Items.Clear();
    //}

    ///// <summary>
    ///// Get or Set the Text shown in the Combo
    ///// </summary>
    //public string Text
    //{
    //    get { return hidVal.Value; }
    //    set { txtCombo.Text = value; }
    //}
}