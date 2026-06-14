using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLD_BuisnessLayer
{
    public class clsPeople
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int PersonID { set; get; }
        public string NationalNo { set; get; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string ThirdName { set; get; }
        public string LastName { set; get; }
        public string FullName 
        {  get
            {
                return FirstName + " " + SecondName + " " + ThirdName + " " + LastName;
            }
        }
       
        public DateTime DateOfBirth { set; get; }

        public int Gendor { set; get; }
        public string Address { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public string ImagePath { set; get; }
        public int NationalityCountryID { set; get; }
        clsCountry CountryInfo;

        public clsPeople()

        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gendor = -1; 
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";

            Mode = enMode.AddNew;

        }

        private clsPeople(int PersonID, string NationalNo, string FirstName,
            string SecondName, string ThirdName, string LastName, DateTime DateOfBirth,
            int Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)

        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;

            CountryInfo = clsCountry.Find(NationalityCountryID);
            Mode = enMode.Update;

        }

        private bool _AddNewContact()
        {
            //call DataAccess Layer 

            this.PersonID = clsPersonData.AddNewPeople(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName,
                this.LastName, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdateContact()
        {
            //call DataAccess Layer 

            return clsPersonData.UpdatePeople(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName,
                this.LastName, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.ImagePath,this.NationalityCountryID);

        }

        public static clsPeople Find(int PersonID)
        {

            string NationalNo="", FirstName = "", SecondName = "",ThirdName = "",
                LastName = "",  Address = "", Phone = "", Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int Gendor = -1;
            int NationalityCountryID = -1;
            int CountryID = -1;

            if (clsPersonData.GetPeopleInfoByID(PersonID, ref NationalNo, ref FirstName,
                          ref SecondName, ref ThirdName, ref LastName,ref DateOfBirth ,ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))

                return new clsPeople(PersonID, NationalNo, FirstName,
            SecondName, ThirdName, LastName, DateOfBirth,Gendor, Address,  Phone, Email, NationalityCountryID,ImagePath);
            else
                return null;
        }

        public static clsPeople Find(string NationalNo)
        {

           string FirstName = "", SecondName = "", ThirdName = "",
                LastName = "", Address = "", Phone = "", Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int PersonID = -1;
            int Gendor = -1;
            int NationalityCountryID = -1;
            int CountryID = -1;

            if (clsPersonData.GetPeopleInfoByNationalNo(ref PersonID, NationalNo, ref FirstName,
                          ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))

                return new clsPeople(PersonID, NationalNo, FirstName,
            SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            else
                return null;
        }

        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewContact())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateContact();

            }




            return false;
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();


        }

        public static bool DeletePeople(int ID)
        {
            return clsPersonData.DeletePeople(ID);
        }

        public static bool isPeopleExist(int ID)
        {
            return clsPersonData.IsPeopleExist(ID);
        }
        public static bool isPeopleExist(string NationalNo)
        {
            return clsPersonData.IsPeopleExist(NationalNo);
        }

    }
}
