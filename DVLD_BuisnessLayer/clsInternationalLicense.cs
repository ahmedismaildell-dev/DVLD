using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsInternationalLicense:clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int InternationalLicenseID { set; get; }
        public int DriverID { set; get; }

        public clsDriver DriverInfo;
        public int IssueUsingLocalLicenseID { set; get; }
        public DateTime IssueDate { set; get; }
        public DateTime ExpirationDate { set; get; }
       
        public bool IsActive { set; get; }
       

        public clsInternationalLicense()

        {
            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssueUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.PaidFees = -1;
            this.IsActive = true;

            Mode = enMode.AddNew;
        }

        private clsInternationalLicense( int ApplicantPersonID,int ApplicationID, DateTime ApplicationDate, int ApplicationTypeID,
            int ApplicationStatus, DateTime LastStatusDate, float PaidFees, int InternationalLicenseID,
            int DriverID, int IssueUsingLocalLicenseID, DateTime IssueDate,
            DateTime ExpirationDate, bool IsActive, int CreatedByUserID)

        {
            base.ApplicationID = ApplicationID;
            base.ApplicantPersonID = ApplicantPersonID;
            base.ApplicationDate = ApplicationDate;
            base.ApplicationTypeID = ApplicationTypeID;
            base.ApplicationStatus = (clsApplication.enApplicationStatus) ApplicationStatus;
            base.LastStatusDate = LastStatusDate;
            base.PaidFees = PaidFees;
            base.CreatedByUserID = CreatedByUserID;

            this.InternationalLicenseID = InternationalLicenseID;
            this.DriverID = DriverID;
            this.IssueUsingLocalLicenseID = IssueUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;


            Mode = enMode.Update;

        }

        private bool _AddNewInternationalLicense()
        {
            //call DataAccess Layer 

            this.InternationalLicenseID = clsInternationalLicenseData.AddNewLicense(this.ApplicationID, this.DriverID, this.IssueUsingLocalLicenseID, this.IssueDate,
            this.ExpirationDate, this.IsActive, this.CreatedByUserID);

            return (this.InternationalLicenseID != -1);
        }

        private bool _UpdateInternationalLicense()
        {
            //call DataAccess Layer 

            return clsInternationalLicenseData.UpdateLicenses(this.InternationalLicenseID, this.ApplicationID, this.DriverID, this.IssueUsingLocalLicenseID, this.IssueDate,
            this.ExpirationDate, this.IsActive,this.CreatedByUserID);

        }

        public static clsInternationalLicense Find(int InternationalLicenseID)
        {
            int ApplicationID = -1;
          
            int CreatedByUserID = -1;

            
            int DriverID = -1;
            int IssueUsingLocalLicenseID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            bool IsActive = false;



            if (clsInternationalLicenseData.GetInternationalLicenseInfoByInternationalLicenseID(InternationalLicenseID, ref ApplicationID, ref DriverID, ref IssueUsingLocalLicenseID, ref IssueDate,
            ref ExpirationDate,ref IsActive, ref CreatedByUserID))
            {
                clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);

                return new clsInternationalLicense(Application.ApplicantPersonID, Application.ApplicationID, Application.ApplicationDate, Application.ApplicationTypeID,
             (int)Application.ApplicationStatus, Application.LastStatusDate, Application.PaidFees,InternationalLicenseID,
             DriverID, IssueUsingLocalLicenseID, IssueDate,
             ExpirationDate, IsActive, CreatedByUserID);
         
            }
            else
                return null;


        }

        public static DataTable GetAllInternationalLicenses()
        {
            return clsInternationalLicenseData.GetAllInternationalLicenses();
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return clsInternationalLicenseData.GetDriverInternationalLicenses(DriverID);
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }
        public bool Save()
        {

            base.Mode = (clsApplication.enMode)Mode;
            if(!base.Save()) 
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInternationalLicense())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateInternationalLicense();

            }




            return false;
        }

        


    }
}
