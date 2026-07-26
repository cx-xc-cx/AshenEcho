from __future__ import annotations

import os
from pathlib import Path

from reportlab.graphics.shapes import Drawing, Line, Polygon, Rect, String
from reportlab.lib import colors
from reportlab.lib.colors import HexColor
from reportlab.lib.enums import TA_CENTER, TA_LEFT
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle, getSampleStyleSheet
from reportlab.lib.units import mm
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.cidfonts import UnicodeCIDFont
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import (
    HRFlowable,
    Image,
    KeepTogether,
    LongTable,
    PageBreak,
    Paragraph,
    SimpleDocTemplate,
    Spacer,
    Table,
    TableStyle,
)
from reportlab.platypus.tableofcontents import TableOfContents
from reportlab.lib.utils import ImageReader


PROJECT_ROOT = Path(__file__).resolve().parents[2]
DOCS_ROOT = PROJECT_ROOT / "Docs"
IMAGES_ROOT = DOCS_ROOT / "Images"
OUTPUT_PATH = DOCS_ROOT / "Ashen_Echo_Technical_Guide.pdf"

PAGE_WIDTH, PAGE_HEIGHT = A4
MARGIN_X = 18 * mm
MARGIN_TOP = 18 * mm
MARGIN_BOTTOM = 17 * mm

INK = HexColor("#172033")
MUTED = HexColor("#566176")
GOLD = HexColor("#C9943A")
CORAL = HexColor("#C85A4A")
TEAL = HexColor("#2A8C82")
PAPER = HexColor("#F5F3ED")
PANEL = HexColor("#E9E6DD")
DARK = HexColor("#0B1020")
WHITE = HexColor("#FAFAF7")
LINE = HexColor("#C9C5BB")


_noto_path = Path(os.environ.get("WINDIR", r"C:\Windows")) / "Fonts" / "NotoSansSC-VF.ttf"
if _noto_path.exists():
    pdfmetrics.registerFont(TTFont("NotoSansSC", str(_noto_path)))
    FONT_CJK = "NotoSansSC"
else:
    pdfmetrics.registerFont(UnicodeCIDFont("STSong-Light"))
    FONT_CJK = "STSong-Light"


class TechnicalGuideDoc(SimpleDocTemplate):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, **kwargs)
        self._bookmark_index = 0

    def afterFlowable(self, flowable):
        if not isinstance(flowable, Paragraph):
            return
        style_name = flowable.style.name
        if style_name not in {"Chapter", "Section"}:
            return
        level = 0 if style_name == "Chapter" else 1
        text = flowable.getPlainText()
        self._bookmark_index += 1
        key = f"heading-{self._bookmark_index}"
        self.canv.bookmarkPage(key)
        self.canv.addOutlineEntry(text, key, level=level, closed=False)
        self.notify("TOCEntry", (level, text, self.page))


def make_styles():
    sample = getSampleStyleSheet()
    return {
        "cover_kicker": ParagraphStyle(
            "CoverKicker",
            parent=sample["Normal"],
            fontName=FONT_CJK,
            fontSize=12,
            leading=16,
            textColor=GOLD,
            alignment=TA_CENTER,
            spaceAfter=7 * mm,
        ),
        "cover_title": ParagraphStyle(
            "CoverTitle",
            parent=sample["Title"],
            fontName=FONT_CJK,
            fontSize=34,
            leading=43,
            textColor=WHITE,
            alignment=TA_CENTER,
            spaceAfter=4 * mm,
        ),
        "cover_subtitle": ParagraphStyle(
            "CoverSubtitle",
            parent=sample["Normal"],
            fontName=FONT_CJK,
            fontSize=14,
            leading=21,
            textColor=HexColor("#CCD2E0"),
            alignment=TA_CENTER,
            spaceAfter=9 * mm,
        ),
        "chapter": ParagraphStyle(
            "Chapter",
            parent=sample["Heading1"],
            fontName=FONT_CJK,
            fontSize=22,
            leading=29,
            textColor=INK,
            spaceBefore=3 * mm,
            spaceAfter=5 * mm,
            keepWithNext=True,
        ),
        "section": ParagraphStyle(
            "Section",
            parent=sample["Heading2"],
            fontName=FONT_CJK,
            fontSize=14,
            leading=20,
            textColor=TEAL,
            spaceBefore=5 * mm,
            spaceAfter=2.5 * mm,
            keepWithNext=True,
        ),
        "body": ParagraphStyle(
            "Body",
            parent=sample["BodyText"],
            fontName=FONT_CJK,
            fontSize=9.5,
            leading=15.2,
            textColor=INK,
            alignment=TA_LEFT,
            spaceAfter=2.5 * mm,
        ),
        "small": ParagraphStyle(
            "Small",
            parent=sample["BodyText"],
            fontName=FONT_CJK,
            fontSize=8.2,
            leading=12.5,
            textColor=MUTED,
            spaceAfter=1.5 * mm,
        ),
        "bullet": ParagraphStyle(
            "Bullet",
            parent=sample["BodyText"],
            fontName=FONT_CJK,
            fontSize=9.2,
            leading=14.5,
            textColor=INK,
            leftIndent=5 * mm,
            firstLineIndent=-3.5 * mm,
            bulletIndent=0,
            spaceAfter=1.3 * mm,
        ),
        "caption": ParagraphStyle(
            "Caption",
            parent=sample["BodyText"],
            fontName=FONT_CJK,
            fontSize=8.2,
            leading=12,
            textColor=MUTED,
            alignment=TA_CENTER,
            spaceBefore=1.8 * mm,
            spaceAfter=4 * mm,
        ),
        "toc_title": ParagraphStyle(
            "TocTitle",
            parent=sample["Heading1"],
            fontName=FONT_CJK,
            fontSize=24,
            leading=30,
            textColor=INK,
            spaceAfter=8 * mm,
        ),
        "callout": ParagraphStyle(
            "Callout",
            parent=sample["BodyText"],
            fontName=FONT_CJK,
            fontSize=9.2,
            leading=15,
            textColor=INK,
        ),
        "table": ParagraphStyle(
            "TableText",
            parent=sample["BodyText"],
            fontName=FONT_CJK,
            fontSize=7.8,
            leading=11,
            textColor=INK,
        ),
        "table_head": ParagraphStyle(
            "TableHead",
            parent=sample["BodyText"],
            fontName=FONT_CJK,
            fontSize=8,
            leading=11,
            textColor=WHITE,
        ),
    }


