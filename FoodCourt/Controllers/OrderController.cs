using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FoodCourt.Framework.ViewModels;
using System.Threading.Tasks;
using FoodCourt.Framework.Helpers;
using FoodCourt.Framework.Models;
using FoodCourt.Service.OrderService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodCourt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : FoodCourtController
    {
        private IOrderService service;
        public OrderController(ExtensionSettings extensionSettings, MyUserManager userManager, 
            IOrderService service) 
            : base(extensionSettings, userManager)
        {
            this.service = service;
        }

        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> PaymentWebhook(PaymentWebhookModel model, [FromHeader(Name = "X-Signature")] string signature)
        {
            bool valid;
            try
            {
                var key = Encoding.UTF8.GetBytes(extensionSettings.appSettings.SecretKey);
                using (var hmac = new HMACSHA256(key))
                {
                    var expected = hmac.ComputeHash(Encoding.UTF8.GetBytes(model.OrderId + ":" + model.Amount));
                    valid = CryptographicOperations.FixedTimeEquals(expected, Convert.FromBase64String(signature));
                }
            }
            catch (Exception)
            {
                valid = false;
            }
            if (!valid)
            {
                return Unauthorized();
            }
            await service.MarkAsPaidAsync(model.OrderId);
            return Ok();
        }



    }
}