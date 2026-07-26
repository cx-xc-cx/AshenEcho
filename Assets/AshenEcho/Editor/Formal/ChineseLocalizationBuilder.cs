using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenEcho.Config;
using AshenEcho.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AshenEcho.Editor
{
    public static class ChineseLocalizationBuilder
    {
        private const string Root = "Assets/AshenEcho";
        private const string ConfigPath = Root + "/Configs/RewardConfig.asset";
        private static readonly List<string> Log = new List<string>();
        private static int changeCount;

        [MenuItem("Ashen Echo/Localization/Apply Simplified Chinese")]
        public static void Build()
        {
            Log.Clear();
            changeCount = 0;
            Log.Add($"[{DateTime.Now:O}] Simplified Chinese localization builder");
            UpdateRewardConfig();
            UpdateTitle();
            UpdateLoading();
            UpdateRoom01();
            UpdateRoom02();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Log.Add($"Changes: {changeCount}");
            WriteLog();
            Debug.Log($"[AshenEcho] Chinese localization complete. Changes: {changeCount}");
        }

        private static void UpdateRewardConfig()
        {
            RewardConfig config = AssetDatabase.LoadAssetAtPath<RewardConfig>(ConfigPath);
            if (config == null)
            {
                throw new InvalidDataException("RewardConfig is missing.");
            }

            Dictionary<RunStatType, (string name, string description)> translations =
                new Dictionary<RunStatType, (string, string)>
                {
                    [RunStatType.AttackPower] = ("炽燃锋刃", "攻击力 +20%"),
                    [RunStatType.MaxHealth] = ("余烬之心", "最大生命 +25"),
                    [RunStatType.SkillCooldownReduction] = ("迅捷余烬", "技能冷却 -20%"),
                    [RunStatType.CriticalChance] = ("致命火花", "暴击率 +15%"),
                    [RunStatType.RollInvulnerability] = ("帷幕步", "翻滚无敌时间 +0.12 秒")
                };
            bool needsUpdate = config.Rewards == null ||
                               config.Rewards.Count != translations.Count ||
                               config.Rewards.Any(entry =>
                                   entry == null ||
                                   !translations.TryGetValue(entry.StatType, out var translated) ||
                                   entry.DisplayName != translated.name ||
                                   entry.Description != translated.description);
            if (!needsUpdate)
            {
                Log.Add("Preserved Chinese RewardConfig.");
                return;
            }

            RewardEntry[] entries = config.Rewards
                .Where(entry => entry != null && translations.ContainsKey(entry.StatType))
                .Select(entry =>
                {
                    (string name, string description) = translations[entry.StatType];
                    return new RewardEntry().Configure(
                        entry.RewardId,
                        name,
                        description,
                        entry.StatType,
                        entry.Amount,
                        entry.Weight);
                })
                .ToArray();
            if (entries.Length != translations.Count)
            {
                throw new InvalidDataException(
                    "RewardConfig does not contain all five expected reward types.");
            }

            config.Configure(entries, config.FixedSeed);
            EditorUtility.SetDirty(config);
            changeCount++;
            Log.Add("Localized five RewardConfig entries.");
        }

        private static void UpdateTitle()
        {
            Scene scene = Open("Title");
            SetText("Title", "灰烬回响");
            SetText("Subtitle", "横版像素动作 · 轻量肉鸽");
            Text startLabel = Object.FindObjectsOfType<Text>(true)
                .FirstOrDefault(text =>
                    text.name == "Label" &&
                    text.transform.parent != null &&
                    text.transform.parent.name == "StartButton");
            Set(startLabel, "开始游戏  [回车]");
            SaveIfChanged(scene, "Title");
        }

        private static void UpdateLoading()
        {
            Scene scene = Open("Loading");
            SetText("LoadingLabel", "正在聚拢余烬……");
            SaveIfChanged(scene, "Loading");
        }

        private static void UpdateRoom01()
        {
            Scene scene = Open("Room_01_Entrance");
            SetText("HealthLabel", "生命");
            SetText("PauseOverlay", "游戏已暂停");
            SetText("DeathOverlay", "余烬已经熄灭");
            SetTextMesh("RoomStatus", "击败房间中的兽人", 0.10f);
            SetTextMesh(
                "Tutorial",
                "A/D 移动 · 空格 跳跃 · S+空格 下落\nJ 连击 · K 翻滚 · L 灰烬斩 · ESC 暂停",
                0.065f);
            SaveIfChanged(scene, "Room_01_Entrance");
        }

        private static void UpdateRoom02()
        {
            Scene scene = Open("Room_02_Ruins");
            SetText("HealthLabel", "生命");
            SetText("PauseOverlay", "游戏已暂停");
            SetText("DeathOverlay", "余烬已经熄灭");
            SetText("RewardHeader", "选择一项灰烬赐福   [1] [2] [3]");
            SetText("RunGrowthSummary", "所选赐福仅在本局生效");
            SetTextMesh("WaveStatus", "房间封锁", 0.10f);
            SetTextMesh(
                "RoomHint",
                "遗迹战场 · 清除两波敌人\n第二波出现精英士兵",
                0.065f);
            SaveIfChanged(scene, "Room_02_Ruins");
        }

        private static Scene Open(string sceneName)
        {
            return EditorSceneManager.OpenScene(
                $"{Root}/Scenes/{sceneName}.unity",
                OpenSceneMode.Single);
        }

        private static void SetText(string objectName, string value)
        {
            Set(
                Object.FindObjectsOfType<Text>(true)
                    .FirstOrDefault(text => text.name == objectName),
                value);
        }

        private static void SetTextMesh(string objectName, string value)
        {
            SetTextMesh(objectName, value, -1f);
        }

        private static void SetTextMesh(string objectName, string value, float characterSize)
        {
            TextMesh text = Object.FindObjectsOfType<TextMesh>(true)
                .FirstOrDefault(candidate => candidate.name == objectName);
            Set(text, value);
            if (characterSize > 0f && !Mathf.Approximately(text.characterSize, characterSize))
            {
                text.characterSize = characterSize;
                EditorUtility.SetDirty(text);
                changeCount++;
            }
        }

        private static void Set(Text text, string value)
        {
            if (text == null)
            {
                throw new InvalidDataException($"UI Text target is missing for '{value}'.");
            }

            if (text.text == value)
            {
                return;
            }

            text.text = value;
            EditorUtility.SetDirty(text);
            changeCount++;
        }

        private static void Set(TextMesh text, string value)
        {
            if (text == null)
            {
                throw new InvalidDataException($"TextMesh target is missing for '{value}'.");
            }

            if (text.text == value)
            {
                return;
            }

            text.text = value;
            EditorUtility.SetDirty(text);
            changeCount++;
        }

        private static void SaveIfChanged(Scene scene, string sceneName)
        {
            if (!scene.isDirty)
            {
                Log.Add($"Preserved localized scene {sceneName}.");
                return;
            }

            EditorSceneManager.SaveScene(scene);
            Log.Add($"Saved localized scene {sceneName}.");
        }

        private static void WriteLog()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string directory = Path.Combine(projectRoot, "Logs");
            Directory.CreateDirectory(directory);
            File.WriteAllLines(Path.Combine(directory, "ChineseLocalizationPipeline.log"), Log);
        }
    }
}