STYLES = make_styles()


def cover_page(canvas, doc):
    canvas.saveState()
    canvas.setFillColor(DARK)
    canvas.rect(0, 0, PAGE_WIDTH, PAGE_HEIGHT, stroke=0, fill=1)
    canvas.setFillColor(GOLD)
    canvas.rect(0, PAGE_HEIGHT - 7 * mm, PAGE_WIDTH, 7 * mm, stroke=0, fill=1)
    canvas.setFillColor(CORAL)
    canvas.rect(0, 0, PAGE_WIDTH, 3 * mm, stroke=0, fill=1)
    canvas.setTitle("Ashen Echo Technical Guide")
    canvas.setAuthor("Ashen Echo Project")
    canvas.setSubject("Unity portfolio engineering, art pipeline, data configuration, YooAsset and QA")
    canvas.restoreState()


def later_page(canvas, doc):
    canvas.saveState()
    canvas.setFillColor(PAPER)
    canvas.rect(0, 0, PAGE_WIDTH, PAGE_HEIGHT, stroke=0, fill=1)
    canvas.setStrokeColor(LINE)
    canvas.setLineWidth(0.5)
    canvas.line(MARGIN_X, PAGE_HEIGHT - 12 * mm, PAGE_WIDTH - MARGIN_X, PAGE_HEIGHT - 12 * mm)
    canvas.line(MARGIN_X, 12 * mm, PAGE_WIDTH - MARGIN_X, 12 * mm)
    canvas.setFont(FONT_CJK, 7.5)
    canvas.setFillColor(MUTED)
    canvas.drawString(MARGIN_X, PAGE_HEIGHT - 9 * mm, "灰烬回响 · 作品集技术手册")
    canvas.drawRightString(PAGE_WIDTH - MARGIN_X, 8 * mm, f"第 {doc.page} 页")
    canvas.restoreState()


def chapter(text):
    return Paragraph(text, STYLES["chapter"])


def section(text):
    return Paragraph(text, STYLES["section"])


def para(text, style="body"):
    return Paragraph(text, STYLES[style])


def bullet(text):
    return Paragraph(f"• {text}", STYLES["bullet"])


def callout(title, text, accent=TEAL):
    body = Paragraph(f"{title}<br/>{text}", STYLES["callout"])
    table = Table([[body]], colWidths=[PAGE_WIDTH - 2 * MARGIN_X])
    table.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, -1), HexColor("#ECEBE5")),
                ("BOX", (0, 0), (-1, -1), 0.7, accent),
                ("LINEBEFORE", (0, 0), (0, -1), 4, accent),
                ("LEFTPADDING", (0, 0), (-1, -1), 11),
                ("RIGHTPADDING", (0, 0), (-1, -1), 9),
                ("TOPPADDING", (0, 0), (-1, -1), 8),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 8),
            ]
        )
    )
    return table


def data_table(headers, rows, widths):
    data = [[Paragraph(value, STYLES["table_head"]) for value in headers]]
    for row in rows:
        data.append([Paragraph(str(value), STYLES["table"]) for value in row])
    table = LongTable(data, colWidths=widths, repeatRows=1, hAlign="LEFT")
    table.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), INK),
                ("ROWBACKGROUNDS", (0, 1), (-1, -1), [WHITE, HexColor("#EEECE6")]),
                ("GRID", (0, 0), (-1, -1), 0.4, LINE),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
                ("LEFTPADDING", (0, 0), (-1, -1), 5),
                ("RIGHTPADDING", (0, 0), (-1, -1), 5),
                ("TOPPADDING", (0, 0), (-1, -1), 5),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 5),
            ]
        )
    )
    return table


def figure(filename, number, caption, max_height=102 * mm):
    path = IMAGES_ROOT / filename
    if not path.exists():
        raise FileNotFoundError(path)
    width, height = ImageReader(str(path)).getSize()
    max_width = PAGE_WIDTH - 2 * MARGIN_X
    scale = min(max_width / width, max_height / height)
    img = Image(str(path), width=width * scale, height=height * scale)
    img.hAlign = "CENTER"
    return KeepTogether(
        [
            img,
            Paragraph(f"图 {number}　{caption}", STYLES["caption"]),
        ]
    )


