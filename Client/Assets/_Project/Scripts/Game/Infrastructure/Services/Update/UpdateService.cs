using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Project.Scripts.Game.Infrastructure.Services.Update
{
    public class UpdateService : MonoBehaviour, IUpdateService
    {
        private readonly List<IUpdatable> _updatables = new();
        
        public void Register(IUpdatable updatable)
        {
            if (_updatables.Contains(updatable))
                throw new Exception("The updatable is already registered");
            
            _updatables.Add(updatable);
        }

        public void Unregister(IUpdatable updatable)
        {
            if (_updatables.Contains(updatable) == false)
                throw new Exception("The updatable is not registered");
            
            _updatables.Remove(updatable);
        }

        private void Update() => 
            _updatables.ForEach(u => u.Update());
    }
}