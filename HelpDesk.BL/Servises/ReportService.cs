using HelpDesk.Db;
using HelpDesk.Db.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HelpDesk.BL.Servises
{
    public class ReportService
    {
        private readonly HelpDesk.Db.Giza _context;
        private readonly HelpDesk.Db.Membership.Con_GIZA _contextGiza;

        public ReportService(HelpDesk.Db.Giza context, HelpDesk.Db.Membership.Con_GIZA con_GIZA)
        {
            _context = context;
            _contextGiza = con_GIZA;
        }

        private Guid GetLoggedInUserId()
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                string username = HttpContext.Current.User.Identity.Name;
                Guid userId = GetUserIdByUsername(username);
                return userId;
            }
            else
            {
                return Guid.Empty;
            }
        }

        private Guid GetUserIdByUsername(string username)
        {
            using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                return userProfile?.UserId ?? Guid.Empty;
            }
        }
    

        public List<TicketTrackingReportDTO> GetTicketTrackingReport()
        {
            var rawData = _context.Tickets
                .Where(t => t.CreatedOn.HasValue)
                .GroupBy(t => new
                {
                    Year = t.CreatedOn.Value.Year,
                    Month = t.CreatedOn.Value.Month,
                    Day = t.CreatedOn.Value.Day
                })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Day = g.Key.Day,
                    NewTickets = g.Count(),
                    DeferredTickets = g.Count(t => t.StateId == 1),
                    CompleteTickets = g.Count(t => t.StateId == 2),
                    OnholdTickets = g.Count(t => t.StateId == 3),
                    ResolvedTickets = g.Count(t => t.StateId == 4),
                    OpenTickets = g.Count(t => t.StateId == 5),
                    InProgressTickets = g.Count(t => t.StateId == 6),
                    CanceledTickets = g.Count(t => t.StateId == 7),
                    RejectedTickets = g.Count(t => t.StateId == 8),
                    DraftTickets = g.Count(t => t.StateId == 9),
                    ReopenTicketTickets = g.Count(t => t.StateId == 10),
                    CreatedTickets = g.Count(t => t.StateId == 11),
                    LeadTime = g.Where(t => t.StateId == 4 || t.StateId == 2)
                                .Sum(t =>
                                    (t.StartDate.HasValue && t.DueDate.HasValue)
                                        ? DbFunctions.DiffSeconds(t.StartDate, t.DueDate)
                                        : 0)
                })
                .ToList();

            var result = rawData.Select(data => new TicketTrackingReportDTO
            {
                Date = new DateTime(data.Year, data.Month, data.Day),
                NewTickets = data.NewTickets,
                OpenTickets = data.OpenTickets,
                ResolvedTickets = data.ResolvedTickets,
                DeferredTickets = data.DeferredTickets,
                CompleteTickets = data.CompleteTickets,
                OnholdTickets = data.OnholdTickets,
                CanceledTickets = data.CanceledTickets,
                InProgressTickets = data.InProgressTickets,
                RejectedTickets = data.RejectedTickets,
                DraftTickets = data.DraftTickets,
                ReopenTicketTickets = data.ReopenTicketTickets,
                CreatedTickets = data.CreatedTickets,
                LeadTime = TimeSpan.FromSeconds(data.LeadTime ?? 0)
            }).ToList();

            return result;
        }

        public List<TicketTrackingReportDTO> GetTicketTrackingReportbyuserid()
        {
            var loggedInUserId = GetLoggedInUserId();

            var rawData = _context.Tickets
                .Where(t => t.CreatedOn.HasValue & t.Createdby == loggedInUserId)
                .GroupBy(t => new
                {
                    Year = t.CreatedOn.Value.Year,
                    Month = t.CreatedOn.Value.Month,
                    Day = t.CreatedOn.Value.Day
                })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Day = g.Key.Day,
                    NewTickets = g.Count(),
                    DeferredTickets = g.Count(t => t.StateId == 1),
                    CompleteTickets = g.Count(t => t.StateId == 2),
                    OnholdTickets = g.Count(t => t.StateId == 3),
                    ResolvedTickets = g.Count(t => t.StateId == 4),
                    OpenTickets = g.Count(t => t.StateId == 5),
                    InProgressTickets = g.Count(t => t.StateId == 6),
                    CanceledTickets = g.Count(t => t.StateId == 7),
                    RejectedTickets = g.Count(t => t.StateId == 8),
                    DraftTickets = g.Count(t => t.StateId == 9),
                    ReopenTicketTickets = g.Count(t => t.StateId == 10),
                    CreatedTickets = g.Count(t => t.StateId == 11),
                    LeadTime = g.Where(t => t.StateId == 4 || t.StateId == 2)
                                .Sum(t =>
                                    (t.StartDate.HasValue && t.DueDate.HasValue)
                                        ? DbFunctions.DiffSeconds(t.StartDate, t.DueDate)
                                        : 0)
                })
                .ToList();

            var result = rawData.Select(data => new TicketTrackingReportDTO
            {
                Date = new DateTime(data.Year, data.Month, data.Day),
                NewTickets = data.NewTickets,
                OpenTickets = data.OpenTickets,
                ResolvedTickets = data.ResolvedTickets,
                DeferredTickets = data.DeferredTickets,
                CompleteTickets = data.CompleteTickets,
                OnholdTickets = data.OnholdTickets,
                CanceledTickets = data.CanceledTickets,
                InProgressTickets = data.InProgressTickets,
                RejectedTickets = data.RejectedTickets,
                DraftTickets = data.DraftTickets,
                ReopenTicketTickets =data.ReopenTicketTickets,
                CreatedTickets = data.CreatedTickets,

                LeadTime = TimeSpan.FromSeconds(data.LeadTime ?? 0)
            }).ToList();

            return result;
        }




        public void UpdateTicketsResolutionPerformance(int selectedYear, string selectedQuarter)
        {
            try
            {
                if (selectedYear != 0 && !string.IsNullOrEmpty(selectedQuarter))
                {
                    var sqlQuery = "EXEC [dbo].[UpdateTicketsResolutionPerformance] @SelectedYear, @SelectedQuarter";
                    _context.Database.ExecuteSqlCommand(sqlQuery,
                        new SqlParameter("@SelectedYear", selectedYear),
                        new SqlParameter("@SelectedQuarter", selectedQuarter));
                }
                else
                {
                    Console.WriteLine("Year or Quarter is not selected properly.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while calling the stored procedure: {ex.Message}");
            }
        }


        public List<WorkHourReportDTO> GetWorkHourBasedTicketResolutionReport(int selectedYear)
        {
            try
            {
                if (selectedYear != 0)
                {
                    var sqlQuery = "EXEC [dbo].[GetWorkHourBasedTicketResolutionReport] @SelectedYear";
                    var parameter = new SqlParameter("@SelectedYear", selectedYear);

                    var result = _context.Database.SqlQuery<WorkHourReportDTO>(sqlQuery, parameter).ToList();

                    return result;
                }
                else
                {
                    Console.WriteLine("Year or Quarter is not selected properly.");
                    return new List<WorkHourReportDTO>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while calling the stored procedure: {ex.Message}");
                return new List<WorkHourReportDTO>();
            }
        }




        public List<YearItem> GetUniqueYears()
        {
            return _context.Tickets
                           .Where(x => x.StartDate.HasValue)
                           .Select(x => new YearItem { Year = x.StartDate.Value.Year })
                           .Distinct()
                           .ToList();
        }

        public class YearItem
        {
            public int Year { get; set; }
        }


        public List<QuarterItem> GetUniqueQuartersByYear(int selectedYear)
        {
            return _context.Tickets
                           .Where(x => x.StartDate.HasValue && x.StartDate.Value.Year == selectedYear)
                           .AsEnumerable()
                           .GroupBy(x => GetQuarter(x.StartDate.Value))
                           .Select(g => new QuarterItem { Quarter = g.Key })
                           .ToList();
        }

        private string GetQuarter(DateTime date)
        {
            if (date.Month >= 1 && date.Month <= 3)
                return "Q1";
            if (date.Month >= 4 && date.Month <= 6)
                return "Q2";
            if (date.Month >= 7 && date.Month <= 9)
                return "Q3";
            return "Q4";
        }

        public class QuarterItem
        {
            public string Quarter { get; set; }
        }


        public List<HelpDesk.Db.TicketsResolutionPerformance_Report> GetDataByYearAndQuarter(int year, string quarter)
        {
            return _context.TicketsResolutionPerformance_Report
                           .Where(x => x.Year == year && x.Quarter == quarter)
                           .ToList();
        }





        public List<KPIsDTO> GetKPIsValidationData()
        {
            var KPIsValidation = (from t in _context.KPI
                                  join kpiD in _contextGiza.Departments on t.DepartmentID equals kpiD.DepartmentID into kpiDj
                                  from kpiD in kpiDj.DefaultIfEmpty()

                                  join kpi in _context.KPIs on t.KPI_ID equals kpi.ID into kpij
                                  from kpi in kpij.DefaultIfEmpty()

                                  join kpit in _context.KPIsTarget on t.KPI_ID equals kpit.KPI_ID into kpitj
                                  from kpit in kpitj.DefaultIfEmpty()

                                  join kpiw in _context.KPIsWeight on t.KPI_ID equals kpiw.KPI_ID into kpiwj
                                  from kpiw in kpiwj.DefaultIfEmpty()

                                  select new KPIsDTO
                                  {
                                      DepartmentName = kpiD.DepartmentName,
                                      KPI_Name = kpi.KPI_Name,
                                      KPIsTarget = kpit.Target ?? "N/A",
                                      Formulas = t.Formulas,
                                      Weight = kpiw != null ? kpiw.Weight : 0,
                                      Results = t.Results,
                                      Achieved = t.Achieved,
                                      KPIDepartmentPercentage = t.KPIDepartmentPercentage,
                                      Quarter = t.Quarter,
                                      Year = t.Year,

                                      Q1 = t.Quarter == "Q1" ? t.KPIDepartmentPercentage.ToString() : "",
                                      Q2 = t.Quarter == "Q2" ? t.KPIDepartmentPercentage.ToString() : "",
                                      Q3 = t.Quarter == "Q4" ? t.KPIDepartmentPercentage.ToString() : "",
                                      Q4 = t.Quarter == "Q4" ? t.KPIDepartmentPercentage.ToString() : "",
                                  }).ToList();

            return KPIsValidation;
        }


        public List<GetKPIsReportDTO> GetKPIsValidationReport()
        {
            return _context.Database.SqlQuery<GetKPIsReportDTO>("EXEC GetKPIsValidationReport").ToList();
        }



    }
}