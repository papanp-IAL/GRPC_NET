using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MulticontextDAL.Model
{
    public class TApplicationlog_1
    {
            [Key]
            public int AppId { get; set; }

            public string ?Name { get; set; }
    }
}
