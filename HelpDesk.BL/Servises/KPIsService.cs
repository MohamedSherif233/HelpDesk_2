using HelpDesk.Db;
using HelpDesk.Db.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.BL.Servises
{
    public class KPIsService
    {
        private readonly HelpDesk.Db.Giza _context;
        private readonly HelpDesk.Db.Membership.Con_GIZA _contextGiza;

        public KPIsService(HelpDesk.Db.Giza context, HelpDesk.Db.Membership.Con_GIZA con_GIZA)
        {
            _context = context;
            _contextGiza = con_GIZA;
        }


        public List<HelpDesk.Db.KPIs> GetKPIs()
        {
            return _context.KPIs.Where(kpi => kpi.IsActive == true).ToList();
        }
        public List<KPIWithDetailsDTO> GetKPIsWithDetails()
        {
            return _context.KPIs
                .Where(kpi => kpi.IsActive == true)
                .Select(kpi => new KPIWithDetailsDTO
                {
                    KPI_ID = kpi.ID,
                    KPI_Name = kpi.KPI_Name,
                    Target = _context.KPIsTarget
                                .Where(t => t.KPI_ID == kpi.ID)
                                .Select(t => t.Target)
                                .FirstOrDefault(),
                    Weight = _context.KPIsWeight
                                .Where(w => w.KPI_ID == kpi.ID)
                                .Select(w => w.Weight)
                                .FirstOrDefault()
                })
                .ToList();
        }


        public HelpDesk.Db.KPIsTarget GetKPIsTarget(int kpiId)
        {
            return _context.KPIsTarget.FirstOrDefault(x => x.KPI_ID == kpiId);
        }

        public void AddKPIs(int departmentID, string quarter, int Year, int kpi_id, int kpistarget, string formulas, int weight, string results, int achieved, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var targetRecord = _context.KPIsTarget.FirstOrDefault(t => t.KPI_ID == kpi_id);
                    if (targetRecord != null && kpistarget == 0)
                    {
                        kpistarget = targetRecord.ID;
                    }

                    var weightRecord = _context.KPIsWeight.FirstOrDefault(t => t.KPI_ID == kpi_id);
                    if (weightRecord != null)
                    {
                        weight = weightRecord.Weight;
                    }
                    else
                    {
                        weight = 0;
                    }

                    int kpiDepartmentPercentage = (achieved * weight) / 100;

                    var newKPI = new HelpDesk.Db.KPI
                    {
                        DepartmentID = departmentID,
                        Quarter = quarter,
                        Year = Year,
                        KPI_ID = kpi_id,
                        KPIsTarget_ID = kpistarget,
                        Formulas = formulas,
                        Weight_ID = weightRecord != null ? weightRecord.ID : 0,
                        Results = results,
                        Achieved = achieved,
                        KPIDepartmentPercentage = kpiDepartmentPercentage,
                        Createdby = createdby,
                        CreatedOn = DateTime.Now
                    };

                    _context.KPI.Add(newKPI);
                    _context.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }


        public void UpdateKPIs(int validationId, int kpi_id, int kpistarget, string formulas, int weight, string results, int achieved)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var kpiValidation = _context.KPI.FirstOrDefault(k => k.ID == validationId);
                    if (kpiValidation != null)
                    {

                        kpiValidation.KPI_ID = kpi_id;
                        kpiValidation.KPIsTarget_ID = kpistarget;
                        kpiValidation.Formulas = formulas;
                        kpiValidation.Weight_ID = weight;
                        kpiValidation.Results = results;
                        kpiValidation.Achieved = achieved;
                        kpiValidation.KPIDepartmentPercentage = (achieved * weight) / 100;


                        _context.SaveChanges();
                        transaction.Commit();
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public bool DeleteKPIRecord(int id)
        {
            try
            {
                var record = _context.KPI.FirstOrDefault(k => k.ID == id);
                if (record != null)
                {
                    _context.KPI.Remove(record);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<KPIsDTO> GetKPIs(bool fetchNewData = false)
        {
            if (!fetchNewData)
            {
                return new List<KPIsDTO>();
            }

            var KPI = (from t in _context.KPI
                                  select new KPIsDTO
                                  {
                                      ID = t.ID,
                                      DepartmentName = _contextGiza.Departments
                                                          .Where(d => d.DepartmentID == t.DepartmentID)
                                                          .Select(d => d.DepartmentName)
                                                          .FirstOrDefault(),

                                      Quarter = t.Quarter,
                                      Year = t.Year,

                                      KPI_Name = _context.KPIs
                                                          .Where(k => k.ID == t.KPI_ID)
                                                          .Select(k => k.KPI_Name)
                                                          .FirstOrDefault(),

                                      KPIsTarget = _context.KPIsTarget
                                                          .Where(kpit => kpit.ID == t.KPIsTarget_ID)
                                                          .Select(kpit => kpit.Target)
                                                          .FirstOrDefault() ?? "N/A",

                                      Formulas = t.Formulas,

                                      Weight = _context.KPIsWeight
                                                      .Where(w => w.ID == t.Weight_ID)
                                                      .Select(w => w.Weight)
                                                      .FirstOrDefault(),

                                      Results = t.Results,
                                      Achieved = t.Achieved,
                                      KPIDepartmentPercentage = t.KPIDepartmentPercentage
                                  }).ToList();

            return KPI;

        }
        public List<KPIsDTO> GetAllKPIs()
        {
            var kpiData = _context.KPI.ToList();

            var kpis = _context.KPIs.ToList();
            var kpiTargets = _context.KPIsTarget.ToList();
            var kpiWeights = _context.KPIsWeight.ToList();

            var departments = _contextGiza.Departments.ToList();

            var result = kpiData.Select(t =>
            {
                var department = departments.FirstOrDefault(d => d.DepartmentID == t.DepartmentID);
                var kpi = kpis.FirstOrDefault(k => k.ID == t.KPI_ID);
                var target = kpiTargets.FirstOrDefault(k => k.ID == t.KPIsTarget_ID);
                var weight = kpiWeights.FirstOrDefault(w => w.ID == t.Weight_ID);

                return new KPIsDTO
                {
                    ID = t.ID,
                    DepartmentName = department?.DepartmentName ?? "N/A",
                    Quarter = t.Quarter,
                    Year = t.Year,
                    KPI_Name = kpi?.KPI_Name ?? "N/A",
                    KPIsTarget = target?.Target ?? "N/A",
                    Formulas = t.Formulas,
                    Weight = weight?.Weight ?? 0,
                    Results = t.Results,
                    Achieved = t.Achieved,
                    KPIDepartmentPercentage = t.KPIDepartmentPercentage
                };
            }).ToList();

            return result;
        }
        public void AddKPI(string kpiName, string target, int weight)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var kpi = new KPIs
                    {
                        KPI_Name = kpiName,
                        IsActive = true
                    };
                    _context.KPIs.Add(kpi);
                    _context.SaveChanges(); 

                    var kpiTarget = new KPIsTarget
                    {
                        Target = target,
                        KPI_ID = kpi.ID, 
                    };
                    _context.KPIsTarget.Add(kpiTarget);

                    var kpiWeight = new KPIsWeight
                    {
                        Weight = weight,
                        KPI_ID = kpi.ID, 
                    };
                    _context.KPIsWeight.Add(kpiWeight);

                    _context.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
