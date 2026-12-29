using System;
using System.IO;
using UnityEngine;

namespace HollowAcre.Net
{
    public enum CoopAction
    {
        Pickup, Shot, Damage, Down, Revive, Reload, Ready, Deploy, Nest, Egg,
        Stun, Contain, Extract, Restart, Objective, Alert, Impact, Sound, Ping
    }

    // World-space positions and rotations. Game logic owns the units for ammo, health and flags.
    [Serializable]
    public struct PlayerPose
    {
        public Vector3 root, head, left, right, gunPos;
        public Quaternion headRot, leftRot, rightRot, gunRot;
        public float yaw, health, height, pitch;
        public int gun, ammo, mags, flags, shots;

        private static void Vector(BinaryWriter writer, Vector3 v)
        {
            writer.Write(v.x); writer.Write(v.y); writer.Write(v.z);
        }
        private static void Rotation(BinaryWriter writer, Quaternion q)
        {
            writer.Write(q.x); writer.Write(q.y); writer.Write(q.z); writer.Write(q.w);
        }
        private static Vector3 Vector(BinaryReader reader)
        {
            return new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        }
        private static Quaternion Rotation(BinaryReader reader)
        {
            return new Quaternion(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        }

        internal void Write(BinaryWriter writer)
        {
            Vector(writer,root); Vector(writer,head); Vector(writer,left); Vector(writer,right); Vector(writer,gunPos);
            Rotation(writer,headRot); Rotation(writer,leftRot); Rotation(writer,rightRot); Rotation(writer,gunRot);
            writer.Write(yaw); writer.Write(health); writer.Write(height); writer.Write(pitch);
            writer.Write(gun); writer.Write(ammo); writer.Write(mags); writer.Write(flags); writer.Write(shots);
        }

        internal static PlayerPose Read(BinaryReader reader)
        {
            PlayerPose p = new PlayerPose();
            p.root=Vector(reader); p.head=Vector(reader); p.left=Vector(reader); p.right=Vector(reader); p.gunPos=Vector(reader);
            p.headRot=Rotation(reader); p.leftRot=Rotation(reader); p.rightRot=Rotation(reader); p.gunRot=Rotation(reader);
            p.yaw=reader.ReadSingle(); p.health=reader.ReadSingle(); p.height=reader.ReadSingle(); p.pitch=reader.ReadSingle();
            p.gun=reader.ReadInt32(); p.ammo=reader.ReadInt32(); p.mags=reader.ReadInt32();
            p.flags=reader.ReadInt32(); p.shots=reader.ReadInt32();
            return p;
        }

        private static float Angle(float a, float b, float alpha)
        {
            float delta=(b-a)%360f;
            if (delta > 180f) delta-=360f;
            if (delta < -180f) delta+=360f;
            return a + alpha * delta;
        }
        private static Vector3 Blend(Vector3 a, Vector3 b, float t)
        {
            return new Vector3(a.x+(b.x-a.x)*t, a.y+(b.y-a.y)*t, a.z+(b.z-a.z)*t);
        }
        private static Quaternion Blend(Quaternion a, Quaternion b, float t)
        {
            float v = a.x*b.x + a.y*b.y + a.z*b.z + a.w*b.w < 0f ? -t : t;
            float u=1f-t;
            float x=u*a.x+v*b.x, y=u*a.y+v*b.y, z=u*a.z+v*b.z, w=u*a.w+v*b.w;
            float d=x*x+y*y+z*z+w*w;
            if (d < 0.000001f) return b;
            float m = 1f / (float)Math.Sqrt(d);
            return new Quaternion(x*m, y*m, z*m, w*m);
        }
        internal static PlayerPose Interpolate(PlayerPose a, PlayerPose b, float t)
        {
            PlayerPose p=b;
            p.root=Blend(a.root,b.root,t); p.head=Blend(a.head,b.head,t);
            p.left=Blend(a.left,b.left,t); p.right=Blend(a.right,b.right,t);
            p.headRot=Blend(a.headRot,b.headRot,t); p.leftRot=Blend(a.leftRot,b.leftRot,t);
            p.rightRot=Blend(a.rightRot,b.rightRot,t);
            if (a.gun==b.gun) { p.gunPos=Blend(a.gunPos,b.gunPos,t); p.gunRot=Blend(a.gunRot,b.gunRot,t); }
            p.yaw=Angle(a.yaw,b.yaw,t); p.pitch=Angle(a.pitch,b.pitch,t);
            p.height=a.height+(b.height-a.height)*t;
            return p;
        }
    }

