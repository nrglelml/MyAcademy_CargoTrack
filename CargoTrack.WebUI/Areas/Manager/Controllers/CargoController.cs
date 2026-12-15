using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.Cargos;
using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.Business.Services.Customers;
using CargoTrack.Business.Services.Pricing;
using CargoTrack.Business.Services.TransferCenters;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.Entity.Constants;
using CargoTrack.Entity.Extensions;
using CargoTrack.WebUI.Areas.Manager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CargoTrack.WebUI.Areas.Manager.Controllers
{
    public class CargoController(ICargoService _cargoService,
                                 ICargoWorkflowService _workflowService,
                                 ICargoPricingService _pricingService,
                                 IBranchService _branchService,
                                 ITransferCenterService _transferCenterService,
                                 ICurrentUserService _currentUser,
                                 ICustomerService _customerService) : BaseManagerController
    {

        public async Task<IActionResult> Index([FromQuery] CargoListFilterDto filter)
        {
            if (_currentUser.IsInRole(RoleNames.Admin))
            {
                var branches = await _branchService.GetAllAsync();
                ViewBag.Branches = branches
                    .Select(b => new SelectListItem($"{b.Name} ({b.City?.Name})", b.Id.ToString(), b.Id == filter.BranchId))
                    .ToList();
            }
            var page = await _cargoService.GetListAsync(filter);
            return View(new ManagerCargoListViewModel { Filter = filter, Page = page });
        }
        // Günlük operasyon: şubenin iş kuyrukları (çıkış bekleyen, dağıtıma çıkacak, dağıtımda, iade, bugün teslim)
        public async Task<IActionResult> Operations(Guid? branchId)
        {
            if (_currentUser.IsInRole(RoleNames.Admin))
            {
                var branches = await _branchService.GetAllAsync();
                ViewBag.Branches = branches
                    .Select(b => new SelectListItem($"{b.Name} ({b.City?.Name})", b.Id.ToString(), b.Id == branchId))
                    .ToList();
            }

            return View(await _cargoService.GetDailyOperationsAsync(branchId));
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var dto = new CreateCargoDto
            {
                // Manager için gönderici şubesi kendi şubesidir; Admin formda seçer
                OriginBranchId = await _currentUser.GetBranchIdAsync() ?? Guid.Empty
            };

            await LoadCreateLookupsAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCargoDto createCargoDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var created = await _cargoService.CreateAsync(createCargoDto);
                    TempData["success"] = $"Kargo kabul edildi. Takip numarası: {created.TrackCode} · " +
                        $"Ücret: {created.Price:C2} · Tahmini teslim: {created.EstimatedDeliveryDate:dd.MM.yyyy} · " +
                        "Etiketi yazdırıp pakete yapıştırmayı unutmayın.";
                    return RedirectToAction(nameof(Detail), new { id = created.Id });
                }
                catch (BusinessRuleException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await LoadCreateLookupsAsync();
            return View(createCargoDto);
        }

        // Formdaki "Ücreti Hesapla" butonu (fetch ile çağrılır, JSON döner)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CalculatePrice(CalculatePriceDto calculatePriceDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Distinct();
                return BadRequest(new { errors });
            }

            // İş kuralı hatası (pasif şube, fiyat kuralı yok ...) GlobalExceptionHandler'da 400 JSON'a çevrilir
            var quote = await _pricingService.CalculateAsync(calculatePriceDto);
            return Json(new
            {
                desi = quote.Desi.ToString("N2"),
                chargeableWeight = quote.ChargeableWeight.ToString("N2"),
                distanceType = quote.DistanceType.GetDisplayName(),
                basePrice = quote.BasePrice.ToString("C2"),
                extraWeightPrice = quote.ExtraWeightPrice.ToString("C2"),
                additionalServicesPrice = quote.AdditionalServicesPrice.ToString("C2"),
                totalPrice = quote.TotalPrice.ToString("C2"),
                estimatedDeliveryDays = quote.EstimatedDeliveryDays,
                estimatedDeliveryDate = quote.EstimatedDeliveryDate.ToString("dd MMMM yyyy dddd")
            });

        }

        public async Task<IActionResult> Detail(Guid id)
        {
            var cargo = await _cargoService.GetDetailAsync(id);

            var model = new ManagerCargoDetailViewModel
            {
                Cargo = cargo,
                AllowedStatuses = await _workflowService.GetAllowedNextStatusesAsync(id),
                TransferCenters = await _transferCenterService.GetActiveAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(ChangeCargoStatusDto changeCargoStatusDto)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = FirstError();
                return RedirectToAction(nameof(Detail), new { id = changeCargoStatusDto.CargoId });
            }

            try
            {
                var deliveryCode = await _workflowService.ChangeStatusAsync(changeCargoStatusDto);
                TempData["success"] = $"Kargo durumu '{changeCargoStatusDto.NewStatus.GetDisplayName()}' olarak güncellendi.";

                // Gerçek sistemde kod alıcıya SMS ile gönderilir; bu projede ekranda gösterilerek simüle edilir
                if (deliveryCode is not null)
                    TempData["info"] = $"Teslimat kodu alıcıya SMS ile gönderildi (simülasyon). Kod: {deliveryCode}";
            }
            catch (BusinessRuleException ex)
            {
                TempData["error"] = ex.Message;
            }

            return RedirectToAction(nameof(Detail), new { id = changeCargoStatusDto.CargoId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deliver(DeliverCargoDto deliverCargoDto)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = FirstError();
                return RedirectToAction(nameof(Detail), new { id = deliverCargoDto.CargoId });
            }

            try
            {
                await _workflowService.DeliverAsync(deliverCargoDto);
                TempData["success"] = "Kargo teslim edildi.";
            }
            catch (BusinessRuleException ex)
            {
                TempData["error"] = ex.Message;
            }

            return RedirectToAction(nameof(Detail), new { id = deliverCargoDto.CargoId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReportFailure(FailedDeliveryDto failedDeliveryDto)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = FirstError();
                return RedirectToAction(nameof(Detail), new { id = failedDeliveryDto.CargoId });
            }

            try
            {
                await _workflowService.ReportFailedDeliveryAsync(failedDeliveryDto);
                TempData["success"] = "Başarısız teslimat denemesi kaydedildi.";
            }
            catch (BusinessRuleException ex)
            {
                TempData["error"] = ex.Message;
            }

            return RedirectToAction(nameof(Detail), new { id = failedDeliveryDto.CargoId });
        }

        [HttpGet]
        public async Task<IActionResult> FindCustomer(string phoneNumber)
        {
            var customer = await _customerService.GetByPhoneNumberAsync(phoneNumber);
            if (customer is null)
                return Json(new { found = false });

            return Json(new
            {
                found = true,
                firstName = customer.FirstName,
                lastName = customer.LastName,
                email = customer.Email
            });
        }

        public async Task<IActionResult> Label(Guid id)
        {
            return View(await _cargoService.GetDetailAsync(id));
        }

        private async Task LoadCreateLookupsAsync()
        {
            var branches = await _branchService.GetAllAsync();
            ViewBag.Branches = branches
                .Select(b => new SelectListItem($"{b.Name} ({b.City?.Name})", b.Id.ToString()))
                .ToList();

            ViewBag.IsAdmin = _currentUser.IsInRole(RoleNames.Admin);

            var ownBranchId = await _currentUser.GetBranchIdAsync();
            ViewBag.OwnBranchName = branches.FirstOrDefault(b => b.Id == ownBranchId)?.Name;
        }

        private string FirstError()
            => ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()
               ?? "Form bilgileri geçersiz.";
    }
}
