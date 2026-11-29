using LenovoLegionToolkit.Lib;
using LenovoLegionToolkit.Plugin.WindowsPowerActions.Resources;
using LenovoLegionToolkit.WPF.Controls.Automation;
using Wpf.Ui.Common;

namespace LenovoLegionToolkit.Plugin.WindowsPowerActions;

public sealed class WindowsEnergySaverStepControl : AbstractComboBoxAutomationStepCardControl<ToggleState>
{
    public WindowsEnergySaverStepControl(WindowsEnergySaverStep step) : base(step)
    {
        Title = Resource.EnergySaverTitle;
        Subtitle = Resource.EnergySaverDescription;
        Icon = SymbolRegular.LeafOne24;
    }
}

public sealed class WindowsPowerModeStepControl : AbstractComboBoxAutomationStepCardControl<WindowsPowerMode>
{
    public WindowsPowerModeStepControl(WindowsPowerModeStep step) : base(step)
    {
        Title = Resource.PowerModeTitle;
        Subtitle = Resource.PowerModeDescription;
        Icon = SymbolRegular.Gauge24;
    }
}
