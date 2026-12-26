using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Werewolf.Interfaces;
using Werewolf.Enumerations;
using Werewolf.Node.Enumerations;
using Werewolf.Node.Models.Roles;
using Werewolf.Node.Helpers;

namespace Werewolf.Node.Models
{
    public class IPlayer
    {
        /// <summary>
        /// Reference to the user
        /// </summary>
        public IUser User { get; init; }

        public String PlatformName => this.User.PlatformName;
        public Int64 PlatformId => this.User.PlatformId;
        public String Name => this.User.Name;
        public IGamePlatform Platform => this.User.Platform;

        /// <summary>
        /// The players role
        /// </summary>
        public IRole PlayerRole
        {
            get
            {
                return this.Role.RoleValue; // _playerRole;
            }
            set
            {
                //_playerRole = value;
                this.Role = PlayerRoleFactory.Create(value);
            }
        }

        internal PlayerRole Role { get; set; }

        public Team Team => this.Role.Team;

        //[JsonConverter(typeof(JsonStringEnumConverter))]
        //public Team Team { get; set; } = Team.Village;


        /// <summary>
        /// Whether or not the player has used their ability this round
        /// </summary>
        public Boolean HasUsedAbility { get; set; } = false;

        /// <summary>
        /// Tracks wether or not the user's action (day/night) was executed. Needed especially for group actions such as wolves or cultists to prevent double execution.
        /// </summary>
        public Boolean ActionCompleted { get; internal set; }

        /// <summary>
        /// Choice of the player they want to use their ability on
        /// </summary>
        public Int64 Choice { get; set; } = 0;

        /// <summary>
        /// Secondary choice of the player they want to use their ability on. Used by Cupid amongst others.
        /// </summary>
        public Int64 Choice2 { get; set; } = 0;

        /// <summary>
        /// Whooops! you died...
        /// </summary>
        public Boolean IsDead { get; set; } = false;

        /// <summary>
        /// If this reaches 2, they are automatically executed
        /// </summary>
        public Int32 NonVote { get; set; } = 0;

        /// <summary>
        /// Indicates this person died overnight
        /// </summary>
        public Boolean DiedLastNight { get; set; }

        /// <summary>
        /// Number of people whom this player killed last night
        /// </summary>
        public Int32 KilledLastNight { get; set; } = 0;

        /// <summary>
        /// How many votes against them they have (lynching)
        /// </summary>
        public Int32 Votes { get; set; } = 0;

        /// <summary>
        /// Who lynched who? (For secret lynching)
        /// </summary>
        public Dictionary<IPlayer, Int32> VotedBy = new Dictionary<IPlayer, Int32>();

        /// <summary>
        /// For the gunner only
        /// </summary>
        public Int32 Bullet { get; set; } = 2;

        /// <summary>
        /// Werewolf gets drunk after killing the drunk, so sits out one turn
        /// </summary>
        public Boolean Drunk { get; set; } = false;

        /// <summary>
        /// Indicates whether user has PM'd the bot.  this is required by telegram.
        /// </summary>
        public Boolean HasPM { get; set; } = false;

        public Boolean Fled { get; set; } = false;


        public Int32 DayCult { get; set; } = 0;
        public Int64 RoleModel { get; set; } = 0;

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public IRole KilledByRole { get; set; }

        public Boolean DiedByVisitingKiller { get; set; } = false;
        public Boolean DiedByVisitingVictim { get; set; } = false;
        public Boolean DiedByFleeOrIdle { get; set; } = false;
        public Boolean WasSavedLastNight { get; set; } = false;
        public Boolean ChemistFailed { get; set; } = false;
        public Boolean Frozen { get; set; } = false;
        public Int32 DugGravesLastNight { get; set; } = 0;
        public Int32 StumbledGrave { get; set; } = 0;

        public Boolean InLove { get; set; } = false;
        public Int64 LoverId { get; set; } = 0;
        public Boolean Doused { get; set; } = false;
        public Boolean Burning { get; set; } = false;
        public Int32 DBPlayerId { get; set; } = 0;
        public Int32 DBGamePlayerId { get; set; } = 0;
        public DateTime TimeDied { get; set; } = DateTime.MaxValue;

        /// <summary>
        /// Currently only used for augur
        /// </summary>
        public List<IRole> SawRoles { get; set; } = new List<IRole>();
        public Boolean IsActionTracked { get; set; } = false;
        public Int32 BarVisits { get; set; } = 0;

        public String Language { get; set; } = "English";
        public Boolean Won { get; set; } = false;

        public QuestionAsked CurrentQuestion { get; set; }

        #region Achievement Related Stuff
        public BitArray NewAchievements { get; set; }

        public Boolean HasBeenVoted { get; set; } = false;
        public Boolean HasStayedHome { get; set; } = false;
        public Boolean HasRepeatedVisit { get; set; } = false;
        public HashSet<Int64> PlayersVisited { get; set; } = new HashSet<Int64>();
        public Int32 ChangedRolesCount { get; set; } = 0;
        public Int32 FirstToLynchCount { get; set; } = 0;
        public Int32 BulletHitBaddies { get; set; } = 0;
        public Int32 FoundBadRolesRowCount { get; set; } = 0;
        public Int32 FoolCorrectSeeCount { get; set; } = 0;
        public Int32 SerialKilledWolvesCount { get; set; } = 0;
        public Boolean PackHunter { get; set; } = false;
        public Boolean LastShotWasSKWolf { get; set; } = false;
        public Boolean DoubleKillEnding { get; set; } = false;
        public Boolean Bitten { get; set; }
        public List<Int64> CorrectSnooped { get; set; } = new List<Int64>();
        public Boolean SpeedDating { get; set; } = false;
        public Int32 FirstStone { get; set; } = 0;
        public Int32 CHHuntedCultCount { get; set; } = 0;
        public Int32 ClumsyCorrectLynchCount { get; set; } = 0;
        public Int32 AlphaConvertCount { get; set; } = 0;
        public Int32 GAGuardWolfCount { get; set; } = 0;
        public Int32 MayorLynchAfterRevealCount { get; set; } = 0;
        public Int32 VisitingSameNightCount { get; set; } = 0;
        public Int32 BeingVisitedSameNightCount { get; set; } = 0;
        public Int32 ChemistVisitSurviveCount { get; set; } = 0;
        public Boolean BusyNight { get; set; } = false;
        public Boolean StrongestAlpha { get; set; } = false;
        public Boolean FoolCorrectlySeenBH { get; set; } = false;
        public Boolean Trustworthy { get; set; } = false;
        public Boolean CultLeader { get; set; } = false;
        public Boolean ConvertedToCult { get; set; } = false;
        public Boolean FrozeHarlot { get; set; } = false;
        public Int32 HasCleanedDoused { get; set; } = 0;
        public Int32 HasShotHunterAttacker { get; set; } = 0;
        public Boolean HasShotHunterAttackerThisNight { get; set; } = false;
        public Boolean HasSeenImpossible { get; set; } = false;
        public Boolean InMiddleOfTrouble { get; set; } = false;
        //public Boolean JustPromotedFromTraitor { get; set; } = false;
        public Int32 ConsecutiveNoBarVisitors { get; set; } = 0;
        public HashSet<Int64> FoodWastedOnPlayers { get; set; } = new HashSet<Int64>();

        public Int32 DonationLevel { get; set; } = 0;
        public Boolean Founder { get; set; } = false;
        public CustomGifData GifPack { get; set; } = null;
        public String LoverMsg { get; set; } = null;
        public KillMethod? FinalShotDelay { get; set; } = null;
        #endregion
    }
}
