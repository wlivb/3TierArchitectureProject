using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Businesslayer
{
    public class clsContact
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ID { set; get; }
        public string FirstName { set; get; }
        public string LastName { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public string Address { set; get; }
        public int CountryID { set; get; }

        public clsContact()
        {
            this.ID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.Email = "";
            this.Phone = "";
            this.Address = "";
            this.CountryID = -1;

            Mode = enMode.AddNew;
        }
        private clsContact(int ID, string FirstName, string LastName, string Email, string Phone, string Address, int CountryID)
        {
            this.ID = ID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Phone = Phone;
            this.Address = Address;
            this.CountryID = CountryID;

            Mode = enMode.Update;
        }
        public static clsContact Find(int ID)
        {
            string FirstName = "", LastName = "", Email = "", Phone = "", Address = "";
            int CountryID = -1;

            if (clsDataAccessLayer.clsContactsAccess.GetContactInfoByID(ID, ref FirstName, ref LastName, ref Email, ref Phone, ref Address, ref CountryID))
            {
                return new clsContact(ID, FirstName, LastName, Email, Phone, Address, CountryID);
            }
            else
            {
                return null;
            }
        }
        private bool _AddNewContact()
        {
            this.ID = clsDataAccessLayer.clsContactsAccess.AddNewContact(this.FirstName, this.LastName, this.Email, this.Phone, this.Address, this.CountryID);

            return (this.ID != -1);
        }
        private bool _UpdateContact()
        {
            return (clsDataAccessLayer.clsContactsAccess.UpdateContact(this.ID, this.FirstName, this.LastName, this.Email, this.Phone, this.Address, this.CountryID));
        }
        public static bool DeleteContact(int ContactID)
        {
            return (clsDataAccessLayer.clsContactsAccess.DeleteContact(ContactID));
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

            return true;
        }
        public static DataTable ListContacts()
        {
            return clsDataAccessLayer.clsContactsAccess.ListContacts();
        }
    }
    public class clsCountry
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ID { set; get; }
        public string Name { set; get; }
        public string Code { set; get; }
        public string PhoneCode { set; get; }

        public clsCountry()
        {
            this.ID = -1;
            this.Name = "";

            Mode = enMode.AddNew;
        }
        private clsCountry(int ID, string Name, string Code, string PhoneCode)
        {
            this.ID = ID;
            this.Name = Name;
            this.Code = Code;
            this.PhoneCode = PhoneCode;

            Mode = enMode.Update;
        }
        public static clsCountry Find(int ID)
        {
            string Name = "";
            string Code = "";
            string PhoneCode = "";

            if (clsDataAccessLayer.clsCountriesAccess.GetCountryByID(ID, ref Name, ref Code, ref PhoneCode))
            {
                return new clsCountry(ID, Name, Code, PhoneCode);
            }
            else
            {
                return null;
            }
        }
        public static clsCountry Find(string Name)
        {
            int ID = -1;
            string Code = "";
            string PhoneCode = "";

            if (clsDataAccessLayer.clsCountriesAccess.GetCountryByName(Name, ref ID, ref Code, ref PhoneCode))
            {
                return new clsCountry(ID, Name, Code, PhoneCode);
            }
            else
            { 
                return null;
            }
        }
        public static DataTable ListCountries()
        {
            return clsDataAccessLayer.clsCountriesAccess.ListCountries();
        }
        private bool _AddNewCountry()
        {
            //call DataAccess Layer 

            this.ID = clsDataAccessLayer.clsCountriesAccess.AddNewCountry(this.Name, this.Code, this.PhoneCode);

            return (this.ID != -1);
        }
        private bool _UpdateContact()
        {
            //call DataAccess Layer 

            return clsDataAccessLayer.clsCountriesAccess.UpdateCountry(this.ID, this.Name, this.Code, this.PhoneCode);

        }
        public static bool DeleteCountry(int ID)
        {
            return clsDataAccessLayer.clsCountriesAccess.DeleteCountry(ID);
        }
        public static bool isCountryExist(int ID)
        {
            return clsDataAccessLayer.clsCountriesAccess.IsCountryExist(ID);
        }
        public static bool isCountryExist(string CountryName)
        {
            return clsDataAccessLayer.clsCountriesAccess.IsCountryExist(CountryName);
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

                    return _UpdateContact();

            }




            return false;
        }
    }
}
