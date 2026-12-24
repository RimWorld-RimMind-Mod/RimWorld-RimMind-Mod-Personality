# AGENTS.md — RimMind-Personality

殖民者心理档案、状态跃迁反思与动态心情 Thought 系统。通过 LLM 维护持久化心理叙事与 `AgentIdentity`，最多注入 3 个独立 `Thought_AIPersonality` 槽位。

## Upward workspace & decision gate

- **跨仓/集成/发布前先向上核销父仓规则**：目录级规则加载止步于当前 `.git` 边界。执行跨模组集成、构建、契约调整或发布前，先运行 `git rev-parse --show-superproject-working-tree` 定位父仓根目录，并读取父仓的 `AGENTS.md` 与唯一决策总账 `docs/README.md`（若独立克隆且该命令返回空，则本文件与 `Source/README.md` 即权威入口，本地编译/测试需将 `RimMind-Core` 置于相邻同级目录）。

## Start here

先读 `Source/README.md`，常用入口：

- 组合根与事件订阅：`Source/RimMindPersonalityMod.cs`、`Source/Patches/PersonalityGameEventHandlers.cs`
- 组件与触发策略：`Source/Comps/CompAIPersonality.cs`、`Source/Personality/PersonalityTriggerPolicy.cs`
- 请求、映射与心情计算：`Source/Personality/PersonalityRequestBuilder.cs`、`Source/Personality/PersonalityThoughtMapper.cs`、`Source/Personality/MoodOffsetCalculator.cs`
- 档案与上下文提供者：`Source/Data/PersonalityProfile.cs`、`Source/Data/PersonalityProfileState.cs`、`Source/Personality/PersonalityProviderRegistrar.cs`

## Structure

```text
Source/
├── Comps/        CompAIPersonality（醒来/黄昏/漫步/仰望星空/娱乐/情绪波动 + 每日抖动）
├── Data/         AIPersonalityWorldComponent、PersonalityProfileState（线程安全快照）、ShapingRecord
├── Patches/      PersonalityGameEventHandlers（订阅 Core GameEvents）+ PersonalityTriggerHelper
├── Personality/  请求构建、Thought 映射、MoodOffsetCalculator、Provider 注册与纯策略
└── UI/           PersonalityBioTabBadgeProvider（IBioTabBadgeProvider）与 Dialog_PersonalityProfile
```

Target: RimWorld 1.6 (`net48`) / 1.7 (`net10.0`)，C# 10.0 / Nullable 继承根 `Directory.Build.props`。

## Local invariants

- **零重复 Harmony 补丁**：`PersonalityGameEventHandlers.Register(OwnerModId)` 统一经 `RimMindAPI.GameEvents.RegisterHumanlikeComp<CompProperties_AIPersonality>(OwnerModId)` 注入组件，并订阅 `SkillLevelUpGameEvent`、`HediffAddedGameEvent`、`PawnKilledGameEvent`、`IncidentExecutedGameEvent`；模组源码不得出现 `[HarmonyPatch`。
- 继承 `RimMindSubmodBase<AIPersonalitySettings>`，统一使用 `RimMindPersonalityMod.CurrentSettings`、`PersonalityRequestDefaults.OwnerModId`（`"RimMindPersonality"`）与基类 `DoSettingsWindowContents`。
- `MoodOffsetCalculator.NormalizeIntensity` / `CalcMoodOffset` 须对浮点强度对称四舍五入（`MidpointRounding.AwayFromZero`）、钳位至 `[-3, +3]` 并对 `NaN`/`Infinity` 返回 `0f`；`MoodSwing` 概率通过 `PersonalityTriggerPolicy.ClampProbability` 钳位至 `[0, 1]`。
- 上下文键 `personality_profile` / `personality_state` / `personality_shaping` 注册在 `L3_State`（Zone 4 动态状态，通过 `RimMindAPI.MainThreadSnapshot.GetAsync` + 只读 `TryGet` 读取），`personality_task` 在 `L0_Static`（仅 `Personality` 场景）。
- 每日清理非活跃档案通过 `RimMindPawnLookup.CollectRetainedColonyPawnIds()` 与 `PruneProfiles`（严禁遍历 `WorldPawns.AllPawnsAlive`）；`Thought_AIPersonality` 存档键 `"aiDesc"` 与 `PersonalityProfileState` 兼容读取不得破坏；后台线程禁止调用 `ThoughtMaker.MakeThought` / `TryGainMemory` / `GetOrCreate`。

## Smallest useful verification

```bash
dotnet test Tests/RimMindPersonality.Tests.csproj -c Release -m:2 /p:BuildInParallel=false
dotnet build Source/RimMindPersonality.csproj -c Release -m:2 /p:BuildInParallel=false
```
