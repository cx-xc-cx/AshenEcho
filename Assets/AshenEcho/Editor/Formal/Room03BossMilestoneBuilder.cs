using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenEcho.Config;
using AshenEcho.Gameplay;
using AshenEcho.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AshenEcho.Editor.Formal
{
    public static class Room03BossMilestoneBuilder
    {
        private const string Root = "Assets/AshenEcho";
        private const string SceneRoot = Root + "/Scenes";
        private const string ConfigPath = Root + "/Configs/NightBorneBossConfig.asset";
        private const string BossPrefabPath = Root + "/Prefabs/Bosses/NightBorne.prefab";
        private const string ProjectilePrefabPath = Root + "/Prefabs/Projectiles/NightBorneArrow.prefab";
        private const string ProjectileArtPath = Root + "/Art/Projectiles/Arrow01.png";
        private const string EnvironmentArt = Root + "/Art/Environment";
        private const string Room02Path = SceneRoot + "/Room_02_Ruins.unity";
        private const string Room03Path = SceneRoot + "/Room_03_MoonAltar.unity";
        private static readonly List<string> Log = new List<string>();
        private static int changes;

        [MenuItem("Ashen Echo/Formal Development/Build M7 Room 03 NightBorne")]
        public static void Build()
        {
            Log.Clear();
            changes = 0;
            Log.Add("M7 Room 03 NightBorne milestone");
            EnsureFolder(Root + "/Prefabs/Projectiles");
            ConfigureProjectileArt();
            BossConfig config = ConfigureBossConfig();
            GameObject projectilePrefab = BuildProjectilePrefab();
            GameObject bossPrefab = UpdateBossPrefab(config, projectilePrefab);
            BuildRoom03(config, bossPrefab, projectilePrefab);
            ConnectRoom02();
            UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Log.Add($"Changes: {changes}");
            WriteLog();
            Debug.Log($"[AshenEcho] M7 Room 03 NightBorne complete. Changes: {changes}");
        }

        public static void Execute()
        {
            Build();
        }

        private static void ConfigureProjectileArt()
        {
            AssetDatabase.ImportAsset(ProjectileArtPath, ImportAssetOptions.ForceSynchronousImport);
            TextureImporter importer = AssetImporter.GetAtPath(ProjectileArtPath) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidDataException("NightBorne arrow art is missing.");
            }

            bool dirty = importer.textureType != TextureImporterType.Sprite ||
                         importer.spriteImportMode != SpriteImportMode.Single ||
                         !Mathf.Approximately(importer.spritePixelsPerUnit, 32f) ||
                         importer.filterMode != FilterMode.Point ||
                         importer.textureCompression != TextureImporterCompression.Uncompressed ||
                         importer.mipmapEnabled;
            if (!dirty)
            {
                Log.Add("Preserved NightBorne arrow import settings.");
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 32f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            changes++;
            Log.Add("Configured existing Soldier arrow art for NightBorne ranged attack.");
        }

        private static BossConfig ConfigureBossConfig()
        {
            BossConfig config = AssetDatabase.LoadAssetAtPath<BossConfig>(ConfigPath);
            if (config == null)
            {
                throw new InvalidDataException("NightBorneBossConfig is missing.");
            }

            bool needsSerializationMigration =
                !File.ReadAllText(Path.GetFullPath(ConfigPath)).Contains("detectRange:");
            bool dirty = needsSerializationMigration ||
                         config.MaxHealth != 420 ||
                         config.PresentationScale != 3 ||
                         !Approximately(config.PhaseTwoThreshold, 0.5f) ||
                         !Approximately(config.DetectRange, 18f) ||
                         !Approximately(config.MoveSpeed, 2.4f) ||
                         !Approximately(config.MeleeRange, 2.1f) ||
                         config.MeleeDamage != 18 ||
                         config.ComboDamage != 24 ||
                         !Approximately(config.DashRange, 7f) ||
                         !Approximately(config.DashSpeed, 11f) ||
                         config.DashDamage != 28 ||
                         !Approximately(config.ProjectileSpeed, 8f) ||
                         config.ProjectileDamage != 16 ||
                         !Approximately(config.AttackCooldown, 1.35f) ||
                         !Approximately(config.TelegraphDuration, 0.45f) ||
                         !Approximately(config.PhaseTwoCooldownMultiplier, 0.68f) ||
                         !Approximately(config.PhaseTwoSpeedMultiplier, 1.3f);
            if (dirty)
            {
                config.Configure(
                    420, 3, 0.5f, 18f, 2.4f, 2.1f, 18, 24,
                    7f, 11f, 28, 8f, 16, 1.35f, 0.45f, 0.68f, 1.3f);
                EditorUtility.SetDirty(config);
                changes++;
                Log.Add("Configured BossConfig combat values and phase-two multipliers.");
            }
            else
            {
                Log.Add("Preserved validated NightBorneBossConfig values.");
            }

            return config;
        }

        private static GameObject BuildProjectilePrefab()
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectilePrefabPath);
            if (existing != null)
            {
                Log.Add("Preserved NightBorne arrow prefab.");
                return existing;
            }

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ProjectileArtPath);
            if (sprite == null)
            {
                throw new InvalidDataException("Imported arrow sprite is missing.");
            }

            GameObject arrow = new GameObject("NightBorneArrow");
            SpriteRenderer renderer = arrow.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 12;
            renderer.color = new Color(0.82f, 0.5f, 1f, 1f);
            arrow.transform.localScale = Vector3.one * 1.5f;
            BoxCollider2D collider = arrow.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(0.75f, 0.22f);
            arrow.AddComponent<NightBorneProjectile>();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(arrow, ProjectilePrefabPath);
            Object.DestroyImmediate(arrow);
            changes++;
            Log.Add("Created NightBorne arrow projectile prefab.");
            return prefab;
        }

        private static GameObject UpdateBossPrefab(BossConfig config, GameObject projectilePrefab)
        {
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(BossPrefabPath);
            if (prefabAsset == null)
            {
                throw new InvalidDataException("NightBorne prefab is missing.");
            }

            GameObject root = PrefabUtility.LoadPrefabContents(BossPrefabPath);
            bool dirty = false;
            if (root.transform.localScale != Vector3.one * 3f)
            {
                root.transform.localScale = Vector3.one * 3f;
                dirty = true;
            }

            Rigidbody2D body = root.GetComponent<Rigidbody2D>();
            if (body == null)
            {
                body = root.AddComponent<Rigidbody2D>();
                body.gravityScale = 3.2f;
                body.freezeRotation = true;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                dirty = true;
            }

            NightBorneBossController controller = root.GetComponent<NightBorneBossController>();
            if (controller == null)
            {
                controller = root.AddComponent<NightBorneBossController>();
                dirty = true;
            }

            Transform origin = root.transform.Find("ProjectileOrigin");
            if (origin == null)
            {
                GameObject originObject = new GameObject("ProjectileOrigin");
                origin = originObject.transform;
                origin.SetParent(root.transform, false);
                origin.localPosition = new Vector3(0f, 0.55f, 0f);
                dirty = true;
            }

            SerializedObject serialized = new SerializedObject(controller);
            dirty |= SetObject(serialized, "config", config);
            dirty |= SetObject(serialized, "projectilePrefab", projectilePrefab);
            dirty |= SetObject(serialized, "projectileOrigin", origin);
            if (dirty)
            {
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, BossPrefabPath);
                changes++;
                Log.Add("Updated NightBorne prefab with Rigidbody2D, combat controller and projectile origin.");
            }
            else
            {
                Log.Add("Preserved validated NightBorne combat prefab.");
            }

            PrefabUtility.UnloadPrefabContents(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(BossPrefabPath);
        }

        private static void BuildRoom03(
            BossConfig config,
            GameObject bossPrefab,
            GameObject projectilePrefab)
        {
            if (File.Exists(Path.GetFullPath(Room03Path)))
            {
                Log.Add("Preserved existing Room_03_MoonAltar scene.");
                return;
            }

            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                Root + "/Prefabs/Characters/Player.prefab");
            if (playerPrefab == null)
            {
                throw new InvalidDataException("Player prefab is missing.");
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera camera = CreateCamera();
            CreateEnvironment();

            GameObject playerObject = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            playerObject.name = "Player";
            playerObject.transform.position = new Vector3(-8f, -2f, 0f);
            PlayerController2D player = playerObject.GetComponent<PlayerController2D>();

            DoorParts entry = CreateDoor("MoonSealEntry", new Vector3(-11f, -0.5f, 0f));
            TextMesh telegraph = CreateWorldText(
                "BossTelegraph",
                "危险：月刃连斩",
                new Vector3(0f, 3.05f, 0f),
                0.09f,
                new Color32(255, 154, 92, 255));
            telegraph.gameObject.SetActive(false);

            GameObject bossObject = (GameObject)PrefabUtility.InstantiatePrefab(bossPrefab);
            bossObject.name = "NightBorne_FinalBoss";
            bossObject.transform.position = new Vector3(5f, -2f, 0f);
            NightBorneBossController boss = bossObject.GetComponent<NightBorneBossController>();
            Transform projectileOrigin = bossObject.transform.Find("ProjectileOrigin");
            boss.Configure(config, player, projectilePrefab, projectileOrigin, telegraph);

            BossHudParts hud = CreateHud(camera, player);
            BossRoomController room = new GameObject("BossRoomController").AddComponent<BossRoomController>();
            room.Configure(
                boss,
                entry.Collider,
                entry.Renderer,
                hud.BossHealth,
                hud.BossHealthLabel,
                hud.PhaseLabel,
                hud.VictoryPanel);
            UnityEventTools.AddPersistentListener(hud.ReturnButton.onClick, room.ReturnToTitle);

            CameraFollow2D follow = camera.gameObject.AddComponent<CameraFollow2D>();
            follow.Configure(player.transform, new Vector2(0f, -0.5f), new Vector2(3f, 1.5f));
            CreateWorldText(
                "RoomHint",
                "第三关 · 月蚀祭坛\n击败 NightBorne，终结灰烬回响",
                new Vector3(-8.4f, 2.55f, 0f),
                0.065f,
                new Color32(208, 194, 238, 255),
                TextAnchor.MiddleLeft);
            CreateEventSystem();
            EditorSceneManager.SaveScene(scene, Room03Path);
            changes++;
            Log.Add("Created Room_03_MoonAltar with final Boss, HUD, phase and victory flow.");
        }

        private static void ConnectRoom02()
        {
            Scene scene = EditorSceneManager.OpenScene(Room02Path, OpenSceneMode.Single);
            ExitPortal portal = Object.FindObjectOfType<ExitPortal>();
            if (portal == null)
            {
                throw new InvalidDataException("Room 02 ExitPortal is missing.");
            }

            SerializedObject serialized = new SerializedObject(portal);
            SerializedProperty destination = serialized.FindProperty("destinationScene");
            SerializedProperty rewardGate = serialized.FindProperty("requireRoomReward");
            bool dirty = destination.stringValue != "Room_03_MoonAltar" || !rewardGate.boolValue;
            if (dirty)
            {
                destination.stringValue = "Room_03_MoonAltar";
                rewardGate.boolValue = true;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene, Room02Path);
                changes++;
                Log.Add("Room 02 exit now requires reward claim and targets Room_03_MoonAltar.");
            }
            else
            {
                Log.Add("Preserved Room 02 reward-gated Room 03 exit.");
            }
        }

        private static Camera CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.625f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(8, 7, 19, 255);
            return camera;
        }

        private static void CreateEnvironment()
        {
            SpriteRenderer background = new GameObject("MoonAltarBackground").AddComponent<SpriteRenderer>();
            background.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(EnvironmentArt + "/Background_0.png");
            background.sortingOrder = -20;
            background.transform.position = new Vector3(0f, 0f, 5f);
            background.transform.localScale = new Vector3(2f, 2f, 1f);
            background.color = new Color(0.35f, 0.3f, 0.58f, 1f);

            Sprite tile = LoadSprite(EnvironmentArt + "/Tiles.png", "Tile_03_03");
            for (int x = -13; x <= 13; x++)
            {
                SpriteRenderer renderer = new GameObject($"AltarGround_{x + 13:00}")
                    .AddComponent<SpriteRenderer>();
                renderer.sprite = tile;
                renderer.sortingOrder = -1;
                renderer.transform.position = new Vector3(x, -2.5f, 0f);
                renderer.color = new Color(0.7f, 0.66f, 0.86f, 1f);
            }

            GameObject ground = new GameObject("Ground");
            ground.transform.position = new Vector3(0f, -2.5f, 0f);
            ground.AddComponent<BoxCollider2D>().size = new Vector2(27f, 1f);
            CreateAltar("MoonAltar", new Vector3(4.8f, -1.95f, 0f), tile);
            CreatePillar("LeftMoonPillar", new Vector3(-5.5f, -0.9f, 0f), tile);
            CreatePillar("RightMoonPillar", new Vector3(8.5f, -0.9f, 0f), tile);
            CreateBoundary("LeftBoundary", new Vector2(-13.5f, 0f));
            CreateBoundary("RightBoundary", new Vector2(13.5f, 0f));
        }

        private static void CreateAltar(string name, Vector3 position, Sprite tile)
        {
            GameObject altar = new GameObject(name);
            altar.transform.position = position;
            for (int index = 0; index < 5; index++)
            {
                SpriteRenderer renderer = new GameObject($"AltarTile_{index:00}")
                    .AddComponent<SpriteRenderer>();
                renderer.transform.SetParent(altar.transform, false);
                renderer.transform.localPosition = new Vector3(index - 2f, 0f, 0f);
                renderer.sprite = tile;
                renderer.color = new Color(0.78f, 0.68f, 0.95f, 1f);
            }
        }

        private static void CreatePillar(string name, Vector3 position, Sprite tile)
        {
            GameObject pillar = new GameObject(name);
            pillar.transform.position = position;
            for (int index = 0; index < 4; index++)
            {
                SpriteRenderer renderer = new GameObject($"PillarTile_{index:00}")
                    .AddComponent<SpriteRenderer>();
                renderer.transform.SetParent(pillar.transform, false);
                renderer.transform.localPosition = new Vector3(0f, index, 0f);
                renderer.sprite = tile;
                renderer.sortingOrder = -2;
                renderer.color = new Color(0.58f, 0.52f, 0.75f, 1f);
            }
        }

        private static DoorParts CreateDoor(string name, Vector3 position)
        {
            GameObject door = new GameObject(name);
            door.transform.position = position;
            SpriteRenderer renderer = door.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(EnvironmentArt + "/Tiles.png", "Tile_01_01");
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = new Vector2(0.8f, 3f);
            renderer.sortingOrder = 4;
            BoxCollider2D collider = door.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(0.8f, 3f);
            return new DoorParts(renderer, collider);
        }

        private static void CreateBoundary(string name, Vector2 position)
        {
            GameObject boundary = new GameObject(name);
            boundary.transform.position = position;
            boundary.AddComponent<BoxCollider2D>().size = new Vector2(1f, 10f);
        }

        private static BossHudParts CreateHud(Camera camera, PlayerController2D player)
        {
            GameObject canvasObject = new GameObject("Room03Hud");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            canvasObject.AddComponent<GraphicRaycaster>();

            Slider playerHealth = CreateSlider(
                canvas.transform, "PlayerHealth", new Vector2(-430f, 300f),
                new Color32(220, 88, 64, 255), new Vector2(300f, 24f));
            Text playerHealthLabel = CreateText(
                canvas.transform, "PlayerHealthLabel", "生命",
                new Vector2(0.12f, 0.92f), new Vector2(420f, 60f), 18);
            Text pause = CreateText(
                canvas.transform, "PauseOverlay", "游戏已暂停\n按 ESC 继续",
                new Vector2(0.5f, 0.5f), new Vector2(700f, 180f), 42);
            Text death = CreateText(
                canvas.transform, "DeathOverlay", "余烬已经熄灭\n按 R / 回车重新开始",
                new Vector2(0.5f, 0.5f), new Vector2(700f, 180f), 38);
            PlayerHud playerHud = canvasObject.AddComponent<PlayerHud>();
            playerHud.Configure(player, playerHealth, playerHealthLabel, pause, death);
            pause.gameObject.SetActive(false);
            death.gameObject.SetActive(false);

            Slider bossHealth = CreateSlider(
                canvas.transform, "BossHealth", new Vector2(0f, -292f),
                new Color32(158, 54, 164, 255), new Vector2(620f, 30f));
            Text bossLabel = CreateText(
                canvas.transform, "BossHealthLabel", "NightBorne · 月蚀君王",
                new Vector2(0.5f, 0.13f), new Vector2(760f, 52f), 22);
            Text phaseLabel = CreateText(
                canvas.transform, "BossPhaseLabel", "第一阶段：暗夜追猎",
                new Vector2(0.5f, 0.91f), new Vector2(650f, 48f), 24);

            GameObject victoryPanel = new GameObject("VictoryPanel");
            victoryPanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = victoryPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(650f, 360f);
            Image panelImage = victoryPanel.AddComponent<Image>();
            panelImage.color = new Color32(18, 14, 32, 242);
            CreateText(
                victoryPanel.transform, "VictoryTitle", "月蚀终结",
                new Vector2(0.5f, 0.72f), new Vector2(560f, 90f), 48,
                new Color32(246, 205, 116, 255));
            CreateText(
                victoryPanel.transform, "VictoryMessage", "NightBorne 已被击败\n灰烬回响重归寂静",
                new Vector2(0.5f, 0.48f), new Vector2(560f, 110f), 26,
                new Color32(220, 211, 241, 255));
            Button returnButton = CreateButton(victoryPanel.transform, "ReturnButton", "返回标题 [回车]");
            victoryPanel.SetActive(false);

            return new BossHudParts(
                bossHealth, bossLabel, phaseLabel, victoryPanel, returnButton);
        }

        private static Slider CreateSlider(
            Transform parent,
            string name,
            Vector2 position,
            Color fillColor,
            Vector2 size)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            RectTransform rect = root.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            root.AddComponent<Image>().color = new Color32(42, 38, 60, 240);
            Slider slider = root.AddComponent<Slider>();
            GameObject fillObject = new GameObject("Fill");
            fillObject.transform.SetParent(root.transform, false);
            RectTransform fillRect = fillObject.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(4f, 4f);
            fillRect.offsetMax = new Vector2(-4f, -4f);
            Image fill = fillObject.AddComponent<Image>();
            fill.color = fillColor;
            slider.fillRect = fillRect;
            slider.targetGraphic = fill;
            slider.value = 1f;
            return slider;
        }

        private static Text CreateText(
            Transform parent,
            string name,
            string content,
            Vector2 anchor,
            Vector2 size,
            int fontSize,
            Color? color = null)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.font = BuiltinFont();
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color ?? Color.white;
            text.text = content;
            RectTransform rect = text.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label)
        {
            GameObject buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.22f);
            rect.sizeDelta = new Vector2(300f, 62f);
            Image image = buttonObject.AddComponent<Image>();
            image.color = new Color32(98, 70, 126, 255);
            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            CreateText(
                buttonObject.transform, "Label", label,
                new Vector2(0.5f, 0.5f), new Vector2(280f, 54f), 24);
            return button;
        }

        private static TextMesh CreateWorldText(
            string name,
            string content,
            Vector3 position,
            float characterSize,
            Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            TextMesh text = new GameObject(name).AddComponent<TextMesh>();
            text.transform.position = position;
            text.text = content;
            text.font = BuiltinFont();
            text.fontSize = 48;
            text.characterSize = characterSize;
            text.anchor = anchor;
            text.alignment = anchor == TextAnchor.MiddleLeft
                ? TextAlignment.Left
                : TextAlignment.Center;
            text.color = color;
            MeshRenderer renderer = text.GetComponent<MeshRenderer>();
            renderer.sortingOrder = 20;
            renderer.sharedMaterial = text.font.material;
            return text;
        }

        private static void CreateEventSystem()
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        private static Sprite LoadSprite(string path, string name)
        {
            Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .FirstOrDefault(candidate => candidate.name == name);
            if (sprite == null)
            {
                throw new InvalidDataException($"Sprite {name} missing at {path}.");
            }

            return sprite;
        }

        private static Font BuiltinFont()
        {
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static void UpdateBuildSettings()
        {
            string[] names =
            {
                "Bootstrap",
                "Title",
                "Loading",
                "Room_01_Entrance",
                "Room_02_Ruins",
                "Room_03_MoonAltar"
            };
            string[] desired = names.Select(name => $"{SceneRoot}/{name}.unity").ToArray();
            string[] current = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();
            if (current.SequenceEqual(desired))
            {
                Log.Add("Preserved build settings with all three rooms.");
                return;
            }

            EditorBuildSettings.scenes = desired
                .Select(path => new EditorBuildSettingsScene(path, true))
                .ToArray();
            changes++;
            Log.Add("Build settings now include Room_03_MoonAltar.");
        }

        private static bool SetObject(
            SerializedObject serialized,
            string propertyName,
            Object value)
        {
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property.objectReferenceValue == value)
            {
                return false;
            }

            property.objectReferenceValue = value;
            return true;
        }

        private static bool Approximately(float left, float right)
        {
            return Mathf.Abs(left - right) < 0.0001f;
        }

        private static void EnsureFolder(string path)
        {
            string[] segments = path.Replace('\\', '/').Split('/');
            string current = segments[0];
            for (int index = 1; index < segments.Length; index++)
            {
                string next = current + "/" + segments[index];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, segments[index]);
                    changes++;
                }

                current = next;
            }
        }

        private static void WriteLog()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string directory = Path.Combine(projectRoot, "Logs");
            Directory.CreateDirectory(directory);
            File.WriteAllLines(Path.Combine(directory, "M7Room03NightBorne.log"), Log);
        }

        private readonly struct DoorParts
        {
            public DoorParts(SpriteRenderer renderer, Collider2D collider)
            {
                Renderer = renderer;
                Collider = collider;
            }

            public SpriteRenderer Renderer { get; }
            public Collider2D Collider { get; }
        }

        private readonly struct BossHudParts
        {
            public BossHudParts(
                Slider bossHealth,
                Text bossHealthLabel,
                Text phaseLabel,
                GameObject victoryPanel,
                Button returnButton)
            {
                BossHealth = bossHealth;
                BossHealthLabel = bossHealthLabel;
                PhaseLabel = phaseLabel;
                VictoryPanel = victoryPanel;
                ReturnButton = returnButton;
            }

            public Slider BossHealth { get; }
            public Text BossHealthLabel { get; }
            public Text PhaseLabel { get; }
            public GameObject VictoryPanel { get; }
            public Button ReturnButton { get; }
        }
    }
}
