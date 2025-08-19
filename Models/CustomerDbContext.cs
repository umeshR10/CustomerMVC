using Microsoft.Data.SqlClient;
using System.Data;

namespace CustomerMVC.Models
{
    public class CustomerDbContext
    {
        private readonly string _connectionString;

        public CustomerDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ---------- CUSTOMERS ----------
        public List<Customer> GetAllCustomers()
        {
            var list = new List<Customer>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SPCustomerMVC", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "read");

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Customer
                        {
                            CustomerId = Convert.ToInt32(reader["CustomerId"]),
                            CustomerName = reader["CustomerName"].ToString(),
                            MobileNo = reader["MobileNo"].ToString(),
                            Email = reader["Email"].ToString(),
                            Age = Convert.ToInt32(reader["Age"]),
                            CountryId = Convert.ToInt32(reader["CountryId"]),
                            StateId = Convert.ToInt32(reader["StateId"]),
                            CityId = Convert.ToInt32(reader["CityId"]),
                            CountryName = reader["CountryName"].ToString(),
                            StateName = reader["StateName"].ToString(),
                            CityName = reader["CityName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void InsertCustomer(Customer c)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SPCustomerMVC", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "insert");
                cmd.Parameters.AddWithValue("@CustomerName", c.CustomerName);
                cmd.Parameters.AddWithValue("@MobileNo", c.MobileNo);
                cmd.Parameters.AddWithValue("@Email", c.Email);
                cmd.Parameters.AddWithValue("@Age", c.Age);
                cmd.Parameters.AddWithValue("@CountryId", c.CountryId);
                cmd.Parameters.AddWithValue("@StateId", c.StateId);
                cmd.Parameters.AddWithValue("@CityId", c.CityId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateCustomer(Customer c)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SPCustomerMVC", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "update");
                cmd.Parameters.AddWithValue("@CustomerId", c.CustomerId);
                cmd.Parameters.AddWithValue("@CustomerName", c.CustomerName);
                cmd.Parameters.AddWithValue("@MobileNo", c.MobileNo);
                cmd.Parameters.AddWithValue("@Email", c.Email);
                cmd.Parameters.AddWithValue("@Age", c.Age);
                cmd.Parameters.AddWithValue("@CountryId", c.CountryId);
                cmd.Parameters.AddWithValue("@StateId", c.StateId);
                cmd.Parameters.AddWithValue("@CityId", c.CityId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteCustomer(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SPCustomerMVC", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "delete");
                cmd.Parameters.AddWithValue("@CustomerId", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- DROPDOWNS ----------
        public List<Country> GetCountries()
        {
            var list = new List<Country>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("GetCountries", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Country
                        {
                            CountryId = Convert.ToInt32(reader["CountryId"]),
                            Name = reader["CountryName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<State> GetStatesByCountry(int countryId)
        {
            var list = new List<State>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("GetStatesByCountry", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CountryId", countryId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new State
                        {
                            StateId = Convert.ToInt32(reader["StateId"]),
                            Name = reader["StateName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<City> GetCitiesByState(int stateId)
        {
            var list = new List<City>();
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("GetCitiesByState", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StateId", stateId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new City
                        {
                            CityId = Convert.ToInt32(reader["CityId"]),
                            Name = reader["CityName"].ToString()
                        });
                    }
                }
            }
            return list;
        }
    }
}
