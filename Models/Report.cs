using Application_GUI.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_GUI.Models
{
    public class Report : IReport
    {
        public string Id { get; set; }
        public string Title {get; set;}
        public string Description {get; set;}
        public string Area {get; set;}
        public string Status {get; set;}
        public string CreatedBy {get; set;}   

        public Report() { }
    }
}