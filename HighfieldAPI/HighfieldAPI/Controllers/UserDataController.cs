using Microsoft.AspNetCore.Mvc;
using HighfieldAPI.Models;
using HighfieldAPI.Services;

namespace HighfieldAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserDataController : ControllerBase
    {
        [HttpGet(Name = "GetUserData")]
        public async Task<ActionResult<ResponseDto>> Get()
        {
            var userData = await UserDataService.GenerateUserData();
            return userData;
        }
    }
}
