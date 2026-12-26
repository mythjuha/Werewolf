using System;
using System.Collections.Generic;

namespace Werewolf.Commands
{
    /// <summary>
    /// Respresents a question or call to action to a user
    /// </summary>
    public abstract class ActionRequest
    {
        /// <summary>
        /// The ID of the action used to identify responses sent by the game platform
        /// </summary>
        public abstract String Id { get; }

        /// <summary>
        /// Icon that can be used by the game platform for this action
        /// </summary>
        public abstract String Icon { get; }
    }

    /// <summary>
    /// Represents a single action or button that can be executed by a user.
    /// </summary>
    public abstract class CommandActionRequest : ActionRequest
    {
        public String CommandText { get; set; }
        public Object[] Parameters { get; set; }

        /// <summary>
        /// Ends the current collection/row if multiple command actions need to be layed out nicely
        /// </summary>
        public Boolean TerminateCollection { get; set; }

        public CommandActionRequest()
        {
        }

        public CommandActionRequest(String commandText)
        {
            this.CommandText = commandText;
        }
    }

    /// <summary>
    /// Represents multiple options between which a user can choose
    /// </summary>
    public abstract class SelectionActionRequest : ActionRequest
    {
        public List<Option> Options { get; set; } = new();

        public SelectionActionRequest()
        {
        }

        public SelectionActionRequest(IEnumerable<Option> options)
        {
            this.Options.AddRange(options);
        }

        public struct Option
        {
            public String Label { get; set; }
            public String Value { get; set; }
            public String Description { get; set; }
            public String Icon { get; set; }

            public Option(String value)
            {
                this.Value = value;
                this.Label = value;
            }

            public Option(String value, String label)
            {
                this.Value = value;
                this.Label = label;
            }
        }
    }
}
