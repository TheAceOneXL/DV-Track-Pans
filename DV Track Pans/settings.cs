using UnityModManagerNet;

namespace DVTrackPans
{
    public class Settings : UnityModManager.ModSettings
    {
        public bool debugEnabled = false;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}
