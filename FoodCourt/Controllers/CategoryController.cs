using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FoodCourt.Framework.Helpers;
using FoodCourt.Framework.Models;
using FoodCourt.Service.CategoryService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodCourt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : FoodCourtController
    {
        private ICategoryService service;
        public CategoryController(ExtensionSettings extensionSettings, MyUserManager userManager,
            ICategoryService service)
            : base(extensionSettings, userManager)
        {
            this.service = service;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<dynamic> GetCategories()
        {
            return await ExecuteInMonitoring(async () =>
            {
                return await service.GetActiveCategoriesAsync();
            });
        }
    }
}
