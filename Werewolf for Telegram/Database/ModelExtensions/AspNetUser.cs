using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Werewolf.Database
{
    public partial class AspNetUser
    {
        [NotMapped]
        public IEnumerable<string> SelectedRoles { get; set; }
    }
}
