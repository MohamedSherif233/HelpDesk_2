using System;

namespace HelpDesk.Db.DTO
{
    public class TicketTrackingReportDTO
    {
        public DateTime Date { get; set; }
        public int NewTickets { get; set; }
        public int OpenTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int DeferredTickets { get; set; }
        public int CompleteTickets { get; set; }
        public int OnholdTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int CanceledTickets { get; set; }
        public int RejectedTickets { get; set; }
        public int DraftTickets { get; set; }
        public int ReopenTicketTickets { get; set; }
        public int CreatedTickets { get; set; }

        public TimeSpan LeadTime { get; set; }

        public string LeadTimeFormatted => $"{LeadTime.Hours:D2}:{LeadTime.Minutes:D2}:{LeadTime.Seconds:D2}";
    }
}