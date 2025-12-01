using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ApexITSolutions.Models
{
    //Define the structure of data for each team member
    public class TeamMember
    {
        //Personal Information
        public string Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Bio { get; set; }

        //Academic and Contact Information
        public string StudentNumber { get; set; }
        public string Degree { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        //Url Links
        public string ImageUrl { get; set; }
        public string LinkedInUrl { get; set; }

        //Focus Areas
        public string FocusAreas { get; set; }

        //Method to turn the Focus Area String into a List for easier handling
        public List<string> GetFocusList()
        {
            if (string.IsNullOrWhiteSpace(FocusAreas))
            {
                return new List<string>();
            }
            return FocusAreas.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(f => f.Trim())
                        .ToList();
        }

        public string FirstName
        {
            get
            {
                // If Name is null, empty, or just whitespace, return an empty string.
                if (string.IsNullOrWhiteSpace(Name))
                {
                    return string.Empty;
                }

                // Find the index of the first space.
                int spaceIndex = Name.IndexOf(' ');

                // If no space is found, return the entire Name.
                if (spaceIndex == -1)
                {
                    return Name;
                }

                // Otherwise, return the part of the string before the first space.
                return Name.Substring(0, spaceIndex);
            }
        }

    }
}