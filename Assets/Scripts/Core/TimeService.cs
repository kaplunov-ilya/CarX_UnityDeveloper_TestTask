using System;
using System.Collections.Generic;
using Core.Contract;
using UnityEngine;

namespace Core
{
    public sealed class TimeService : MonoBehaviour, ITimeService
    {
        [field: SerializeField] public float TimeScale { get; private set; }
        
        private readonly List<ECombatPhase> _priorities = new()
        {
            ECombatPhase.Movement,
            ECombatPhase.Decision,
            ECombatPhase.Execution,
            ECombatPhase.PostProcess,
        };
        
        private bool _isPlaying;
        
        public float DeltaTime { get; private set; }
        
        public Action<ECombatPhase> Tick { get; set; }

        public void SetPhaseGame(bool isPlaying)
        {
            _isPlaying = isPlaying;
        }

        private void Update()
        {
            if(!_isPlaying)
                return;
            
            DeltaTime = Time.deltaTime * TimeScale;

            foreach (var priority in _priorities)
            {
                Tick?.Invoke(priority);
            }
        }
    }
}