def _arrow(drawing, x1, y1, x2, y2, color=INK):
    drawing.add(Line(x1, y1, x2, y2, strokeColor=color, strokeWidth=1.3))
    if abs(x2 - x1) >= abs(y2 - y1):
        direction = 1 if x2 >= x1 else -1
        drawing.add(
            Polygon(
                [x2, y2, x2 - 5 * direction, y2 + 3, x2 - 5 * direction, y2 - 3],
                fillColor=color,
                strokeColor=color,
            )
        )
    else:
        direction = 1 if y2 >= y1 else -1
        drawing.add(
            Polygon(
                [x2, y2, x2 - 3, y2 - 5 * direction, x2 + 3, y2 - 5 * direction],
                fillColor=color,
                strokeColor=color,
            )
        )


def _box(drawing, x, y, w, h, label, fill, text_color=WHITE, size=8):
    drawing.add(Rect(x, y, w, h, rx=3, ry=3, fillColor=fill, strokeColor=colors.white, strokeWidth=0.7))
    drawing.add(
        String(
            x + w / 2,
            y + h / 2 - size / 3,
            label,
            fontName="Helvetica-Bold",
            fontSize=size,
            fillColor=text_color,
            textAnchor="middle",
        )
    )


def architecture_diagram():
    d = Drawing(500, 250)
    _box(d, 15, 105, 70, 40, "Core", INK)
    _box(d, 110, 185, 85, 40, "Config", TEAL)
    _box(d, 110, 105, 85, 40, "Infrastructure", CORAL, size=7)
    _box(d, 225, 105, 85, 40, "Gameplay", GOLD)
    _box(d, 340, 105, 70, 40, "UI", HexColor("#5D4A85"))
    _box(d, 340, 185, 70, 40, "Editor", HexColor("#596575"))
    _box(d, 430, 105, 60, 40, "Tests", HexColor("#347260"))
    _box(d, 110, 25, 85, 32, "YooAsset", HexColor("#384D66"))
    _box(d, 225, 25, 85, 32, "DOTween", HexColor("#8D4D64"))
    _arrow(d, 110, 205, 85, 145)
    _arrow(d, 110, 125, 85, 125)
    _arrow(d, 195, 125, 225, 125)
    _arrow(d, 195, 205, 225, 145)
    _arrow(d, 310, 125, 340, 125)
    _arrow(d, 340, 205, 310, 145)
    _arrow(d, 410, 125, 430, 125)
    _arrow(d, 152, 57, 152, 105)
    _arrow(d, 267, 57, 267, 105)
    d.add(String(250, 238, "Directional assembly dependencies", fontName="Helvetica-Bold", fontSize=10, fillColor=INK, textAnchor="middle"))
    return d


def startup_diagram():
    d = Drawing(500, 230)
    labels = [
        ("Bootstrap", INK),
        ("Mode + Settings", TEAL),
        ("Init Package", CORAL),
        ("Version/Manifest", GOLD),
        ("Downloader", HexColor("#5D4A85")),
        ("ConfigCatalog", HexColor("#347260")),
        ("Load Scenes", HexColor("#384D66")),
        ("Release Handles", HexColor("#596575")),
    ]
    positions = [(15, 155), (135, 155), (255, 155), (375, 155), (375, 65), (255, 65), (135, 65), (15, 65)]
    for (label, color), (x, y) in zip(labels, positions):
        _box(d, x, y, 105, 42, label, color, size=7.3)
    for index in range(3):
        x1, y1 = positions[index]
        x2, y2 = positions[index + 1]
        _arrow(d, x1 + 105, y1 + 21, x2, y2 + 21)
    _arrow(d, 427, 155, 427, 107)
    for index in range(4, 7):
        x1, y1 = positions[index]
        x2, y2 = positions[index + 1]
        _arrow(d, x1, y1 + 21, x2 + 105, y2 + 21)
    d.add(String(250, 212, "Startup and resource ownership flow", fontName="Helvetica-Bold", fontSize=10, fillColor=INK, textAnchor="middle"))
    return d


def room_diagram():
    d = Drawing(500, 210)
    labels = [
        ("Title", 15, 125, INK),
        ("Room 01", 95, 125, TEAL),
        ("Room 02\nWave 1", 185, 125, CORAL),
        ("Room 02\nWave 2", 285, 125, GOLD),
        ("Reward", 385, 125, HexColor("#5D4A85")),
        ("Boss P1", 385, 45, HexColor("#384D66")),
        ("Boss P2", 255, 45, HexColor("#8D4D64")),
        ("Victory", 125, 45, HexColor("#347260")),
        ("Title", 15, 45, INK),
    ]
    for label, x, y, color in labels:
        _box(d, x, y, 75 if "Room" not in label else 85, 40, label.replace("\n", " / "), color, size=7)
    _arrow(d, 90, 145, 95, 145)
    _arrow(d, 180, 145, 185, 145)
    _arrow(d, 270, 145, 285, 145)
    _arrow(d, 370, 145, 385, 145)
    _arrow(d, 422, 125, 422, 85)
    _arrow(d, 385, 65, 330, 65)
    _arrow(d, 255, 65, 200, 65)
    _arrow(d, 125, 65, 90, 65)
    d.add(String(250, 188, "Three-room progression and idempotent run state", fontName="Helvetica-Bold", fontSize=10, fillColor=INK, textAnchor="middle"))
    return d


