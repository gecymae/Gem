using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqresIntegratedApplication.Integration.ReqresIntegration.Entities
{
    public class Resource
    {
        public int Page { get; set; }
        public int PerPage { get; set; }
        public int Total { get; set; }
        public int TotalPage { get; set; }
        public List<ResourceData>? Data { get; set; }
    }
}
