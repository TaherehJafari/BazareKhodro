using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;
using System.Configuration;

namespace Portal
{
    public class Menu
    {
         private static object updateStatusLock = new object();
               
       
         public static DataTable SelectAll(Int16? PositionId, string Title, int CreatBy, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("PositionId", PositionId);
                cmd.Parameters.AddWithValue("Title", Title);
                cmd.Parameters.AddWithValue("CreatBy", CreatBy);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

         public static DataTable SelectAllClient(int? IdParent, Int16? PositionId, bool? ShowIndex)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_ListClient";
                #region Command Parameters
                cmd.Parameters.AddWithValue("IdParent", IdParent);
                cmd.Parameters.AddWithValue("PositionId", PositionId);
                cmd.Parameters.AddWithValue("ShowIndex", ShowIndex);


                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


         public static DataTable SelectAllClient(int Id)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Menu_ListChield";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Id", Id);

                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }

		public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_Count";
                #region Command Parameters
                Function.SetCommandParameters(ref cmd, Parameters);
                #endregion
               DataTable DtData = Function.ExecuteSP(cmd);
                if (DtData != null)
                {
                    if (DtData.Rows.Count > 0)
                        return Convert.ToInt32(DtData.Rows[0]["Count"]);
                    else
                        return 0;
                }
                else
                    return 0;
            }
        }


		public static DataTable SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectParent(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_SelectParent";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataTable SelectChild(int Idparent,bool? IsShow)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_GetListChild";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Idparent", Idparent);
                cmd.Parameters.AddWithValue("IsShow", IsShow);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


        public static DataTable SelectKeyword(string Url)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_SelectKeyword";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Url", Url);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static DataRow UpdateRow(int Id, Int16 Type, Int16 PositionId)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_UpdateRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("PositionId", PositionId);

          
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


        public static DataRow InsertRow(int? IdParent, string Title, string Description, short PositionId, bool IsShow, string Image, string PageId, string Keyword, 
            string descriptionMeta, int CreatBy, Int16 Type, bool NewTab, bool ShowIndex, bool Access, int? Id, string Sumery, bool chOpenIframe, int MenuType,bool ShowSubMenu)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("IdParent",IdParent);
					cmd.Parameters.AddWithValue("Title",Title);
					cmd.Parameters.AddWithValue("Description",Description);
					cmd.Parameters.AddWithValue("PositionId",PositionId);
					cmd.Parameters.AddWithValue("IsShow",IsShow);
					cmd.Parameters.AddWithValue("Image",Image);
					cmd.Parameters.AddWithValue("PageId",PageId);
					cmd.Parameters.AddWithValue("Keyword",Keyword);
                    cmd.Parameters.AddWithValue("MetaDescription", descriptionMeta);
					cmd.Parameters.AddWithValue("CreatBy",CreatBy);
                    cmd.Parameters.AddWithValue("Type", Type);
                    cmd.Parameters.AddWithValue("NewTab", NewTab);
                    cmd.Parameters.AddWithValue("ShowIndex", ShowIndex);
                    cmd.Parameters.AddWithValue("Access", Access);
                    cmd.Parameters.AddWithValue("Sumery", Sumery);
                    cmd.Parameters.AddWithValue("Id", Id);
                    cmd.Parameters.AddWithValue("OpenIframe", chOpenIframe);
                    cmd.Parameters.AddWithValue("MenuType", MenuType);
                    cmd.Parameters.AddWithValue("ShowSubMenu", ShowSubMenu);
                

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

public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Menu_Delete";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                Function.SetCommandParameters(ref cmd, Parameters);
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

public static DataTable SelectRowTitle(string Title)
{
    lock (updateStatusLock)
    {
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = "Menu_SelectRowTitle";
        #region Command Parameters
        cmd.Parameters.AddWithValue("Title", Title);
        return Function.ExecuteSP(cmd);
        #endregion
    }
}

    }
}