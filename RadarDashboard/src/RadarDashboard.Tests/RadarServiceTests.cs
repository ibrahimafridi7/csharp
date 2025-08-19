using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using RadarDashboard.Services;
using RadarDashboard.Models;

namespace RadarDashboard.Tests
{
    public class RadarServiceTests
    {
        private readonly RadarService _radarService;

        public RadarServiceTests()
        {
            _radarService = new RadarService();
        }

        [Fact]
        public void GenerateRadarTargets_ShouldReturnCorrectNumberOfTargets()
        {
            // Arrange
            int expectedCount = 5;

            // Act
            var targets = _radarService.GenerateRadarTargets(expectedCount);

            // Assert
            Assert.Equal(expectedCount, targets.Count());
        }

        [Fact]
        public void GenerateRadarTargets_ShouldGenerateUniqueIds()
        {
            // Arrange
            int targetCount = 10;

            // Act
            var targets = _radarService.GenerateRadarTargets(targetCount);

            // Assert
            var uniqueIds = targets.Select(t => t.Id).Distinct().Count();
            Assert.Equal(targetCount, uniqueIds);
        }

        [Fact]
        public void GetActiveTargets_ShouldReturnOnlyActiveTargets()
        {
            // Arrange
            _radarService.GenerateRadarTargets(5);
            _radarService.RemoveTarget(1); // Assuming this method exists to remove a target

            // Act
            var activeTargets = _radarService.GetActiveTargets();

            // Assert
            Assert.DoesNotContain(activeTargets, t => t.Id == 1);
        }

        [Fact]
        public void UpdateTargets_ShouldUpdateTargetProperties()
        {
            // Arrange
            var target = _radarService.GenerateRadarTargets(1).First();
            target.Speed = 100;

            // Act
            _radarService.UpdateTarget(target);

            // Assert
            var updatedTarget = _radarService.GetActiveTargets().First(t => t.Id == target.Id);
            Assert.Equal(100, updatedTarget.Speed);
        }
    }
}