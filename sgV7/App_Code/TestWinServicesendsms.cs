using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for TestWinServicesendsms
/// </summary>
public class TestWinServicesendsms
{
    public static DataSet SelectAll(string Connection)
    {
        SqlConnection cnn;
        DataSet DS = new DataSet();

        cnn = new SqlConnection(ConfigurationManager.ConnectionStrings[Connection].ToString());
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandTimeout = 120;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Shop.ProductAvailableInfo_select";
            //cmd.Parameters.AddWithValue("IdParent", IdParent);
            cmd.Connection = cnn;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cnn.Open();
            da.Fill(DS);
            cmd.Dispose();
            cnn.Close();
        }
        catch (Exception ex)
        {
        }
        return DS;
    }


    public static DataTable PublicSelectAllValue(int? Start, int? End, string Connection, params object[] Parameters)
    {
        SqlConnection cnn;
        DataTable DS = new DataTable();

        cnn = new SqlConnection(ConfigurationManager.ConnectionStrings[Connection].ToString());
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandTimeout = 120;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Public_ListValue";
            cmd.Parameters.AddWithValue("Start", Start);
            cmd.Parameters.AddWithValue("End", End);

            cmd.Connection = cnn;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cnn.Open();
            da.Fill(DS);
            cmd.Dispose();
            cnn.Close();
        }
        catch (Exception ex)
        {
        }
        return DS;

    }

    public static void UpdateRow(string Connection, string SendXml)
    {
        SqlConnection cnn;
        DataTable DS = new DataTable();

        cnn = new SqlConnection(ConfigurationManager.ConnectionStrings[Connection].ToString());
        try
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandTimeout = 120;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Shop.ProductAvailableInfo_Update";
            cmd.Parameters.AddWithValue("SendXml", SendXml);

            cmd.Connection = cnn;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cnn.Open();
            da.Fill(DS);
            cmd.Dispose();
            cnn.Close();
        }
        catch (Exception ex)
        {
        }
    }

}