using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Werewolf.Database;

[Table("Admin")]
public partial class Admin
{
    [Key]
    public int UserId { get; set; }
}

