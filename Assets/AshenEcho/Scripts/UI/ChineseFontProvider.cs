using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace AshenEcho.UI
{
    public static class ChineseFontProvider
    {
        private static readonly string[] PreferredFonts =
        {
            "Microsoft YaHei UI",
            "Microsoft YaHei",
            "SimHei",
            "SimSun",
            "Arial Unicode MS"
        };

        private static Font runtimeFont;

        public static Font RuntimeFont
        {
            get
            {
                if (runtimeFont == null)
                {
                    string[] installed = Font.GetOSInstalledFontNames();
                    string[] available = PreferredFonts
                        .Where(candidate => installed.Any(font =>
                            string.Equals(font, candidate, StringComparison.OrdinalIgnoreCase)))
                        .ToArray();
                    runtimeFont = available.Length > 0
                        ? Font.CreateDynamicFontFromOSFont(available, 32)
                        : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    runtimeFont.RequestCharactersInTexture(
                        "灰烬回响开始游戏正在聚拢生命暂停继续余烬熄灭重新开始" +
                        "移动跳跃下落连击翻滚斩击败敌人出口开启房间封锁" +
                        "第一二波精英兽人士兵遗迹已清除选择一项赐福" +
                        "炽燃锋刃之心迅捷致命火花帷幕步攻击力最大冷却暴击率无敌时间",
                        32);
                }

                return runtimeFont;
            }
        }

        public static void ApplyToLoadedScenes()
        {
            Font font = RuntimeFont;
            foreach (Text text in UnityEngine.Object.FindObjectsOfType<Text>(true))
            {
                if (text.gameObject.scene.IsValid())
                {
                    text.font = font;
                }
            }

            foreach (TextMesh textMesh in UnityEngine.Object.FindObjectsOfType<TextMesh>(true))
            {
                if (!textMesh.gameObject.scene.IsValid())
                {
                    continue;
                }

                textMesh.font = font;
                MeshRenderer renderer = textMesh.GetComponent<MeshRenderer>();
                if (renderer != null)
                {
                    renderer.sharedMaterial = font.material;
                }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            if (UnityEngine.Object.FindObjectOfType<ChineseFontBootstrap>(true) != null)
            {
                return;
            }

            GameObject bootstrap = new GameObject("ChineseFontBootstrap");
            UnityEngine.Object.DontDestroyOnLoad(bootstrap);
            bootstrap.AddComponent<ChineseFontBootstrap>();
        }
    }
}
