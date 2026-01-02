using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Core
{
    public interface IReportRenderer
    {
        byte[] Render(ProcessedReport report);
        string GetContentType();
        string GetFileExtension();
    }
}
