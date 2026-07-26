using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AshenEcho.ArtCompatibility;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace AshenEcho.Editor
{
    /// <summary>
    /// Idempotent M1 compatibility-lab generator.
    /// Scope: Assets/AshenEcho plus Docs/Images screenshot output.
    /// </summary>
    public static class ArtCompatibilityBuilder
    {
        private const string Root = "Assets/AshenEcho";
        private const string ArtRoot = Root + "/Art/Compatibility";
        private const string GeneratedRoot = Root + "/ArtCompatibility/Generated";
        private const string AnimationRoot = GeneratedRoot + "/Animations";
        private const string ScenePath = Root + "/Scenes/ArtCompatibility.unity";
        private const float Ppu = 32f;
        private const float GroundY = -2.8f;

        private static readonly string PlayerIdle = ArtRoot + "/Player/Player_Idle.png";
        private static readonly string PlayerMove = ArtRoot + "/Player/Player_Run.png";
        private static readonly string PlayerAttack = ArtRoot + "/Player/Player_Attack.png";
        private static readonly string OrcIdle = ArtRoot + "/Enemies/Orc/Orc_Idle.png";
        private static readonly string OrcMove = ArtRoot + "/Enemies/Orc/Orc_Walk.png";
        private static readonly string OrcAttack = ArtRoot + "/Enemies/Orc/Orc_Attack01.png";
        private static readonly string SoldierIdle = ArtRoot + "/Enemies/Soldier/Soldier_Idle.png";
        private static readonly string SoldierMove = ArtRoot + "/Enemies/Soldier/Soldier_Walk.png";
        private static readonly string SoldierAttack = ArtRoot + "/Enemies/Soldier/Soldier_Attack01.png";
        private static readonly string BloodMonsterIdle =
            ArtRoot + "/Enemies/BloodMonster/BloodMonster_Idle.png";
        private static readonly string BloodMonsterMove =
            ArtRoot + "/Enemies/BloodMonster/BloodMonster_Walk.png";
        private static readonly string BloodMonsterAttack =
            ArtRoot + "/Enemies/BloodMonster/BloodMonster_Attack01.png";
        private static readonly string DemonIdle = ArtRoot + "/Enemies/Demon/Demon_Idle.png";
        private static readonly string DemonMove = ArtRoot + "/Enemies/Demon/Demon_Walk.png";
        private static readonly string DemonAttack = ArtRoot + "/Enemies/Demon/Demon_Attack01.png";
        private static readonly string BossSheet = ArtRoot + "/Boss/NightBorne.png";
        private static readonly string Background = ArtRoot + "/Environment/Background_0.png";
        private static readonly string Tiles = ArtRoot + "/Environment/Tiles.png";
        private static readonly string Brush = ArtRoot + "/Environment/brush.png";
        private static readonly string UiAtlas = ArtRoot + "/UI/MediavelFree.png";

        [MenuItem("Ashen Echo/Art Audit/Build Compatibility Scene")]
        public static void BuildScene()
        {
            EnsureFolders();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureImports();
            BuildAnimationAssets();
            CreateScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("[AshenEcho] M1 ArtCompatibility scene generated.");
        }

        [MenuItem("Ashen Echo/Art Audit/Build And Capture")]
        public static void BuildAndCapture()
        {
            BuildScene();
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera camera = UnityEngine.Object.FindObjectOfType<Camera>();
            if (camera == null)
            {
                throw new InvalidOperationException("ArtCompatibility camera was not generated.");
            }

            GameObject nativeGroup = FindRootObject(scene, "NativeScaleGroup");
            GameObject integerGroup = FindRootObject(scene, "IntegerScaleGroup");
            GameObject attackGroup = FindRootObject(scene, "AttackComparisonGroup");
            Text modeLabel = GameObject.Find("ModeLabel").GetComponent<Text>();

            SetGroupMode(nativeGroup, integerGroup, attackGroup, 0);
            modeLabel.text = "OVERVIEW — native scale, idle state";
            ArtCompatibilityController controller = UnityEngine.Object.FindObjectOfType<ArtCompatibilityController>();
            controller.ShowIdle();
            Capture(camera, "01-art-compatibility-overview.png");

            SetGroupMode(nativeGroup, integerGroup, attackGroup, 1);
            modeLabel.text =
                "SCALE CHECK — player 1x; enemy candidates 2x; boss at native 1x / integer 2x";
            Capture(camera, "02-player-enemy-scale.png");

            SetGroupMode(nativeGroup, integerGroup, attackGroup, 2);
            modeLabel.text = "ANIMATION CHECK — representative attack frames";
            Capture(camera, "03-animation-comparison.png");

            SetGroupMode(nativeGroup, integerGroup, attackGroup, 0);
            modeLabel.text = "OVERVIEW — native scale, idle state";
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("[AshenEcho] Genuine camera renders saved to Docs/Images.");
        }

        private static GameObject FindRootObject(Scene scene, string name)
        {
            GameObject result = scene.GetRootGameObjects()
                .FirstOrDefault(candidate => candidate.name == name);
            if (result == null)
            {
                throw new InvalidOperationException($"Scene root '{name}' was not generated.");
            }

            return result;
        }

        private static void EnsureFolders()
        {
            EnsureFolder(Root, "ArtCompatibility");
            EnsureFolder(Root + "/ArtCompatibility", "Generated");
            EnsureFolder(GeneratedRoot, "Animations");
            EnsureFolder(Root, "Scenes");
        }

        private static void EnsureFolder(string parent, string child)
        {
            string path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static void ConfigureImports()
        {
            ConfigureSheet(PlayerIdle, 120, 80, "Player_Idle", Repeat(10, 0f));
            ConfigureSheet(PlayerMove, 120, 80, "Player_Move",
                new[] { 0.0125f, 0f, 0f, 0.0125f, 0.0375f, 0.025f, 0f, 0f, 0.0125f, 0.0375f });
            ConfigureSheet(PlayerAttack, 120, 80, "Player_Attack", Repeat(4, 0f));

            ConfigureSheet(OrcIdle, 100, 100, "Orc_Idle", Repeat(6, 0.43f));
            ConfigureSheet(OrcMove, 100, 100, "Orc_Move",
                new[] { 0.43f, 0.44f, 0.43f, 0.43f, 0.43f, 0.43f, 0.42f, 0.43f });
            ConfigureSheet(OrcAttack, 100, 100, "Orc_Attack",
                new[] { 0.43f, 0.43f, 0.43f, 0.38f, 0.38f, 0.38f });

            ConfigureSheet(SoldierIdle, 100, 100, "Soldier_Idle", Repeat(6, 0.40f));
            ConfigureSheet(SoldierMove, 100, 100, "Soldier_Move", Repeat(8, 0.40f));
            ConfigureSheet(SoldierAttack, 100, 100, "Soldier_Attack", Repeat(6, 0.40f));

            ConfigureSheet(
                BloodMonsterIdle,
                100,
                100,
                "BloodMonster_Idle",
                new[] { 0.43f, 0.43f, 0.42f, 0.42f, 0.42f, 0.42f });
            ConfigureSheet(
                BloodMonsterMove,
                100,
                100,
                "BloodMonster_Move",
                new[] { 0.43f, 0.44f, 0.43f, 0.43f, 0.43f, 0.43f, 0.42f, 0.42f });
            ConfigureSheet(
                BloodMonsterAttack,
                100,
                100,
                "BloodMonster_Attack",
                new[] { 0.43f, 0.43f, 0.43f, 0.43f, 0.43f, 0.42f, 0.42f, 0.42f });

            ConfigureSheet(
                DemonIdle,
                100,
                100,
                "Demon_Idle",
                new[] { 0.41f, 0.41f, 0.42f, 0.42f, 0.42f, 0.42f });
            ConfigureSheet(
                DemonMove,
                100,
                100,
                "Demon_Move",
                new[] { 0.41f, 0.43f, 0.42f, 0.40f, 0.41f, 0.42f, 0.41f, 0.40f });
            ConfigureSheet(
                DemonAttack,
                100,
                100,
                "Demon_Attack",
                new[] { 0.41f, 0.40f, 0.40f, 0.40f, 0.43f, 0.43f, 0.43f });
            ConfigureBossSheet();

            ConfigureSingle(Background, new Vector2(0.5f, 0.5f));
            ConfigureSingle(Brush, new Vector2(0.5f, 0.5f));
            ConfigureTiles();
            ConfigureUiAtlas();
        }

        private static float[] Repeat(int count, float value)
        {
            return Enumerable.Repeat(value, count).ToArray();
        }

        private static void ConfigureSheet(
            string path,
            int frameWidth,
            int frameHeight,
            string prefix,
            IReadOnlyList<float> pivotY)
        {
            TextureImporter importer = GetTextureImporter(path);
            ConfigurePixelTexture(importer);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Ppu;

            SpriteMetaData[] sprites = new SpriteMetaData[pivotY.Count];
            for (int index = 0; index < sprites.Length; index++)
            {
                sprites[index] = new SpriteMetaData
                {
                    name = $"{prefix}_{index:00}",
                    rect = new Rect(index * frameWidth, 0, frameWidth, frameHeight),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot = new Vector2(0.5f, pivotY[index]),
                    border = Vector4.zero
                };
            }

#pragma warning disable 0618
            importer.spritesheet = sprites;
#pragma warning restore 0618
            importer.SaveAndReimport();
        }

        private static void ConfigureBossSheet()
        {
            TextureImporter importer = GetTextureImporter(BossSheet);
            ConfigurePixelTexture(importer);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Ppu;

            List<SpriteMetaData> sprites = new List<SpriteMetaData>();
            AddBossRow(sprites, "Boss_Idle", 0, Repeat(9, 0.20f));
            AddBossRow(
                sprites,
                "Boss_Move",
                1,
                new[] { 0.2125f, 0.2125f, 0.20f, 0.2125f, 0.20f, 0.225f });
            AddBossRow(
                sprites,
                "Boss_Attack",
                2,
                new[]
                {
                    0.20f, 0.20f, 0.20f, 0.20f, 0.20f, 0.20f,
                    0.20f, 0.20f, 0.20f, 0.125f, 0.1625f, 0.20f
                });
            AddBossRow(sprites, "Boss_Hurt", 3, Repeat(5, 0.20f));
            AddBossRow(sprites, "Boss_Death", 4, Repeat(23, 0.20f));

#pragma warning disable 0618
            importer.spritesheet = sprites.ToArray();
#pragma warning restore 0618
            importer.SaveAndReimport();
        }

        private static void AddBossRow(
            ICollection<SpriteMetaData> sprites,
            string prefix,
            int rowFromTop,
            IReadOnlyList<float> pivotY)
        {
            const int cellSize = 80;
            const int textureHeight = 400;
            for (int index = 0; index < pivotY.Count; index++)
            {
                sprites.Add(new SpriteMetaData
                {
                    name = $"{prefix}_{index:00}",
                    rect = new Rect(
                        index * cellSize,
                        textureHeight - ((rowFromTop + 1) * cellSize),
                        cellSize,
                        cellSize),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot = new Vector2(0.5f, pivotY[index]),
                    border = Vector4.zero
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
            TextureImporter importer = GetTextureImporter(Tiles);
            ConfigurePixelTexture(importer);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Ppu;

            const int columns = 11;
            const int rows = 12;
            SpriteMetaData[] sprites = new SpriteMetaData[columns * rows];
            int index = 0;
            for (int rowFromTop = 0; rowFromTop < rows; rowFromTop++)
            {
                for (int column = 0; column < columns; column++)
                {
                    sprites[index++] = new SpriteMetaData
                    {
                        name = $"Tiles_r{rowFromTop:00}_c{column:00}",
                        rect = new Rect(column * 32, (rows - rowFromTop - 1) * 32, 32, 32),
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f),
                        border = Vector4.zero
                    };
                }
            }

#pragma warning disable 0618
            importer.spritesheet = sprites;
#pragma warning restore 0618
            importer.SaveAndReimport();
        }

        private static void ConfigureUiAtlas()
        {
            TextureImporter importer = GetTextureImporter(UiAtlas);
            ConfigurePixelTexture(importer);
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Ppu;

            SpriteMetaData[] sprites =
            {
                new SpriteMetaData
                {
                    name = "UI_HealthBar",
                    rect = TopLeftRect(2, 98, 61, 12, 128),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                },
                new SpriteMetaData
                {
                    name = "UI_Button",
                    rect = TopLeftRect(224, 34, 32, 29, 128),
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

        private static Rect TopLeftRect(int x, int y, int width, int height, int textureHeight)
        {
            return new Rect(x, textureHeight - y - height, width, height);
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

        private static void BuildAnimationAssets()
        {
            BuildCharacterAnimationSet(
                "Player",
                PlayerIdle,
                PlayerMove,
                PlayerAttack,
                "Player_Idle",
                "Player_Move",
                "Player_Attack");
            BuildCharacterAnimationSet(
                "Orc",
                OrcIdle,
                OrcMove,
                OrcAttack,
                "Orc_Idle",
                "Orc_Move",
                "Orc_Attack");
            BuildCharacterAnimationSet(
                "Soldier",
                SoldierIdle,
                SoldierMove,
                SoldierAttack,
                "Soldier_Idle",
                "Soldier_Move",
                "Soldier_Attack");
            BuildCharacterAnimationSet(
                "BloodMonster",
                BloodMonsterIdle,
                BloodMonsterMove,
                BloodMonsterAttack,
                "BloodMonster_Idle",
                "BloodMonster_Move",
                "BloodMonster_Attack");
            BuildCharacterAnimationSet(
                "Demon",
                DemonIdle,
                DemonMove,
                DemonAttack,
                "Demon_Idle",
                "Demon_Move",
                "Demon_Attack");
            BuildBossAnimationSet();
        }

        private static void BuildCharacterAnimationSet(
            string character,
            string idleSheet,
            string moveSheet,
            string attackSheet,
            string idlePrefix,
            string movePrefix,
            string attackPrefix)
        {
            AnimationClip idle = CreateOrUpdateClip(
                AnimationRoot + $"/{character}_Idle.anim",
                LoadSprites(idleSheet, idlePrefix),
                10f);
            AnimationClip move = CreateOrUpdateClip(
                AnimationRoot + $"/{character}_Move.anim",
                LoadSprites(moveSheet, movePrefix),
                10f);
            AnimationClip attack = CreateOrUpdateClip(
                AnimationRoot + $"/{character}_Attack.anim",
                LoadSprites(attackSheet, attackPrefix),
                12f,
                false);

            string controllerPath = AnimationRoot + $"/{character}.controller";
            AssetDatabase.DeleteAsset(controllerPath);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            AnimatorState idleState = stateMachine.AddState("Idle");
            idleState.motion = idle;
            stateMachine.defaultState = idleState;
            stateMachine.AddState("Move").motion = move;
            stateMachine.AddState("Attack").motion = attack;
        }

        private static void BuildBossAnimationSet()
        {
            AnimationClip idle = CreateOrUpdateClip(
                AnimationRoot + "/Boss_Idle.anim",
                LoadSprites(BossSheet, "Boss_Idle"),
                10f);
            AnimationClip move = CreateOrUpdateClip(
                AnimationRoot + "/Boss_Move.anim",
                LoadSprites(BossSheet, "Boss_Move"),
                10f);
            AnimationClip attack = CreateOrUpdateClip(
                AnimationRoot + "/Boss_Attack.anim",
                LoadSprites(BossSheet, "Boss_Attack"),
                12f,
                false);
            AnimationClip hurt = CreateOrUpdateClip(
                AnimationRoot + "/Boss_Hurt.anim",
                LoadSprites(BossSheet, "Boss_Hurt"),
                10f,
                false);
            AnimationClip death = CreateOrUpdateClip(
                AnimationRoot + "/Boss_Death.anim",
                LoadSprites(BossSheet, "Boss_Death"),
                12f,
                false);

            string controllerPath = AnimationRoot + "/Boss.controller";
            AssetDatabase.DeleteAsset(controllerPath);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            AnimatorState idleState = stateMachine.AddState("Idle");
            idleState.motion = idle;
            stateMachine.defaultState = idleState;
            stateMachine.AddState("Move").motion = move;
            stateMachine.AddState("Attack").motion = attack;
            stateMachine.AddState("Hurt").motion = hurt;
            stateMachine.AddState("Death").motion = death;
        }

        private static Sprite[] LoadSprites(string path, string prefix)
        {
            return AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .Where(sprite => sprite.name.StartsWith(prefix, StringComparison.Ordinal))
                .OrderBy(sprite => sprite.name, StringComparer.Ordinal)
                .ToArray();
        }

        private static AnimationClip CreateOrUpdateClip(
            string path,
            Sprite[] sprites,
            float frameRate,
            bool loop = true)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, path);
            }

            clip.ClearCurves();
            clip.frameRate = frameRate;
            EditorCurveBinding binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = string.Empty,
                propertyName = "m_Sprite"
            };
            ObjectReferenceKeyframe[] frames = new ObjectReferenceKeyframe[sprites.Length];
            for (int index = 0; index < sprites.Length; index++)
            {
                frames[index] = new ObjectReferenceKeyframe
                {
                    time = index / frameRate,
                    value = sprites[index]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(clip, binding, frames);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static void CreateScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Camera camera = CreateCamera();
            CreateEnvironment();

            GameObject nativeGroup = new GameObject("NativeScaleGroup");
            Animator playerAnimator = CreateActor(
                nativeGroup.transform,
                "Player_Native1x",
                new Vector3(-8f, GroundY, 0f),
                1,
                PlayerIdle,
                "Player_Idle_00",
                AnimationRoot + "/Player.controller",
                "PLAYER 1x | 38 px");
            Animator orcAnimator = CreateActor(
                nativeGroup.transform,
                "Orc_Native1x",
                new Vector3(-5f, GroundY, 0f),
                1,
                OrcIdle,
                "Orc_Idle_00",
                AnimationRoot + "/Orc.controller",
                "ORC 1x | 15–16 px");
            Animator soldierAnimator = CreateActor(
                nativeGroup.transform,
                "Soldier_Native1x",
                new Vector3(-2f, GroundY, 0f),
                1,
                SoldierIdle,
                "Soldier_Idle_00",
                AnimationRoot + "/Soldier.controller",
                "SOLDIER 1x | 21–22 px");
            Animator bloodMonsterAnimator = CreateActor(
                nativeGroup.transform,
                "BloodMonster_Native1x",
                new Vector3(1f, GroundY, 0f),
                1,
                BloodMonsterIdle,
                "BloodMonster_Idle_00",
                AnimationRoot + "/BloodMonster.controller",
                "BLOOD 1x | 15–16 px");
            Animator demonAnimator = CreateActor(
                nativeGroup.transform,
                "Demon_Native1x",
                new Vector3(4f, GroundY, 0f),
                1,
                DemonIdle,
                "Demon_Idle_00",
                AnimationRoot + "/Demon.controller",
                "DEMON 1x | 19–20 px");
            Animator bossAnimator = CreateActor(
                nativeGroup.transform,
                "Boss_Native1x",
                new Vector3(7f, GroundY, 0f),
                1,
                BossSheet,
                "Boss_Idle_00",
                AnimationRoot + "/Boss.controller",
                "BOSS 1x | 27–30 px");

            GameObject integerGroup = new GameObject("IntegerScaleGroup");
            CreateStaticActor(
                integerGroup.transform,
                "Player_1x",
                new Vector3(-7.5f, GroundY, 0f),
                PlayerIdle,
                "Player_Idle_00",
                1,
                "PLAYER 1x");
            CreateStaticActor(
                integerGroup.transform,
                "Orc_2x",
                new Vector3(-5f, GroundY, 0f),
                OrcIdle,
                "Orc_Idle_00",
                2,
                "ORC 2x");
            CreateStaticActor(
                integerGroup.transform,
                "Soldier_2x",
                new Vector3(-2.5f, GroundY, 0f),
                SoldierIdle,
                "Soldier_Idle_00",
                2,
                "SOLDIER 2x");
            CreateStaticActor(
                integerGroup.transform,
                "BloodMonster_2x",
                new Vector3(0f, GroundY, 0f),
                BloodMonsterIdle,
                "BloodMonster_Idle_00",
                2,
                "BLOOD 2x");
            CreateStaticActor(
                integerGroup.transform,
                "Demon_2x",
                new Vector3(2.5f, GroundY, 0f),
                DemonIdle,
                "Demon_Idle_00",
                2,
                "DEMON 2x");
            CreateStaticActor(
                integerGroup.transform,
                "Boss_1x",
                new Vector3(5.5f, GroundY, 0f),
                BossSheet,
                "Boss_Idle_00",
                1,
                "BOSS 1x");
            CreateStaticActor(
                integerGroup.transform,
                "Boss_2x",
                new Vector3(8f, GroundY, 0f),
                BossSheet,
                "Boss_Idle_00",
                2,
                "BOSS 2x (integer)");

            GameObject attackGroup = new GameObject("AttackComparisonGroup");
            CreateStaticActor(
                attackGroup.transform,
                "Player_AttackSample",
                new Vector3(-8f, GroundY, 0f),
                PlayerAttack,
                "Player_Attack_01",
                1,
                "PLAYER attack frame 02");
            CreateStaticActor(
                attackGroup.transform,
                "Orc_AttackSample",
                new Vector3(-5f, GroundY, 0f),
                OrcAttack,
                "Orc_Attack_03",
                1,
                "ORC attack frame 04");
            CreateStaticActor(
                attackGroup.transform,
                "Soldier_AttackSample",
                new Vector3(-2f, GroundY, 0f),
                SoldierAttack,
                "Soldier_Attack_03",
                1,
                "SOLDIER attack frame 04");
            CreateStaticActor(
                attackGroup.transform,
                "BloodMonster_AttackSample",
                new Vector3(1f, GroundY, 0f),
                BloodMonsterAttack,
                "BloodMonster_Attack_05",
                1,
                "BLOOD attack frame 06");
            CreateStaticActor(
                attackGroup.transform,
                "Demon_AttackSample",
                new Vector3(4f, GroundY, 0f),
                DemonAttack,
                "Demon_Attack_05",
                1,
                "DEMON attack frame 06");
            CreateStaticActor(
                attackGroup.transform,
                "Boss_AttackSample",
                new Vector3(7f, GroundY, 0f),
                BossSheet,
                "Boss_Attack_09",
                1,
                "BOSS attack frame 10");

            integerGroup.SetActive(false);
            attackGroup.SetActive(false);

            GameObject controllerObject = new GameObject("ArtCompatibilityController");
            ArtCompatibilityController controller = controllerObject.AddComponent<ArtCompatibilityController>();
            SerializedObject serializedController = new SerializedObject(controller);
            SerializedProperty animators = serializedController.FindProperty("animators");
            animators.arraySize = 6;
            animators.GetArrayElementAtIndex(0).objectReferenceValue = playerAnimator;
            animators.GetArrayElementAtIndex(1).objectReferenceValue = orcAnimator;
            animators.GetArrayElementAtIndex(2).objectReferenceValue = soldierAnimator;
            animators.GetArrayElementAtIndex(3).objectReferenceValue = bloodMonsterAnimator;
            animators.GetArrayElementAtIndex(4).objectReferenceValue = demonAnimator;
            animators.GetArrayElementAtIndex(5).objectReferenceValue = bossAnimator;
            serializedController.ApplyModifiedPropertiesWithoutUndo();

            CreateUi(camera, controller);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static Camera CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 5.625f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(9, 13, 25, 255);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;

            PixelPerfectCamera pixelPerfect = cameraObject.AddComponent<PixelPerfectCamera>();
            pixelPerfect.assetsPPU = 32;
            pixelPerfect.refResolutionX = 640;
            pixelPerfect.refResolutionY = 360;
            pixelPerfect.upscaleRT = true;
            pixelPerfect.pixelSnapping = true;
            pixelPerfect.cropFrameX = false;
            pixelPerfect.cropFrameY = false;
            pixelPerfect.stretchFill = false;
            return camera;
        }

        private static void CreateEnvironment()
        {
            SpriteRenderer background = new GameObject("Background").AddComponent<SpriteRenderer>();
            background.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Background);
            background.sortingOrder = -20;
            background.transform.position = new Vector3(0f, 0f, 4f);

            Sprite platformTile = LoadSpriteByName(Tiles, "Tiles_r01_c01");
            for (int x = -10; x <= 10; x++)
            {
                SpriteRenderer tile = new GameObject($"Platform_{x + 10:00}").AddComponent<SpriteRenderer>();
                tile.sprite = platformTile;
                tile.sortingOrder = -2;
                tile.transform.position = new Vector3(x, GroundY - 0.5f, 0f);
            }

            GameObject collisionReference = new GameObject("CollisionReference");
            collisionReference.transform.position = new Vector3(0f, GroundY - 0.5f, 0f);
            BoxCollider2D platformCollider = collisionReference.AddComponent<BoxCollider2D>();
            platformCollider.size = new Vector2(20f, 1f);

            CreateLine(
                "CollisionReferenceLine",
                new Vector3(-10f, GroundY, -0.05f),
                new Vector3(10f, GroundY, -0.05f),
                0.08f,
                new Color32(255, 83, 178, 255),
                11);
            CreateLine(
                "UnifiedFootLine",
                new Vector3(-10f, GroundY, -0.1f),
                new Vector3(10f, GroundY, -0.1f),
                0.025f,
                new Color32(82, 222, 255, 255),
                12);

            for (int index = 0; index <= 4; index++)
            {
                float y = GroundY + index * 0.5f;
                CreateLine(
                    $"RulerTick_{index:00}",
                    new Vector3(-9.5f, y, -0.1f),
                    new Vector3(-9.15f, y, -0.1f),
                    0.025f,
                    new Color32(255, 197, 92, 255),
                    12);
            }

            CreateLine(
                "HeightRuler",
                new Vector3(-9.5f, GroundY, -0.1f),
                new Vector3(-9.5f, GroundY + 2f, -0.1f),
                0.025f,
                new Color32(255, 197, 92, 255),
                12);
            CreateWorldLabel(
                "HeightRulerLabel",
                "0.5-unit ticks",
                new Vector3(-8.9f, GroundY + 2.25f, -0.2f),
                new Color32(255, 210, 120, 255),
                TextAnchor.MiddleLeft);

            SpriteRenderer foreground = new GameObject("Foreground_Brush").AddComponent<SpriteRenderer>();
            foreground.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Brush);
            foreground.sortingOrder = 1;
            foreground.color = new Color(1f, 1f, 1f, 0.6f);
            foreground.transform.position = new Vector3(10f, -3.5f, -0.2f);
        }

        private static Animator CreateActor(
            Transform parent,
            string name,
            Vector3 position,
            int integerScale,
            string spritePath,
            string spriteName,
            string controllerPath,
            string label)
        {
            GameObject actor = new GameObject(name);
            actor.transform.SetParent(parent);
            actor.transform.position = position;
            actor.transform.localScale = Vector3.one * integerScale;
            SpriteRenderer renderer = actor.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSpriteByName(spritePath, spriteName);
            renderer.sortingOrder = 5;
            Animator animator = actor.AddComponent<Animator>();
            animator.runtimeAnimatorController =
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath);
            CreateWorldLabel(
                name + "_Label",
                label,
                position + new Vector3(0f, 2.1f, -0.2f),
                Color.white,
                TextAnchor.MiddleCenter,
                parent);
            return animator;
        }

        private static void CreateStaticActor(
            Transform parent,
            string name,
            Vector3 position,
            string spritePath,
            string spriteName,
            int integerScale,
            string label)
        {
            GameObject actor = new GameObject(name);
            actor.transform.SetParent(parent);
            actor.transform.position = position;
            actor.transform.localScale = Vector3.one * integerScale;
            SpriteRenderer renderer = actor.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSpriteByName(spritePath, spriteName);
            renderer.sortingOrder = 5;
            CreateWorldLabel(
                name + "_Label",
                label,
                position + new Vector3(0f, 2.1f, -0.2f),
                Color.white,
                TextAnchor.MiddleCenter,
                parent);
        }

        private static Sprite LoadSpriteByName(string path, string name)
        {
            Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .FirstOrDefault(candidate => candidate.name == name);
            if (sprite == null)
            {
                throw new InvalidOperationException($"Sprite '{name}' not found at {path}.");
            }

            return sprite;
        }

        private static void CreateLine(
            string name,
            Vector3 start,
            Vector3 end,
            float width,
            Color color,
            int sortingOrder)
        {
            GameObject lineObject = new GameObject(name);
            LineRenderer line = lineObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
            line.startWidth = width;
            line.endWidth = width;
            line.useWorldSpace = true;
            line.numCapVertices = 0;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = color;
            line.endColor = color;
            line.sortingOrder = sortingOrder;
        }

        private static void CreateWorldLabel(
            string name,
            string text,
            Vector3 position,
            Color color,
            TextAnchor anchor,
            Transform parent = null)
        {
            GameObject labelObject = new GameObject(name);
            if (parent != null)
            {
                labelObject.transform.SetParent(parent);
            }

            labelObject.transform.position = position;
            TextMesh textMesh = labelObject.AddComponent<TextMesh>();
            textMesh.text = text;
            textMesh.anchor = anchor;
            textMesh.alignment = TextAlignment.Center;
            textMesh.font = GetBuiltinFont();
            textMesh.fontSize = 48;
            textMesh.characterSize = 0.035f;
            textMesh.color = color;
            MeshRenderer renderer = labelObject.GetComponent<MeshRenderer>();
            renderer.sortingOrder = 20;
            renderer.sharedMaterial = textMesh.font.material;
        }

        private static Font GetBuiltinFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return font;
        }

        private static void CreateUi(Camera camera, ArtCompatibilityController controller)
        {
            GameObject canvasObject = new GameObject("AuditCanvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            canvas.pixelPerfect = true;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();

            Font font = GetBuiltinFont();
            CreateUiText(
                canvas.transform,
                "Title",
                "ASHEN ECHO — ART COMPATIBILITY GATE",
                new Vector2(24f, -20f),
                new Vector2(760f, 40f),
                28,
                TextAnchor.UpperLeft,
                new Color32(255, 211, 115, 255),
                font);
            CreateUiText(
                canvas.transform,
                "ModeLabel",
                "OVERVIEW — native scale, idle state",
                new Vector2(24f, -62f),
                new Vector2(760f, 34f),
                19,
                TextAnchor.UpperLeft,
                new Color32(202, 218, 240, 255),
                font);
            CreateUiText(
                canvas.transform,
                "Footer",
                "PPU 32  |  Point  |  Mipmaps off  |  Uncompressed  |  cyan = foot line  |  magenta = collider top",
                new Vector2(24f, 42f),
                new Vector2(900f, 30f),
                16,
                TextAnchor.LowerLeft,
                new Color32(196, 211, 231, 255),
                font,
                false);

            Sprite health = LoadSpriteByName(UiAtlas, "UI_HealthBar");
            GameObject healthObject = new GameObject("HealthBar");
            healthObject.transform.SetParent(canvas.transform, false);
            Image healthImage = healthObject.AddComponent<Image>();
            healthImage.sprite = health;
            healthImage.preserveAspect = true;
            RectTransform healthRect = healthObject.GetComponent<RectTransform>();
            healthRect.anchorMin = new Vector2(0f, 1f);
            healthRect.anchorMax = new Vector2(0f, 1f);
            healthRect.pivot = new Vector2(0f, 1f);
            healthRect.anchoredPosition = new Vector2(24f, -106f);
            healthRect.sizeDelta = new Vector2(280f, 36f);

            Sprite buttonSprite = LoadSpriteByName(UiAtlas, "UI_Button");
            CreateButton(canvas.transform, "IdleButton", "IDLE", new Vector2(-340f, -28f),
                buttonSprite, font, controller.ShowIdle);
            CreateButton(canvas.transform, "MoveButton", "MOVE", new Vector2(-220f, -28f),
                buttonSprite, font, controller.ShowMove);
            CreateButton(canvas.transform, "AttackButton", "ATTACK", new Vector2(-100f, -28f),
                buttonSprite, font, controller.ShowAttack);
        }

        private static Text CreateUiText(
            Transform parent,
            string name,
            string content,
            Vector2 anchoredPosition,
            Vector2 size,
            int fontSize,
            TextAnchor alignment,
            Color color,
            Font font,
            bool anchorTop = true)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.text = content;
            text.font = font;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.raycastTarget = false;
            RectTransform rect = textObject.GetComponent<RectTransform>();
            if (anchorTop)
            {
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0f, 1f);
            }
            else
            {
                rect.anchorMin = new Vector2(0f, 0f);
                rect.anchorMax = new Vector2(0f, 0f);
                rect.pivot = new Vector2(0f, 0f);
            }

            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            return text;
        }

        private static void CreateButton(
            Transform parent,
            string name,
            string label,
            Vector2 anchoredPosition,
            Sprite sprite,
            Font font,
            UnityEngine.Events.UnityAction action)
        {
            GameObject buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);
            Image image = buttonObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            UnityEventTools.AddPersistentListener(button.onClick, action);

            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(108f, 42f);

            GameObject labelObject = new GameObject("Label");
            labelObject.transform.SetParent(buttonObject.transform, false);
            Text text = labelObject.AddComponent<Text>();
            text.text = label;
            text.font = font;
            text.fontSize = 17;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            RectTransform textRect = labelObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
        }

        private static void SetGroupMode(
            GameObject nativeGroup,
            GameObject integerGroup,
            GameObject attackGroup,
            int mode)
        {
            nativeGroup.SetActive(mode == 0);
            integerGroup.SetActive(mode == 1);
            attackGroup.SetActive(mode == 2);
            Canvas.ForceUpdateCanvases();
        }

        private static void Capture(Camera camera, string fileName)
        {
            const int width = 1280;
            const int height = 720;
            RenderTexture renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Point,
                antiAliasing = 1
            };
            Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture previousTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = renderTexture;
                RenderTexture.active = renderTexture;
                camera.Render();
                screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                screenshot.Apply();

                string projectRoot = Directory.GetParent(Application.dataPath).FullName;
                string outputDirectory = Path.Combine(projectRoot, "Docs", "Images");
                Directory.CreateDirectory(outputDirectory);
                File.WriteAllBytes(Path.Combine(outputDirectory, fileName), screenshot.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                renderTexture.Release();
                UnityEngine.Object.DestroyImmediate(renderTexture);
                UnityEngine.Object.DestroyImmediate(screenshot);
            }
        }
    }
}
