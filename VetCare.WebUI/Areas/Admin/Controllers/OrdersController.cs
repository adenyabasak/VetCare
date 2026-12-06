
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;
using VetCare.Entities.Enums;

namespace VetCare.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly IGenericService<Order> _orderService;

        public OrdersController(
            IGenericService<Order> orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? search,
            OrderStatus? status)
        {
            search = search?.Trim();

            var orders = await _orderService.GetAllAsync(
                x =>
                    (string.IsNullOrEmpty(search) ||
                     x.OrderNumber.Contains(search) ||
                     x.RecipientName.Contains(search)) &&
                    (!status.HasValue ||
                     x.Status == status.Value),
                x => x.AppUser,
                x => x.Payment,
                x => x.OrderItems);

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(
                orders.OrderByDescending(x => x.OrderDate)
                      .ToList());
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var orders = await _orderService.GetAllAsync(
                x => x.Id == id,
                x => x.AppUser,
                x => x.Payment,
                x => x.OrderItems);

            var order = orders.FirstOrDefault();

            if (order == null)
                return NotFound();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id,
            OrderStatus status)
        {
            if (!ModelState.IsValid ||
                !Enum.IsDefined(typeof(OrderStatus), status))
            {
                TempData["Error"] =
                    "Geçersiz sipariş durumu.";

                return RedirectToAction(
                    nameof(Details), new { id });
            }

            var order = await _orderService.GetByIdAsync(id);

            if (order == null)
                return NotFound();

            if (order.Status == status)
            {
                TempData["Success"] =
                    "Sipariş durumu zaten güncel.";

                return RedirectToAction(
                    nameof(Details), new { id });
            }

            var validTransition = order.Status switch
            {
                OrderStatus.Pending =>
                    status == OrderStatus.Confirmed,

                OrderStatus.Confirmed =>
                    status == OrderStatus.Preparing,

                OrderStatus.Preparing =>
                    status == OrderStatus.Shipped,

                OrderStatus.Shipped =>
                    status == OrderStatus.Delivered,

                _ => false
            };

            if (!validTransition)
            {
                TempData["Error"] =
                    "Bu sipariş durumu değişikliğine izin verilmiyor.";

                return RedirectToAction(
                    nameof(Details), new { id });
            }

            order.Status = status;

            try
            {
                await _orderService.UpdateAsync(order);

                TempData["Success"] =
                    "Sipariş durumu başarıyla güncellendi.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Sipariş güncellenirken bir hata oluştu.";
            }

            return RedirectToAction(
                nameof(Details), new { id });
        }
    }
}
