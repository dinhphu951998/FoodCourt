using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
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

        [HttpGet("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<dynamic> GetOrder(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            return await ExecuteInMonitoring(async () =>
            {
                return await service.GetOrderForUserAsync(id, userId);
            });
        }



    }
}