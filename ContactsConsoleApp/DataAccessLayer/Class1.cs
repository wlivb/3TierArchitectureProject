using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsDataAccessLayer
    {
        public class clsContactsAccess
        {
            public static bool GetContactInfoByID(int ID, ref string FirstName, ref string LastName, ref string Email, ref string Phone, ref string Address, ref int CountryID)
            {
                bool isFound = false;

                SqlConnection Connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = "Select * From Contacts Where ContactID = @ContactID";

                SqlCommand cmd = new SqlCommand(query, Connection);
                cmd.Parameters.AddWithValue("@ContactID", ID);

                try
                {
                    Connection.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        isFound = true;

                        FirstName = (string)reader["FirstName"];
                        LastName = (string)reader["LastName"];
                        Email = (string)reader["Email"];
                        Phone = (string)reader["Phone"];
                        Address = (string)reader["Address"];
                        CountryID = (int)reader["CountryID"];
                    }
                    else
                    {
                        isFound = false;
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    // Console.WriteLine("Error " + ex.Message);
                    isFound = false;
                }
                finally
                {
                    Connection.Close();
                }

                return isFound;
            }

            public static int AddNewContact(string FirstName, string LastName, string Email, string Phone, string Address, int CountryID)
            {
                int ContactID = -1;

                SqlConnection Connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = @"INSERT INTO Contacts (FirstName, LastName, Email, Phone, Address, CountryID) VALUES (@FirstName, @LastName, @Email, @Phone, @Address, @CountryID);
                           Select Scope_Identity();";

                SqlCommand cmd = new SqlCommand(query, Connection);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Phone", Phone);
                cmd.Parameters.AddWithValue("@Address", Address);
                cmd.Parameters.AddWithValue("@CountryID", CountryID);

                try
                {
                    Connection.Open();

                    Object result = cmd.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                    {
                        ContactID = InsertedID;
                    }
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error " + ex.Message);

                }
                finally
                {
                    Connection.Close();
                }

                return ContactID;
            }

            public static bool UpdateContact(int ContactID, string FirstName, string LastName, string Email, string Phone, string Address, int CountryID)
            {
                bool isUpdate = false;

                SqlConnection Connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = @"UPDATE Contacts set FirstName = @FirstName,
                                             LastName = @LastName, 
                                             Email = @Email,
                                             Phone = @Phone, 
                                             Address= @Address,
                                             CountryID= @CountryID
                        WHERE ContactID = @ContactID";

                SqlCommand cmd = new SqlCommand(query, Connection);
                cmd.Parameters.AddWithValue("@ContactID", ContactID);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Phone", Phone);
                cmd.Parameters.AddWithValue("@Address", Address);
                cmd.Parameters.AddWithValue("@CountryID", CountryID);

                try
                {
                    Connection.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        isUpdate = true;
                    }
                    else
                    {
                        isUpdate = false;
                    }
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error " + ex.Message);
                    isUpdate = false;

                }
                finally
                {
                    Connection.Close();
                }

                return isUpdate;
            }

            public static bool DeleteContact(int ContactID)
            {
                bool isDeleted = false;

                SqlConnection Connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = @"Delete Contacts where ContactID = @ContactID";

                SqlCommand cmd = new SqlCommand(query, Connection);
                cmd.Parameters.AddWithValue("@ContactID", ContactID);

                try
                {
                    Connection.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        isDeleted = true;
                    }
                    else
                    {
                        isDeleted = false;
                    }
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error " + ex.Message);
                    isDeleted = false;
                }
                finally
                {
                    Connection.Close();
                }

                return isDeleted;
            }

            public static DataTable ListContacts()
            {
                DataTable dt = new DataTable();

                SqlConnection Connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = "Select * From Contacts";

                SqlCommand cmd = new SqlCommand(query, Connection);

                try
                {
                    Connection.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error " + ex.Message);
                }
                finally
                {
                    Connection.Close();
                }

                return dt;
            }

        }

        public class clsCountriesAccess
        {
        public static bool GetCountryByID(int ID, ref string CountyName, ref string Code, ref string PhoneCode)
        {
            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

            string query = "Select * From Countries Where CountryID = @CountryID";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@CountryID", ID);

            try
            {
                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    CountyName = (string)reader["CountryName"];

                        if (reader["Code"] != DBNull.Value)
                        {
                            Code = (string)reader["Code"];
                        }
                        else
                        {
                            Code = "";
                        }

                        if (reader["PhoneCode"] != DBNull.Value)
                        {
                            PhoneCode = (string)reader["PhoneCode"];
                        }
                        else
                        {
                            PhoneCode = "";
                        }
                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error " + ex.Message);
                isFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return isFound;
        }
        public static bool GetCountryByName(string CountryName, ref int CountryID, ref string Code, ref string PhoneCode)
        {
            bool isFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

            string query = "Select * From Countries Where CountryName = @CountryName";

            SqlCommand cmd = new SqlCommand(query, Connection);
            cmd.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    CountryID = (int)reader["CountryID"];
                    CountryName = (string)reader["CountryName"];

                        if (reader["Code"] != DBNull.Value)
                        {
                            Code = (string)reader["Code"];
                        }
                        else
                        {
                            Code = "";
                        }

                        if (reader["PhoneCode"] != DBNull.Value)
                        {
                            PhoneCode = (string)reader["PhoneCode"];
                        }
                        else
                        {
                            PhoneCode = "";
                        }
                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                 Console.WriteLine("Error " + ex.Message);
                isFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return isFound;
        }
        public static DataTable ListCountries()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

            string query = "Select * From Countries";

            SqlCommand cmd = new SqlCommand(query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error " + ex.Message);
            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }
        public static int AddNewCountry(string CountryName, string Code, string PhoneCode)
            {
                //this function will return the new contact id if succeeded and -1 if not.
                int CountryID = -1;

                SqlConnection connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = @"INSERT INTO Countries (CountryName,Code,PhoneCode)
                             VALUES (@CountryName,@Code,@PhoneCode);
                             SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@CountryName", CountryName);

                if (Code != "")
                    command.Parameters.AddWithValue("@Code", Code);
                else
                    command.Parameters.AddWithValue("@Code", System.DBNull.Value);

                if (PhoneCode != "")
                    command.Parameters.AddWithValue("@PhoneCode", PhoneCode);
                else
                    command.Parameters.AddWithValue("@PhoneCode", System.DBNull.Value);


                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();


                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        CountryID = insertedID;
                    }
                }

                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);

                }

                finally
                {
                    connection.Close();
                }


                return CountryID;
            }
        public static bool UpdateCountry(int ID, string CountryName, string Code, string PhoneCode)
            {

                int rowsAffected = 0;
                SqlConnection connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = @"Update  Countries  
                            set CountryName=@CountryName,
                                Code=@Code,
                                PhoneCode=@PhoneCode
                                where CountryID = @CountryID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@CountryID", ID);
                command.Parameters.AddWithValue("@CountryName", CountryName);
                command.Parameters.AddWithValue("@Code", Code);
                command.Parameters.AddWithValue("@PhoneCode", PhoneCode);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();

                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);
                    return false;
                }

                finally
                {
                    connection.Close();
                }

                return (rowsAffected > 0);
            }
        public static bool DeleteCountry(int CountryID)
            {

                int rowsAffected = 0;

                SqlConnection connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = @"Delete Countries 
                                where CountryID = @CountryID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@CountryID", CountryID);

                try
                {
                    connection.Open();

                    rowsAffected = command.ExecuteNonQuery();

                }
                catch (Exception ex)
                {
                    // Console.WriteLine("Error: " + ex.Message);
                }
                finally
                {

                    connection.Close();

                }

                return (rowsAffected > 0);

            }
        public static bool IsCountryExist(int ID)
            {
                bool isFound = false;

                SqlConnection connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = "SELECT Found=1 FROM Countries WHERE CountryID = @CountryID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@CountryID", ID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    isFound = reader.HasRows;

                    reader.Close();
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);
                    isFound = false;
                }
                finally
                {
                    connection.Close();
                }

                return isFound;
            }
        public static bool IsCountryExist(string CountryName)
            {
                bool isFound = false;

                SqlConnection connection = new SqlConnection(clsDataAccessLayerSetting.ConnectionString);

                string query = "SELECT Found=1 FROM Countries WHERE CountryName = @CountryName";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@CountryName", CountryName);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    isFound = reader.HasRows;

                    reader.Close();
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);
                    isFound = false;
                }
                finally
                {
                    connection.Close();
                }

                return isFound;
            }



        }
    }
    static class clsDataAccessLayerSetting
    {
        public static string ConnectionString = "Server=. ;Database=ContactsDB;User Id=sa;password= 123456;"; 
    }
}
