namespace Api.DTOs.Dashboard;

public class DashboardResponse
{
    public int PropertiesCount { get; set; }
    public int ReservationsTotal { get; set; }
    public int ReservationsActive { get; set; }
    public int ReservationsUpcoming { get; set; }

    public decimal TotalRevenue { get; set; }
    public decimal RevenueLast30Days { get; set; }

    public int TasksPending { get; set; }
    public int TasksInProgress { get; set; }
    public int TasksCompleted { get; set; }

    public double OccupancyPercent { get; set; }

    public List<UpcomingReservationDto> UpcomingReservations { get; set; } = new();
}

public class UpcomingReservationDto
{
    public Guid Id { get; set; }
    public string PropertyName { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}