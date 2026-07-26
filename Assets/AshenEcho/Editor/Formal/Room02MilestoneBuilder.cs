using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenEcho.Config;
using AshenEcho.Gameplay;
using AshenEcho.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AshenEcho.Editor
{
    public static class Room02MilestoneBuilder
    {
        private const string Root = "Assets/AshenEcho";
        private const string SoldierArt = Root + "/Art/Characters/Enemies/Soldier";
        private const string AnimationRoot = Root + "/Animations";
        private const string ConfigRoot = Root + "/Configs";
        private const string PrefabRoot = Root + "/Prefabs";
        private const string SceneRoot = Root + "/Scenes";
        private const string EnvironmentArt = Root + "/Art/Environment";
        private const string Room02Path = SceneRoot + "/Room_02_Ruins.unity";
        private const float Ppu = 32f;
        private static readonly List<string> Log = new List<string>();

        [MenuItem("Ashen Echo/Milestones/Build M5 Room 02")]
        public static void Build()
        {
            Log.Clear();
            Log.Add($"[{DateTime.Now:O}] M5 Room 02 builder");
            Log.Add("Scope: Soldier prototype import/animation/prefab, Room_02_Ruins, Room 01 exit and build settings.");
            EnsureFolderPath(SoldierArt);
            EnsureFolderPath(PrefabRoot + "/Enemies");
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureSoldierImports();
            RuntimeAnimatorController controller = BuildSoldierAnimations();
            EliteEnemyConfig config = BuildEliteConfig();
            GameObject soldierPrefab = BuildSoldierPrefab(config, controller);
            BuildRoom02(config, soldierPrefab);
            ConnectRoom01Exit();
            UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            WriteLog();
            Debug.Log("[AshenEcho] M5 Room_02_Ruins generated.");
        }

        private static void ConfigureSoldierImports()
        {
            ConfigureSheet("Soldier_Idle.png", "Soldier_Idle", 0.40f);
            ConfigureSheet("Soldier_Walk.png", "Soldier_Move", 0.40f);
            ConfigureSheet("Soldier_Attack01.png", "Soldier_Attack1", 0.40f);
            ConfigureSheet("Soldier_Attack02.png", "Soldier_Attack2", 0.40f);
            ConfigureSheet("Soldier_Attack03.png", "Soldier_Thrust", 0.40f);
            ConfigureSheet("Soldier_Hurt.png", "Soldier_Hurt", 0.40f);
            ConfigureSheet("Soldier_Death.png", "Soldier_Death", 0.40f);
        }

        private static void ConfigureSheet(string file, string prefix, float pivotY)
        {
            string path = SoldierArt + "/" + file;
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new FileNotFoundException($"Soldier importer missing: {path}");
            }

            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            if (height != 100 || width % 100 != 0)
            {
                throw new InvalidDataException($"Unexpected Soldier sheet: {path} ({width}x{height})");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Ppu;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            int count = width / 100;
            SpriteMetaData[] frames = new SpriteMetaData[count];
            for (int index = 0; index < count; index++)
            {
                frames[index] = new SpriteMetaData
                {
                    name = $"{prefix}_{index:00}",
                    rect = new Rect(index * 100, 0, 100, 100),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot = new Vector2(0.5f, pivotY)
                };
            }

#pragma warning disable 0618
            importer.spritesheet = frames;
#pragma warning restore 0618
            importer.SaveAndReimport();
            Log.Add($"Imported {file}: {count} frames.");
        }

        private static RuntimeAnimatorController BuildSoldierAnimations()
        {
            Dictionary<string, AnimationClip> clips = new Dictionary<string, AnimationClip>
            {
                ["Idle"] = CreateOrUpdateClip("Soldier_Elite_Idle", "Soldier_Idle.png", "Soldier_Idle", 10f, true),
                ["Move"] = CreateOrUpdateClip("Soldier_Elite_Move", "Soldier_Walk.png", "Soldier_Move", 10f, true),
                ["Attack1"] = CreateOrUpdateClip("Soldier_Elite_Attack1", "Soldier_Attack01.png", "Soldier_Attack1", 12f, false),
                ["Attack2"] = CreateOrUpdateClip("Soldier_Elite_Attack2", "Soldier_Attack02.png", "Soldier_Attack2", 12f, false),
                ["Thrust"] = CreateOrUpdateClip("Soldier_Elite_Thrust", "Soldier_Attack03.png", "Soldier_Thrust", 15f, false),
                ["Hurt"] = CreateOrUpdateClip("Soldier_Elite_Hurt", "Soldier_Hurt.png", "Soldier_Hurt", 12f, false),
                ["Death"] = CreateOrUpdateClip("Soldier_Elite_Death", "Soldier_Death.png", "Soldier_Death", 10f, false)
            };

            string path = AnimationRoot + "/SoldierElite.controller";
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(path);
                Log.Add("Created SoldierElite.controller.");
            }
            else
            {
                Log.Add("Preserved SoldierElite.controller; adding only missing states.");
            }

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            Dictionary<string, AnimatorState> states = stateMachine.states
                .Select(item => item.state)
                .ToDictionary(state => state.name, StringComparer.Ordinal);
            foreach (KeyValuePair<string, AnimationClip> pair in clips)
            {
                if (!states.ContainsKey(pair.Key))
                {
                    AnimatorState state = stateMachine.AddState(pair.Key);
                    state.motion = pair.Value;
                    states.Add(pair.Key, state);
                }
            }

            stateMachine.defaultState = states["Idle"];
            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static AnimationClip CreateOrUpdateClip(
            string clipName,
            string sheetFile,
            string prefix,
            float frameRate,
            bool loop)
        {
            string path = AnimationRoot + "/" + clipName + ".anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip { name = clipName };
                AssetDatabase.CreateAsset(clip, path);
            }

            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(SoldierArt + "/" + sheetFile)
                .OfType<Sprite>()
                .Where(sprite => sprite.name.StartsWith(prefix, StringComparison.Ordinal))
                .OrderBy(sprite => sprite.name, StringComparer.Ordinal)
                .ToArray();
            ObjectReferenceKeyframe[] frames = new ObjectReferenceKeyframe[sprites.Length];
            for (int index = 0; index < sprites.Length; index++)
            {
                frames[index] = new ObjectReferenceKeyframe
                {
                    time = index / frameRate,
                    value = sprites[index]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(
                clip,
                EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite"),
                frames);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            clip.frameRate = frameRate;
            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static EliteEnemyConfig BuildEliteConfig()
        {
            string path = ConfigRoot + "/SoldierEliteConfig.asset";
            EliteEnemyConfig config = AssetDatabase.LoadAssetAtPath<EliteEnemyConfig>(path);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<EliteEnemyConfig>();
                config.SetStableId("enemy.soldier.elite.prototype");
                AssetDatabase.CreateAsset(config, path);
                Log.Add("Created SoldierEliteConfig.");
            }
            else
            {
                Log.Add("Preserved SoldierEliteConfig.");
            }

            ConfigCatalog catalog = AssetDatabase.LoadAssetAtPath<ConfigCatalog>(
                ConfigRoot + "/ConfigCatalog.asset");
            if (catalog == null)
            {
                throw new InvalidDataException("ConfigCatalog is missing.");
            }

            if (catalog.AddIfMissing(config))
            {
                EditorUtility.SetDirty(catalog);
                Log.Add("Added SoldierEliteConfig to ConfigCatalog.");
            }
            else
            {
                Log.Add("ConfigCatalog already contains SoldierEliteConfig.");
            }

            IReadOnlyList<string> errors = ConfigValidator.Validate(catalog);
            if (errors.Count > 0)
            {
                throw new InvalidDataException(string.Join("\n", errors));
            }

            return config;
        }

        private static GameObject BuildSoldierPrefab(
            EliteEnemyConfig config,
            RuntimeAnimatorController controller)
        {
            string path = PrefabRoot + "/Enemies/Soldier_Elite_Prototype.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                Log.Add("Preserved Soldier Elite prefab.");
                return existing;
            }

            GameObject soldier = new GameObject("Soldier_Elite_Prototype");
            soldier.transform.localScale = Vector3.one * 2f;
            SpriteRenderer renderer = soldier.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(SoldierArt + "/Soldier_Idle.png", "Soldier_Idle_00");
            renderer.sortingOrder = 9;
            Rigidbody2D body = soldier.AddComponent<Rigidbody2D>();
            body.gravityScale = 3.2f;
            body.freezeRotation = true;
            CapsuleCollider2D collider = soldier.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.48f, 0.9f);
            collider.offset = new Vector2(0f, 0.45f);
            Animator animator = soldier.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            SoldierEliteController elite = soldier.AddComponent<SoldierEliteController>();
            elite.Configure(config, null);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(soldier, path);
            Object.DestroyImmediate(soldier);
            Log.Add("Created Soldier Elite prototype prefab.");
            return prefab;
        }

        private static void BuildRoom02(EliteEnemyConfig soldierConfig, GameObject soldierPrefab)
        {
            if (File.Exists(Path.GetFullPath(Room02Path)))
            {
                Log.Add("Preserved existing Room_02_Ruins scene.");
                return;
            }

            EnemyConfig orcConfig = AssetDatabase.LoadAssetAtPath<EnemyConfig>(
                ConfigRoot + "/OrcEnemyConfig.asset");
            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                PrefabRoot + "/Characters/Player.prefab");
            GameObject orcPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                PrefabRoot + "/Enemies/Orc_Prototype.prefab");
            if (orcConfig == null || playerPrefab == null || orcPrefab == null)
            {
                throw new InvalidDataException("Prompt 1 configs/prefabs are missing.");
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera camera = CreateCamera();
            CreateEnvironment();

            GameObject playerObject = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            playerObject.name = "Player";
            playerObject.transform.position = new Vector3(-8f, -2f, 0f);
            PlayerController2D player = playerObject.GetComponent<PlayerController2D>();

            DoorParts entry = CreateDoor("EntryDoor", new Vector3(-11f, -0.5f, 0f));
            DoorParts exit = CreateDoor("ExitDoor", new Vector3(11f, -0.5f, 0f));
            TextMesh status = CreateWorldText(
                "WaveStatus",
                "房间封锁",
                new Vector3(0f, 3.2f, 0f),
                0.10f,
                new Color32(255, 194, 96, 255));

            WaveRoomController room = new GameObject("WaveRoomController").AddComponent<WaveRoomController>();
            room.Configure(
                player,
                orcConfig,
                soldierConfig,
                orcPrefab,
                soldierPrefab,
                new[] { new Vector3(-2.5f, -2f, 0f), new Vector3(4f, -2f, 0f) },
                new[] { new Vector3(-3f, -2f, 0f) },
                new Vector3(5f, -2f, 0f),
                entry.Collider,
                exit.Collider,
                entry.Renderer,
                exit.Renderer,
                status);

            GameObject exitTrigger = new GameObject("ExitPortalTrigger");
            exitTrigger.transform.position = new Vector3(11.6f, -0.5f, 0f);
            BoxCollider2D trigger = exitTrigger.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.2f, 3f);
            ExitPortal portal = exitTrigger.AddComponent<ExitPortal>();
            portal.Configure(room, "Title");

            CameraFollow2D follow = camera.gameObject.AddComponent<CameraFollow2D>();
            follow.Configure(player.transform, new Vector2(0f, -0.5f), new Vector2(3f, 1.5f));
            CreateHud(camera, player);
            CreateWorldText(
                "RoomHint",
                "遗迹战场 · 清除两波敌人\n第二波出现精英士兵",
                new Vector3(-8.5f, 2.55f, 0f),
                0.065f,
                new Color32(190, 218, 238, 255),
                TextAnchor.MiddleLeft);
            EditorSceneManager.SaveScene(scene, Room02Path);
            Log.Add("Created Room_02_Ruins with two configured waves.");
        }

        private static void ConnectRoom01Exit()
        {
            string path = SceneRoot + "/Room_01_Entrance.unity";
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            ExitPortal portal = Object.FindObjectOfType<ExitPortal>();
            if (portal == null)
            {
                throw new InvalidDataException("Room 01 ExitPortal is missing.");
            }

            portal.ConfigureDestination("Room_02_Ruins");
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
            Log.Add("Room 01 exit now targets Room_02_Ruins.");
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
            camera.backgroundColor = new Color32(12, 13, 24, 255);
            PixelPerfectCamera pixelPerfect = cameraObject.AddComponent<PixelPerfectCamera>();
            pixelPerfect.assetsPPU = 32;
            pixelPerfect.refResolutionX = 640;
            pixelPerfect.refResolutionY = 360;
            pixelPerfect.upscaleRT = true;
            pixelPerfect.pixelSnapping = true;
            return camera;
        }

        private static void CreateEnvironment()
        {
            SpriteRenderer background = new GameObject("RuinsBackground").AddComponent<SpriteRenderer>();
            background.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(
                EnvironmentArt + "/Background_0.png");
            background.sortingOrder = -20;
            background.transform.position = new Vector3(0f, 0f, 5f);
            background.transform.localScale = new Vector3(2f, 2f, 1f);
            background.color = new Color(0.58f, 0.62f, 0.72f, 1f);

            Sprite tile = LoadSprite(EnvironmentArt + "/Tiles.png", "Tile_03_03");
            for (int x = -13; x <= 13; x++)
            {
                SpriteRenderer renderer = new GameObject($"RuinsGround_{x + 13:00}")
                    .AddComponent<SpriteRenderer>();
                renderer.sprite = tile;
                renderer.sortingOrder = -1;
                renderer.transform.position = new Vector3(x, -2.5f, 0f);
            }

            GameObject ground = new GameObject("Ground");
            ground.transform.position = new Vector3(0f, -2.5f, 0f);
            ground.AddComponent<BoxCollider2D>().size = new Vector2(27f, 1f);
            CreatePlatform("LeftRuinPlatform", new Vector3(-4f, 0f, 0f), 4, tile, false);
            CreatePlatform("CenterOneWay", new Vector3(1.5f, 0.9f, 0f), 5, tile, true);
            CreatePlatform("RightRuinPlatform", new Vector3(6f, -0.2f, 0f), 3, tile, false);
            CreateBoundary("LeftBoundary", new Vector2(-13.5f, 0f));
            CreateBoundary("RightBoundary", new Vector2(13.5f, 0f));
        }

        private static void CreatePlatform(
            string name,
            Vector3 center,
            int width,
            Sprite tile,
            bool oneWay)
        {
            GameObject platform = new GameObject(name);
            platform.transform.position = center;
            for (int index = 0; index < width; index++)
            {
                SpriteRenderer renderer = new GameObject($"Tile_{index:00}")
                    .AddComponent<SpriteRenderer>();
                renderer.transform.SetParent(platform.transform, false);
                renderer.transform.localPosition = new Vector3(index - (width - 1) * 0.5f, 0f, 0f);
                renderer.sprite = tile;
            }

            BoxCollider2D collider = platform.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(width, 0.35f);
            if (oneWay)
            {
                collider.usedByEffector = true;
                PlatformEffector2D effector = platform.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true;
                effector.surfaceArc = 160f;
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

        private static void CreateHud(Camera camera, PlayerController2D player)
        {
            GameObject canvasObject = new GameObject("Room02Hud");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            canvasObject.AddComponent<GraphicRaycaster>();

            Slider health = CreateSlider(canvas.transform);
            Text healthLabel = CreateText(canvas.transform, "HealthLabel", new Vector2(0.12f, 0.92f), 18);
            Text pause = CreateText(canvas.transform, "PauseOverlay", new Vector2(0.5f, 0.5f), 42);
            Text death = CreateText(canvas.transform, "DeathOverlay", new Vector2(0.5f, 0.5f), 38);
            PlayerHud hud = canvasObject.AddComponent<PlayerHud>();
            hud.Configure(player, health, healthLabel, pause, death);
            pause.gameObject.SetActive(false);
            death.gameObject.SetActive(false);
        }

        private static Slider CreateSlider(Transform parent)
        {
            GameObject root = new GameObject("Health");
            root.transform.SetParent(parent, false);
            RectTransform rect = root.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(-430f, 300f);
            rect.sizeDelta = new Vector2(300f, 24f);
            root.AddComponent<Image>().color = new Color32(42, 51, 67, 240);
            Slider slider = root.AddComponent<Slider>();
            GameObject fillObject = new GameObject("Fill");
            fillObject.transform.SetParent(root.transform, false);
            RectTransform fillRect = fillObject.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(4f, 4f);
            fillRect.offsetMax = new Vector2(-4f, -4f);
            Image fill = fillObject.AddComponent<Image>();
            fill.color = new Color32(220, 88, 64, 255);
            slider.fillRect = fillRect;
            slider.targetGraphic = fill;
            slider.value = 1f;
            return slider;
        }

        private static Text CreateText(Transform parent, string name, Vector2 anchor, int fontSize)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.font = BuiltinFont();
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            RectTransform rect = text.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(700f, 180f);
            return text;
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
                "Room_02_Ruins"
            };
            EditorBuildSettings.scenes = names
                .Select(name => new EditorBuildSettingsScene(
                    $"{SceneRoot}/{name}.unity",
                    true))
                .ToArray();
            Log.Add("Build settings include Room_02_Ruins.");
        }

        private static void EnsureFolderPath(string path)
        {
            string[] segments = path.Replace('\\', '/').Split('/');
            string current = segments[0];
            for (int index = 1; index < segments.Length; index++)
            {
                string next = current + "/" + segments[index];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, segments[index]);
                }

                current = next;
            }
        }

        private static void WriteLog()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string directory = Path.Combine(projectRoot, "Logs");
            Directory.CreateDirectory(directory);
            File.WriteAllLines(Path.Combine(directory, "M5Room02Pipeline.log"), Log);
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
    }
}
