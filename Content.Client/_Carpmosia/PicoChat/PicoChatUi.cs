using Content.Client.UserInterface.Fragments;
using Content.Shared.CartridgeLoader;
using Content.Shared.CartridgeLoader.Cartridges;
using Robust.Client.UserInterface;

namespace Content.Client.CartridgeLoader.Cartridges;

/// <summary>
///     UI fragment responsible for displaying PicoChat controls in a PDA and coordinating with the PicoChatCartridgeSystem for state
/// </summary>
public sealed partial class PicoChatUi : UIFragment
{
    private PicoChatChatMenu? _fragment;
    private PicoChatItemPopup? _popup;

    public override Control GetUIFragmentRoot()
    {
        return _fragment!;
    }

    public override void Setup(BoundUserInterface userInterface, EntityUid? fragmentOwner)
    {
        _fragment = new PicoChatUiFragment();
        _popup = new PicoChatItemPopup();
        _fragment.NewTask += () =>
        {
            _popup.ResetInputs(null);
            _popup.SetEditingTaskId(null);
            _popup.OpenCentered();
        };
        _fragment.OpenTask += id =>
        {
            if (_fragment.Messages.Find(task => task.Id == id) is not PicoChatItemAndId task)
                return;

            _popup.ResetInputs(task.Data);
            _popup.SetEditingTaskId(task.Id);
            _popup.OpenCentered();
        };
        _fragment.ToggleTaskCompletion += id =>
        {
            if (_fragment.Messages.Find(task => task.Id == id) is not PicoChatItemAndId task)
                return;

            userInterface.SendPredictedMessage(new CartridgeUiMessage(new PicoChatUiMessageEvent(new PicoChatUpdateTask(new(id, new(
                description: task.Data.Description,
                taskIsFor: task.Data.TaskIsFor,
                isTaskDone: !task.Data.IsTaskDone,
                priority: task.Data.Priority
            ))))));
        };
        _popup.TaskSaved += (id, data) =>
        {
            userInterface.SendPredictedMessage(new CartridgeUiMessage(new PicoChatUiMessageEvent(new PicoChatUpdateTask(new(id, data)))));
            _popup.Close();
        };
        _popup.TaskDeleted += id =>
        {
            userInterface.SendPredictedMessage(new CartridgeUiMessage(new PicoChatUiMessageEvent(new PicoChatDeleteTask(id))));
            _popup.Close();
        };
        _popup.TaskCreated += data =>
        {
            userInterface.SendPredictedMessage(new CartridgeUiMessage(new PicoChatUiMessageEvent(new PicoChatAddTask(data))));
            _popup.Close();
        };
        _popup.TaskPrinted += data =>
        {
            userInterface.SendPredictedMessage(new CartridgeUiMessage(new PicoChatUiMessageEvent(new PicoChatPrintTask(data))));
        };
    }

    public override void UpdateState(BoundUserInterfaceState state)
    {
        if (state is not PicoChatUiState PicoChatState)
            return;

        _fragment?.UpdateState(PicoChatState.Tasks);
    }
}
