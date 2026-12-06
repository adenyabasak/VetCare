
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;

namespace VetCare.WebUI.Controllers
{
    [Authorize(Roles = "Customer")]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<AppUser> _userManager;

        public OrdersController(
            IOrderService orderService,
            UserManager<AppUser> userManager)
        {
            _orderService = orderService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            var orders =
                await _orderService.GetUserOrdersAsync(user.Id);

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            var order =
                await _orderService.GetUserOrderAsync(
                    user.Id, id);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
