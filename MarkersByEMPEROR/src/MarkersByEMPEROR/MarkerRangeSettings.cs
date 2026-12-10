using ModSettings;
namespace MarkersByEMPEROR;

internal sealed class MarkerRangeSettings : ModSettingsBase
{
    [Name("MARKERS_RANGE_NAME", Localize = true)]
    [Description("MARKERS_RANGE_DESC", Localize = true)]
    [Slider(10f, 5000f, 500)]
    public float Range = 150f;

    public static void Register()
    {
        var settings = new MarkerRangeSettings { Range = Config.Range };
        settings.AddToModSettings("MarkersByEMPEROR");
    }

    protected override void OnConfirm()
    {
        Config.Range = System.Math.Clamp(Range, 10f, 5000f);
        Config.Save();
    }
}
