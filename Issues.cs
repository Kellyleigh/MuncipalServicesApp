using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public class Issues
    {
        //Declare fields
        public int DataReadPersonId { get; set; }
        public String Location { get; set; }
        public String Category { get; set; }
        public String Description { get; set; }
        public String Media { get; set; }


        public override string ToString()
        {
            return $"Location: {Location}" +
                    $"\nCategory: {Category}" +
                    $"\nDescription: {Description}" +
                    $"\nFile Location: {Media} " +
                    $"~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~";
        }
    }
}
