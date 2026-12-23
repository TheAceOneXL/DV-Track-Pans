//this is a test
//Trackpan test parameters. Location: Track north of SM, the fast bit.
float panLength = 1200f;
float panWidth = 0.47f;
float panDepth = 0.18f;

//Water math, calcs estimated water volume and interaction math with scoop

float panCapacity = panLength * panWidth * panDepth * 1000f;
float panWater = panCapacity;
bool scoopLowered = true;
bool scoopAbove = false;
float scoopRate = 300f;
float trainSpeed = 0f;
float minScoopSpeed = 7f;
float panRefillRate = 15f;
float updateInterval = 0.1f;
float undateTimer = 0f;

void CollectWater()
{
    if (scoopLowered && scoopAbove && panWater > 0f && trainSpeed >= minScoopSpeed)
    {
        panWater -= scoopRate * Time.deltaTime;
        if (panWater <= 10f)
        {
            panWater = 0f;
        }
    }
}

void RefillPan()
{
    if (panWater < panCapacity)
    {
        panWater += panRefillRate * Time.deltaTime;
        if (panWater > panCapacity)
        {
            panWater = panCapacity;
        }
    }
}

void Update()
{
    CollectWater();
    RefillPan();
}
