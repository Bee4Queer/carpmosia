using Content.Shared.Hands.EntitySystems;
using Content.Shared.Interaction;
using Content.Shared.Paper;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Audio;
using Robust.Shared.Timing;
using Robust.Shared.Utility;
using Content.Shared.Examine;

namespace Content.Shared.CartridgeLoader.Cartridges;

public sealed partial class PicoChatCartridgeSystem : EntitySystem
{
    [Dependency] private CartridgeLoaderSystem _cartridgeLoader = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private PaperSystem _paper = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedHandsSystem _hands = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<PicoChatCartridgeComponent, CartridgeMessageEvent>(OnUiMessage);
        SubscribeLocalEvent<PicoChatCartridgeComponent, CartridgeUiReadyEvent>(OnUiReady);
    }

    /// <summary>
    /// This gets called when the ui fragment needs to be updated for the first time after activating
    /// </summary>
    private void OnUiReady(Entity<PicoChatCartridgeComponent> ent, ref CartridgeUiReadyEvent args)
    {
        UpdateUiState(ent, args.Loader);
    }

    private void SetupPrintedTask(EntityUid uid, PicoChatMessage message)
    {
        PaperComponent? paper = null;
        if (!Resolve(uid, ref paper))
            return;

        PicoChatChatComponent? chat = null;
        if (!Resolve(message.Chat, ref chat))
            return;

        var msg = new FormattedMessage();
        msg.AddMarkupOrThrow(Loc.GetString(
            "pico-chat-printed-text",
            ("source", FormattedMessage.EscapeText(Name(message.MessageSource))),
            ("chat-name", FormattedMessage.EscapeText(chat.ChatName(entity => Name(entity)))),
            ("message", FormattedMessage.EscapeText(message.Message))
        ));
        msg.PushNewline();
        msg.PushNewline();
        msg.AddMarkupOrThrow(Loc.GetString("pico-chat-printed-thanks"));

        _paper.SetContent((uid, paper), msg.ToMarkup());
    }

    /// <summary>
    /// The ui messages received here get wrapped by a CartridgeMessageEvent and are relayed from the <see cref="CartridgeLoaderSystem"/>
    /// </summary>
    /// <remarks>
    /// The cartridge specific ui message event needs to inherit from the CartridgeMessageEvent
    /// </remarks>
    private void OnUiMessage(Entity<PicoChatCartridgeComponent> ent, ref CartridgeMessageEvent args)
    {
        if (args is not PicoChatUiMessageEvent eve)
            return;

        switch (eve.Payload)
        {
            case PicoChatSendMessage msg:
            {
                var message = msg.Message;
                if (!message.Message.Validate())
                    return;

                PicoChatChatComponent? chat = null;
                if (!Resolve(message.Message.Chat, ref chat))
                    return;

                chat.Messages.Add(message);

                Dirty(message.Message.Chat, chat);
                break;
            }
            case PicoChatAddMember message:
            {
                PicoChatChatComponent? chat = null;
                if (!Resolve(message.Chat, ref chat))
                    return;

                chat.Members.Add(message.Member);

                Dirty(message.Chat, chat);
                break;
            }
            case PicoChatRemoveMember message:
            {
                PicoChatChatComponent? chat = null;
                if (!Resolve(message.Chat, ref chat))
                    return;

                chat.Members.Remove(message.Member);

                Dirty(message.Chat, chat);
                break;
            }
            case PicoChatPrintMessage message:
            {
                if (!message.Message.Validate())
                    return;

                if (_timing.CurTime < ent.Comp.NextPrintAllowedAfter)
                    return;

                ent.Comp.NextPrintAllowedAfter = _timing.CurTime + ent.Comp.PrintDelay;
                var printed = PredictedSpawnAtPosition("PaperPicoChatItem", Transform(eve.Actor).Coordinates);
                _hands.PickupOrDrop(eve.Actor, printed);
                _audio.PlayPredicted(new SoundPathSpecifier("/Audio/Machines/printer.ogg"), ent.Owner, args.User);
                SetupPrintedTask(printed, message.Message);
                Dirty(ent);
                break;
            }
        }

        UpdateUiState(ent, GetEntity(args.LoaderUid));
    }

    private void UpdateUiState(Entity<PicoChatCartridgeComponent> ent, EntityUid loaderUid)
    {
        var state = new PicoChatUiState(ent.Comp.Chats);
        _cartridgeLoader.UpdateCartridgeUiState(loaderUid, state);
    }
}
