using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReqresIntegratedApplication.Integration.ReqresIntegration.ReqresIntegration;

namespace ReqresIntegratedApplication.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public UserController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        [HttpPut]
        public async Task<IActionResult> PutUser()
        {
            string baseUrl = "https://reqres.in/api/users";
            UserServices userServices = new UserServices(_httpClient, baseUrl);

            return Ok(userServices);
        }
    }
}
