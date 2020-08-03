using System;
using System.Threading.Tasks;
using com.API.Models;
using com.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace com.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountsService accountsService;

        public AccountsController(IAccountsService accountsService)
        {
            this.accountsService = accountsService;
        }

        // GET: api/Products
        [HttpPost]
        public async Task<ActionResult<UserForReturn>> CompleteRegistration(UserForAdd userForAdd)
        {
            if (string.IsNullOrWhiteSpace(userForAdd.Code) || userForAdd.Code != "nTSuKsKuj45n8jGHBeMUMn8v")
                return BadRequest();

            return await accountsService.Add(userForAdd);
        }

        //// GET: api/Brands
        //[HttpGet]
        //public async Task<ActionResult<SearchResult<BrandForReturn>>> Get()
        //{
        //    return await brandsService.Find<BrandForReturn>();
        //}

        //// GET api/Brands/5
        //[HttpGet("{referenceId}")]
        //public async Task<ActionResult<BrandForReturn>> GetByReferenceId(Guid referenceId)
        //{
        //   await  brandsService.MarkAsDeletedAsync(referenceId);
        //    return await brandsService.GetByReferenceId<BrandForReturn>(referenceId);
        //}


    }
}
