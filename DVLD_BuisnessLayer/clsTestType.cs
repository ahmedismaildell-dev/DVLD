using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BuisnessLayer
{
    public class clsTestType
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };

        public clsTestType.enTestType ID { set; get; }
        public string TestTypeTitle { set; get; }
        public string TestTypeDescription { set; get; }

        public float TestFees { set; get; }

        private clsTestType(clsTestType.enTestType ID, string TestTypeTitle, string TestTypeDescription, float TestFees)

        {
            this.ID = ID;
            this.TestTypeTitle = TestTypeTitle;
            this.TestTypeDescription = TestTypeDescription;
            this.TestFees = TestFees;


            Mode = enMode.Update;

        }
        private bool _UpdateTestType()
        {
            //call DataAccess Layer 

            return clsTestTypeData.UpdateTestType((int)this.ID, this.TestTypeTitle, this.TestTypeDescription,this.TestFees);

        }

        public static clsTestType Find(clsTestType.enTestType ID)
        {

            string TestTypeTitle = "";
            string TestTypeDescription = "";
            float TestFees=0 ;

            if (clsTestTypeData.GetTestTypeInfotByID((int)ID, ref TestTypeTitle, ref TestTypeDescription,ref TestFees))

                return new clsTestType(ID, TestTypeTitle, TestTypeDescription, TestFees);
            else
                return null;
        }



        public bool Save()
        {


            switch (Mode)
            {

                case enMode.Update:

                    return _UpdateTestType();

            }




            return false;
        }

        public static DataTable GetAllTestType()
        {
            return clsTestTypeData.GetAllTestTypes();


        }
    }
}
