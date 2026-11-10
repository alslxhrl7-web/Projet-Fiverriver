using System.Collections.Generic;
using UnityEngine;

namespace FiveRivers.Narrative
{
    // Tank entrance written in code (2026-11-10, "Fable take"): six shots cut together, each camera worked out
    // from the level at the moment the sequence starts, so it follows the road, the squad leader and the player
    // wherever they are. The tank keeps its normal road speed, so the fight starts where it would have been.
    //   1  0.0  long lens from the trench: the silhouette comes out of the haze under a flare
    //   2  3.2  low at the roadside: the tracks grind past
    //   3  6.6  over the squad leader's shoulder: he calls it
    //   4  9.2  in front of the tank: the turret searches, swings to the trench and fires
    //   5 11.1  from the trench: the round lands in front of the wall
    //   6 12.6  down behind the player into his own eyes, looking at the tank
    public sealed class TankEntranceFableTake : TankEntranceTake
    {
        const float Shot2 = 3.2f, Shot3 = 6.6f, Shot4 = 9.2f, Shot5 = 11.1f, Shot6 = 12.6f, End = 15f;
        const float RoadSpeed = 3.5f, FireAt = 10.95f;

        TankEntranceContext level;
        Vector3 road, side;          // along the tank's road towards the trench, and to its right
        float routeLength, hullYaw;
        Vector3 impact, roadsideCamera;
        readonly List<TankEntranceCue> cues = new List<TankEntranceCue>();

        public override string Name => "Fable";
        public override float Duration => End;
        public override IReadOnlyList<TankEntranceCue> Cues => cues;

        public override bool Begin(TankEntranceContext context)
        {
            level = context;
            var route = level.tankHold - level.tankStart;
            route.y = 0f;
            routeLength = route.magnitude;
            if (routeLength < 1f) return false;
            road = route / routeLength;
            side = Vector3.Cross(Vector3.up, road);
            hullYaw = Mathf.Atan2(road.x, road.z) * Mathf.Rad2Deg;
            // the round lands in the open in front of the trench, on the far side of the wall from the player
            var fromTank = level.playerEye - TankAt(FireAt);
            fromTank.y = 0f;
            impact = level.OnGround(level.playerEye - fromTank.normalized * 11f + Vector3.Cross(Vector3.up, fromTank.normalized) * 3f);
            // the roadside camera waits where the tank will be at the middle of shot 2, on the trench side of the road
            float trenchSide = Vector3.Dot(level.playerEye - level.tankStart, side) >= 0f ? 1f : -1f;
            roadsideCamera = level.OnGround(TankAt((Shot2 + Shot3) * 0.5f) + side * (4.6f * trenchSide), 0.55f);
            cues.Clear();
            cues.Add(new TankEntranceCue { time = 0.4f, kind = TankEntranceCueKind.Flare });
            cues.Add(new TankEntranceCue { time = Shot3 + 0.5f, kind = TankEntranceCueKind.Line });
            cues.Add(new TankEntranceCue { time = FireAt, kind = TankEntranceCueKind.Fire, point = impact });
            return true;
        }

        Vector3 TankAt(float time) => level.tankStart + road * Mathf.Min(RoadSpeed * time, routeLength);

        public override TankEntranceFrame Evaluate(float time)
        {
            var frame = new TankEntranceFrame();
            var tank = TankAt(time);
            var hull = tank + Vector3.up * 1.5f; // about the top of the hull
            frame.tankPosition = tank;
            frame.hullYaw = hullYaw;
            // turret: straight ahead on the march, a look to the open side, then round to the trench for the shot
            float toTrench = Yaw(impact - tank);
            float search = hullYaw - 26f * Mathf.Sin(Mathf.Clamp01((time - Shot3) / 2.2f) * Mathf.PI);
            frame.turretYaw = Mathf.LerpAngle(search, toTrench, Ease((time - (Shot4 + 0.3f)) / 1.2f));
            frame.gunPitch = Mathf.Lerp(0f, -1.5f, Ease((time - Shot4) / 1.5f));

            if (time < Shot2)
            {
                float u = Ease(time / Shot2);
                var toTank = (hull - level.playerEye).normalized;
                var from = level.playerEye + Vector3.up * 0.12f + toTank * Mathf.Lerp(1.0f, 1.5f, u);
                Aim(ref frame, from, hull + Vector3.up * 0.3f, Mathf.Lerp(13f, 10.5f, u));
            }
            else if (time < Shot3)
            {
                Aim(ref frame, roadsideCamera, tank + Vector3.up * 1.2f, 42f);
                // the ground trembles as it comes up to the camera
                frame.shake = Mathf.InverseLerp(26f, 6f, Vector3.Distance(roadsideCamera, tank)) * 0.7f;
            }
            else if (time < Shot4)
            {
                float u = Ease((time - Shot3) / (Shot4 - Shot3));
                var toTank = hull - (level.squadLeader + Vector3.up * 1.5f);
                toTank.y = 0f;
                toTank.Normalize();
                var right = Vector3.Cross(Vector3.up, toTank);
                var from = level.squadLeader + Vector3.up * 1.68f - toTank * Mathf.Lerp(1.9f, 1.55f, u) + right * 0.5f;
                Aim(ref frame, from, hull + Vector3.up * 0.2f, Mathf.Lerp(30f, 26f, u));
            }
            else if (time < Shot5)
            {
                float u = Ease((time - Shot4) / (Shot5 - Shot4));
                float trenchSide = Vector3.Dot(level.playerEye - tank, side) >= 0f ? 1f : -1f;
                var ahead = TankAt(Shot4) + road * 13f + side * (3.2f * trenchSide);
                var from = level.OnGround(ahead, Mathf.Lerp(1.0f, 1.25f, u));
                Aim(ref frame, from, tank + Vector3.up * 2.0f, Mathf.Lerp(36f, 32f, u));
                frame.shake = 0.25f + (time >= FireAt ? Mathf.Exp(-(time - FireAt) * 6f) : 0f);
            }
            else if (time < Shot6)
            {
                var from = level.playerEye + Vector3.up * 0.1f;
                Aim(ref frame, from, impact + Vector3.up * 1.2f, 50f);
                frame.shake = Mathf.Exp(-(time - FireAt) * 2.2f);
            }
            else
            {
                float u = Ease((time - Shot6) / (End - Shot6 - 1.0f));
                var forward = level.playerView * Vector3.forward;
                var from = level.playerEye - forward * Mathf.Lerp(1.6f, 0f, u) + Vector3.up * Mathf.Lerp(0.55f, 0f, u);
                frame.cameraPosition = from;
                frame.cameraRotation = Quaternion.Slerp(Quaternion.LookRotation(hull - from), level.playerView, u);
                frame.fieldOfView = Mathf.Lerp(46f, 60f, u);
            }
            return frame;
        }

        static void Aim(ref TankEntranceFrame frame, Vector3 from, Vector3 at, float fieldOfView)
        {
            frame.cameraPosition = from;
            frame.cameraRotation = Quaternion.LookRotation(at - from);
            frame.fieldOfView = fieldOfView;
        }

        static float Yaw(Vector3 direction) => Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        static float Ease(float u) { u = Mathf.Clamp01(u); return u * u * (3f - 2f * u); }
    }
}
