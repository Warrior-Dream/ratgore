using Content.Shared.Roles;
using Robust.Shared.Prototypes;

namespace Content.Shared._WD.Roles;

/// <summary>
///     Validates the <see cref="BaseGameRolePrototype"/> on startup (server and client)
///     and on prototype hot-reload.
/// </summary>
public sealed class BaseGameRoleSystem : EntitySystem
{
    [Dependency] private readonly IPrototypeManager _prototype = default!;

    public override void Initialize()
    {
        base.Initialize();

        // Throws -> the game fails to start on a broken config.
        Validate();

        SubscribeLocalEvent<PrototypesReloadedEventArgs>(OnPrototypesReloaded);
    }

    private void OnPrototypesReloaded(PrototypesReloadedEventArgs args)
    {
        if (!args.WasModified<BaseGameRolePrototype>() && !args.WasModified<JobPrototype>())
            return;

        // Don't kill a running game because of a bad hot-reload, just log the error.
        try
        {
            Validate();
        }
        catch (Exception e)
        {
            Log.Error(e.Message);
        }
    }

    private void Validate()
    {
        var roleId = _prototype.GetBaseGameRole().RoleId;

        if (!_prototype.TryIndex<JobPrototype>(roleId, out var job))
            throw new InvalidOperationException($"baseGameRole points to unknown job '{roleId}'.");

        // Profile validation strips jobs with setPreference: false, so such a role would silently vanish from new characters.
        if (!job.SetPreference)
            throw new InvalidOperationException($"baseGameRole job '{roleId}' must have setPreference: true.");
    }
}
