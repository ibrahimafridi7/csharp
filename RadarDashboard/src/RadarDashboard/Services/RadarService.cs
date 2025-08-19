using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;

namespace RadarDashboard.Services
{
    public class RadarService
    {
        private readonly List<RadarTrack> _activeTargets;
        private readonly Timer _timer;

        public RadarService()
        {
            _activeTargets = new List<RadarTrack>();
            _timer = new Timer(2000); // Generate data every 2 seconds
            _timer.Elapsed += GenerateRadarData;
            _timer.Start();
        }

        public List<RadarTrack> GetActiveTargets()
        {
            return _activeTargets;
        }

        private void GenerateRadarData(object sender, ElapsedEventArgs e)
        {
            var newTarget = new RadarTrack
            {
                Id = Guid.NewGuid(),
                Angle = new Random().Next(0, 360),
                Distance = new Random().Next(1, 100),
                Speed = new Random().Next(1, 300)
            };

            _activeTargets.Add(newTarget);
            if (_activeTargets.Count > 10) // Limit to 10 active targets
            {
                _activeTargets.RemoveAt(0);
            }
        }
    }
}