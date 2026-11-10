using System.Collections.Generic;
using UnityEngine;

namespace FiveRivers.Narrative
{
    // One moment of a tank entrance sequence: where the sequence camera is and where the tank is.
    public struct TankEntranceFrame
    {
        public Vector3 cameraPosition;
        public Quaternion cameraRotation;
        public float fieldOfView;
        public Vector3 tankPosition; // on the ground plane; the tank takes its height from the terrain
        public float hullYaw;        // world heading, degrees
        public float turretYaw;      // world heading, degrees
        public float gunPitch;       // degrees above the turret's level
        public float shake;          // 0..1 extra camera tremble (engine close by, cannon blast)
    }

    public enum TankEntranceCueKind
    {
        Flare = 0,     // a flare goes up
        Line = 1,      // the squad leader's "tank!" line
        Fire = 2,      // the tank fires; point = where the round lands
    }

    public struct TankEntranceCue
    {
        public float time;
        public TankEntranceCueKind kind;
        public Vector3 point;
    }

    // What a take may use from the level. Filled in by TankEntranceDirector when the sequence starts.
    public sealed class TankEntranceContext
    {
        public Vector3 tankStart, tankHold;      // the tank's road: it must stay on this line so it can carry on afterwards
        public Vector3 playerEye;                // where the sequence hands the view back
        public Quaternion playerView;
        public Vector3 squadLeader;              // Park Yong-pal (feet)
        public Vector3 trenchFront;              // on the ground just in front of the trench wall, facing the road
        public Vector3 mound;                    // the flank mound the player must reach
        public Terrain terrain;

        public float Ground(Vector3 p) => terrain != null ? terrain.SampleHeight(p) + terrain.transform.position.y : p.y;
        public Vector3 OnGround(Vector3 p, float above = 0f) => new Vector3(p.x, Ground(p) + above, p.z);
    }

    // A tank entrance sequence: from the tank's first appearance until the player is given the fight.
    // Two were made on 2026-11-10 to compare: one written in code (TankEntranceFableTake) and one authored in
    // Blender and baked (TankEntranceBakedTake).
    public abstract class TankEntranceTake
    {
        public abstract string Name { get; }
        public abstract float Duration { get; }
        public abstract IReadOnlyList<TankEntranceCue> Cues { get; }
        // false when the take cannot be played (its data is missing)
        public abstract bool Begin(TankEntranceContext context);
        public abstract TankEntranceFrame Evaluate(float time);
    }
}
