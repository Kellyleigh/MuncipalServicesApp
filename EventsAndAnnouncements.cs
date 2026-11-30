using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public class EventsAndAnnouncements
    {
        public String Name { get; set; }
        public DateTime Date { get; set; }
        public String Category { get; set; }
        public String Description { get; set; }
        public String Location { get; set; }

        public EventsAndAnnouncements(string name, DateTime date, string category, string description, string location)
        {
            Name = name;
            Date = date;
            Category = category;
            Description = description;
            Location = location;
        }

//Allows a more controlled display of the events and announcements by overriding the ToString() method
public override string ToString()
        {
            return $"{Name}                 {Date}" +
                    $"\n{Description}" +
                    $"\n{Location}";
        }
    }
}