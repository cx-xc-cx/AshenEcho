using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenEcho.Config;
using AshenEcho.Core;
using AshenEcho.Gameplay;
using AshenEcho.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AshenEcho.Editor
{
    public static class RewardMilestoneBuilder
    {
        private const string Root = "Assets/AshenEcho";
        private const string ConfigPath = Root + "/Configs/RewardConfig.asset";
        private const string CatalogPath = Root + "/Configs/ConfigCatalog.asset";
        private const string RoomPath = Root + "/Scenes/Room_02_Ruins.unity";
        private const string UiAtlasPath = Root + "/Art/UI/MediavelFree.png";
        private static readonly List<string> Log = new List<string>();
        private static int changeCount;

        [MenuItem("Ashen Echo/Milestones/Build M6 Reward Choice")]
        public static void Build()
        {
            Log.Clear();
            changeCount = 0;
            Log.Add($"[{DateTime.Now:O}] M6 reward choice builder");
            Log.Add("Scope: five reward definitions, atlas icons, Room 02 three-choice UI.");
            ConfigureRewardIcons();
            RewardConfig config = ConfigureRewardConfig();
            AddRewardPanelToRoom(config);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Log.Add($"Changes: {changeCount}");
            WriteLog();
            Debug.Log($"[AshenEcho] M6 reward choice builder complete. Changes: {changeCount}");
        }

        private static void ConfigureRewardIcons()
        {
            TextureImporter importer = AssetImporter.GetAtPath(UiAtlasPath) as TextureImporter;
            if (importer == null)
            {
                throw new FileNotFoundException($"UI atlas importer missing: {UiAtlasPath}");
            }

            SpriteDataProviderFactories factories = new SpriteDataProviderFactories();
            factories.Init();
            ISpriteEditorDataProvider provider =
                factories.GetSpriteEditorDataProviderFromObject(importer);
            if (provider == null)
            {
                throw new InvalidDataException("UI atlas has no Sprite Editor data provider.");
            }

            provider.InitSpriteEditorDataProvider();
            List<SpriteRect> sprites = provider.GetSpriteRects().ToList();
            SpriteRect[] required =
            {
                Icon("UI_Reward_Attack", 224, 24),
                Icon("UI_Reward_Health", 216, 24),
                Icon("UI_Reward_Cooldown", 240, 24),
                Icon("UI_Reward_Critical", 232, 8),
                Icon("UI_Reward_Roll", 208, 8)
            };
            bool changed = false;
            foreach (SpriteRect metadata in required)
            {
                if (sprites.Any(sprite => sprite.name == metadata.name))
                {
                    continue;
                }

                sprites.Add(metadata);
                changed = true;
            }

            if (!changed)
            {
                Log.Add("Preserved reward icon slices.");
                return;
            }

            provider.SetSpriteRects(sprites.ToArray());
            ISpriteNameFileIdDataProvider names =
                provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            if (names != null)
            {
                names.SetNameFileIdPairs(sprites.Select(sprite =>
                    new SpriteNameFileIdPair(sprite.name, sprite.spriteID)));
            }

            provider.Apply();
            importer.SaveAndReimport();
            changeCount++;
            Log.Add("Added five reward icon slices to the existing UI atlas.");
        }

        private static SpriteRect Icon(string name, int x, int y)
        {
            return new SpriteRect
            {
                name = name,
                rect = new Rect(x, y, 8, 8),
                alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f),
                spriteID = GUID.Generate()
            };
        }

        private static RewardConfig ConfigureRewardConfig()
        {
            RewardConfig config = AssetDatabase.LoadAssetAtPath<RewardConfig>(ConfigPath);
            ConfigCatalog catalog = AssetDatabase.LoadAssetAtPath<ConfigCatalog>(CatalogPath);
            if (config == null || catalog == null)
            {
                throw new InvalidDataException("RewardConfig or ConfigCatalog is missing.");
            }

            RunStatType[] requiredTypes =
            {
                RunStatType.AttackPower,
                RunStatType.MaxHealth,
                RunStatType.SkillCooldownReduction,
                RunStatType.CriticalChance,
                RunStatType.RollInvulnerability
            };
            bool configured = config.Rewards != null &&
                              config.Rewards.Count == requiredTypes.Length &&
                              requiredTypes.All(type => config.Rewards.Any(entry =>
                                  entry != null && entry.StatType == type));
            if (!configured)
            {
                config.Configure(new[]
                {
                    new RewardEntry().Configure(
                        "reward.attack-power",
                        "炽燃锋刃",
                        "攻击力 +20%",
                        RunStatType.AttackPower,
                        0.20f,
                        1f),
                    new RewardEntry().Configure(
                        "reward.max-health",
                        "余烬之心",
                        "最大生命 +25",
                        RunStatType.MaxHealth,
                        25f,
                        1f),
                    new RewardEntry().Configure(
                        "reward.skill-cooldown",
                        "迅捷余烬",
                        "技能冷却 -20%",
                        RunStatType.SkillCooldownReduction,
                        0.20f,
                        1f),
                    new RewardEntry().Configure(
                        "reward.critical-chance",
                        "致命火花",
                        "暴击率 +15%",
                        RunStatType.CriticalChance,
                        0.15f,
                        1f),
                    new RewardEntry().Configure(
                        "reward.roll-invulnerability",
                        "帷幕步",
                        "翻滚无敌时间 +0.12 秒",
                        RunStatType.RollInvulnerability,
                        0.12f,
                        1f)
                }, 20260726);
                EditorUtility.SetDirty(config);
                changeCount++;
                Log.Add("Migrated RewardConfig to five configured run-stat rewards.");
            }
            else
            {
                Log.Add("Preserved configured five-entry RewardConfig.");
            }

            if (catalog.AddIfMissing(config))
            {
                EditorUtility.SetDirty(catalog);
                changeCount++;
                Log.Add("Added RewardConfig to ConfigCatalog.");
            }

            IReadOnlyList<string> errors = ConfigValidator.Validate(catalog);
            if (errors.Count > 0)
            {
                throw new InvalidDataException(string.Join("\n", errors));
            }

            return config;
        }

        private static void AddRewardPanelToRoom(RewardConfig config)
        {
            Scene scene = EditorSceneManager.OpenScene(RoomPath, OpenSceneMode.Single);
            Canvas canvas = Object.FindObjectsOfType<Canvas>()
                .FirstOrDefault(candidate => candidate.name == "Room02Hud");
            if (canvas == null)
            {
                throw new InvalidDataException("Room 02 HUD is missing.");
            }

            bool sceneChanged = false;
            if (canvas.sortingOrder < 100)
            {
                canvas.sortingOrder = 100;
                EditorUtility.SetDirty(canvas);
                sceneChanged = true;
                changeCount++;
                Log.Add("Raised Room 02 HUD sorting order above world sprites.");
            }

            RewardChoicePanel existing = Object.FindObjectOfType<RewardChoicePanel>(true);
            if (existing != null)
            {
                if (sceneChanged)
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene, RoomPath);
                }

                Log.Add("Preserved existing Room 02 reward panel.");
                return;
            }

            WaveRoomController room = Object.FindObjectOfType<WaveRoomController>();
            PlayerController2D player = Object.FindObjectOfType<PlayerController2D>();
            if (room == null || player == null)
            {
                throw new InvalidDataException("Room 02 controller or player is missing.");
            }

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject(
                    "EventSystem",
                    typeof(EventSystem),
                    typeof(StandaloneInputModule));
                eventSystem.transform.SetAsLastSibling();
            }

            Sprite woodenButton = LoadSprite("UI_Button");
            Sprite[] statIcons =
            {
                LoadSprite("UI_Reward_Attack"),
                LoadSprite("UI_Reward_Health"),
                LoadSprite("UI_Reward_Cooldown"),
                LoadSprite("UI_Reward_Critical"),
                LoadSprite("UI_Reward_Roll")
            };

            GameObject controllerObject = new GameObject("RewardChoiceController");
            RewardChoicePanel controller = controllerObject.AddComponent<RewardChoicePanel>();

            GameObject panel = new GameObject("RewardChoicePanel");
            panel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            Image dimmer = panel.AddComponent<Image>();
            dimmer.color = new Color(0.035f, 0.025f, 0.04f, 0.86f);

            Text header = CreateText(
                panel.transform,
                "RewardHeader",
                new Vector2(0.5f, 0.82f),
                new Vector2(900f, 80f),
                34,
                new Color32(255, 210, 116, 255));
            header.text = "选择一项灰烬赐福   [1] [2] [3]";

            Button[] buttons = new Button[3];
            Text[] labels = new Text[3];
            Image[] icons = new Image[3];
            for (int index = 0; index < 3; index++)
            {
                GameObject card = new GameObject($"RewardCard_{index + 1}");
                card.transform.SetParent(panel.transform, false);
                RectTransform cardRect = card.AddComponent<RectTransform>();
                cardRect.anchorMin = cardRect.anchorMax = new Vector2(0.5f, 0.5f);
                cardRect.anchoredPosition = new Vector2((index - 1) * 320f, -20f);
                cardRect.sizeDelta = new Vector2(280f, 300f);
                Image cardImage = card.AddComponent<Image>();
                cardImage.sprite = woodenButton;
                cardImage.type = Image.Type.Sliced;
                cardImage.color = new Color32(200, 143, 76, 255);
                Button button = card.AddComponent<Button>();
                button.targetGraphic = cardImage;
                buttons[index] = button;

                GameObject iconObject = new GameObject("Icon");
                iconObject.transform.SetParent(card.transform, false);
                RectTransform iconRect = iconObject.AddComponent<RectTransform>();
                iconRect.anchorMin = iconRect.anchorMax = new Vector2(0.5f, 0.74f);
                iconRect.sizeDelta = new Vector2(64f, 64f);
                Image icon = iconObject.AddComponent<Image>();
                icon.preserveAspect = true;
                icon.color = new Color32(255, 216, 132, 255);
                icons[index] = icon;

                Text label = CreateText(
                    card.transform,
                    "Label",
                    new Vector2(0.5f, 0.42f),
                    new Vector2(235f, 180f),
                    20,
                    new Color32(53, 28, 18, 255));
                label.fontStyle = FontStyle.Bold;
                labels[index] = label;
            }

            Text summary = CreateText(
                panel.transform,
                "RunGrowthSummary",
                new Vector2(0.5f, 0.16f),
                new Vector2(980f, 70f),
                20,
                new Color32(224, 228, 235, 255));
            summary.text = "所选赐福仅在本局生效";

            controller.Configure(
                config,
                room,
                player,
                panel,
                buttons,
                labels,
                icons,
                statIcons,
                header);
            panel.SetActive(false);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, RoomPath);
            changeCount++;
            Log.Add("Added three-card reward choice UI to Room_02_Ruins.");
        }

        private static Text CreateText(
            Transform parent,
            string name,
            Vector2 anchor,
            Vector2 size,
            int fontSize,
            Color color)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            Text text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            return text;
        }

        private static Sprite LoadSprite(string name)
        {
            Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(UiAtlasPath)
                .OfType<Sprite>()
                .FirstOrDefault(candidate => candidate.name == name);
            if (sprite == null)
            {
                throw new InvalidDataException($"Sprite {name} missing at {UiAtlasPath}.");
            }

            return sprite;
        }

        private static void WriteLog()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string directory = Path.Combine(projectRoot, "Logs");
            Directory.CreateDirectory(directory);
            File.WriteAllLines(Path.Combine(directory, "M6RewardPipeline.log"), Log);
        }
    }
}
