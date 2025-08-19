using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Timer = System.Timers.Timer;
using RadarDashboard.Models;

namespace RadarDashboard.Services
{
    public class RadarService
    {
        private readonly List<RadarTrack> _activeTargets;
        private readonly Timer _timer;
        public List<RadarTrack> Targets => _activeTargets;

        public RadarService()
        {
            _activeTargets = new List<RadarTrack>();
            _timer = new Timer(2000); // Generate data every 2 seconds
            _timer.Elapsed += GenerateRadarData;
        }

        public Task StartTracking()
        {
            _timer.Start();
            return Task.CompletedTask;
        }

    private void GenerateRadarData(object? sender, System.Timers.ElapsedEventArgs e)
        {
            var rand = new Random();
            var newTarget = new RadarTrack
            {
                Id = rand.Next(1, 10000),
                Angle = rand.NextDouble() * 360,
                Distance = rand.NextDouble() * 100,
                Speed = rand.NextDouble() * 50
            };
            _activeTargets.Add(newTarget);
            if (_activeTargets.Count > 10) // Limit to 10 active targets
            {
                _activeTargets.RemoveAt(0);
            }
        }
    }
}