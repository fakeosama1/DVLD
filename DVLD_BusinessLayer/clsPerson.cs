using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
namespace DVLD_BusinessLayer
{
    public class clsPerson
    {

        public enum enMode
        {
            Add = 1, Update = 2
        }
        private enMode _Mode;
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string NationalNo { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public byte Gender { get; set; }//0 for male 1 for female
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string ImagePath { get; set; }
        public int CountryID { get; set; }

        public string FullName()
        {
            return $"{FirstName} {SecondName} {ThirdName} {LastName}";
        }
        private clsPerson(int PersonID, string FirstName, string SecondName, string ThirdName, string LastName, string NationalNo, string Address, byte Gender,
           string Email, string Phone, DateTime DateOfBirth, string ImagePath, int CountryID)
        {


            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.NationalNo = NationalNo;
            this.Address = Address;
            this.Gender = Gender;
            this.Email = Email;
            this.Phone = Phone;
            this.DateOfBirth = DateOfBirth;
            this.ImagePath = ImagePath;
            this.CountryID = CountryID;
            _Mode = enMode.Update;
        }
        public clsPerson()
        {
            PersonID = -1;
            FirstName = string.Empty;
            SecondName = string.Empty;
            ThirdName = string.Empty;
            LastName = string.Empty;
            NationalNo = string.Empty;
            Address = string.Empty;
            Email = string.Empty;
            Gender = 0;
            DateOfBirth = DateTime.MinValue;
            Phone = string.Empty;
            ImagePath = string.Empty;
            CountryID = -1;
            _Mode = enMode.Add;
        }
        public static bool DeletePeople(int PersonID)
        {
            return clsPeopleDataAccess.DeletePerson(PersonID);
        }
        public static DataTable GetAllPeople(string selectedField="", string Search="")
        {
            return clsPeopleDataAccess.GetAllPeople(selectedField, Search);
        }

        public bool AddNewPerson()
        {
            this.PersonID = clsPeopleDataAccess.AddNewPerson(this.NationalNo, this.FirstName,
    this.SecondName,
    this.ThirdName,
    this.LastName,
    this.Gender,
    this.DateOfBirth,
    this.CountryID,
    this.Address,
    this.Phone,
    this.Email,
    this.ImagePath);
            return (this.PersonID != -1);
        }
        public bool UpdatePerson()
        {
            return clsPeopleDataAccess.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName,
    this.SecondName,
    this.ThirdName,
    this.LastName,
    this.Gender,
    this.DateOfBirth,
    this.CountryID,
    this.Address,
    this.Phone,
    this.Email,
    this.ImagePath);




        }
        public static clsPerson Find(int PersonID)
        {
            string FirstName = string.Empty;
            string SecondName = string.Empty;
            string ThirdName = string.Empty;
            string LastName = string.Empty;
            string NationalNo = string.Empty;
            string Address = string.Empty;
            string Email = string.Empty;
          byte  Gender = 0;
          DateTime  DateOfBirth = DateTime.MinValue;
          string  Phone = string.Empty;
             string ImagePath = string.Empty;
           int CountryID = -1;
            
            if (clsPeopleDataAccess.Find(PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName,
                  ref LastName, ref Gender, ref DateOfBirth, ref CountryID,
                  ref Address, ref Phone, ref Email, ref ImagePath)){
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName, NationalNo, Address, Gender,
            Email, Phone, DateOfBirth, ImagePath, CountryID);
            }
            else
            {
                return null;// person not found

            }

        }
        public static bool FindNationalNo(string NationalNo)
        {
            return clsPeopleDataAccess.isExist(NationalNo);
        }
        public static bool IsExist(int PersonID)
        {
            return clsPeopleDataAccess.IsExist(PersonID);
        }
        public static clsPerson Find(string NationalNo)
        {
            string FirstName = string.Empty;
            string SecondName = string.Empty;
            string ThirdName = string.Empty;
            string LastName = string.Empty;
            int PersonID = -1;
            string Address = string.Empty;
            string Email = string.Empty;
            byte Gender = 0;
            DateTime DateOfBirth = DateTime.MinValue;
            string Phone = string.Empty;
            string ImagePath = string.Empty;
            int CountryID = -1;

            if (clsPeopleDataAccess.Find(NationalNo, ref PersonID, ref FirstName, ref SecondName, ref ThirdName,
                  ref LastName, ref Gender, ref DateOfBirth, ref CountryID,
                  ref Address, ref Phone, ref Email, ref ImagePath))
            {
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName, NationalNo, Address, Gender,
            Email, Phone, DateOfBirth, ImagePath, CountryID);
            }
            else
            {
                return null;// person not found

            }
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.Add:
                    if (AddNewPerson())
                    {
                        _Mode = enMode.Update; // Change mode to Update after successful addition
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return UpdatePerson();
                default:
                    return false;
            }
        }

    }
}