def diagram_figure(drawing, number, caption):
    drawing.hAlign = "CENTER"
    return KeepTogether([drawing, Paragraph(f"图 {number}　{caption}", STYLES["caption"])])


def add_standard_close(story, expected, issues, recovery):
    closing = [
        section("预期结果"),
        para(expected),
        section("常见问题"),
        para(issues),
        section("恢复方法"),
        para(recovery),
    ]
    story.append(KeepTogether(closing))


def build_story():
    story = []

    story.extend(
        [
            Spacer(1, 24 * mm),
            para("ASHEN ECHO · PORTFOLIO DELIVERY", "cover_kicker"),
            para("《灰烬回响》<br/>作品集技术手册", "cover_title"),
            para("甲方美术接入 · 数据驱动 · YooAsset 资源/配置热更新 · Unity QA", "cover_subtitle"),
            figure("13-m10-windows-release.png", 0, "Windows Release 本地资源配置加载", max_height=82 * mm),
            Spacer(1, 6 * mm),
            para("版本 1.0　2026-07-26<br/>Unity 2022.3.62f3c1", "cover_subtitle"),
            PageBreak(),
        ]
    )

    toc = TableOfContents()
    toc.levelStyles = [
        ParagraphStyle("TOC1", fontName=FONT_CJK, fontSize=10.5, leading=18, textColor=INK, leftIndent=0, firstLineIndent=0, spaceAfter=1.5 * mm),
        ParagraphStyle("TOC2", fontName=FONT_CJK, fontSize=8.8, leading=15, textColor=MUTED, leftIndent=7 * mm, firstLineIndent=0),
    ]
    story.extend(
        [
            Paragraph("目录", STYLES["toc_title"]),
            para("本 PDF 由项目内脚本从真实工程证据生成。图 1 至图 13 为真实截图；图 14 至图 16 明确标注为架构图。", "small"),
            Spacer(1, 3 * mm),
            toc,
            PageBreak(),
        ]
    )

    story.extend(
        [
            chapter("1　项目目标与最终结果"),
            section("目的"),
            para("《灰烬回响》是一个面向 Unity 客户端初级岗位的三关横版像素动作肉鸽垂直切片。重点是把甲方美术审计、可重复导入、玩法闭环、ScriptableObject 数据、YooAsset 更新、DOTween 表现、测试和 Windows 构建串成可复查的本地交付。"),
            section("前置条件"),
            bullet("Unity 2022.3.62f3c1 与完整项目目录。"),
            bullet("默认 Windows Release 使用 Offline 资源模式，不需要服务器。"),
            bullet("所有玩家可见文本为简体中文；原始交付目录保持只读。"),
            section("最终能力"),
            data_table(
                ["范围", "已完成内容", "验证"],
                [
                    ["三关", "入口教学、遗迹两波、月蚀祭坛 Boss", "真实运行截图与 PlayMode"],
                    ["玩家", "移动、跳跃、穿台、连击、翻滚、灰烬斩、受伤、死亡/重开", "EditMode + PlayMode"],
                    ["敌人", "Orc 原型、Soldier 精英原型、NightBorne 两阶段 Boss", "三种角色层级可运行"],
                    ["成长", "五类奖励、固定种子、不重复三选一", "奖励选择测试"],
                    ["交付", "83/83 EditMode、11/11 PlayMode、Windows Release", "0 警告、0 错误"],
                ],
                [28 * mm, 91 * mm, 55 * mm],
            ),
            Spacer(1, 4 * mm),
            figure("07-room02-reward-choice-runtime.png", 1, "第二关清场后的中文奖励三选一"),
            figure("09-room03-nightborne-combat.png", 2, "NightBorne 生命低于 50% 后进入第二阶段"),
            figure("09-room03-nightborne-victory.png", 3, "最终 Boss 击败后的中文胜利结算"),
        ]
    )
    add_standard_close(
        story,
        "从 Bootstrap、标题、三关到胜利/失败均可闭合；本局成长只存在于当前运行状态；新局会重置。",
        "只复制可执行文件会缺少 Data、MonoBleedingEdge 或 UnityPlayer.dll；Host 演示在服务器未启动时会失败。",
        "从完整 Windows 目录或 ZIP 运行。普通演示使用 Offline；只有热更新演示才显式传入 Host 参数。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("2　甲方美术接入与兼容性门槛"),
            section("目的"),
            para("在不修改原始交付的前提下建立许可、清单、哈希和视觉兼容性证据，先判断资源能否进入正式横版游戏，再投入完整制作。"),
            section("前置条件"),
            bullet("把源目录登记为 DELIVERY_ROOT，禁止移动、重命名、覆盖、重新压缩或上传。"),
            bullet("确认商用、修改、署名、作品集展示和公开再分发边界。"),
            bullet("确定目标 PPU、参考分辨率、透视方向和最小验收集合。"),
            section("逐步操作"),
            bullet("扫描格式、数量、尺寸、动作、空帧和系统元数据。"),
            bullet("计算 SHA256，建立逻辑源路径到项目路径的 CSV 映射。"),
            bullet("在同一 Game View 展示主角、候选敌人、场景和 UI。"),
            bullet("比较像素密度、身体高度、透视、脚底 Pivot、轮廓和动画抖动。"),
            bullet("输出最终可用、原型或阻塞结论，记录用户决策。"),
            figure("01-art-compatibility-overview.png", 4, "美术兼容性总览：角色、场景和 UI 同屏"),
            figure("02-player-enemy-scale.png", 5, "PPU 32 下主角与候选敌人的比例证据"),
            callout("实际结论", "NightBorne 是侧视角，并由用户批准以整数 3×作为最终 Boss。Orc、Soldier、Blood Monster 和 Demon 为正视或 3/4 透视，不能作为最终常规敌人；Orc/Soldier 仅用于技术原型。", accent=CORAL),
        ]
    )
    add_standard_close(
        story,
        "每个正式资源都有逻辑源路径、项目路径和哈希；源目录零修改；不兼容资源不会被缩放伪装成通过。",
        "目录名称可能与实际像素内容不一致；不规则 UI 不能网格盲切；许可允许使用不一定等于允许公开源文件。",
        "以哈希和实际画面为准。许可或透视不明确时停止最终美术声明，只保留明确标记的原型。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("3　Unity 自动导入管线"),
            section("目的"),
            para("使用 Unity Editor API 把批准的源副本转换为稳定的 Sprite 切片、AnimationClip、Animator Controller、Prefab、Tile 和固定场景；第二次运行不重复生成或覆盖人工配置。"),
            section("前置条件"),
            bullet("Builder 只允许修改 Assets/AshenEcho 和必要项目设置。"),
            bullet("Unity 生成 .meta 和 GUID；禁止猜测序列化 YAML。"),
            section("导入基线"),
            data_table(
                ["资源", "单元尺寸", "规则"],
                [
                    ["Player", "120×80", "PPU 32、Point、脚底 Pivot"],
                    ["Orc / Soldier", "100×100", "原型切片与动作可重复生成"],
                    ["NightBorne", "80×80", "55 有效帧，Prefab 整数 3×"],
                    ["Environment", "32×32 Tile", "Pixel Perfect 640×360"],
                    ["UI Atlas", "不规则", "只切测量过的 Rect"],
                ],
                [38 * mm, 36 * mm, 100 * mm],
            ),
            section("逐步操作"),
            bullet("复制正式副本并重新比对 SHA256。"),
            bullet("TextureImporter 设置 Sprite、PPU 32、Point、无 Mipmap、Uncompressed、Alpha、Clamp。"),
            bullet("按单元尺寸切片并过滤透明空格；NightBorne 保留 55 帧。"),
            bullet("创建动画曲线；Animator 只表达视觉，规则留在 Gameplay/Core。"),
            bullet("生成 Prefab、Tilemap 和固定 Scene，再运行 Builder 第二次检查幂等。"),
            figure("03-animation-comparison.png", 6, "主角与敌人动画的真实运行对比"),
            figure("04-first-room-runtime.png", 7, "第一关场景、平台、教学和 Orc 原型运行证据"),
        ]
    )
    add_standard_close(
        story,
        "像素边缘清晰、脚底稳定，生产资产集中在 Assets/AshenEcho，Builder 重跑保留配置、Controller、Prefab 和 Scene。",
        "常见问题是 Filter/Mipmap 错误、非整数缩放、Pivot 抖动、透明空帧和脚本文件名不匹配。",
        "修正导入规则后由 Unity API 重建项目副本；禁止修改原始交付、手工替换 GUID 或直接拼 Scene YAML。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("4　工程架构与运行流程"),
            section("目的"),
            para("让 Core、Config、Infrastructure、Gameplay、UI、Editor 和 Tests 形成单向依赖；把 YooAsset 隔离在 IAssetService 后面；把静态定义与运行状态分开。"),
            diagram_figure(architecture_diagram(), 8, "程序集依赖架构图：生产层单向、测试只依赖生产"),
            diagram_figure(startup_diagram(), 9, "启动与资源所有权流程图"),
            diagram_figure(room_diagram(), 10, "三关进度与本局状态流程图"),
            section("关键职责"),
            data_table(
                ["层", "职责", "边界"],
                [
                    ["Core", "伤害、生命、冷却、加权选择、本局状态", "不依赖 Gameplay/UI/YooAsset"],
                    ["Config", "稳定 ID ScriptableObject 与校验", "不保存当前生命/领奖结果"],
                    ["Infrastructure", "IAssetService、租约、YooAsset 启动", "不写具体战斗规则"],
                    ["Gameplay", "角色、敌人、房间、奖励应用", "不散落 YooAsset API"],
                    ["UI", "启动、标题、HUD、奖励、中文字体", "不作为核心状态唯一来源"],
                    ["Editor/Tests", "生成、构建、验证", "不进入 Player 运行逻辑"],
                ],
                [30 * mm, 76 * mm, 68 * mm],
            ),
            section("资源与状态"),
            para("HotUpdateRuntime 持有资源服务和 ConfigCatalog 租约。目录加载后活动句柄为 1，Reset 后为 0。房间完成、奖励领取和本局倍率保存在普通 C# RunSessionState，不写回 ScriptableObject。"),
        ]
    )
    add_standard_close(
        story,
        "程序集依赖无环，生产脚本不使用 Resources.Load，Tween 中断不影响伤害、奖励或通关。",
        "扩展功能时容易出现反向引用、Gameplay 暴露 AssetHandle、或 UI 成为状态源。",
        "共享模型下沉 Core；扩展 IAssetService；核心状态同步提交到运行对象，UI 和 Tween 只订阅/显示。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("5　玩法、房间、奖励与 Boss"),
            section("目的"),
            para("用有限内容构建可完成、可失败、可成长和可结算的战斗循环，并保证房间重入与奖励领取幂等。"),
            section("前置条件"),
            bullet("Input System、玩家/攻击/技能/敌人配置已加载。"),
            bullet("三关 Scene、Prefab、摄像机边界和 UI 已生成。"),
            section("房间流程"),
            bullet("Room 01：教学与 Orc 原型，击败后开放出口。"),
            bullet("Room 02：第一波两个 Orc；第二波一个 Orc + Soldier 精英。"),
            bullet("Soldier 精英执行 light、combo、thrust 三种攻击模式。"),
            bullet("清场后从五种奖励中以固定种子选择三个不重复条目。"),
            bullet("Room 03：NightBorne 420 HP、3×展示、50% 阈值进入第二阶段。"),
            figure("06-room02-wave2-runtime.png", 11, "第二关第二波：Orc 与 Soldier 精英原型"),
            section("运行状态"),
            para("RunSessionState 保存已完成房间、已领取房间奖励和已选奖励。TryClaimRoomReward 同时要求房间已完成且未领取，避免通过重进场景重复成长。"),
        ]
    )
    add_standard_close(
        story,
        "三关顺序可完成；奖励只领取一次；新局重置；Boss 死亡进入胜利面板。",
        "出口提前开放、波次重复、奖励重复或 Boss 阶段不切换，通常源于 UI 状态替代核心状态或配置引用错误。",
        "统一从房间状态机和 RunSessionState 查询；重跑 PlayMode 的房间幂等、奖励和 Boss 测试。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("6　ScriptableObject 数据配置"),
            section("目的"),
            para("使用可编辑、可校验、可通过 YooAsset 更新的静态定义，同时把当前生命、冷却、阶段、房间进度和本局成长留在普通 C# 对象。"),
            section("配置清单"),
            data_table(
                ["稳定 ID", "类型/用途", "已验证关键值"],
                [
                    ["player.default", "PlayerConfig", "基础生命 100，移动/跳跃/翻滚参数"],
                    ["attacks.player.default", "AttackConfig", "普通攻击段"],
                    ["skill.ash-slash", "SkillConfig", "灰烬斩"],
                    ["enemy.orc.prototype", "EnemyConfig", "Orc 原型"],
                    ["enemy.soldier.elite.prototype", "EliteEnemyConfig", "三种攻击模式"],
                    ["boss.nightborne", "BossConfig", "420 HP、3×、50% 二阶段"],
                    ["rewards.room.default", "RewardConfig", "五类奖励、种子 20260726、攻击 +30%"],
                    ["room.01.entrance", "RoomConfig", "第一关场景地址"],
                    ["balance.default", "GameBalanceConfig", "全局平衡定义"],
                ],
                [57 * mm, 55 * mm, 62 * mm],
            ),
            figure("05-nightborne-config-inspector.png", 12, "真实 NightBorne BossConfig Inspector 证据", max_height=108 * mm),
            section("逐步操作"),
            bullet("创建正确类型并分配唯一的小写点分稳定 ID。"),
            bullet("填写合法正值、有效引用、场景地址和奖励条目。"),
            bullet("加入 ConfigCatalog，通过 IConfigProvider 查询。"),
            bullet("运行重复 ID、空引用、负数、错误地址和奖励重复校验。"),
            bullet("需要更新时构建新的 Config Bundle；新增 C# 语义必须重建客户端。"),
        ]
    )
    add_standard_close(
        story,
        "配置可编辑、查询、校验和热更新；进入/退出 Play Mode 不会把运行结果写回资产。",
        "运行值仍旧、Catalog 为空或新奖励不兼容，通常是资源版本、稳定 ID、Collector 或旧代码语义问题。",
        "核对 Provider ID、Manifest 和 Collector；旧客户端不认识的新代码语义改为重新构建 Player。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("7　YooAsset 资源与配置热更新"),
            section("目的"),
            para("使用 YooAsset 2.3.19 更新美术、场景和 ScriptableObject 配置。此项目没有 C# 逻辑热更新，HybridCLR 不在范围内。"),
            section("三种模式"),
            data_table(
                ["模式", "用途", "资源来源"],
                [
                    ["EditorSimulate", "编辑器快速验证", "YooAsset Editor 文件系统"],
                    ["Offline", "无网络基线/默认 Release", "StreamingAssets 内置包"],
                    ["Host", "真实更新流程", "内置包 + 缓存 + HTTP 主/备用地址"],
                ],
                [38 * mm, 62 * mm, 74 * mm],
            ),
            section("真实旧客户端验证"),
            bullet("基线 1.0.0：RewardConfig 攻击强化 +20%。"),
            bullet("更新 1.1.0：只改为 +30%，部署本地 HTTP。"),
            bullet("同一个旧客户端下载 1 个 Bundle，4,971 字节。"),
            bullet("20 个 Bundle 的共享依赖继续复用，未重复下载角色、场景或 UI。"),
            figure("10-update-before.png", 13, "热更新前：旧客户端读取 +20%"),
            figure("11-update-download.png", 14, "下载中：1 个文件，约 4.9 KB"),
            figure("12-update-after.png", 15, "热更新后：同一旧客户端读取 +30%"),
            callout("资源边界", "业务代码只通过 IAssetService 访问资源；IAssetLease<T> 负责句柄释放。ConfigCatalog 加载后活动句柄为 1，HotUpdateRuntime.Reset() 后为 0。", accent=TEAL),
        ]
    )
    add_standard_close(
        story,
        "Host 显示版本、Manifest、文件数、字节数、进度、失败、重试和退出；Offline Release 不依赖服务器。",
        "404、旧值缓存、Manifest 版本错误和服务器根目录错误是主要问题。EditorSimulate 不能冒充真实更新。",
        "检查主/备用 URL、版本目录、Manifest 和缓存；现场演示失败时切回 Offline 并展示三张真实更新证据。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("8　DOTween 表现层工作流"),
            section("目的"),
            para("增强标题、启动进度、血条、奖励卡、技能残影和 Boss 入场，同时保持核心规则独立于动画。"),
            section("前置条件"),
            para("DOTween Free 1.3.030 安装在 Assets/AshenEcho/ThirdParty。源压缩包 SHA256 为 62A0ECECD274E1587EB0DEA15F3AFAB392FBDA5A0F8CAC7287FBF7F64925A1BA。"),
            section("生命周期规则"),
            bullet("组件保存自己创建的 Tween/Sequence 引用。"),
            bullet("替换前 Kill(false)，OnDisable/销毁时清理。"),
            bullet("标题、加载和暂停奖励界面使用 independent update。"),
            bullet("不在 Update 中逐帧创建 Tween。"),
            bullet("伤害、领奖和房间完成先由核心逻辑提交，不依赖 OnComplete。"),
            section("实际位置"),
            data_table(
                ["组件", "表现"],
                [
                    ["BootstrapController / LoadingController", "下载和场景加载进度平滑"],
                    ["TitleController", "标题淡入、开始游戏淡出"],
                    ["PlayerHud / BossRoomController", "玩家与 Boss 血条平滑"],
                    ["RewardChoiceTweenView", "三卡错峰进入、选择和退出"],
                    ["PlayerController2D.AfterimageFade", "灰烬斩残影淡出"],
                    ["NightBorneBossController", "Boss 入场淡入"],
                ],
                [78 * mm, 96 * mm],
            ),
        ]
    )
    add_standard_close(
        story,
        "暂停时奖励动画仍完成；连续五次中断开关后无活动 Tween；核心状态不因 Kill 丢失。",
        "重复界面叠加、暂停动画停止、对象销毁后 Tween 存活，通常是缺少引用所有权或清理路径。",
        "统一在新建前 Kill，在 OnDisable/销毁清理；把状态提交移出动画完成回调。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("9　测试、Windows 构建与交付"),
            section("目的"),
            para("把工程状态转换为可复查的测试 XML、构建日志、完整运行目录、ZIP、SHA256 和真实 Player 截图。"),
            section("已验证结果"),
            data_table(
                ["项目", "结果"],
                [
                    ["EditMode", "83/83 passed"],
                    ["PlayMode", "11/11 passed"],
                    ["Windows x86_64 Release", "成功，0 warnings，0 errors"],
                    ["Build report size", "73,706,674 bytes"],
                    ["ZIP size", "28,287,376 bytes"],
                    ["ZIP SHA256", "43D07DAF152FB8872DAC4B6F5C038881903F0A763495E3A16469D2C24A4F4585"],
                ],
                [56 * mm, 118 * mm],
            ),
            section("构建步骤"),
            bullet("运行 EditMode/PlayMode 并保存 XML。"),
            bullet("M10 Builder 构建 YooAsset 1.2.0 内置资源，临时切 Player 为 Offline。"),
            bullet("Release 只直接内置 Bootstrap，其余场景通过资源服务加载。"),
            bullet("构建后按资产路径重新加载并恢复项目设置为 Host。"),
            bullet("真实启动 Player，检查中文、资源配置、日志和响应状态。"),
            figure("13-m10-windows-release.png", 16, "Windows Offline Release 真实启动证据"),
            callout("本地交付边界", "Builds/Windows 和 ZIP 只保存在本机。当前包未签名、没有安装器或商店清单，也不会自动上传到网站、GitHub、Steam 或 TapTap。", accent=GOLD),
        ]
    )
    add_standard_close(
        story,
        "Release 双击可运行且无需服务器；构建后项目回到 Host；没有 Unity、Bee、dotnet 或游戏进程残留。",
        "常见失败包括只复制 exe、StreamingAssets 不完整、Collector 缺场景和构建后设置未恢复。",
        "使用完整目录重新构建/解压；核对内置包和 Collector；重新运行 Release Builder 与 M10 测试。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("10　五分钟面试演示"),
            section("演示顺序"),
            data_table(
                ["时间", "内容", "证据"],
                [
                    ["0:00–0:30", "中文标题、三关、奖励和 Boss 结算", "Windows Release / 运行截图"],
                    ["0:30–1:30", "只读源、清单、哈希、兼容性结论", "CSV + 图 4/5"],
                    ["1:30–2:30", "稳定 ID、Catalog、静态/运行状态分离", "Config + RunSessionState"],
                    ["2:30–4:00", "+20% → 1 Bundle → +30%", "图 13/14/15"],
                    ["4:00–4:40", "架构、测试和构建", "图 8/9/10 + XML"],
                    ["4:40–5:00", "取舍、风险和下一步", "已知限制清单"],
                ],
                [31 * mm, 84 * mm, 59 * mm],
            ),
            section("三个重点"),
            callout("甲方美术管线", "只读交付 → 自动盘点/哈希 → 同屏兼容性门槛 → 最小正式复制 → Unity API 可重复生成。", accent=CORAL),
            Spacer(1, 3 * mm),
            callout("ScriptableObject", "稳定 ID 静态定义进入 ConfigCatalog；当前生命、冷却、完成房间和已选奖励保存在普通 C# 运行状态。", accent=TEAL),
            Spacer(1, 3 * mm),
            callout("YooAsset", "IAssetService 隔离插件；真实旧客户端下载一个 4,971 字节 Bundle，把 RewardConfig 从 +20% 更新为 +30%。", accent=GOLD),
            section("常见问答"),
            bullet("为什么固定三关？短周期作品集优先完整节奏、镜头、测试和结算，不追求浅层程序化地图。"),
            bullet("为什么不用 HybridCLR？需求重点是资源/配置更新，代码热更新的 AOT 和发布复杂度超出范围。"),
            bullet("为什么保留 Orc/Soldier？只作为 replaceable prototype 验证 AI、波次和战斗，没有宣称最终美术。"),
            bullet("性能做了什么？Point/Pixel Perfect、共享 Bundle、状态变化时创建 Tween；未声称完成全面硬件压力测试。"),
        ]
    )
    add_standard_close(
        story,
        "先展示可玩结果，再展示工程证据和取舍；五分钟内覆盖三个面试重点。",
        "现场 Unity 导入、服务器或网络等待会消耗时间；扩大未实现功能声明会降低可信度。",
        "优先使用 Offline Release；Host 失败时展示真实三连截图；对未实现项直接说明边界。",
    )
    story.append(PageBreak())

    story.extend(
        [
            chapter("11　已知限制与公开发布检查"),
            section("当前限制"),
            bullet("Orc/Soldier 为混合透视原型，仍需正式侧视常规敌人。"),
            bullet("没有音效和音乐；未获准下载替代资源。"),
            bullet("没有手柄、输入重绑定、联网、账号、复杂背包、程序化地图或 C# 热更新。"),
            bullet("Windows 包未签名、无安装器、无商店清单。"),
            bullet("未覆盖多硬件、DPI、杀毒软件、可访问性和长时间 Profiler 矩阵。"),
            bullet("部分 Editor 截图待人工补拍，详见 Docs/SCREENSHOT_CHECKLIST.md。"),
            section("公开发布前检查"),
            bullet("复核每个美术包、插件、字体和截图的公开再分发许可。"),
            bullet("扫描并删除个人路径、账号、密钥和其他项目标识。"),
            bullet("决定公开源代码、只公开构建或只展示视频/截图的范围。"),
            bullet("补正式常规敌人、音频、版权说明和第三方 Notices。"),
            bullet("完成代码签名、安装器/商店页、隐私文本和目标机复测。"),
            section("最终结论"),
            para("M11 文档交付不会把项目发布到网上。README、中文指南、PDF、截图和 Windows 构建均保存在本地项目目录；任何公开上传都需要用户另行选择平台、账号、许可文本和发布范围。"),
            HRFlowable(width="100%", thickness=1, color=LINE, spaceBefore=8 * mm, spaceAfter=5 * mm),
            para("详细章节：Docs/Guide/00–09　·　测试：Docs/Tests　·　美术审计：Docs/ArtAudit　·　里程碑：Docs/Progress", "small"),
        ]
    )
    add_standard_close(
        story,
        "只有在许可、隐私、签名、目标机和内容质量检查全部通过后，才进入公开发布。",
        "把本地 Windows 构建误解为已发布、或把使用授权误解为源文件公开授权，是主要交付风险。",
        "检查不通过时保留本地交付，不上传；修复后重新生成 ZIP、哈希、截图和本 PDF。",
    )

    return story


def main():
    os.makedirs(OUTPUT_PATH.parent, exist_ok=True)
    doc = TechnicalGuideDoc(
        str(OUTPUT_PATH),
        pagesize=A4,
        rightMargin=MARGIN_X,
        leftMargin=MARGIN_X,
        topMargin=MARGIN_TOP,
        bottomMargin=MARGIN_BOTTOM,
        title="Ashen Echo Technical Guide",
        author="Ashen Echo Project",
        subject="Unity portfolio technical guide",
    )
    doc.multiBuild(build_story(), onFirstPage=cover_page, onLaterPages=later_page)
    print(f"Generated: {OUTPUT_PATH}")


if __name__ == "__main__":
    main()