    public sealed class Peer
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public PlayerPose Pose { get; private set; }
        public bool HasPose { get; private set; }
        public bool Ready { get; internal set; }
        public float PoseAge { get { return HasPose ? (float)(Wire.Now-times[newest]) : float.PositiveInfinity; } }
        private const int Samples=6;
        private readonly PlayerPose[] history=new PlayerPose[Samples];
        private readonly double[] times=new double[Samples];
        private int newest, count;

        internal Peer(int id, string name) { Id=id; Name=name; }
        internal void Record(PlayerPose p)
        {
            double now=Wire.Now;
            var v=Pose.root; var w=p.root;
            float dx=v.x-w.x, dy=v.y-w.y, dz=v.z-w.z;
            if (dx*dx + dy*dy + dz*dz > 4 || now-times[newest] > 0.45) count=0;
            Pose=p; HasPose=true;
            newest=(newest+1)%Samples;
            history[newest]=p; times[newest]=now;
            if (count<Samples) count++;
        }

        // Interpolate only transform fields. Gameplay flags, shot sequence and health are immediate.
        public PlayerPose SamplePose(float delaySeconds=0.07f)
        {
            return Sample(delaySeconds,false);
        }

        // Display grip state, chamber movement and fingers on the same frame
        // as the delayed wrist. Immediate pose flags are still available to logic.
        public PlayerPose Visual(float delaySeconds=0.078f)
        {
            return Sample(delaySeconds,true);
        }
        private PlayerPose Sample(float delaySeconds,bool visual)
        {
            if (count<2 || delaySeconds<=0) return Pose;
            double at=Wire.Now-Math.Min(delaySeconds,0.2f);
            if (at>=times[newest]) return Pose;
            int next=newest;
            for (int n=1; n<count; n++)
            {
                int prev=(next+Samples-1)%Samples;
                if (times[prev] <= at || n == count-1)
                {
                    double span=times[next]-times[prev];
                    float t=span>0.0001 ? (float)Math.Max(0,Math.Min(1,(at-times[prev])/span)) : 1;
                    var p=PlayerPose.Interpolate(history[prev],history[next],t);
                    if(visual){
                        var key=t<.5f?history[prev]:history[next];
                        p.flags=key.flags;p.shots=key.shots;p.gun=key.gun;
                        p.mags=key.mags;p.ammo=key.ammo;p.health=Pose.health;
                        var a=history[prev];var b=history[next];
                        float dx=b.gunPos.x-a.gunPos.x,dy=b.gunPos.y-a.gunPos.y,dz=b.gunPos.z-a.gunPos.z;
                        if(a.gun!=b.gun||dx*dx+dy*dy+dz*dz>1.44f){
                            p.gunPos=key.gunPos;p.gunRot=key.gunRot;p.pitch=key.pitch;
                        }
                        return p;
                    }
                    p.gun=Pose.gun; p.ammo=Pose.ammo; p.flags=Pose.flags; p.shots=Pose.shots;
                    p.mags=Pose.mags; p.health=Pose.health;
                    if (p.gun!=history[next].gun) { p.gunPos=Pose.gunPos; p.gunRot=Pose.gunRot; }
                    return p;
                }
                next=prev;
            }
            return Pose;
        }
    }
}
