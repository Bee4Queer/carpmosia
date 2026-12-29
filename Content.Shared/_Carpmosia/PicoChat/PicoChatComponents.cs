using System.Linq;
using Content.Shared.Localizations;
using Robust.Shared.GameStates;

namespace Content.Shared.CartridgeLoader.Cartridges;

/// <summary>
///     Component attached to an entity to represent that it is a chat.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class PicoChatChatComponent : Component
{
    /// <summary>
    ///     If null, use the default name (in english, "A, B, C").
    /// </summary>
    [DataField, AutoNetworkedField]
    public string? ChosenName;

    public string ChatName(Func<EntityUid, string> name)
    {
        if (ChosenName is string)
            return ChosenName;

        return ContentLocalizationManager.FormatList([.. Members.Select(name)]);
    }

    /// <summary>
    ///     The members of this chat.
    /// </summary>
    [DataField, AutoNetworkedField]
    public List<EntityUid> Members = [];

    /// <summary>
    ///     The messages in this chat.
    /// </summary>
    [DataField, AutoNetworkedField]
    public List<PicoChatMessageWithId> Messages = [];

    [DataField, AutoNetworkedField]
    public int Ids = 0;
}
