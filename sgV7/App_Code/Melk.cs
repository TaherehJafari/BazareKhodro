using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class Melk
    {
         private static object updateStatusLock = new object();

         public static DataTable SelectTypeRow(int Id)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Amlak.Melk_SelectTypeRow";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Id", Id);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }
         public static int GetSpecialListCount(params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Amlak.Melk_SpecialListCount";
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
         public static DataTable SelectSpecialList(int? Start, int? End, params object[] Parameters)
         {
             lock (updateStatusLock)
             {
                 SqlCommand cmd = new SqlCommand();
                 cmd.CommandText = "Amlak.Melk_SelectSpecialList";
                 #region Command Parameters
                 cmd.Parameters.AddWithValue("Start", Start);
                 cmd.Parameters.AddWithValue("End", End);
                 Function.SetCommandParameters(ref cmd, Parameters);
                 return Function.ExecuteSP(cmd);
                 #endregion
             }
         }

		public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

        public static int GetCount(int? ProvinceId_fk,
       int? ProvinceIdCity_fk,
       int? MelkTypeId_fk,
       int? AssignmentTypeId_fk,
       int? Region,
       decimal? LowPrice,
       decimal? highPrice,
         int? Area,
       int? UnitPrice,
string FacilitiesId_fk)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_ListMasterCount";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProvinceId_fk", ProvinceId_fk);
                cmd.Parameters.AddWithValue("ProvinceIdCity_fk", ProvinceIdCity_fk);
                cmd.Parameters.AddWithValue("MelkTypeId_fk", MelkTypeId_fk);
                cmd.Parameters.AddWithValue("AssignmentTypeId_fk", AssignmentTypeId_fk);
                cmd.Parameters.AddWithValue("Region", Region);
                cmd.Parameters.AddWithValue("LowPrice", LowPrice);
                cmd.Parameters.AddWithValue("highPrice", highPrice);
                cmd.Parameters.AddWithValue("Area", Area);
                cmd.Parameters.AddWithValue("UnitPrice", UnitPrice);
                cmd.Parameters.AddWithValue("FacilitiesId_fk", FacilitiesId_fk);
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

       



        public static DataTable SelectAllMaster(int? ProvinceId_fk ,
		int? ProvinceIdCity_fk ,
		int? MelkTypeId_fk ,
		int? AssignmentTypeId_fk ,
		int? Region ,
		decimal? LowPrice,
		decimal? highPrice, 
          int?  Area ,
		int? UnitPrice ,
 string FacilitiesId_fk ,
	int? Start ,
	int? End )
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_ListMaster";
                #region Command Parameters
                cmd.Parameters.AddWithValue("ProvinceId_fk", ProvinceId_fk);
                cmd.Parameters.AddWithValue("ProvinceIdCity_fk", ProvinceIdCity_fk);
                cmd.Parameters.AddWithValue("MelkTypeId_fk", MelkTypeId_fk);
                cmd.Parameters.AddWithValue("AssignmentTypeId_fk", AssignmentTypeId_fk);
                cmd.Parameters.AddWithValue("Region", Region);
                cmd.Parameters.AddWithValue("LowPrice", LowPrice);
                cmd.Parameters.AddWithValue("highPrice", highPrice);
                cmd.Parameters.AddWithValue("Area", Area);
                cmd.Parameters.AddWithValue("UnitPrice", UnitPrice);
                cmd.Parameters.AddWithValue("FacilitiesId_fk", FacilitiesId_fk);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }



		public static int GetCount(params object[] Parameters)
         {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_Count";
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
		public static DataSet SelectRow(int Id)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSPSet(cmd);
                #endregion
            }
        }
        public static DataRow UpdateShow(int status,int Id,Boolean IsSpecial)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkShowStatus_Update1";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Status", status);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("IsSpecial", IsSpecial);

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
      //  public static DataRow InsertRow(int? ProvinceId_fk, int Region, string Address, int? PositionId_fk, int? MelkTypeId_fk, int? MelkUseId_fk, DateTime CreateDate, string AssignmentTypeId_fk, decimal Area,decimal Meter,int? Infrastructure, int? Density, decimal Length, int? Crossing, decimal CommercialAreas, decimal Corrective, int? ViewId_fk, int? StatusDocumentId_fk, string StatusResidenceId_fk, int? AgeId_fk, int? FloorsId_fk, int? NumberFloorsId_fk, int? NumberUnitsId_fk, int? NumberBedroomId_fk, decimal TerraceArea, int? FlooringId_fk, int? KitchenServiceId_fk, int? WcServiceId_fk, int? TellId_fk,double? AllPrice, double? PriceOnemeter, double? Pricemortgage, double? PriceRent, double? PriceLoan, string Description, string OtherFacilities, string FacilitiesId_fk,int? UnitAllPrice, int? UnitPrice, int? UnitPricemortgage, int? UnitPriceRent, int? UnitPriceLoan, string OtherAllFacilities,int Userid,int show, params object[] Parameters)

        public static DataRow InsertRow(int? ProvinceId_fk, int Region, string Address, int? PositionId_fk, int? MelkTypeId_fk, int? MelkUseId_fk, DateTime CreateDate, string AssignmentTypeId_fk, decimal Area,decimal Meter,int? Infrastructure, int? Density, decimal Length, int? Crossing, decimal CommercialAreas, decimal Corrective, int? ViewId_fk, int? StatusDocumentId_fk, string StatusResidenceId_fk, int? AgeId_fk, int? FloorsId_fk, int? NumberFloorsId_fk, int? NumberUnitsId_fk, int? NumberBedroomId_fk, decimal TerraceArea, int? FlooringId_fk, int? KitchenServiceId_fk, int? WcServiceId_fk, int? TellId_fk,double? AllPrice, double? PriceOnemeter, double? Pricemortgage, double? PriceRent, double? PriceLoan, string Description, string OtherFacilities, string FacilitiesId_fk,int? UnitAllPrice, int? UnitPrice, int? UnitPricemortgage, int? UnitPriceRent, int? UnitPriceLoan, string OtherAllFacilities,int Userid,int show,string Name,string Family,string Email,string Tell,string Mobile, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_Save1";//ba sabtenam Melk_Save bod
                #region Command Parameters
					cmd.Parameters.AddWithValue("ProvinceId_fk",ProvinceId_fk);
                    cmd.Parameters.AddWithValue("Region", Region);
                    cmd.Parameters.AddWithValue("Address", Address);
					cmd.Parameters.AddWithValue("PositionId_fk",PositionId_fk);
					cmd.Parameters.AddWithValue("MelkTypeId_fk",MelkTypeId_fk);
					cmd.Parameters.AddWithValue("MelkUseId_fk",MelkUseId_fk);
					cmd.Parameters.AddWithValue("CreateDate",CreateDate);
                //-----------------
                    cmd.Parameters.AddWithValue("AssignmentTypeId_fk", AssignmentTypeId_fk);
                    cmd.Parameters.AddWithValue("Area", Area);
                    cmd.Parameters.AddWithValue("Meter", Meter);
                    cmd.Parameters.AddWithValue("Infrastructure", Infrastructure);
                    cmd.Parameters.AddWithValue("Density", Density);
                    cmd.Parameters.AddWithValue("Length", Length);
                    cmd.Parameters.AddWithValue("Crossing", Crossing);
                    cmd.Parameters.AddWithValue("CommercialAreas", CommercialAreas);
                    cmd.Parameters.AddWithValue("Corrective", Corrective);
                    cmd.Parameters.AddWithValue("ViewId_fk", ViewId_fk);
                    cmd.Parameters.AddWithValue("StatusDocumentId_fk", StatusDocumentId_fk);
                    cmd.Parameters.AddWithValue("StatusResidenceId_fk", StatusResidenceId_fk);
                    cmd.Parameters.AddWithValue("AgeId_fk", AgeId_fk);
                    cmd.Parameters.AddWithValue("FloorsId_fk", FloorsId_fk);
                    cmd.Parameters.AddWithValue("NumberFloorsId_fk", NumberFloorsId_fk);
                    cmd.Parameters.AddWithValue("NumberUnitsId_fk", NumberUnitsId_fk);
                    cmd.Parameters.AddWithValue("NumberBedroomId_fk", NumberBedroomId_fk);
                    cmd.Parameters.AddWithValue("TerraceArea", TerraceArea);
                    cmd.Parameters.AddWithValue("FlooringId_fk", FlooringId_fk);
                    cmd.Parameters.AddWithValue("KitchenServiceId_fk", KitchenServiceId_fk);
                    cmd.Parameters.AddWithValue("WcServiceId_fk", WcServiceId_fk);
                    cmd.Parameters.AddWithValue("TellId_fk", TellId_fk);

                    cmd.Parameters.AddWithValue("PriceAll", AllPrice);
                    cmd.Parameters.AddWithValue("PriceOnemeter", PriceOnemeter);
                    cmd.Parameters.AddWithValue("Pricemortgage", Pricemortgage);
                    cmd.Parameters.AddWithValue("PriceRent", PriceRent);
                    cmd.Parameters.AddWithValue("PriceLoan", PriceLoan);
                    cmd.Parameters.AddWithValue("Description", Description);
                    cmd.Parameters.AddWithValue("OtherFacilities", OtherFacilities);
                    cmd.Parameters.AddWithValue("Experience", FacilitiesId_fk);

                    cmd.Parameters.AddWithValue("UnitPriceAll", UnitAllPrice);
                    cmd.Parameters.AddWithValue("UnitPrice", UnitPrice);
                    cmd.Parameters.AddWithValue("UnitPricemortgage", UnitPricemortgage);
                    cmd.Parameters.AddWithValue("UnitPriceRent", UnitPriceRent);
                    cmd.Parameters.AddWithValue("UnitPriceLoan", UnitPriceLoan);
                    cmd.Parameters.AddWithValue("OtherAllFacilities", OtherAllFacilities);
                    cmd.Parameters.AddWithValue("Userid", Userid);
                    cmd.Parameters.AddWithValue("Show", show);
                   // cmd.Parameters.AddWithValue("RequestType", RequestType);

                    
                    cmd.Parameters.AddWithValue("Name", Name);
                    cmd.Parameters.AddWithValue("Family", Family);
                    cmd.Parameters.AddWithValue("Email", Email);
                    cmd.Parameters.AddWithValue("Tell", Tell);
                    cmd.Parameters.AddWithValue("Mobile", Mobile);
                    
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

      public static DataRow DeleteRow(int Id, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_Delete";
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
public static DataTable SelectAllRequest(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_MelkRequest_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


		public static int GetCountRequest(params object[] Parameters)
         {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_MelkRequest_Count";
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

        public static DataTable SelectAmlakNews(string Type,int? Start,int? End)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.Melk_ListNews";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Type", Type);
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);

                return Function.ExecuteSP(cmd);
                #endregion
            }
        }

    }


}