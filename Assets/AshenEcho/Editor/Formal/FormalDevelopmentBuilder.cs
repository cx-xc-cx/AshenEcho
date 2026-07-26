using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenEcho.Config;
using AshenEcho.Gameplay;
using AshenEcho.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AshenEcho.Editor
{
    /// <summary>
    /// Repeatable Prompt-1 production builder.
    /// Mutates only Assets/AshenEcho, ProjectSettings input/build-scene settings,
    /// and Logs/FormalAssetPipeline.log. Existing generated assets are preserved.
    /// </summary>
    public static class FormalDevelopmentBuilder
    {
        private const string Root = "Assets/AshenEcho";
        private const string PlayerArt = Root + "/Art/Characters/Player";
        private const string OrcArt = Root + "/Art/Characters/Enemies/Orc";
        private const string BossArt = Root + "/Art/Characters/Bosses/NightBorne";
        private const string EnvironmentArt = Root + "/Art/Environment";
        private const string UiArt = Root + "/Art/UI";
        private const string AnimationRoot = Root + "/Animations";
        private const string ConfigRoot = Root + "/Configs";
        private const string PrefabRoot = Root + "/Prefabs";
        private const string SceneRoot = Root + "/Scenes";
        private const float Ppu = 32f;

        private static readonly List<string> Log = new List<string>();

        [MenuItem("Ashen Echo/Formal Development/Build Prompt 1")]
        public static void BuildPromptOne()
        {
            Log.Clear();
            Log.Add($"[{DateTime.Now:O}] Prompt 1 formal build");
            Log.Add("Scope: Assets/AshenEcho; ProjectSettings input/build scenes; Logs/FormalAssetPipeline.log");
            Log.Add("Existing configs, prefabs, controllers and formal scenes are preserved.");

            EnsureFolders();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureInputSystem();
            ConfigureArtImports();
            BuildAnimationLibrary();
            FormalConfigs configs = BuildConfigs();
            FormalPrefabs prefabs = BuildPrefabs(configs);
            BuildScenes(configs, prefabs);
            ConfigureBuildScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            WriteLog();
            Debug.Log("[AshenEcho] Prompt 1 formal assets and first playable room are ready.");
        }

        [MenuItem("Ashen Echo/Formal Development/Repair Initial Script-Bound Assets")]
        public static void RepairInitialScriptBoundAssets()
        {
            const string recoveryRoot = Root + "/GeneratedRecovery/Prompt1ScriptRepair";
            string[] generatedPaths =
            {
                ConfigRoot + "/PlayerConfig.asset",
                ConfigRoot + "/AttackConfig.asset",
                ConfigRoot + "/AshSlashSkillConfig.asset",
                ConfigRoot + "/OrcEnemyConfig.asset",
                ConfigRoot + "/NightBorneBossConfig.asset",
                ConfigRoot + "/RewardConfig.asset",
                ConfigRoot + "/Room01Config.asset",
                ConfigRoot + "/GameBalanceConfig.asset",
                ConfigRoot + "/ConfigCatalog.asset",
                PrefabRoot + "/Characters/Player.prefab",
                PrefabRoot + "/Enemies/Orc_Prototype.prefab",
                PrefabRoot + "/Bosses/NightBorne.prefab",
                SceneRoot + "/Bootstrap.unity",
                SceneRoot + "/Title.unity",
                SceneRoot + "/Loading.unity",
                SceneRoot + "/Room_01_Entrance.unity"
            };

            EnsureFolderPath(recoveryRoot);
            foreach (string source in generatedPaths)
            {
                if (AssetDatabase.LoadMainAssetAtPath(source) == null &&
                    string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(source)))
                {
                    continue;
                }

                string relative = source.Substring(Root.Length + 1);
                string destination = recoveryRoot + "/" + relative;
                EnsureFolderPath(Path.GetDirectoryName(destination)?.Replace('\\', '/'));
                string error = AssetDatabase.MoveAsset(source, destination);
                if (!string.IsNullOrEmpty(error))
                {
                    throw new IOException($"Could not back up {source}: {error}");
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            BuildPromptOne();
        }

        [MenuItem("Ashen Echo/Formal Development/Inspect NightBorne Boss Config")]
        public static void InspectNightBorneBossConfig()
        {
            BossConfig boss = AssetDatabase.LoadAssetAtPath<BossConfig>(
                ConfigRoot + "/NightBorneBossConfig.asset");
            if (boss == null)
            {
                throw new InvalidOperationException("NightBorneBossConfig has not been generated.");
            }

            Selection.activeObject = boss;
            EditorGUIUtility.PingObject(boss);
            EditorApplication.ExecuteMenuItem("Window/General/Inspector");
            Debug.Log("[AshenEcho] NightBorneBossConfig selected for Inspector evidence.");
        }

        private static void EnsureFolders()
        {
            string[] paths =
            {
                Root + "/Art/Characters/Player",
                Root + "/Art/Characters/Enemies/Orc",
                Root + "/Art/Characters/Bosses/NightBorne",
                Root + "/Art/Environment",
                Root + "/Art/UI",
                Root + "/Art/VFX",
                AnimationRoot,
                ConfigRoot,
                PrefabRoot + "/Characters",
                PrefabRoot + "/Enemies",
                PrefabRoot + "/Bosses",
                PrefabRoot + "/Environment",
                SceneRoot
            };

            foreach (string path in paths)
            {
                EnsureFolderPath(path);
            }
        }

        private static void EnsureFolderPath(string path)
        {
            string normalized = path.Replace('\\', '/');
            string[] segments = normalized.Split('/');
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

        private static void ConfigureInputSystem()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets.Length == 0)
            {
                throw new InvalidOperationException("PlayerSettings asset was not found.");
            }

            SerializedObject settings = new SerializedObject(assets[0]);
            SerializedProperty activeInputHandler = settings.FindProperty("activeInputHandler");
            if (activeInputHandler == null)
            {
                throw new InvalidOperationException("PlayerSettings.activeInputHandler was not found.");
            }

            if (activeInputHandler.intValue != 2)
            {
                activeInputHandler.intValue = 2;
                settings.ApplyModifiedPropertiesWithoutUndo();
                Log.Add("Changed Active Input Handling to Both (Input System + legacy compatibility).");
            }
            else
            {
                Log.Add("Active Input Handling already uses Both; skipped.");
            }
        }

        private static void ConfigureArtImports()
        {
            ConfigureHorizontalSheet(PlayerArt + "/Player_Idle.png", 120, 80, "Player_Idle", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_Run.png", 120, 80, "Player_Run", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_Jump.png", 120, 80, "Player_Jump", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_Fall.png", 120, 80, "Player_Fall", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_Roll.png", 120, 80, "Player_Roll", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_Attack1.png", 120, 80, "Player_Attack1", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_Attack2.png", 120, 80, "Player_Attack2", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_Combo.png", 120, 80, "Player_Combo", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_AshSlash.png", 120, 80, "Player_Skill", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_Hurt.png", 120, 80, "Player_Hurt", 0f);
            ConfigureHorizontalSheet(PlayerArt + "/Player_Death.png", 120, 80, "Player_Death", 0f);

            ConfigureHorizontalSheet(OrcArt + "/Orc_Idle.png", 100, 100, "Orc_Idle", 0.43f);
            ConfigureHorizontalSheet(OrcArt + "/Orc_Walk.png", 100, 100, "Orc_Move", 0.43f);
            ConfigureHorizontalSheet(OrcArt + "/Orc_Attack01.png", 100, 100, "Orc_Attack", 0.43f);
            ConfigureHorizontalSheet(OrcArt + "/Orc_Attack02.png", 100, 100, "Orc_Attack2", 0.43f);
            ConfigureHorizontalSheet(OrcArt + "/Orc_Hurt.png", 100, 100, "Orc_Hurt", 0.43f);
            ConfigureHorizontalSheet(OrcArt + "/Orc_Death.png", 100, 100, "Orc_Death", 0.43f);

            ConfigureBossSheet();
            ConfigureSingle(EnvironmentArt + "/Background_0.png", new Vector2(0.5f, 0.5f));
            ConfigureSingle(EnvironmentArt + "/brush.png", new Vector2(0.5f, 0.5f));
            ConfigureTiles();
            ConfigureUiAtlas();
        }

        private static void ConfigureHorizontalSheet(
            string path,
            int frameWidth,
            int frameHeight,
            string prefix,
            float pivotY)
        {
            TextureImporter importer = GetTextureImporter(path);
            ConfigurePixelTexture(importer);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Ppu;
            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            int frameCount = width / frameWidth;
            if (height != frameHeight || frameCount <= 0)
            {
                throw new InvalidDataException($"Unexpected sheet dimensions at {path}: {width}x{height}");
            }

            SpriteMetaData[] frames = new SpriteMetaData[frameCount];
            for (int index = 0; index < frameCount; index++)
            {
                frames[index] = new SpriteMetaData
                {
                    name = $"{prefix}_{index:00}",
                    rect = new Rect(index * frameWidth, 0, frameWidth, frameHeight),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot = new Vector2(0.5f, pivotY),
                    border = Vector4.zero
                };
            }

#pragma warning disable 0618
            importer.spritesheet = frames;
#pragma warning restore 0618
            importer.SaveAndReimport();
            Log.Add($"Imported {path}: {frameCount} frames at {frameWidth}x{frameHeight}.");
        }

        private static void ConfigureBossSheet()
        {
            string path = BossArt + "/NightBorne.png";
            TextureImporter importer = GetTextureImporter(path);
            ConfigurePixelTexture(importer);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Ppu;
            List<SpriteMetaData> frames = new List<SpriteMetaData>();
            AddBossRow(frames, "Boss_Idle", 0, 9);
            AddBossRow(frames, "Boss_Move", 1, 6);
            AddBossRow(frames, "Boss_Attack", 2, 12);
            AddBossRow(frames, "Boss_Hurt", 3, 5);
            AddBossRow(frames, "Boss_Death", 4, 23);
#pragma warning disable 0618
            importer.spritesheet = frames.ToArray();
#pragma warning restore 0618
            importer.SaveAndReimport();
            Log.Add("Imported NightBorne: 55 frames; approved production presentation scale is integer 3x.");
        }

        private static void AddBossRow(List<SpriteMetaData> target, string prefix, int rowFromTop, int count)
        {
            const int cell = 80;
            const int textureHeight = 400;
            for (int index = 0; index < count; index++)
            {
                target.Add(new SpriteMetaData
                {
                    name = $"{prefix}_{index:00}",
                    rect = new Rect(index * cell, textureHeight - ((rowFromTop + 1) * cell), cell, cell),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot = new Vector2(0.5f, 0.2f)
                });
            }
        }

        private static void ConfigureSingle(string path, Vector2 pivot)
        {
            TextureImporter importer = GetTextureImporter(path);
            ConfigurePixelTexture(importer);
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = Ppu;
            importer.spritePivot = pivot;
            importer.SaveAndReimport();
        }

        private static void ConfigureTiles()
        {
            string path = EnvironmentArt + "/Tiles.png";
            TextureImporter importer = GetTextureImporter(path);
            ConfigurePixelTexture(importer);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Ppu;
            const int columns = 11;
            const int rows = 12;
            List<SpriteMetaData> sprites = new List<SpriteMetaData>();
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    sprites.Add(new SpriteMetaData
                    {
                        name = $"Tile_{row:00}_{column:00}",
                        rect = new Rect(column * 32, (rows - row - 1) * 32, 32, 32),
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f)
                    });
                }
            }

#pragma warning disable 0618
            importer.spritesheet = sprites.ToArray();
#pragma warning restore 0618
            importer.SaveAndReimport();
        }

        private static void ConfigureUiAtlas()
        {
            string path = UiArt + "/MediavelFree.png";
            TextureImporter importer = GetTextureImporter(path);
            ConfigurePixelTexture(importer);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Ppu;
            SpriteMetaData[] sprites =
            {
                new SpriteMetaData
                {
                    name = "UI_HealthBar",
                    rect = new Rect(2, 18, 61, 12),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                },
                new SpriteMetaData
                {
                    name = "UI_Button",
                    rect = new Rect(224, 65, 32, 29),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    border = new Vector4(6, 6, 6, 6)
                }
            };
#pragma warning disable 0618
            importer.spritesheet = sprites;
#pragma warning restore 0618
            importer.SaveAndReimport();
        }

        private static TextureImporter GetTextureImporter(string path)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new FileNotFoundException($"Texture importer not found: {path}");
            }

            return importer;
        }

        private static void ConfigurePixelTexture(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
        }

        private static void BuildAnimationLibrary()
        {
            Dictionary<string, AnimationClip> player = new Dictionary<string, AnimationClip>
            {
                ["Idle"] = CreateOrUpdateClip("Player_Idle", PlayerArt + "/Player_Idle.png", "Player_Idle", 10f, true),
                ["Run"] = CreateOrUpdateClip("Player_Run", PlayerArt + "/Player_Run.png", "Player_Run", 12f, true),
                ["Jump"] = CreateOrUpdateClip("Player_Jump", PlayerArt + "/Player_Jump.png", "Player_Jump", 12f, false),
                ["Fall"] = CreateOrUpdateClip("Player_Fall", PlayerArt + "/Player_Fall.png", "Player_Fall", 12f, true),
                ["Roll"] = CreateOrUpdateClip("Player_Roll", PlayerArt + "/Player_Roll.png", "Player_Roll", 20f, false),
                ["Attack1"] = CreateOrUpdateClip("Player_Attack1", PlayerArt + "/Player_Attack1.png", "Player_Attack1", 15f, false),
                ["Attack2"] = CreateOrUpdateClip("Player_Attack2", PlayerArt + "/Player_Attack2.png", "Player_Attack2", 15f, false),
                ["Skill"] = CreateOrUpdateClip("Player_Skill", PlayerArt + "/Player_AshSlash.png", "Player_Skill", 14f, false),
                ["Hurt"] = CreateOrUpdateClip("Player_Hurt", PlayerArt + "/Player_Hurt.png", "Player_Hurt", 10f, false),
                ["Death"] = CreateOrUpdateClip("Player_Death", PlayerArt + "/Player_Death.png", "Player_Death", 12f, false)
            };
            CreateOrExtendController(AnimationRoot + "/Player.controller", player, "Idle");

            Dictionary<string, AnimationClip> orc = new Dictionary<string, AnimationClip>
            {
                ["Idle"] = CreateOrUpdateClip("Orc_Idle", OrcArt + "/Orc_Idle.png", "Orc_Idle", 10f, true),
                ["Move"] = CreateOrUpdateClip("Orc_Move", OrcArt + "/Orc_Walk.png", "Orc_Move", 10f, true),
                ["Attack"] = CreateOrUpdateClip("Orc_Attack", OrcArt + "/Orc_Attack01.png", "Orc_Attack", 12f, false),
                ["Hurt"] = CreateOrUpdateClip("Orc_Hurt", OrcArt + "/Orc_Hurt.png", "Orc_Hurt", 12f, false),
                ["Death"] = CreateOrUpdateClip("Orc_Death", OrcArt + "/Orc_Death.png", "Orc_Death", 10f, false)
            };
            CreateOrExtendController(AnimationRoot + "/Orc.controller", orc, "Idle");

            Dictionary<string, AnimationClip> boss = new Dictionary<string, AnimationClip>
            {
                ["Idle"] = CreateOrUpdateClip("Boss_Idle", BossArt + "/NightBorne.png", "Boss_Idle", 10f, true),
                ["Move"] = CreateOrUpdateClip("Boss_Move", BossArt + "/NightBorne.png", "Boss_Move", 10f, true),
                ["Attack"] = CreateOrUpdateClip("Boss_Attack", BossArt + "/NightBorne.png", "Boss_Attack", 12f, false),
                ["Hurt"] = CreateOrUpdateClip("Boss_Hurt", BossArt + "/NightBorne.png", "Boss_Hurt", 12f, false),
                ["Death"] = CreateOrUpdateClip("Boss_Death", BossArt + "/NightBorne.png", "Boss_Death", 10f, false)
            };
            CreateOrExtendController(AnimationRoot + "/NightBorne.controller", boss, "Idle");
        }

        private static AnimationClip CreateOrUpdateClip(
            string clipName,
            string sheetPath,
            string spritePrefix,
            float frameRate,
            bool loop)
        {
            string path = AnimationRoot + "/" + clipName + ".anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip { name = clipName };
                AssetDatabase.CreateAsset(clip, path);
                Log.Add($"Created animation {path}.");
            }

            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(sheetPath)
                .OfType<Sprite>()
                .Where(sprite => sprite.name.StartsWith(spritePrefix, StringComparison.Ordinal))
                .OrderBy(sprite => sprite.name, StringComparer.Ordinal)
                .ToArray();
            if (sprites.Length == 0)
            {
                throw new InvalidDataException($"No sprites with prefix {spritePrefix} at {sheetPath}.");
            }

            ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[sprites.Length];
            for (int index = 0; index < sprites.Length; index++)
            {
                keyframes[index] = new ObjectReferenceKeyframe
                {
                    time = index / frameRate,
                    value = sprites[index]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(
                clip,
                EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite"),
                keyframes);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            clip.frameRate = frameRate;
            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static void CreateOrExtendController(
            string path,
            IReadOnlyDictionary<string, AnimationClip> clips,
            string defaultState)
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(path);
                Log.Add($"Created controller {path}.");
            }
            else
            {
                Log.Add($"Preserved existing controller {path}; only missing states are added.");
            }

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            Dictionary<string, AnimatorState> states = stateMachine.states
                .Select(item => item.state)
                .ToDictionary(state => state.name, StringComparer.Ordinal);
            foreach (KeyValuePair<string, AnimationClip> pair in clips)
            {
                if (!states.TryGetValue(pair.Key, out AnimatorState state))
                {
                    state = stateMachine.AddState(pair.Key);
                    state.motion = pair.Value;
                    states.Add(pair.Key, state);
                }
            }

            stateMachine.defaultState = states[defaultState];
            EditorUtility.SetDirty(controller);
        }

        private static FormalConfigs BuildConfigs()
        {
            PlayerConfig player = CreateConfig<PlayerConfig>("PlayerConfig", "player.default");
            AttackConfig attacks = CreateConfig<AttackConfig>("AttackConfig", "attacks.player.default", created =>
                created.Configure(
                    new[]
                    {
                        new AttackDefinition().Configure("player.light.1", 12, 1.45f, 0.24f, 0.1f, new Vector2(4f, 1.5f)),
                        new AttackDefinition().Configure("player.light.2", 16, 1.65f, 0.32f, 0.12f, new Vector2(5.5f, 2f)),
                        new AttackDefinition().Configure("player.light.3", 22, 1.9f, 0.45f, 0.15f, new Vector2(7f, 2.5f))
                    },
                    0.62f));
            SkillConfig skill = CreateConfig<SkillConfig>("AshSlashSkillConfig", "skill.ash-slash");
            EnemyConfig enemy = CreateConfig<EnemyConfig>("OrcEnemyConfig", "enemy.orc.prototype");
            BossConfig boss = CreateConfig<BossConfig>("NightBorneBossConfig", "boss.nightborne");
            RewardConfig rewards = CreateConfig<RewardConfig>("RewardConfig", "rewards.room.default", created =>
                created.Configure(
                    new[]
                    {
                        new RewardEntry().Configure("reward.ember", 70f),
                        new RewardEntry().Configure("reward.ash-shard", 25f),
                        new RewardEntry().Configure("reward.relic", 5f)
                    }));
            RoomConfig room = CreateConfig<RoomConfig>("Room01Config", "room.01.entrance");
            GameBalanceConfig balance = CreateConfig<GameBalanceConfig>("GameBalanceConfig", "balance.default");

            ConfigCatalog catalog = LoadOrCreate<ConfigCatalog>(ConfigRoot + "/ConfigCatalog.asset", out bool catalogCreated);
            if (catalogCreated)
            {
                catalog.Configure(new StableConfig[]
                {
                    player, attacks, skill, enemy, boss, rewards, room, balance
                });
                EditorUtility.SetDirty(catalog);
                Log.Add("Created ConfigCatalog with eight stable-ID entries.");
            }
            else
            {
                Log.Add("Preserved existing ConfigCatalog manual contents.");
            }

            IReadOnlyList<string> errors = ConfigValidator.Validate(catalog);
            if (errors.Count > 0)
            {
                throw new InvalidDataException("Config validation failed:\n" + string.Join("\n", errors));
            }

            if (boss.PresentationScale != 3)
            {
                throw new InvalidDataException("NightBorneBossConfig must retain the user-approved integer 3x scale.");
            }

            return new FormalConfigs(player, attacks, skill, enemy, boss, rewards, room, balance, catalog);
        }

        private static T CreateConfig<T>(string assetName, string stableId, Action<T> initialize = null)
            where T : StableConfig
        {
            string path = ConfigRoot + "/" + assetName + ".asset";
            T asset = LoadOrCreate<T>(path, out bool created);
            if (created)
            {
                asset.SetStableId(stableId);
                initialize?.Invoke(asset);
                EditorUtility.SetDirty(asset);
                Log.Add($"Created config {path} ({stableId}).");
            }
            else
            {
                Log.Add($"Preserved existing config {path}.");
            }

            return asset;
        }

        private static T LoadOrCreate<T>(string path, out bool created) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            created = asset == null;
            if (created)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        private static FormalPrefabs BuildPrefabs(FormalConfigs configs)
        {
            GameObject player = LoadOrBuildPrefab(
                PrefabRoot + "/Characters/Player.prefab",
                () => CreatePlayerObject(configs));
            GameObject orc = LoadOrBuildPrefab(
                PrefabRoot + "/Enemies/Orc_Prototype.prefab",
                () => CreateOrcObject(configs));
            GameObject boss = LoadOrBuildPrefab(
                PrefabRoot + "/Bosses/NightBorne.prefab",
                () => CreateBossObject(configs));
            return new FormalPrefabs(player, orc, boss);
        }

        private static GameObject LoadOrBuildPrefab(string path, Func<GameObject> factory)
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                Log.Add($"Preserved existing prefab {path}.");
                return existing;
            }

            GameObject temporary = factory();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temporary, path);
            Object.DestroyImmediate(temporary);
            Log.Add($"Created prefab {path}.");
            return prefab;
        }

        private static GameObject CreatePlayerObject(FormalConfigs configs)
        {
            GameObject player = new GameObject("Player");
            SpriteRenderer renderer = player.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(PlayerArt + "/Player_Idle.png", "Player_Idle_00");
            renderer.sortingOrder = 10;
            Rigidbody2D body = player.AddComponent<Rigidbody2D>();
            body.gravityScale = 3.2f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            CapsuleCollider2D collider = player.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.72f, 1.25f);
            collider.offset = new Vector2(0f, 0.625f);
            Animator animator = player.AddComponent<Animator>();
            animator.runtimeAnimatorController =
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AnimationRoot + "/Player.controller");
            GameObject attackOrigin = new GameObject("AttackOrigin");
            attackOrigin.transform.SetParent(player.transform, false);
            attackOrigin.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            PlayerController2D controller = player.AddComponent<PlayerController2D>();
            controller.Configure(configs.Player, configs.Attacks, configs.Skill, attackOrigin.transform);
            CharacterAnimationDriver driver = player.AddComponent<CharacterAnimationDriver>();
            driver.Configure(controller);
            return player;
        }

        private static GameObject CreateOrcObject(FormalConfigs configs)
        {
            GameObject orc = new GameObject("Orc_Prototype");
            orc.transform.localScale = Vector3.one * 2f;
            SpriteRenderer renderer = orc.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(OrcArt + "/Orc_Idle.png", "Orc_Idle_00");
            renderer.sortingOrder = 9;
            Rigidbody2D body = orc.AddComponent<Rigidbody2D>();
            body.gravityScale = 3.2f;
            body.freezeRotation = true;
            CapsuleCollider2D collider = orc.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.42f, 0.78f);
            collider.offset = new Vector2(0f, 0.39f);
            Animator animator = orc.AddComponent<Animator>();
            animator.runtimeAnimatorController =
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AnimationRoot + "/Orc.controller");
            OrcController controller = orc.AddComponent<OrcController>();
            controller.Configure(configs.Enemy, null, null);
            return orc;
        }

        private static GameObject CreateBossObject(FormalConfigs configs)
        {
            GameObject boss = new GameObject("NightBorne");
            boss.transform.localScale = Vector3.one * configs.Boss.PresentationScale;
            SpriteRenderer renderer = boss.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(BossArt + "/NightBorne.png", "Boss_Idle_00");
            renderer.sortingOrder = 9;
            Animator animator = boss.AddComponent<Animator>();
            animator.runtimeAnimatorController =
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AnimationRoot + "/NightBorne.controller");
            CapsuleCollider2D collider = boss.AddComponent<CapsuleCollider2D>();
            collider.size = new Vector2(0.55f, 0.95f);
            collider.offset = new Vector2(0f, 0.475f);
            return boss;
        }

        private static void BuildScenes(FormalConfigs configs, FormalPrefabs prefabs)
        {
            CreateSceneIfMissing(SceneRoot + "/Bootstrap.unity", CreateBootstrapScene);
            CreateSceneIfMissing(SceneRoot + "/Title.unity", CreateTitleScene);
            CreateSceneIfMissing(SceneRoot + "/Loading.unity", CreateLoadingScene);
            CreateSceneIfMissing(
                SceneRoot + "/Room_01_Entrance.unity",
                scene => CreateRoomScene(scene, configs, prefabs));
        }

        private static void CreateSceneIfMissing(string path, Action<Scene> builder)
        {
            if (File.Exists(Path.GetFullPath(path)))
            {
                Log.Add($"Preserved existing formal scene {path}.");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            builder(scene);
            EditorSceneManager.SaveScene(scene, path);
            Log.Add($"Created scene {path}.");
        }

        private static void CreateBootstrapScene(Scene scene)
        {
            GameObject bootstrap = new GameObject("Bootstrap");
            bootstrap.AddComponent<BootstrapController>();
        }

        private static void CreateTitleScene(Scene scene)
        {
            Camera camera = CreateCamera(new Color32(8, 12, 22, 255), false);
            Canvas canvas = CreateCanvas(camera, "TitleCanvas");
            Font font = BuiltinFont();
            Text title = CreateText(
                canvas.transform,
                "Title",
                "灰烬回响",
                54,
                new Vector2(0.5f, 0.68f),
                new Vector2(700f, 100f),
                TextAnchor.MiddleCenter,
                new Color32(244, 194, 96, 255));
            title.fontStyle = FontStyle.Bold;
            CreateText(
                canvas.transform,
                "Subtitle",
                "横版像素动作 · 轻量肉鸽",
                22,
                new Vector2(0.5f, 0.57f),
                new Vector2(700f, 60f),
                TextAnchor.MiddleCenter,
                new Color32(184, 203, 224, 255));
            TitleController controller = new GameObject("TitleController").AddComponent<TitleController>();
            Button button = CreateButton(canvas.transform, "StartButton", "开始游戏  [回车]", font, new Vector2(0f, -90f));
            UnityEventTools.AddPersistentListener(button.onClick, controller.StartGame);
            CreateEventSystem();
        }

        private static void CreateLoadingScene(Scene scene)
        {
            Camera camera = CreateCamera(new Color32(8, 12, 22, 255), false);
            Canvas canvas = CreateCanvas(camera, "LoadingCanvas");
            CreateText(
                canvas.transform,
                "LoadingLabel",
                "正在聚拢余烬……",
                30,
                new Vector2(0.5f, 0.55f),
                new Vector2(700f, 80f),
                TextAnchor.MiddleCenter,
                new Color32(244, 194, 96, 255));
            Slider slider = CreateSlider(canvas.transform, "LoadingProgress", new Vector2(0f, -45f), 480f);
            LoadingController loading = new GameObject("LoadingController").AddComponent<LoadingController>();
            SerializedObject serialized = new SerializedObject(loading);
            serialized.FindProperty("progress").objectReferenceValue = slider;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateRoomScene(Scene scene, FormalConfigs configs, FormalPrefabs prefabs)
        {
            Camera camera = CreateCamera(new Color32(10, 15, 27, 255), true);
            CreateRoomEnvironment();

            GameObject playerObject = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.Player);
            playerObject.name = "Player";
            playerObject.transform.position = new Vector3(-7f, -2f, 0f);
            PlayerController2D player = playerObject.GetComponent<PlayerController2D>();

            GameObject exit = new GameObject("ExitGate");
            exit.transform.position = new Vector3(11f, -0.5f, 0f);
            SpriteRenderer exitRenderer = exit.AddComponent<SpriteRenderer>();
            exitRenderer.sprite = LoadSprite(EnvironmentArt + "/Tiles.png", "Tile_01_01");
            exitRenderer.drawMode = SpriteDrawMode.Sliced;
            exitRenderer.size = new Vector2(1f, 3f);
            exitRenderer.sortingOrder = 4;
            BoxCollider2D blocker = exit.AddComponent<BoxCollider2D>();
            blocker.size = new Vector2(1f, 3f);

            GameObject portalObject = new GameObject("ExitPortalTrigger");
            portalObject.transform.position = new Vector3(11.4f, -0.5f, 0f);
            BoxCollider2D portalCollider = portalObject.AddComponent<BoxCollider2D>();
            portalCollider.isTrigger = true;
            portalCollider.size = new Vector2(1.2f, 3f);
            ExitPortal portal = portalObject.AddComponent<ExitPortal>();

            TextMesh status = CreateWorldText(
                "RoomStatus",
                "击败房间中的兽人",
                new Vector3(7.5f, 1.6f, 0f),
                0.10f,
                new Color32(255, 190, 94, 255));
            RoomController room = new GameObject("RoomController").AddComponent<RoomController>();
            room.Configure(configs.Room, blocker, exitRenderer, status);
            portal.Configure(room);

            GameObject orcObject = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.Orc);
            orcObject.name = "Orc_Prototype";
            orcObject.transform.position = new Vector3(5f, -2f, 0f);
            OrcController orc = orcObject.GetComponent<OrcController>();
            orc.Configure(configs.Enemy, player, room);

            CameraFollow2D follow = camera.gameObject.AddComponent<CameraFollow2D>();
            follow.Configure(player.transform, new Vector2(0f, -0.5f), new Vector2(3f, 1.5f));
            CreateRoomHud(camera, player);

            CreateWorldText(
                "Tutorial",
                "A/D 移动 · 空格 跳跃 · S+空格 下落\nJ 连击 · K 翻滚 · L 灰烬斩 · ESC 暂停",
                new Vector3(-8.5f, 2.8f, 0f),
                0.065f,
                new Color32(192, 218, 238, 255),
                TextAnchor.MiddleLeft);
        }

        private static Camera CreateCamera(Color background, bool pixelPerfect)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.625f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            if (pixelPerfect)
            {
                PixelPerfectCamera component = cameraObject.AddComponent<PixelPerfectCamera>();
                component.assetsPPU = 32;
                component.refResolutionX = 640;
                component.refResolutionY = 360;
                component.upscaleRT = true;
                component.pixelSnapping = true;
            }

            return camera;
        }

        private static void CreateRoomEnvironment()
        {
            SpriteRenderer background = new GameObject("Background").AddComponent<SpriteRenderer>();
            background.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(EnvironmentArt + "/Background_0.png");
            background.sortingOrder = -20;
            background.transform.position = new Vector3(0f, 0f, 5f);
            background.transform.localScale = new Vector3(2f, 2f, 1f);

            Sprite tile = LoadSprite(EnvironmentArt + "/Tiles.png", "Tile_01_01");
            for (int x = -13; x <= 13; x++)
            {
                SpriteRenderer renderer = new GameObject($"GroundTile_{x + 13:00}").AddComponent<SpriteRenderer>();
                renderer.sprite = tile;
                renderer.sortingOrder = -1;
                renderer.transform.position = new Vector3(x, -2.5f, 0f);
            }

            GameObject ground = new GameObject("Ground");
            ground.transform.position = new Vector3(0f, -2.5f, 0f);
            BoxCollider2D groundCollider = ground.AddComponent<BoxCollider2D>();
            groundCollider.size = new Vector2(27f, 1f);
            CreatePlatform("HighPlatform", new Vector3(-2.5f, -0.2f, 0f), 4, tile, false);
            CreatePlatform("OneWayPlatform", new Vector3(3f, 0.65f, 0f), 4, tile, true);
            CreateBoundary("LeftBoundary", new Vector3(-13.5f, 0f), new Vector2(1f, 10f));
            CreateBoundary("RightBoundary", new Vector3(13.5f, 0f), new Vector2(1f, 10f));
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
                SpriteRenderer renderer = new GameObject($"Tile_{index:00}").AddComponent<SpriteRenderer>();
                renderer.transform.SetParent(platform.transform, false);
                renderer.transform.localPosition = new Vector3(index - (width - 1) * 0.5f, 0f, 0f);
                renderer.sprite = tile;
                renderer.sortingOrder = 0;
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

        private static void CreateBoundary(string name, Vector2 position, Vector2 size)
        {
            GameObject boundary = new GameObject(name);
            boundary.transform.position = position;
            BoxCollider2D collider = boundary.AddComponent<BoxCollider2D>();
            collider.size = size;
        }

        private static void CreateRoomHud(Camera camera, PlayerController2D player)
        {
            Canvas canvas = CreateCanvas(camera, "RoomHud");
            Slider health = CreateSlider(canvas.transform, "Health", new Vector2(-430f, 300f), 300f);
            Text healthLabel = CreateText(
                canvas.transform,
                "HealthLabel",
                "生命",
                18,
                new Vector2(0.12f, 0.92f),
                new Vector2(300f, 36f),
                TextAnchor.MiddleLeft,
                Color.white);
            Text pause = CreateText(
                canvas.transform,
                "PauseOverlay",
                "游戏已暂停",
                42,
                new Vector2(0.5f, 0.5f),
                new Vector2(640f, 160f),
                TextAnchor.MiddleCenter,
                new Color32(244, 194, 96, 255));
            Text death = CreateText(
                canvas.transform,
                "DeathOverlay",
                "余烬已经熄灭",
                38,
                new Vector2(0.5f, 0.5f),
                new Vector2(700f, 180f),
                TextAnchor.MiddleCenter,
                new Color32(255, 110, 105, 255));
            PlayerHud hud = canvas.gameObject.AddComponent<PlayerHud>();
            hud.Configure(player, health, healthLabel, pause, death);
            pause.gameObject.SetActive(false);
            death.gameObject.SetActive(false);
        }

        private static Canvas CreateCanvas(Camera camera, string name)
        {
            GameObject canvasObject = new GameObject(name);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            canvas.pixelPerfect = true;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static Text CreateText(
            Transform parent,
            string name,
            string content,
            int size,
            Vector2 normalizedAnchor,
            Vector2 dimensions,
            TextAnchor alignment,
            Color color)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.text = content;
            text.font = BuiltinFont();
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            RectTransform rect = text.GetComponent<RectTransform>();
            rect.anchorMin = normalizedAnchor;
            rect.anchorMax = normalizedAnchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = dimensions;
            return text;
        }

        private static Button CreateButton(
            Transform parent,
            string name,
            string label,
            Font font,
            Vector2 anchoredPosition)
        {
            GameObject buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);
            Image image = buttonObject.AddComponent<Image>();
            image.sprite = LoadSprite(UiArt + "/MediavelFree.png", "UI_Button");
            image.type = Image.Type.Sliced;
            image.color = new Color32(150, 83, 62, 255);
            Button button = buttonObject.AddComponent<Button>();
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(280f, 64f);
            Text text = CreateText(
                buttonObject.transform,
                "Label",
                label,
                22,
                new Vector2(0.5f, 0.5f),
                rect.sizeDelta,
                TextAnchor.MiddleCenter,
                Color.white);
            text.font = font;
            return button;
        }

        private static Slider CreateSlider(Transform parent, string name, Vector2 position, float width)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            RectTransform rootRect = root.AddComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0.5f, 0.5f);
            rootRect.anchorMax = new Vector2(0.5f, 0.5f);
            rootRect.anchoredPosition = position;
            rootRect.sizeDelta = new Vector2(width, 24f);
            Image background = root.AddComponent<Image>();
            background.color = new Color32(42, 51, 67, 240);
            Slider slider = root.AddComponent<Slider>();

            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(root.transform, false);
            RectTransform areaRect = fillArea.AddComponent<RectTransform>();
            areaRect.anchorMin = Vector2.zero;
            areaRect.anchorMax = Vector2.one;
            areaRect.offsetMin = new Vector2(4f, 4f);
            areaRect.offsetMax = new Vector2(-4f, -4f);

            GameObject fillObject = new GameObject("Fill");
            fillObject.transform.SetParent(fillArea.transform, false);
            RectTransform fillRect = fillObject.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fill = fillObject.AddComponent<Image>();
            fill.color = new Color32(220, 88, 64, 255);
            slider.fillRect = fillRect;
            slider.targetGraphic = fill;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            return slider;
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
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }

        private static Sprite LoadSprite(string path, string name)
        {
            Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .FirstOrDefault(candidate => candidate.name == name);
            if (sprite == null)
            {
                throw new InvalidDataException($"Sprite '{name}' not found at {path}.");
            }

            return sprite;
        }

        private static Font BuiltinFont()
        {
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static void ConfigureBuildScenes()
        {
            string[] names = { "Bootstrap", "Title", "Loading", "Room_01_Entrance" };
            EditorBuildSettings.scenes = names
                .Select(name => new EditorBuildSettingsScene($"{SceneRoot}/{name}.unity", true))
                .ToArray();
            Log.Add("Updated build scenes: Bootstrap, Title, Loading, Room_01_Entrance.");
        }

        private static void WriteLog()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string logDirectory = Path.Combine(projectRoot, "Logs");
            Directory.CreateDirectory(logDirectory);
            File.WriteAllLines(Path.Combine(logDirectory, "FormalAssetPipeline.log"), Log);
        }

        private readonly struct FormalConfigs
        {
            public FormalConfigs(
                PlayerConfig player,
                AttackConfig attacks,
                SkillConfig skill,
                EnemyConfig enemy,
                BossConfig boss,
                RewardConfig rewards,
                RoomConfig room,
                GameBalanceConfig balance,
                ConfigCatalog catalog)
            {
                Player = player;
                Attacks = attacks;
                Skill = skill;
                Enemy = enemy;
                Boss = boss;
                Rewards = rewards;
                Room = room;
                Balance = balance;
                Catalog = catalog;
            }

            public PlayerConfig Player { get; }
            public AttackConfig Attacks { get; }
            public SkillConfig Skill { get; }
            public EnemyConfig Enemy { get; }
            public BossConfig Boss { get; }
            public RewardConfig Rewards { get; }
            public RoomConfig Room { get; }
            public GameBalanceConfig Balance { get; }
            public ConfigCatalog Catalog { get; }
        }

        private readonly struct FormalPrefabs
        {
            public FormalPrefabs(GameObject player, GameObject orc, GameObject boss)
            {
                Player = player;
                Orc = orc;
                Boss = boss;
            }

            public GameObject Player { get; }
            public GameObject Orc { get; }
            public GameObject Boss { get; }
        }
    }
}
