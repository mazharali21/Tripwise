namespace TripWise.Web.Components.Admin.Data;

/// <summary>Platform preferences held in memory; they reset when the application restarts.</summary>
public static class AdminSettings
{
    public static string SupportEmail { get; set; } = "";
    public static string DefaultCurrency { get; set; } = "PKR";
    public static bool EmailNotifications { get; set; }
    public static bool MaintenanceMode { get; set; }
}
