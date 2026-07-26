using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenEcho.Editor.Formal;
using AshenEcho.Infrastructure;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AshenEcho.Tests.EditMode
{
    public sealed class M10ReleaseReadinessEditModeTests
    {
        private static readonly string[] ExpectedScenes =
        {
            "Assets/AshenEcho/Scenes/Bootstrap.unity",
            "Assets/AshenEcho/Scenes/Title.unity",
            "Assets/AshenEcho/Scenes/Loading.unity",
            "Assets/AshenEcho/Scenes/Room_01_Entrance.unity",
            "Assets/AshenEcho/Scenes/Room_02_Ruins.unity",
            "Assets/AshenEcho/Scenes/Room_03_MoonAltar.unity"
        };

        [Test]
        public void PlayerSettings_AreReleaseReady()
        {
            Assert.That(PlayerSettings.companyName,
                Is.EqualTo(M10ReleaseBuilder.CompanyName));
            Assert.That(PlayerSettings.productName,
                Is.EqualTo(M10ReleaseBuilder.ProductName));
            Assert.That(PlayerSettings.bundleVersion,
                Is.EqualTo(M10ReleaseBuilder.PlayerVersion));
            Assert.That(PlayerSettings.GetApplicationIdentifier(
                    BuildTargetGroup.Standalone),
                Is.EqualTo(M10ReleaseBuilder.ApplicationIdentifier));
            Assert.That(PlayerSettings.defaultScreenWidth, Is.EqualTo(1280));
            Assert.That(PlayerSettings.defaultScreenHeight, Is.EqualTo(720));
            Assert.That(PlayerSettings.fullScreenMode,
                Is.EqualTo(FullScreenMode.Windowed));
            Assert.That(PlayerSettings.resizableWindow, Is.True);
            Assert.That(PlayerSettings.usePlayerLog, Is.True);
            string projectSettings = File.ReadAllText(
                "ProjectSettings/ProjectSettings.asset");
            Assert.That(projectSettings,
                Does.Contain("runInBackground: 0"));
        }

        [Test]
        public void BuildSettings_ContainAllFormalScenesInOrder()
        {
            string[] actual = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
            Assert.That(actual, Is.EqualTo(ExpectedScenes));
        }

        [Test]
        public void ReleaseBuilder_IsLocalOfflineBootstrapBuild()
        {
            Assert.That(M10ReleaseBuilder.ReleasePlayerMode,
                Is.EqualTo(AssetServiceMode.Offline));
            Assert.That(M10ReleaseBuilder.ReleaseScenes,
                Is.EqualTo(new[] { ExpectedScenes[0] }));
            Assert.That(M10ReleaseBuilder.ExecutablePath,
                Does.StartWith("Builds/Windows/"));
            Assert.That(Path.IsPathRooted(M10ReleaseBuilder.ExecutablePath),
                Is.False);
        }

        [Test]
        public void ProductionScripts_DoNotUseResourcesLoad()
        {
            string[] scripts = Directory.GetFiles(
                "Assets/AshenEcho/Scripts",
                "*.cs",
                SearchOption.AllDirectories);
            List<string> offenders = scripts
                .Where(path => File.ReadAllText(path)
                    .Contains("Resources.Load"))
                .ToList();
            Assert.That(offenders, Is.Empty,
                $"Resources.Load found in: {string.Join(", ", offenders)}");
        }

        [Test]
        public void AshenEchoAssemblyDefinitions_HaveNoInternalCycle()
        {
            string[] paths = Directory.GetFiles(
                "Assets/AshenEcho",
                "*.asmdef",
                SearchOption.AllDirectories);
            Dictionary<string, AssemblyDefinitionData> definitions = paths
                .Select(path => JsonUtility.FromJson<AssemblyDefinitionData>(
                    File.ReadAllText(path)))
                .Where(definition =>
                    definition != null &&
                    definition.name.StartsWith(
                        "AshenEcho.",
                        StringComparison.Ordinal))
                .ToDictionary(definition => definition.name);

            Dictionary<string, int> states = definitions.Keys
                .ToDictionary(name => name, _ => 0);
            foreach (string assemblyName in definitions.Keys)
            {
                Visit(assemblyName, definitions, states, new List<string>());
            }
        }

        [Test]
        public void YooAssetSceneTransitions_UseTheRuntimeService()
        {
            string bossRoom = File.ReadAllText(
                "Assets/AshenEcho/Scripts/Gameplay/BossRoomController.cs");
            string player = File.ReadAllText(
                "Assets/AshenEcho/Scripts/Gameplay/PlayerController2D.cs");
            Assert.That(bossRoom, Does.Contain(
                "HotUpdateRuntime.LoadSceneAsync"));
            Assert.That(player, Does.Contain(
                "HotUpdateRuntime.LoadSceneAsync"));
        }

        private static void Visit(
            string name,
            IReadOnlyDictionary<string, AssemblyDefinitionData> definitions,
            IDictionary<string, int> states,
            IList<string> stack)
        {
            if (states[name] == 2)
            {
                return;
            }

            if (states[name] == 1)
            {
                throw new AssertionException(
                    $"Assembly cycle: {string.Join(" -> ", stack)} -> {name}");
            }

            states[name] = 1;
            stack.Add(name);
            string[] references = definitions[name].references ??
                                  Array.Empty<string>();
            foreach (string reference in references)
            {
                if (definitions.ContainsKey(reference))
                {
                    Visit(reference, definitions, states, stack);
                }
            }

            stack.RemoveAt(stack.Count - 1);
            states[name] = 2;
        }

        [Serializable]
        private sealed class AssemblyDefinitionData
        {
            public string name;
            public string[] references;
        }
    }
}
