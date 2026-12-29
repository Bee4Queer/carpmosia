using Robust.Shared.Serialization;

namespace Content.Shared.CartridgeLoader.Cartridges;

/// <summary>
///     A message sent to someone over PicoChat.
/// </summary>
[Serializable, NetSerializable, DataRecord]
public sealed partial class PicoChatMessage(EntityUid messageSource, string message, EntityUid chat) : IRobustCloneable<PicoChatMessage>
{
    /// <summary>
    ///     The maximum length of the message
    /// </summary>
    public static int MaxMessageSize = 1000;
    public readonly EntityUid MessageSource = messageSource;
    public readonly string Message = message;
    public readonly EntityUid Chat = chat;

    public bool Validate()
    {
        return Message.Length <= MaxMessageSize;
    }

    public PicoChatMessage Clone()
    {
        return new(MessageSource, Message, Chat);
    }
}

[Serializable, NetSerializable, DataRecord]
public sealed partial class PicoChatMessageWithId(int id, PicoChatMessage message)
{
    public int Id = id;
    public PicoChatMessage Message = message;
}

/// <summary>
///     The UI state of the PicoChat
/// </summary>
[Serializable, NetSerializable]
public sealed class PicoChatUiState(List<EntityUid> chats) : BoundUserInterfaceState
{
    public List<EntityUid> Chats = chats;
}
