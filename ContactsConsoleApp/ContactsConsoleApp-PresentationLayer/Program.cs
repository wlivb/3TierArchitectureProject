using Businesslayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsConsoleApp_PresentationLayer
{
    internal class Program
    {
        static void FindContact(int ID)
        {
            clsContact Contact = clsContact.Find(ID);

            if(Contact != null)
            {
                Console.WriteLine("Name: " + Contact.FirstName + " " + Contact.LastName);
                Console.WriteLine("Email: "+ Contact.Email);
                Console.WriteLine("Phone: "+Contact.Phone);
                Console.WriteLine("Address: "+Contact.Address);
                Console.WriteLine("CountryID: "+Contact.CountryID);
            }
            else
            {
                Console.WriteLine("Conact [" + ID + "] Not Found!");
            }
        }
        static void AddNewContact()
        {
            clsContact contact1 = new clsContact();

            Console.WriteLine("Enter Then FirstName: "); contact1.FirstName = Console.ReadLine();
            Console.WriteLine("Enter Then LastName: "); contact1.LastName = Console.ReadLine();
            Console.WriteLine("Enter Then Email: "); contact1.Email = Console.ReadLine();
            Console.WriteLine("Enter Then Phone: "); contact1.Phone = Console.ReadLine();
            Console.WriteLine("Enter Then Address: "); contact1.Address = Console.ReadLine();
            Console.WriteLine("Enter Then CountryID: "); contact1.CountryID = Convert.ToInt32(Console.ReadLine());

            if(contact1.Save())
            {
                Console.WriteLine("Contact Added Successfully with Id= "+contact1.ID);
            }
            else
            {
                Console.WriteLine("Contact Not Added Successfully");
            }
        }  
        static void UpdateContact(int ID)
        {
            clsContact Contact = clsContact.Find(ID);

            if (Contact != null)
            {
                Console.WriteLine("Enter Then FirstName: "); Contact.FirstName = Console.ReadLine();
                Console.WriteLine("Enter Then LastName: "); Contact.LastName = Console.ReadLine();
                Console.WriteLine("Enter Then Email: "); Contact.Email = Console.ReadLine();
                Console.WriteLine("Enter Then Phone: "); Contact.Phone = Console.ReadLine();
                Console.WriteLine("Enter Then Address: "); Contact.Address = Console.ReadLine();
                Console.WriteLine("Enter Then CountryID: "); Contact.CountryID = Convert.ToInt32(Console.ReadLine());

                if (Contact.Save())
                {
                    Console.WriteLine("Contact Update Successfully with Id= " + Contact.ID);
                }
            }
            else
            {
                Console.WriteLine("Conact [" + ID + "] Not Found!");
            }
        }
        static void DeleteContact(int ID)
        {
            if (clsContact.DeleteContact(ID))
            {
                Console.WriteLine("Delete Is Successfully");
            }
            else
            {
                Console.WriteLine("Delete Is Not Successfully");
            }
        }
        static void ListContacts()
        {
            DataTable datatable = clsContact.ListContacts();

            Console.WriteLine("Contacts Data:\n");

            foreach(DataRow row in datatable.Rows)
            {
                Console.WriteLine($"ID: {row[0]}, Name: {row[1]} {row[2]}, Email: {row[3]}");
            }
            
        }


        static void FindCountryByID(int ID)
        {
            clsCountry Country1 = clsCountry.Find(ID);

            if (Country1 != null)
            {
                Console.WriteLine("Name: " + Country1.Name);
                Console.WriteLine("Code: " + Country1.Code);
                Console.WriteLine("PhoneCode: " + Country1.PhoneCode);
            }
            else
            {
                Console.WriteLine("Country [" + ID + "] Not Found!");
            }
        }
        static void FindCountryByName(string Name)
        {
            clsCountry Country1 = clsCountry.Find(Name);

            if (Country1 != null)
            {
                Console.WriteLine("Country [" + Name + "] isFound with ID = " + Country1.ID);
                Console.WriteLine("Name: " + Country1.Name);
                Console.WriteLine("Code: " + Country1.Code);
                Console.WriteLine("PhoneCode: " + Country1.PhoneCode);
            }
            else
            {
                Console.WriteLine("Country [" + Name + "] Not Found!");
            }
        }
        static void ListCountries()
        {
            DataTable datatable = clsCountry.ListCountries();

            Console.WriteLine("Countrys Data:\n");

            foreach (DataRow row in datatable.Rows)
            {
                Console.WriteLine($"ID: {row[0]}, Name: {row[1]}");
            }

        }
        static void IsCountryExistByID(int ID)
        {

            if (clsCountry.isCountryExist(ID))

                Console.WriteLine("Yes, Country is there.");

            else
                Console.WriteLine("No, Country Is not there.");

        }
        static void IsCountryExistByName(string Name)
        {

            if (clsCountry.isCountryExist(Name))

                Console.WriteLine("Yes, Country is there.");

            else
                Console.WriteLine("No, Country Is not there.");

        }
        static void AddNewCountry()
        {
            clsCountry Country1 = new clsCountry();

            Country1.Name = "Iraq";
            Country1.Code = "222";
            Country1.PhoneCode = "001";


            if (Country1.Save())
            {

                Console.WriteLine("Country Added Successfully with id=" + Country1.ID);
            }

        }
        static void UpdateCountry(int ID)

        {
            clsCountry Country1 = clsCountry.Find(ID);

            if (Country1 != null)
            {
                //update whatever info you want
                Country1.Name = "Iraq";
                Country1.Code = "111";
                Country1.PhoneCode = "555";


                if (Country1.Save())
                {

                    Console.WriteLine("Country updated Successfully ");
                }

            }
            else
            {
                Console.WriteLine("Country is you want to update is Not found!");
            }
        }
        static void DeleteCountry(int ID)
        {

            if (clsCountry.isCountryExist(ID))

                if (clsCountry.DeleteCountry(ID))

                    Console.WriteLine("Country Deleted Successfully.");
                else
                    Console.WriteLine("Faild to delete Country.");

            else
                Console.WriteLine("Faild to delete: The Country with id = " + ID + " is not found");

        }
        static void Main(string[] args)
        {
       
        }
    }
}
