# M11 Portfolio Documentation Record

Date: 2026-07-27  
Unity: `2022.3.62f3c1`  
Milestone: final documentation and PDF delivery

## Objective

Deliver an English README, Chinese project guides, an interview-ready technical manual, a rendered PDF, a screenshot checklist, and a truthful record of the final verified state.

## Completed artifacts

- `README.md`
- `Docs/Guide/00_PROJECT_OVERVIEW.md`
- `Docs/Guide/01_CLIENT_ART_INTAKE_SOP.md`
- `Docs/Guide/02_ART_IMPORT_PIPELINE.md`
- `Docs/Guide/03_GAME_ARCHITECTURE.md`
- `Docs/Guide/04_YOOASSET_HOT_UPDATE.md`
- `Docs/Guide/05_SCRIPTABLEOBJECT_CONFIG.md`
- `Docs/Guide/06_DOTWEEN_WORKFLOW.md`
- `Docs/Guide/07_BUILD_AND_DEMO.md`
- `Docs/Guide/08_START_A_NEW_GAME_FROM_CLIENT_ART.md`
- `Docs/Guide/09_INTERVIEW_NOTES.md`
- `Docs/PORTFOLIO_TECHNICAL_GUIDE.md`
- `Docs/Ashen_Echo_Technical_Guide.pdf`
- `Docs/Tools/build_technical_pdf.py`
- `Docs/SCREENSHOT_CHECKLIST.md`
- `Docs/DEPENDENCIES.md` updated to final resolved versions

## Evidence used

- M10 EditMode: `83/83`, `Docs/Tests/M10QA-EditMode.xml`
- M10 PlayMode: `11/11`, `Docs/Tests/M10QA-PlayMode.xml`
- Windows x86_64 Release: success, 0 warnings, 0 errors
- ZIP SHA256: `43D07DAF152FB8872DAC4B6F5C038881903F0A763495E3A16469D2C24A4F4585`
- Existing genuine runtime, configuration, hot-update and Windows screenshots in `Docs/Images`
- Final asmdef dependency and `Resources.Load` checks included in M10 tests

## PDF verification

ReportLab generated the PDF with a cover, table of contents, page numbers, figure captions and 26 pages. Poppler rendered every page to PNG under `tmp/pdfs-m11-v2`; all rendered pages were inspected in five contact sheets after the pagination fix. Chinese text, tables, screenshots and architecture diagrams were visible, with no observed clipping or overlap.

Poppler emitted non-fatal fallback-font notices for optional unembedded Windows font names used by PDF metadata. The PDF uses the system-available Noto Sans SC font at generation time for consistent Chinese and Latin spacing; no font file was copied into the project.

## Privacy and source-delivery handling

- Absolute personal delivery paths in the three ArtAudit CSV files were replaced with logical `DELIVERY_ROOT/...` paths by structured CSV rewrite.
- M0 progress and build/HotUpdate guides use `<PROJECT_ROOT>` or logical paths where public documentation does not require a local path.
- Original client delivery folders were not modified, moved, renamed, recompressed or uploaded.
- No project, PDF, build or prompt content was uploaded or publicly published.

## Remaining manual evidence

The following editor screenshots were not fabricated and remain listed in `Docs/SCREENSHOT_CHECKLIST.md`: Project layout, Sprite Import Settings, Sprite Editor slicing, Orc/Soldier slicing, Animator Controller, Tile Palette, three Scene views, Player/Enemy/Reward inspectors, config validation window, YooAsset Collector, Test Runner and Windows build folder.

Existing runtime screenshots are sufficient evidence for the three rooms, reward choice, Boss combat/victory, Chinese UI, hot update and Windows Release.

## Known risks

- Orc and Soldier remain replaceable mixed-perspective prototypes; final side-view enemy art is still required for a content-complete release.
- No audio was supplied.
- Release is unsigned and has no installer, store metadata or broad target-machine compatibility pass.
- Public release still requires independent license/provenance confirmation for client art, dependencies and screenshots.

## Manual handoff steps

1. Open the complete project with Unity `2022.3.62f3c1` if editor screenshots are needed.
2. Capture only the missing editor evidence listed in the checklist, hiding account and absolute path information.
3. Re-run Markdown link checks and `Docs/Tools/build_technical_pdf.py` after adding images.
4. Re-render every PDF page with Poppler and inspect the output.
5. Before any public release, choose the platform, license text, signing and publication scope explicitly.

## Result

M11 documentation is complete for the verified local portfolio delivery. The project remains a local, unpublished Windows/Unity artifact; the remaining checklist items are evidence-improvement tasks, not claims of missing gameplay functionality.
