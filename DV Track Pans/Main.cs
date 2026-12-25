//this is a test
//Trackpan test parameters. Location: Track north of SM, the fast bit.
//classes work by having a base to build objects from. structure and behavoir.
using UnityEngine;
using UnityModManagerNet;

//usings are basically an adress book
namespace DVTrackPans
{
    public static class Main
    {
        public static Settings settings = new Settings();

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            settings = UnityModManager.ModSettings.Load<Settings>(modEntry);
            GameObject manager = new GameObject("DVTrackPansManager");
            manager.AddComponent<TrackPanMan>();
            UnityEngine.Object.DontDestroyOnLoad(manager);
            modEntry.Logger.Log("DV Track Pans loaded succsessfully.");
            return true;
        }

        //creates debug button in mod manager
        static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            settings.debugEnabled = GUILayout.Toggle(settings.debugEnabled, "Enable debug logging");
        }

        static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            settings.Save(modEntry);
        }
    }
}

class TrackPan
{
    float panLength;
    float panWidth;
    float panDepth;

    //Water math, calcs estimated water volume and interaction math with scoop.

    float panCapacity;
    float panWater;
    bool scoopLowered = true;
    bool scoopAbove = false;
    float scoopRate = 300f;
    float trainSpeed = 0f;
    float minScoopSpeed = 7f;
    float panRefillRate;

    // public tells the code info can be used for what ever needs it. think something along the lines of dictionary or somehting.
    // lets classes go on field trips .

    public TrackPan(float length, float width, float depth, float refillRate)
    {
        panLength = length;
        panWidth = width;
        panDepth = depth;
        panRefillRate = refillRate;
        panCapacity = panLength * panWidth * panDepth * 1000f;
        panWater = panCapacity;
    }

    //voids basically tell objects to do work and can call to public for definition on task components.
    //methods perform tasks, no return info.

    public void CollectWater(float elapsedTime)
    {
        if (scoopLowered && scoopAbove && panWater > 0f && trainSpeed >= minScoopSpeed)
        {
            panWater -= scoopRate * elapsedTime;
            if (panWater <= 10f)
            {
                panWater = 0f;
            }
        }
    }

    public void RefillPan(float elapsedTime)
    {
        if (panWater < panCapacity)
        {
            panWater += panRefillRate * elapsedTime;
            if (panWater > panCapacity)
            {
                panWater = panCapacity;
            }
        }
    }
}

public class TrackPanMan : MonoBehaviour
{
    // Central highspeed rail in the middle of the map, if youre looking here you know the one
    TrackPan cenHSpd = new TrackPan(1200f, 0.47f, 0.18f, 15f);
    float updateInterval = 0.1f;
    float updateTimer = 0f;
    float activationRange = 500f;
    float playerDistance = 0f;
    float debugTimer = 0f;
    float debugInterval = 30f;

    void Update()
    {
        DebugUpdate();
        if (playerDistance > activationRange)
        {
            updateTimer = 0f;
            return;
        }
        updateTimer += Time.deltaTime;
        if (updateTimer >= updateInterval)
        {
            cenHSpd.CollectWater(updateTimer);
            cenHSpd.RefillPan(updateTimer);
            updateTimer = 0f;
        }
    }

    void DebugUpdate()
    {
        if (!DVTrackPans.Main.settings.debugEnabled)
        {
            debugTimer = 0f;
            return;
        }
        //debug interval and writes message to logs showing it's active
        debugTimer += Time.deltaTime;
        if (debugTimer >= debugInterval)
        {
            Debug.Log("[DVTrackPans] Manager is running.");
            debugTimer = 0f;
        }
    }
}
