using System.IO;
using System.Linq;
using Game.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests
{
    public class ProjectSettingsTests
    {
        [Test]
        public void BuildSettings_ListGameScenesInBootOrder_ThenOnlyDevScenes()
        {
            string[] paths = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
            string[] expected = new[] { SceneNames.Boot, SceneNames.MainMenu, SceneNames.Training }.Concat(SceneNames.Levels).ToArray();
            string[] gameScenes = paths.Take(expected.Length).Select(Path.GetFileNameWithoutExtension).ToArray();

            Assert.That(gameScenes, Is.EqualTo(expected));
            Assert.That(paths.Skip(expected.Length), Has.All.Contains("/Scenes/Dev/"));
        }

        [TestCase("Ground")]
        [TestCase("Player")]
        [TestCase("Enemy")]
        [TestCase("PlayerAttack")]
        [TestCase("EnemyAttack")]
        [TestCase("Hazard")]
        [TestCase("Collectible")]
        [TestCase("Interactable")]
        [TestCase("Trigger")]
        public void PhysicsLayer_Exists(string layer)
        {
            Assert.That(LayerMask.NameToLayer(layer), Is.GreaterThanOrEqualTo(0));
        }

        // PRD 8.12 collision matrix.
        [TestCase("PlayerAttack", "Enemy", true)]
        [TestCase("EnemyAttack", "Player", true)]
        [TestCase("Player", "Hazard", true)]
        [TestCase("PlayerAttack", "Interactable", true)]
        [TestCase("Player", "Enemy", false)]
        [TestCase("Enemy", "Enemy", false)]
        [TestCase("PlayerAttack", "Player", false)]
        [TestCase("Enemy", "Hazard", false)]
        public void PhysicsLayers_CollideAsSpecified(string a, string b, bool shouldCollide)
        {
            bool ignored = Physics2D.GetIgnoreLayerCollision(LayerMask.NameToLayer(a), LayerMask.NameToLayer(b));

            Assert.That(!ignored, Is.EqualTo(shouldCollide));
        }
    }
}
