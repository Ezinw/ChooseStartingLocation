using MelonLoader;

namespace ChooseStartingLocation
{
    public class Implementation : MelonMod
    {
        public static Location startLocation = new Location();

        public override void OnInitializeMelon()
        {
            base.OnInitializeMelon();
            MelonLogger.Msg($"[{Info.Name}] Version {Info.Version} loaded!");
            Settings.OnLoad();
        }
    }
}
