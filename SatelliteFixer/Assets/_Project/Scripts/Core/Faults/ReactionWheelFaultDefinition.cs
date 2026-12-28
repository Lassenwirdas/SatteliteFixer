using System;
using UnityEngine;
using UnityEngine.Assemblies;

namespace SatelliteFixer.Core
{
    [Serializable]
    public class ReactionWheelFaultPayload
    {
        public int[] target;
        public int[] current;
    }
    public struct ReactionWheelRepairAttempt
    {
        public int[] values;
    }
    [CreateAssetMenu(menuName = "SatelliteFixer/Faults/Reaction Wheel", fileName = "ReactionWheelFault")]
    public class ReactionWheelFaultDefinition : FaultDefinition
    {
        [SerializeField, Min(1), Tooltip("Number reaction wheels.")]
        int m_WheelCount = 4;

        [SerializeField, Tooltip("Minimum wheel value")]
        int m_MinValue = 0;

        [SerializeField, Tooltip("Maximum wheel value")]
        int m_MaxValue = 5000;

        [SerializeField, Min(1), Tooltip("Step size")]
        int m_Step = 500;

        public int WheelCount => m_WheelCount;
        public int MinValue => m_MinValue;
        public int MaxValue => m_MaxValue;
        public int Step => m_Step;
    
    public override string CreateInitialPayload()
        {
            var target = new int[m_WheelCount];
            var initial = new int[m_WheelCount];
            for (int i = 0; i < m_WheelCount; i++) {
                target[i] = FaultRandom.RollIntstepped(m_MinValue, m_MaxValue, m_Step);
                initial[i] = FaultRandom.RollDifferentIntstepped(target[i], m_MinValue, m_MaxValue, m_Step);
            }
            var payload = new ReactionWheelFaultPayload {
                target = target,
                current = initial,
            };
            return JsonUtility.ToJson(payload);

        }
    }
}