using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.DTOs.Reports
{
    public class UserExcelReportDto
    {
        public bool FirstName { get; set; }
        public bool LastName { get; set; }
        public bool PhoneNumber { get; set; }
        public bool Province { get; set; }
        public bool City { get; set; }
    }

}
