// ReSharper disable PossibleMultipleEnumeration warning
#pragma warning disable 4014

namespace Werewolf.Node.Enumerations
{
    internal enum VisitResult
    {
        Success,
        VisitorDied,
        Fail,
        AlreadyDead,
        TargetNull
    }
}