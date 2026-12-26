using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Werewolf.Database;

[PrimaryKey(nameof(GroupId), nameof(PlayerId))]
[Table("GroupAdmin")]
public partial class GroupAdmin
{
    public int GroupId { get; set; }

    public int PlayerId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public virtual Group Group { get; set; }

    [ForeignKey(nameof(PlayerId))]
    public virtual Player Player { get; set; }
}

