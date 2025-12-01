using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace ApexITSolutions.Models
{
    public class TeamRepository
    {
        // --- Connection String ---

        //Hold the connection string for database access
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["ApexSolutionsDB"].ConnectionString;

        // --- Helper Methods ---

        //Helper method to map the data from the database to a TeamMember object
        private TeamMember MapMemberFromReader(SqlDataReader reader)
        {
            return new TeamMember
            {
                // Mapping the VARCHAR Id
                Id = reader["Id"].ToString(),

                // Mapping standard string fields
                Name = reader["Name"].ToString(),
                Role = reader["Role"].ToString(),
                Bio = reader["Bio"].ToString(),

                // Mapping academic and contact info
                StudentNumber = reader["StudentNumber"].ToString(),
                Degree = reader["Degree"].ToString(),
                Email = reader["Email"].ToString(),
                PhoneNumber = reader["PhoneNumber"].ToString(),

                // Mapping URL fields
                LinkedInUrl = reader["LinkedInUrl"].ToString(),
                ImageUrl = reader["ImageUrl"].ToString(),

                // Mapping the FocusAreas field
                FocusAreas = reader["FocusAreas"].ToString()
            };
        }

        // --- Repository Methods ---

        //Method to get all team members with full details
        public async Task<List<TeamMember>> GetAllFullMembersAsync()
        {
            var members = new List<TeamMember>();
            // The SQL query to select all data from the TeamMembers table
            string query = "SELECT Id, Name, Role, Bio, StudentNumber, Degree, Email, PhoneNumber, LinkedInUrl, ImageUrl, FocusAreas FROM TeamMembers";

            try
            {
                // Using statement ensures the connection is closed even if an error occurs
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Using synchronous methods since classic System.Data.SqlClient can sometimes cause issues with async in older frameworks
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                members.Add(MapMemberFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching all team members: {ex.Message}");
                return new List<TeamMember>();
            }
            return members;
        }

        //Method to get a specific team member by their ID
        public TeamMember GetMemberById(string id)
        {
            TeamMember member = null;
            // SQL query to select a specific member using a parameterized query
            string query = "SELECT Id, Name, Role, Bio, StudentNumber, Degree, Email, PhoneNumber, LinkedInUrl, ImageUrl, FocusAreas FROM TeamMembers WHERE Id = @Id";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // IMPORTANT: Use parameters to prevent SQL injection attacks.
                        cmd.Parameters.AddWithValue("@Id", id);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                member = MapMemberFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching member with ID '{id}': {ex.Message}");
            }

            return member;
        }
    }
}