namespace Schedule_Management.ViewModels
{
    public class AdminDashboardViewModel
    {
        // =========================
        // MAIN DASHBOARD COUNTS
        // =========================

        public int TotalUsers { get; set; }

        public int TotalCoaches { get; set; }

        public int TotalBookings { get; set; }

        public int TotalActivityTypes { get; set; }

        // =========================
        // BOOKING STATUS COUNTS
        // =========================

        public int UpcomingBookings { get; set; }

        public int CompletedBookings { get; set; }

        public int CancelledBookings { get; set; }

        // =========================
        // TODAY'S DATA
        // =========================

        public int TodayBookings { get; set; }


        // =========================
        // RECENT BOOKINGS
        // =========================

        public List<RecentBookingViewModel> RecentBookings { get; set; }  = new List<RecentBookingViewModel>();

        // LAST 7 DAYS BOOKING CHART
        public List<string> BookingChartLabels { get; set; }= new List<string>();
        public List<int> BookingChartData { get; set; } = new List<int>();

        public class RecentBookingViewModel
        {
            public int BookingId { get; set; }

            public string UserName { get; set; } = string.Empty;

            public string CoachName { get; set; } = string.Empty;

            public string ActivityName { get; set; } = string.Empty;

            // Appointment Date
            public DateOnly BookingDate { get; set; }

            // Appointment Time
            public TimeOnly StartTime { get; set; }

            public TimeOnly EndTime { get; set; }

            public string Status { get; set; } = string.Empty;
        }
}
}
