#if ACRE_QA
using System.Collections;
using UnityEngine;

namespace HollowAcre {
public partial class Operation {
    IEnumerator WetProof(){
        Sim(56);
        for(int k=0;k<2;k++){
            bool deep=k==1;
            if(k==0)Click("solo");else Click("water");
            Click("deploy");world.time=41.6f;Sim(21);
            world.protect[Slot]=300;
            string key=deep?"pool":"rain";
            var target=deep?new Vector3(.316f,0,-7.842f):new Vector3(25.568f,0,3.56f);
            target.y=deep?drain.SurfaceAt(target):Yard.Grade(target.x,target.z);
            Position(target-Z*1.881f,target);Sim(54);
            body.root.gameObject.SetActive(false);gun.view.root.gameObject.SetActive(false);
            var muzzle=target-Z*1.446f+Y*1.391f;
            var dir=(target-muzzle).normalized;
            if(deep){
                float overSill=drain.SurfaceAt(Plan.Arrival)-LowWater.Grade(0,Plan.Arrival.z);
                Check(overSill>.065f&&Mathf.Abs(overSill-drain.DepthAt(Plan.Arrival))<.0005f,"water above raised deck");
            }else Check(!Yard.InChannel(Plan.Arrival),"firm soil at recovery truck");
            Check(!weather.SurfaceShot(muzzle,dir,.75f)&&!weather.SurfaceShot(muzzle,-dir,7),"no spray beyond cover or upward");
            Check(weather.SurfaceShot(muzzle,dir,6.71f),"shot lands in water");
            weather.Casing(muzzle,Vector3.right,false,true);
            for(int f=0;f<63;f++){
                Sim();if(f!=6&&f!=14&&f!=23&&f!=38&&f!=56)continue;
                ui.Hide();Lens(target+X*.224f-Z*1.027f+Y*.459f,target+Y*.098f,38,.886f);
                yield return null;Cap(key+f);
                if(f==14){Lens(pilot.p.head,target+Y*.119f,66,1);Cap(key+"-eye");}
            }
            Check(weather.LiveDebris>0,"case still simulated");
            Debug.Log($"HA_SPLASH {key} surface {target.y}");
            if(deep){
                world.ice=1;Sim(248);
                Check(drain.DepthAt(Plan.Arrival)<.022f&&drain.DepthAt(target)>.046f,"falling water clears elevated deck first");
                world.ice=3;Sim(295);
                Check(drain.DepthAt(Plan.Arrival)==0&&drain.DepthAt(target)==0&&!weather.SurfaceShot(muzzle,dir,8),"drained concrete no longer splashes");
            }
            body.root.gameObject.SetActive(true);gun.view.root.gameObject.SetActive(true);
            world.phase=Phase.Success;Sim(48);Click("return");Sim(46);
        }
        Debug.Log($"HA_WET_END checks={checks} failed={failed}");Application.Quit();
    }
}
}
#endif
