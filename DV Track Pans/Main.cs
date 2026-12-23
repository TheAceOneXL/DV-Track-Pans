//this is a test
//Trackpan test parameters. Location: Track north of SM, the fast bit.
//classes work by having a base to build objects from. structure and behavoir.
using UnityEngine;
using UnityModManagerNet;

namespace DVTrackPans
{
    public static class Main
    {
        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            modEntry.Logger.Log("DV Track Pans loaded succsessfully.");
            return true;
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

class TrackPanMan
{
    TrackPan cenHSpd = new TrackPan(1200f, 0.47f, 0.18f, 15f);
    float updateInterval = 0.1f;
    float updateTimer = 0f;
    float activationRange = 500f;
    float playerDistance = 0f;

    void Update()
    {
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
}
