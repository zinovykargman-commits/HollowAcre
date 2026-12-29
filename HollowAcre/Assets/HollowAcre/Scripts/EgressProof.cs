#if ACRE_QA
using System.Collections;
using UnityEngine;
using HollowAcre.Net;
namespace HollowAcre {
public partial class Operation {
    IEnumerator EgressProof(){
        eye.fieldOfView=74;Sim(66);
        for(int k=0;k<2;k++){
            bool deep=k==0;
            if(k==0){Click("solo");Click("water");}else Click("farm");
            Click("deploy");Sim(5);world.time=41.67f;Sim(9);
            Check(world.phase==Phase.Field&&world.deep==deep,"site loaded");
            world.protect[Slot]=240;
            world.ice=deep?3:7;
            if(deep){
                world.aided=world.boarded=3;
                for(int n=0;n<2;n++)world.evac[n]=Plan.Arrival+X*(n==0?-1.52f:1.52f)-Z*1.39f;
            }else{world.trapped=true;world.beings[0].Enter(BehaviourState.Contained);}
            string tag=deep?"cage":"carrier";
            Vector3 point=Plan.Truck;
            var load=Plan.Arrival-X*.967f;
            Position(load,point);
            Sim(24);yield return null;
            void Frame(int frame){
                ui.Hide();
                if(deep)Lens(Plan.Arrival-Z*.91f+Y*1.463f,new Vector3(0,1.36f,-18.464f),74,1.48f);
                else Lens(new Vector3(-.81f,1.649f,-15.67f),new Vector3(-5.33f,1.497f,-20.38f),57,1.47f);
                Cap(tag+frame);
            }
            if(deep){
                var snap=pilot.p;
                Check(Tasks.InsideLift(snap),"boarding accepted");
                snap.root.z=-18.23f;Check(!Tasks.InsideLift(snap),"not from hall");
                snap=pilot.p;snap.left.z=-18.995f;Check(!Tasks.InsideLift(snap),"left hand across gate");
                snap=pilot.p;snap.right.z=-18.926f;Check(!Tasks.InsideLift(snap),"right hand across gate");
                snap=pilot.p;snap.head.z=-18.619f;Check(!Tasks.InsideLift(snap),"head across sill");
                snap=pilot.p;snap.left=Vector3.zero;Check(Tasks.InsideLift(snap),"untracked hand cannot hold gate");
            }
            Check(world.extraction==0&&focus==4,"extract ready");
            Frame(0);
            pilot.l.first=true;Sim(52);
            Check(world.extraction>.364f&&world.extraction<.57f,"part-way");
            Frame(1);
            if(deep){
                Position(new Vector3(-1.669f,0,-18.75f),point);
                pilot.l.first=true;
            }else pilot.l.first=false;
            Sim(42);yield return null;
            Check(world.extraction==0&&progressVisual<.01f,"cancel, open and let others board");
            Position(load,point);pilot.l.first=false;Sim(22);
            Frame(2);
            pilot.l.first=true;
            for(int j=0;j<126;j++){
                Sim();
                if(j==86||j==111){yield return null;Frame(j);}
            }
            Check(world.phase==Phase.Success&&menu.page==Page.End&&progressVisual==1,"mission complete");
            var card=menu.record;
            Check(card.improved&&card.seconds==(int)world.time&&card.Best(world,1)==(int)world.time,"site best time after extraction");
            Check(card.Best(world,2)==0&&card.Best(new Mission{deep=deep,blackout=true},1)==0,"separate records by crew and difficulty");
            yield return null;Sim(52);Cap(tag+"-account");
            var simulation=new Mission{run=711,phase=Phase.Field,deep=deep,present=1};
            card.Begin(simulation);simulation.time=87;simulation.phase=Phase.Success;card.Finish(simulation);
            Check(!card.improved&&card.Best(world,1)==(int)world.time,"slower replay retains record");
            simulation.time=0;simulation.phase=Phase.Field;card.Begin(simulation);card.ChangeCrew();
            simulation.time=1;simulation.phase=Phase.Success;card.Finish(simulation);
            Check(!card.improved&&card.Best(world,1)==(int)world.time,"roster changes do not count");
            pilot.l.first=false;
            if(deep)Check(signals.subtitle=="Head count confirmed.","dispatch on the lift");
            Click("return");Sim(55);
            Check(world.phase==Phase.Station&&progressVisual==0,"equipment resets");
            menu.Open(Page.Squad,world);Sim(10);Cap(tag+"-replay");
        }
        Debug.Log($"HA_EGRESS_END checks={checks} failed={failed}");Application.Quit();
    }
}
}
#endif
