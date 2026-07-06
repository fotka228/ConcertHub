using ConcertHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;

namespace ConcertHub.Controllers
{
    public class BookingController : Controller
    {
        private readonly ILogger<BookingController> _logger;
        private readonly IConfiguration _configuration;

        // Значення-заглушка, яке вважається "порожнім" / дефолтним
        private const string DefaultTokenPlaceholder = "REPLACE_ME";

        public BookingController(ILogger<BookingController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new BookingViewModel());
        }

        // Рівень Information: клік на перегляд схеми залу
        [HttpGet]
        public IActionResult ViewLayout()
        {
            _logger.LogInformation("Користувач переглянув схему залу фестивалю.");
            return Redirect("https://via.placeholder.com/800x400?text=Схема+Залу");
        }

        // Рівень Information: успішний вибір квитка у Фан-зону
        [HttpPost]
        public IActionResult BookFanZone()
        {
            _logger.LogInformation("Користувач успішно обрав квиток у Фан-зону.");

            var model = new BookingViewModel
            {
                TicketType = "Фан-зона",
                Quantity = 1
            };

            ViewBag.Message = "Ви обрали Фан-зону. Заповніть email для оплати.";
            return View("Index", model);
        }

        // Рівень Warning, Error та перевірка платіжного токена
        [HttpPost]
        public IActionResult ProcessPayment(BookingViewModel model)
        {
            // --- Перевірка платіжного секрету ---
            var paymentToken = _configuration["PaymentSettings:ApiSecretToken"];

            if (string.IsNullOrWhiteSpace(paymentToken) || paymentToken == DefaultTokenPlaceholder)
            {
                _logger.LogError(
                    "Платіжний токен не налаштовано або має дефолтне значення. " +
                    "Транзакцію для {Email} відхилено.", model.CustomerEmail ?? "невідомий");

                ModelState.AddModelError(string.Empty,
                    "Платіжний сервіс тимчасово недоступний. Зверніться до адміністратора.");
                return View("Index", model);
            }

            // Рівень Warning: підозріла кількість квитків
            if (model.Quantity > 10)
            {
                _logger.LogWarning(
                    "Підозріла активність (можлива спекуляція): спроба замовити {Quantity} квитків " +
                    "за один раз на Email: {Email}.",
                    model.Quantity, model.CustomerEmail ?? "не вказано");

                ModelState.AddModelError("Quantity",
                    "Максимальна кількість квитків для одного замовлення — 10 шт.");
                return View("Index", model);
            }

            if (string.IsNullOrEmpty(model.CustomerEmail))
            {
                ModelState.AddModelError("CustomerEmail", "Вкажіть Email для отримання квитка.");
                return View("Index", model);
            }

            // --- Симуляція успішної транзакції ---
            _logger.LogInformation(
                "Оплата успішна. Тип квитка: {TicketType}, Кількість: {Quantity}, Email: {Email}.",
                model.TicketType, model.Quantity, model.CustomerEmail);

            ViewBag.SuccessMessage =
                $"✅ Транзакцію підтверджено! Квитки ({model.TicketType} × {model.Quantity}) " +
                $"надіслано на {model.CustomerEmail}.";

            return View("Index", new BookingViewModel());
        }
    }
}