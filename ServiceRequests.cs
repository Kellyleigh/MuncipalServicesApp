using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public class ServiceRequest
    {
        public int RequestID { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public DateTime DateSubmitted { get; set; }

        public ServiceRequest(int id, string title, string status, DateTime dateSubmitted)
        {
            RequestID = id;
            Title = title;
            Status = status;
            DateSubmitted = dateSubmitted;
        }
    }
}