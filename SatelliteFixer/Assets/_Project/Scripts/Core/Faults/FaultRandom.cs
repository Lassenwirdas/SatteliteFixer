using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace SatelliteFixer.Core
{

    public static class FaultRandom
    {
        // Note: This uses min as the base for steps
        public static int RollIntstepped(int min, int max, int step)
        {
            step = math.max(1, step);
            if (max <= min)
            {
                return min;
            }
            int maxsteps = (max - min) / step + 1;
            return Mathf.Clamp(min + UnityEngine.Random.Range(0, maxsteps) * step, min, max);
        }
        public static float Rollfloatstepped(float min, float max, float step)
        {
            step = math.max(1, step);
            if (max <= min)
            {
                return min;
            }
            float maxsteps = (max - min) / step + 1;
            return Mathf.Clamp(min + UnityEngine.Random.Range(0, maxsteps) * step, min, max);
        }
        public static int RollDifferentIntstepped(int current, int min, int max, int step)
        {
            step = math.max(1, step);
            if (max <= min)
            {
                return min;
            }
            int maxsteps = (max - min) / step + 1;
            int newer = current;
            for (int i = 0; i < 100; i++)
            {
                newer = Mathf.Clamp(min + UnityEngine.Random.Range(0, maxsteps) * step, min, max);
                if (newer != current)
                {
                    break;
                }
            }
            return newer;
        }

        public static float RollDifferentFloatstepped(float current, float min, float max, float step)
        {
            step = math.max(1, step);
            if (max <= min)
            {
                return min;
            }
            float maxsteps = (max - min) / step + 1;
            float newer = current;
            for (int i = 0; i < 100; i++)
            {
                newer = Mathf.Clamp(min + UnityEngine.Random.Range(0, maxsteps) * step, min, max);
                if (newer != current)
                {
                    break;
                }
            }
            return newer;
        }



    }
}