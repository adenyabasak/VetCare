using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;
using VetCare.WebUI.ViewModels;

namespace VetCare.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IGenericService<Product> _products;
        private readonly IGenericService<Category> _categories;
        private readonly IGenericService<Order> _orders;
        private readonly IGenericService<Pet> _pets;
        private readonly IGenericService<PetOwner> _petOwners;
        private readonly IGenericService<Veterinarian> _veterinarians;
        private readonly IGenericService<Appointment> _appointments;
        private readonly UserManager<AppUser> _userManager;

        public DashboardController(
            IGenericService<Product> products,
            IGenericService<Category> categories,
            IGenericService<Order> orders,
            IGenericService<Pet> pets,
            IGenericService<PetOwner> petOwners,
            IGenericService<Veterinarian> veterinarians,
            IGenericService<Appointment> appointments,
            UserManager<AppUser> userManager)
        {
            _products = products;
            _categories = categories;
            _orders = orders;
            _pets = pets;
            _petOwners = petOwners;
            _veterinarians = veterinarians;
            _appointments = appointments;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _userManager
                .GetUsersInRoleAsync("Customer");

            var model = new DashboardViewModel
            {
                TotalProducts = await _products.CountAsync(),
                TotalCategories = await _categories.CountAsync(),
                TotalOrders = await _orders.CountAsync(),
                TotalPets = await _pets.CountAsync(),
                TotalPetOwners = await _petOwners.CountAsync(),
                TotalVeterinarians =
                    await _veterinarians.CountAsync(),
                TotalAppointments =
                    await _appointments.CountAsync(),
                TotalCustomers = customers.Count,
                LowStockProducts = await _products.CountAsync(
                    x => x.StockQuantity <= x.CriticalStockLevel)
            };

            return View(model);
        }
    }
}