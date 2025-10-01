using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqresIntegratedApplication.Integration.ReqresIntegration.Entities
{

    public class User
    {
        public int Page { get; set; }
        public int PerPage { get; set; }
        public int Total { get; set; }
        public int TotalPage { get; set; }
        public List<UserData> Data { get; set; }
        public User(int page, int per_page, int total, int total_page, List<UserData> data) 
        {
            Page = page;
            PerPage = per_page;
            Total = total;
            TotalPage = total_page;
            Data = data;
        }
    }

}
