using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_GUI.Interface
{
    internal interface IReport
    {
        string Id { get; set; }
        string Title {get; set;}
        string Description {get; set;} 
        string Area {get; set;}
        string Status {get; set;}
        string CreatedBy {get; set;}    
    }
}
