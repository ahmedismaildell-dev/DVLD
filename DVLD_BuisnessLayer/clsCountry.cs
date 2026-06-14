using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsCountry
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int CountryID { set; get; }
        public string CountryName { set; get; }
        
        public clsCountry()

        {
            this.CountryID = -1;
            this.CountryName = "";
           
            Mode = enMode.AddNew;

        }

        private clsCountry(int CountryID, string CountryName)

        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
           

            Mode = enMode.Update;

        }

        private bool _AddNewCountry()
        {
            //call DataAccess Layer 

            this.CountryID = clsCountryData.AddNewCountry(this.CountryName);

            return (this.CountryID != -1);
        }

        private bool _UpdateCountry()
        {
            //call DataAccess Layer 

            return clsCountryData.UpdateCountry(this.CountryID, this.CountryName);

        }

        public static clsCountry Find(int CountryID)
        {

            string CountryName = "";

            if (clsCountryData.GetCountryInfoByID(CountryID, ref CountryName))

                return new clsCountry(CountryID, CountryName);
            else
                return null;
        }

        public static clsCountry Find(string CountryName)
        {

            int CountryID =-1;

            if (clsCountryData.GetCountryInfoByCountryName(ref CountryID,  CountryName))

                return new clsCountry(CountryID, CountryName);
            else
                return null;
        }

        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCountry())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateCountry();

            }




            return false;
        }

        public static DataTable GetAllCountry()
        {
            return clsCountryData.GetAllCountries();


        }

        public static bool DeleteCountry(int ID)
        {
            return clsCountryData.DeleteCountry(ID);
        }

        public static bool isCountryExist(int ID)
        {
            return clsCountryData.IsCountryExist(ID);
        }

    }
}
