using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RandomURL
/// </summary>
public class RandomURL
{
    private static object updateStatusLock = new object();
    public RandomURL()
	{
	}
    private static List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
    private static List<char> characters = new List<char>()
    {'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n',
    'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', 'A', 'B',
    'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P',
    'Q', 'R', 'S',  'T', 'U', 'V', 'W', 'X', 'Y', 'Z', '-', '_'};

    public static string GetURL()
    {
        string URL = "";
        Random rand = new Random();
        // run the loop till I get a string of 10 characters  
        for (int i = 0; i < 8; i++)
        {
            // Get random numbers, to get either a character or a number...  
            int random = rand.Next(0, 3);
            if (random == 1)
            {
                // use a number  
                random = rand.Next(0, numbers.Count);
                URL += numbers[random].ToString();
            }
            else
            {
                random = rand.Next(0, characters.Count);
                URL += characters[random].ToString();
            }
        }
        return URL;
    }

    public static DataRow GetUrlString(string ShortUrl)
    {
        lock (updateStatusLock)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "[RandomUrls_GetUrlString]";
            #region Command Parameters
            cmd.Parameters.AddWithValue("ShortUrl", ShortUrl);
            
            #endregion
            DataTable DtData = Function.ExecuteSP(cmd);

            if (DtData != null)
            {
                if (DtData.Rows.Count > 0)
                    return DtData.Rows[0];
                else
                    return null;
            }
            else return null;
        }
    }
}