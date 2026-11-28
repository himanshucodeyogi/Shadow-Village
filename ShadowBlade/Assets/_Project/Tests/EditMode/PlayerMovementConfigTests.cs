using Game.Data;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class PlayerMovementConfigTests
    {
        private PlayerMovementConfig config;

        [SetUp]
        public void SetUp() => config = ScriptableObject.CreateInstance<PlayerMovementConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(config);

        [Test]
        public void JumpVelocity_PeaksAtFullJumpHeight()
        {
            Assert.That(HeightFor(config.JumpVelocity), Is.EqualTo(config.FullJumpHeight).Within(1e-4f));
        }

        [Test]
        public void JumpVelocity_PeaksAfterTimeToApex()
        {
            Assert.That(config.JumpVelocity / config.Gravity, Is.EqualTo(config.TimeToJumpApex).Within(1e-4f));
        }

        [Test]
        public void ShortJumpVelocity_PeaksAtShortJumpHeight()
        {
            Assert.That(HeightFor(config.ShortJumpVelocity), Is.EqualTo(config.ShortJumpHeight).Within(1e-4f));
        }

        [Test]
        public void DoubleJumpVelocity_PeaksAtDoubleJumpHeight()
        {
            Assert.That(HeightFor(config.DoubleJumpVelocity), Is.EqualTo(config.DoubleJumpHeight).Within(1e-4f));
        }

        [Test]
        public void Defaults_MatchPrd()
        {
            Assert.That(config.CoyoteTime, Is.EqualTo(0.05f));
            Assert.That(config.JumpBufferTime, Is.EqualTo(0.1f));
            Assert.That(config.MaxAirJumps, Is.EqualTo(1));
        }

        private float HeightFor(float launchVelocity) => launchVelocity * launchVelocity / (2f * config.Gravity);
    }
}
