using UnityEngine;
using static HollowAcre.Art;

namespace HollowAcre {
public sealed partial class Yard {
    // The extraction clock is authoritative. This purely visual circuit does
    // not change a route, request a sound or advance the mission.
    public void RecoveryLights(float progress,float dt){
        SetTruckCircuits(Underground?0:Mathf.Clamp01(progress),Mathf.Max(0,dt));
    }
    partial void SetTruckCircuits(float progress,float dt);
}
}
