using Robust.Shared.Serialization;

namespace Content.Shared.CartridgeLoader.Cartridges;

/// <summary>
///     Base UI message for PicoChat interactions
/// </summary>
public interface IPicoChatUiMessagePayload
{
}

/// <summary>
///     Dispatched when a new message is sent
/// </summary>
[Serializable, NetSerializable, DataRecord]
public sealed partial class PicoChatSendMessage(PicoChatMessageWithId message) : IPicoChatUiMessagePayload
{
    /// <summary>
    ///     The newly sent message
    /// </summary>
    public readonly PicoChatMessageWithId Message = message;
}

/// <summary>
///     Dispatched when a member is added to the chat
/// </summary>
[Serializable, NetSerializable, DataRecord]
public sealed partial class PicoChatAddMember(EntityUid chat, EntityUid member) : IPicoChatUiMessagePayload
{
    /// <summary>
    ///     The chat that the member was added to.
    /// </summary>
    public readonly EntityUid Chat = chat;
    /// <summary>
    ///     The newly added member.
    /// </summary>
    public readonly EntityUid Member = member;
}

/// <summary>
///     Dispatched when a member is removed from the chat
/// </summary>
[Serializable, NetSerializable, DataRecord]
public sealed partial class PicoChatRemoveMember(EntityUid chat, EntityUid member) : IPicoChatUiMessagePayload
{
    /// <summary>
    ///     The chat that the member was removed from.
    /// </summary>
    public readonly EntityUid Chat = chat;
    /// <summary>
    ///     The newly removed member.
    /// </summary>
    public readonly EntityUid Member = member;
}

/// <summary>
///     Dispatched when a new chat is made.
/// </summary>
[Serializable, NetSerializable, DataRecord]
public sealed partial class PicoChatNewChat(List<EntityUid> members) : IPicoChatUiMessagePayload
{
    /// <summary>
    ///     The members of the new chat
    /// </summary>
    public readonly List<EntityUid> Members = members;
}

/// <summary>
///     Dispatched when a message is requested to be printed
/// </summary>
[Serializable, NetSerializable, DataRecord]
public sealed partial class PicoChatPrintMessage : IPicoChatUiMessagePayload
{
    /// <summary>
    ///     The message to print
    /// </summary>
    public readonly PicoChatMessage Message;

    public PicoChatPrintMessage(PicoChatMessage message)
    {
        Message = message;
    }
}

/// <summary>
///     Cartridge message event carrying the PicoChat UI messages
/// </summary>
[Serializable, NetSerializable]
public sealed class PicoChatUiMessageEvent : CartridgeMessageEvent
{
    public readonly IPicoChatUiMessagePayload Payload;
    public PicoChatUiMessageEvent(IPicoChatUiMessagePayload payload)
    {
        Payload = payload;
    }
}
