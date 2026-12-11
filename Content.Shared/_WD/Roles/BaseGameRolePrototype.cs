using Content.Shared.Roles;
using Robust.Shared.Prototypes;

namespace Content.Shared._WD.Roles;

/// <summary>
///     Defines the base ("fallback / overflow") role of the game.
///     This role is given as High priority to every newly created character,
///     and is used as the preferred job when a profile has no High priority job.
///     Replaces the old hardcoded SharedGameTicker.FallbackOverflowJob constant.
/// </summary>
/// <remarks>
///     There must be exactly ONE prototype of this type. The ID is arbitrary and not used by code.
///     The rule is enforced by <see cref="BaseGameRoleSystem"/>: the server and the client fail to start
///     if there are zero or several of them. Always get it through
///     <see cref="BaseGameRoleExtensions.GetBaseGameRole"/>.
/// </remarks>
[Prototype("baseGameRole")]
public sealed partial class BaseGameRolePrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>
    ///     The job prototype ID (for example FreeholderDSM).
    /// </summary>
    [DataField("roleId", required: true)]
    public ProtoId<JobPrototype> RoleId;
}

public static class BaseGameRoleExtensions
{
    /// <summary>
    ///     Returns the only <see cref="BaseGameRolePrototype"/>.
    ///     Throws if there are none or more than one.
    /// </summary>
    public static BaseGameRolePrototype GetBaseGameRole(this IPrototypeManager prototypeManager)
    {
        BaseGameRolePrototype? found = null;

        foreach (var proto in prototypeManager.EnumeratePrototypes<BaseGameRolePrototype>())
        {
            if (found != null)
            {
                throw new InvalidOperationException(
                    $"Only one baseGameRole prototype is allowed, but found at least two: '{found.ID}' and '{proto.ID}'.");
            }

            found = proto;
        }

        return found ?? throw new InvalidOperationException(
            "No baseGameRole prototype found. Exactly one is required (see Resources/Prototypes/_Rat/Roles/base_game_role.yml).");
    }
}
