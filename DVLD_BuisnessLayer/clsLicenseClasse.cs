using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLD_BuisnessLayer
{
    public class clsLicenseClasse
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int LicenseClassID { set; get; }
        public string ClassName { set; get; }
        public string ClassDescription { set; get; }
        public int MinimumAllowedAge { set; get; }
        public int DefaultValidityLength { set; get; }
        public float ClassFees { set; get; }


        public clsLicenseClasse()

        {
            this.LicenseClassID = -1;
            this.ClassName = "";
            this.ClassDescription = "";
            this.MinimumAllowedAge = -1;
            this.DefaultValidityLength = -1;
            this.ClassFees = 0;

            Mode = enMode.AddNew;

        }

        private clsLicenseClasse(int LicenseClassID, string ClassName,string ClassDescription,int MinimumAllowedAge,int DefaultValidityLength,float ClassFees)

        {
            this.LicenseClassID = LicenseClassID;
            this.ClassName = ClassName;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.ClassFees = ClassFees;


            Mode = enMode.Update;

        }

        private bool _AddNewLicenseClass()
        {
            //call DataAccess Layer 

            this.LicenseClassID = clsLicenseClasseData.AddNewLicenseClasse(this.ClassName, this.ClassDescription, this.MinimumAllowedAge, this.DefaultValidityLength, this.ClassFees);

            return (this.LicenseClassID != -1);
        }

        private bool _UpdateLicenseClass()
        {
            //call DataAccess Layer 

            return clsLicenseClasseData.UpdateLicenseClasse(this.LicenseClassID, this.ClassName, this.ClassDescription, this.MinimumAllowedAge, this.DefaultValidityLength, this.ClassFees);

        }

        public static clsLicenseClasse Find(int LicenseClasseID)
        {

            string ClassName = "";
            string ClassDescription = "";
            int MinimumAllowedAge = -1;
            int DefaultValidityLength = -1;
            float ClassFees =0;

            if (clsLicenseClasseData.GetLicenseClasseInfoByID(LicenseClasseID,ref ClassName, ref ClassDescription,ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
                return new clsLicenseClasse(LicenseClasseID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            else
                return null;
        }

        public static clsLicenseClasse Find(string ClassName)
        {

            int LicenseClasseID =-1;
            string ClassDescription = "";
            int MinimumAllowedAge = -1;
            int DefaultValidityLength = -1;
            float ClassFees = 0;

            if (clsLicenseClasseData.GetLicenseClasseInfoByClassName(ref LicenseClasseID, ClassName, ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
                return new clsLicenseClasse(LicenseClasseID, ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            else
                return null;
        }



        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicenseClass())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateLicenseClass();

            }




            return false;
        }

        public static DataTable GetAllLicenseClasse()
        {
            return clsLicenseClasseData.GetAllLicenseClasse();


        }

        public static bool DeleteLicenseClasse(int LicenseClasseID)
        {
            return clsLicenseClasseData.DeleteLicenseClasse(LicenseClasseID);
        }

        public static bool isLicenseClasseExist(int LicenseClasseID)
        {
            return clsLicenseClasseData.IsLicenceClassExist(LicenseClasseID);
        }

    }
}
