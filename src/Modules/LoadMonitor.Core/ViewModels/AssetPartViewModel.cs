using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LoadMonitor.Core.ViewModels;

public class AssetPartViewModel
{
    public double RatedPowerKw { get; set; }
    public double RunningHours { get; set; }

    [BindNever]
    public double? CurrentPowerW { get; set; }

    public double? LoadPercent => CurrentPowerW is double power && RatedPowerKw > 0 ? power / (RatedPowerKw * 1000) * 100 : null;

    public string LoadProfile { get; set; } = "";

    public string LoadLevel => LoadPercent switch
    {
        null => "none",
        > 100 => "over",
        >= 80 => "high",
        _ => "normal",
    };

    [BindNever]
    public IEnumerable<SelectListItem> Profiles { get; set; } = [];
}
