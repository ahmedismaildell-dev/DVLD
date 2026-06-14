using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsDriver
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int DriverID { set; get; }
        public int PersonID { set; get; }

        public clsPeople PersonInfo;

        public int CreatedByUserID { set; get; }
        public DateTime CreateDate { set; get; }
       
        public clsDriver()

        {
            this.DriverID = -1;
            this.PersonID = -1;
            this.CreatedByUserID = -1;
            this.CreateDate = DateTime.Now;
            

            Mode = enMode.AddNew;
        }

        private clsDriver(int DriverID, int PersonID, int CreatedByUserID, DateTime CreateDate)

        {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPeople.Find(PersonID);
            this.CreatedByUserID = CreatedByUserID;
            this.CreateDate = CreateDate;
          

            Mode = enMode.Update;

        }

        private bool _AddNewDriver()
        {
            //call DataAccess Layer 

            this.DriverID = clsDriverData.AddNewDriver(this.PersonID, this.CreatedByUserID);

            return (this.DriverID != -1);
        }

        private bool _UpdateDriver()
        {
            //call DataAccess Layer 

            return clsDriverData.UpdateDrivers(this.DriverID, this.PersonID, this.CreatedByUserID, this.CreateDate);

        }

        public static clsDriver FindByDriverID(int DriverID)
        {

            int PersonID = -1;
            int CreatedByUserID = -1;
            DateTime CreateDate=DateTime.Now ;
            

            if (clsDriverData.GetDriverInfoByDriverID(DriverID, ref PersonID, ref CreatedByUserID, ref CreateDate))

                return new clsDriver(DriverID, PersonID, CreatedByUserID, CreateDate);
            else
                return null;
        }

        public static clsDriver FindByPersonID(int PersonID)
        {

            int DriverID = -1;
            int CreatedByUserID = -1;
            DateTime CreateDate = DateTime.Now;


            if (clsDriverData.GetDriverInfoByPersonID(ref DriverID,  PersonID, ref CreatedByUserID, ref CreateDate))

                return new clsDriver(DriverID, PersonID, CreatedByUserID, CreateDate);
            else
                return null;
        }


        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDriver())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateDriver();

            }




            return false;
        }

        public static DataTable GetAllDrivers()
        {
            return clsDriverData.GetAllDrivers();

        }

        public static DataTable GetLicenses(int DriverID)
        {
            return clsLicense.GetDriverLicenses(DriverID);
        }

        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return clsInternationalLicense.GetDriverInternationalLicenses(DriverID);
        }
    }
}
