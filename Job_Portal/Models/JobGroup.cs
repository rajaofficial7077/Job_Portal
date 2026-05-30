using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Job_Portal.Models
{
    public class JobGroup
    {
        public string JobType { get; set; }           // e.g., IT, Finance
        public List<JobDetail> Jobs { get; set; }     // List of jobs for that type
    }
}