using Werewolf.Commands;
using Werewolf.Interfaces;
using System.Linq;

namespace Werewolf.Node.Models
{
    public class QuestionAsked
    {
        public QuestionAsked() { }

        public QuestionAsked(IMessage message)
        {
            this.Message = message;
            this.Action = message.Actions?.FirstOrDefault();
        }

        public QuestionAsked(IMessage message, SelectionActionRequest action)
        {
            this.Message = message;
            this.Action = action;
        }

        public IMessage Message { get; set; }
        public ActionRequest Action { get; }
    }

    public enum QuestionType
    {
        Lynch,
        Kill,
        Visit,
        See,
        Shoot,
        Guard,
        Detect,
        Convert,
        RoleModel,
        Hunt,
        HunterKill,
        SerialKill,
        Lover1,
        Lover2,
        Mayor,
        SpreadSilver,
        Kill2,
        Sandman,
        Pacifist,
        Thief,
        Trouble,
        Chemistry,
        Freeze,
        Douse,
        ScatterRice,
    }
}
