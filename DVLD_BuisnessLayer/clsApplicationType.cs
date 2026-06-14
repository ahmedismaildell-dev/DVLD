using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsApplicationType
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ApplicationTypeID { set; get; }
        public string ApplicationTypeTitle { set; get; }
        public float ApplicationFees { set; get; }

        public clsApplicationType()

        {
            this.ApplicationTypeID = -1;
            this.ApplicationTypeTitle = "";
            this.ApplicationFees = 0;
            Mode = enMode.AddNew;

        }

        private clsApplicationType(int ApplicationTypeID, string ApplicationTypeTitle, float ApplicationFees)

        {
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypeTitle = ApplicationTypeTitle;
            this.ApplicationFees = ApplicationFees;

            Mode = enMode.Update;

        }

        private bool _AddNewApplicationType()
        {
            //call DataAccess Layer 

            this.ApplicationTypeID = clsApplicationTypeData.AddNewApplicationType(this.ApplicationTypeTitle, this.ApplicationFees);


            return (this.ApplicationTypeID != -1);
        }
        private bool _UpdateApplicationType()
        {
            //call DataAccess Layer 

            return clsApplicationTypeData.UpdateApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle,this.ApplicationFees);

        }

        public static clsApplicationType Find(int ApplicationTypeID)
        {

            string ApplicationTypeTitle = "";
            float ApplicationFees = -1;

            if (clsApplicationTypeData.GeApplicationTypeInfotByID(ApplicationTypeID, ref ApplicationTypeTitle,ref ApplicationFees))

                return new clsApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
            else
                return null;
        }

       

        public bool Save()
        {


            switch (Mode)
            {
                
                case enMode.Update:

                    return _UpdateApplicationType();

            }




            return false;
        }

        public static DataTable GetAllApplicationType()
        {
            return clsApplicationTypeData.GetAllApplicationTypes();


        }

      
    }
}
