using Application_GUI.FileHandler;
using Application_GUI.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application_GUI.Collections
{
    internal class ReportsCollection
    {
        public static List<Report> ReportList = new List<Report>();

        public static void AppendReport(Report report)
        {
            ReportList.Add(report);
            ReportsHandeling.AppendReport(report);
        }

        public static List<Report> ShowAllReports()
        {
            ReportsHandeling.LoadAllReports();
            return ReportList;
        }

        public static List<Report> ShowReportsByEmail(string email)
        {
            ReportsHandeling.LoadAllReports();
            List<Report> FilteredList = new List<Report>();

            foreach (Report item in ReportList)
            {
                if (item.CreatedBy == email)
                {
                    FilteredList.Add(item);
                }
            }
            return FilteredList;
        }

        public static void EditReport(Report report)
        {
            foreach (Report item in ReportList)
            {
                if (item.Id == report.Id)
                {
                    item.Title = report.Title;
                    item.Description = report.Description;
                    item.Area = report.Area;
                    item.Status = report.Status;
                    item.CreatedBy = report.CreatedBy;
                    break;
                }
            }
            ReportsHandeling.UpdateReports(report);
        }
    }
}