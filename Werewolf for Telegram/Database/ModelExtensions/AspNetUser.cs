using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database
{
    public partial class AspNetUser
    {
        [NotMapped]
        public IEnumerable<string> SelectedRoles { get; set; }
    }
}
