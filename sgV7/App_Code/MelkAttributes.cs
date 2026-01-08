using System;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel;

namespace Portal
{
    public class MelkAttributes
    {
         private static object updateStatusLock = new object();
		public static DataTable SelectAll(int? Start, int? End, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkAttributes_List";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Start", Start);
                cmd.Parameters.AddWithValue("End", End);
                Function.SetCommandParameters(ref cmd, Parameters);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


		public static int GetCount(params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkAttributes_Count";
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
                cmd.CommandText = "Amlak.MelkAttributes_SelectRow";
                #region Command Parameters
                cmd.Parameters.AddWithValue("Id", Id);
                return Function.ExecuteSP(cmd);
                #endregion
            }
        }


 public static DataRow InsertRow(int MelkId_fk,int? AssignmentTypeId_fk,string Area,int? Infrastructure,int? Density,string Length,string Crossing,string CommercialAreas,string Corrective,int? ViewId_fk,int? StatusDocumentId_fk,int? StatusResidenceId_fk,int? AgeId_fk,int? FloorsId_fk,int? NumberFloorsId_fk,int? NumberUnitsId_fk,int? NumberBedroomId_fk,string TerraceArea,int? FlooringId_fk,int? KitchenServiceId_fk,int? WcServiceId_fk,int? TellId_fk,double? PriceOnemeter,double? Pricemortgage,double? PriceRent,double? PriceLoan,string Description,string OtherFacilities,int? FacilitiesId_fk,int? LicenseId_fk,int? UnitPrice,int? UnitPricemortgage,int? UnitPriceRent,int? UnitPriceLoan, params object[] Parameters)
        {
            lock (updateStatusLock)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "Amlak.MelkAttributes_Save";
                #region Command Parameters
					cmd.Parameters.AddWithValue("MelkId_fk",MelkId_fk);
					cmd.Parameters.AddWithValue("AssignmentTypeId_fk",AssignmentTypeId_fk);
					cmd.Parameters.AddWithValue("Area",Area);
					cmd.Parameters.AddWithValue("Infrastructure",Infrastructure);
					cmd.Parameters.AddWithValue("Density",Density);
					cmd.Parameters.AddWithValue("Length",Length);
					cmd.Parameters.AddWithValue("Crossing",Crossing);
					cmd.Parameters.AddWithValue("CommercialAreas",CommercialAreas);
					cmd.Parameters.AddWithValue("Corrective",Corrective);
					cmd.Parameters.AddWithValue("ViewId_fk",ViewId_fk);
					cmd.Parameters.AddWithValue("StatusDocumentId_fk",StatusDocumentId_fk);
					cmd.Parameters.AddWithValue("StatusResidenceId_fk",StatusResidenceId_fk);
					cmd.Parameters.AddWithValue("AgeId_fk",AgeId_fk);
					cmd.Parameters.AddWithValue("FloorsId_fk",FloorsId_fk);
					cmd.Parameters.AddWithValue("NumberFloorsId_fk",NumberFloorsId_fk);
					cmd.Parameters.AddWithValue("NumberUnitsId_fk",NumberUnitsId_fk);
					cmd.Parameters.AddWithValue("NumberBedroomId_fk",NumberBedroomId_fk);
					cmd.Parameters.AddWithValue("TerraceArea",TerraceArea);
					cmd.Parameters.AddWithValue("FlooringId_fk",FlooringId_fk);
					cmd.Parameters.AddWithValue("KitchenServiceId_fk",KitchenServiceId_fk);
					cmd.Parameters.AddWithValue("WcServiceId_fk",WcServiceId_fk);
					cmd.Parameters.AddWithValue("TellId_fk",TellId_fk);
					cmd.Parameters.AddWithValue("PriceOnemeter",PriceOnemeter);
					cmd.Parameters.AddWithValue("Pricemortgage",Pricemortgage);
					cmd.Parameters.AddWithValue("PriceRent",PriceRent);
					cmd.Parameters.AddWithValue("PriceLoan",PriceLoan);
					cmd.Parameters.AddWithValue("Description",Description);
					cmd.Parameters.AddWithValue("OtherFacilities",OtherFacilities);
					cmd.Parameters.AddWithValue("FacilitiesId_fk",FacilitiesId_fk);
					cmd.Parameters.AddWithValue("LicenseId_fk",LicenseId_fk);
					cmd.Parameters.AddWithValue("UnitPrice",UnitPrice);
					cmd.Parameters.AddWithValue("UnitPricemortgage",UnitPricemortgage);
					cmd.Parameters.AddWithValue("UnitPriceRent",UnitPriceRent);
					cmd.Parameters.AddWithValue("UnitPriceLoan",UnitPriceLoan);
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
                cmd.CommandText = "Amlak.MelkAttributes_Delete";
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
    }
}