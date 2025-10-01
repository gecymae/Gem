using ReqresIntegratedApplication.Integration.ReqresIntegration.Entities;
using ReqresIntegratedApplication.Integration.ReqresIntegration.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqresIntegratedApplication.Integration.ReqresIntegration.ReqresIntegration
{
    public class UserServices
    {
        protected readonly HttpClient httpClient;
        protected readonly string _baseURL;

        public UserServices(HttpClient httpClient, string baseURL)
        {
            httpClient = httpClient;
            _baseURL = baseURL;
        }   
        public async Task<User> PutUser(User user)
        {
            User requestBody = new User(user.Page, user.PerPage,user.Total, user.TotalPage, user.Data );
            UserManager userManager = new UserManager (httpClient, _baseURL, requestBody);
            return await userManager.Put();

        }
    }
}
