using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Werewolf.Interfaces;

namespace Werewolf.Database;

[Table("Player")]
public partial class Player //: IUser
{
    [Key]
    public Int32 Id { get; set; }

    /// <summary>
    ///  The name of the platform the group belongs too
    /// </summary>
    [StringLength(20)]
    public String Platform { get; set; }

    /// <summary>
    /// The platform ID of the player
    /// </summary>
    public Int64 PlatformId { get; set; }

    [Required]
    public String Name { get; set; }

    public String UserName { get; set; }

    public bool? Banned { get; set; }

    public string BannedBy { get; set; }

    public bool? HasPM { get; set; }

    public string BanReason { get; set; }

    public string ImageFile { get; set; }

    public string Language { get; set; }

    public int? TempBanCount { get; set; }

    public bool? HasPM2 { get; set; }

    public bool? HasDebugPM { get; set; }

    public long? Achievements { get; set; }

    [StringLength(128)]
    public string WebUserId { get; set; }

    public int? DonationLevel { get; set; }

    public bool? Founder { get; set; }

    public string CustomGifSet { get; set; }

    public bool? GifPurchased { get; set; }

    [MaxLength(50)]
    public byte[] NewAchievements { get; set; }

    [InverseProperty("Killer")]
    public virtual ICollection<GameKill> GameKills { get; set; } = new List<GameKill>();

    [InverseProperty("Player")]
    public virtual ICollection<GamePlayer> GamePlayers { get; set; } = new List<GamePlayer>();

    [InverseProperty(nameof(GameKill.Victim))]
    public virtual ICollection<GameKill> GameKillsAsVictim { get; set; } = new List<GameKill>();

    [InverseProperty(nameof(GroupAdmin.Player))]
    public virtual ICollection<GroupAdmin> GroupAdmins { get; set; } = new List<GroupAdmin>();

    [InverseProperty(nameof(PlayerStat.Player))]
    public virtual ICollection<PlayerStat> PlayerStats { get; set; } = new List<PlayerStat>();

    [InverseProperty(nameof(Group.NotifyPlayers))]
    public virtual ICollection<Group> NotifyGroups { get; set; } = new List<Group>();
}

