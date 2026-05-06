# Unity IL2CPP 游戏工程还原项目

## 项目简介

本项目是一个 Unity IL2CPP 移动端游戏的工程还原与资源恢复练习项目。项目从安卓包与 AssetRipper 导出的 Unity 工程入手，围绕场景结构、Prefab 引用、资源依赖、Shader/Material、Spine 动画、UI 流程和部分运行逻辑进行整理与修复，目标是把导出工程整理成一个可以在 Unity 中打开、查看、调试和继续分析的项目。

项目主要用于学习 Unity 工程结构、IL2CPP 构建机制、资源管线和游戏运行逻辑分析，不包含原始安装包、反编译工具和本地分析缓存。

## 技术栈与工具

- Unity 版本：2022.3.62f3c1
- 工程来源：AssetRipper 导出的 Unity 工程
- 分析工具：AssetRipper、Il2CppDumper、ILSpy、APK 解包工具
- 重点内容：Scene、Prefab、Material、Shader、Spine 动画、UI、资源引用、脚本结构分析

## 已整理内容

- 整理 AssetRipper 导出的 Unity 工程目录，使工程入口更清晰。
- 保留 `Assets`、`Packages`、`ProjectSettings` 等 Unity 必要工程文件。
- 排除 `Library`、`Logs`、`UserSettings` 等本地生成目录，避免仓库体积过大。
- 分析并修复部分导出工程中的资源引用问题，包括 Prefab 断链、Missing Script、材质缺失和动画异常等。
- 根据导出资源和 IL2CPP 分析结果，梳理 UI、奖励、广告入口、任务和主界面相关逻辑。
- 整理项目说明文档，方便后续复盘、面试讲解和继续维护。

## 工程结构

```text
ExportedProject/
├─ Assets/             # 还原后的 Unity 资源、Prefab、脚本、场景和素材
├─ Packages/           # Unity Package 配置
├─ ProjectSettings/    # Unity 工程设置
├─ docs/               # 还原过程与功能分析文档
├─ .gitignore          # Git 忽略规则
├─ .gitattributes      # Git 文本/二进制文件规则
└─ README.md           # 项目说明
```

以下目录不会上传到 Git：

```text
Library/
Logs/
UserSettings/
Temp/
Obj/
Build/
Builds/
```

这些目录属于 Unity 本地缓存、日志或构建产物，重新打开工程时 Unity 会自动生成。

## 如何打开

1. 安装 Unity 2022.3.62f3c1 或相近的 Unity 2022.3 LTS 版本。
2. 使用 Unity Hub 选择本目录作为项目打开：

```text
F:\project1\project1\BusGo_AssetRipper_UnityProject\ExportedProject
```

3. 第一次打开时 Unity 会重新生成 `Library` 缓存，等待导入完成即可。
4. 如果出现材质、Shader、脚本引用或动画状态异常，可以结合 `docs/` 中的记录继续排查。

## 还原思路

本项目不是单纯导出资源，而是围绕 Unity 工程恢复进行整理：

- 从 APK 和导出资源中确认原项目资源结构。
- 使用 IL2CPP 元数据和反编译结果辅助理解脚本、枚举、UI 入口和运行流程。
- 对导出后的 Scene、Prefab、Material、Shader、Spine 动画和脚本引用进行检查。
- 针对 AssetRipper 导出工程中常见的 Missing Script、Prefab 引用断链、Shader/Material 丢失、动画状态缺失等问题逐步修复。
- 将分析过程和关键恢复点记录到文档中，方便复盘和后续扩展。

## 面试讲解重点

可以从下面几个角度介绍这个项目：

- 熟悉 Unity 项目打包后的资源结构和导出工程组成。
- 了解 IL2CPP 项目中 `libil2cpp.so`、`global-metadata.dat` 和 C# 脚本结构之间的关系。
- 能使用 AssetRipper、Il2CppDumper、ILSpy 等工具完成资源导出、脚本结构查看和工程恢复。
- 处理过 Missing Script、Prefab 断链、Shader/Material 丢失、Spine 动画异常等常见导出问题。
- 能将一个混乱的导出工程整理成可打开、可查看、可继续分析的 Unity 项目。

## 说明

本仓库只保留 Unity 工程恢复与学习展示所需内容，不上传原始 APK/APKS、逆向工具、本地缓存、构建产物和大型分析文件。
