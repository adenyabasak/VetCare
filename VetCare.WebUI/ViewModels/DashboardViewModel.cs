namespace VetCare.WebUI.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalPets { get; set; }
        public int TotalPetOwners { get; set; }
        public int TotalVeterinarians { get; set; }
        public int TotalAppointments { get; set; }
        public int LowStockProducts { get; set; }
    }
}