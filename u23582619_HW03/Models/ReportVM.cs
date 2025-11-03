using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23582619_HW03.Models
{
    public class TopProductRow
    {
        public string product_name { get; set; } // used as "label" for the chart, or Month label for the month dataset
        public string brand_name { get; set; }
        public int Count { get; set; }
    }

    public class ArchivedFile
    {
        public string Name { get; set; }         // filename with extension
        public string Description { get; set; }  // sidecar note
    }

    public class ReportVM
    {
        public List<TopProductRow> Data { get; set; } = new List<TopProductRow>();
        public List<ArchivedFile> Archive { get; set; } = new List<ArchivedFile>();

        // which dataset is currently selected: "top" or "month"
        public string Dataset { get; set; } = "top";
    }
}