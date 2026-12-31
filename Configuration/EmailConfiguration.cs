using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mitc_report_Update.Configuration
{
    public class EmailConfiguration
    {
        public string FromEmail { get; set; } = "greatmoh007@gmail.com";
        public string FromName { get; set; } = "MITCRMS";
        public string LoginUrl { get; set; } = "https://rms.mitctechnicalcollege.org/";
    }
}