using System.Collections.Generic;
using System.Linq;

namespace CodexProviderSync.Core;

public static class TextFormatter
{
    public static string FormatStatus(StatusSnapshot status)
    {
        List<string> lines =
        [
            $"Codex 目录: {status.CodexHome}",
            $"当前提供方: {status.CurrentProvider.Provider}{(status.CurrentProvider.Implicit ? "（隐式默认）" : string.Empty)}",
            $"已配置提供方: {string.Join(", ", status.ConfiguredProviders)}",
            $"备份: {status.BackupSummary.Count} ({FormatBytes(status.BackupSummary.TotalBytes)})",
            $"备份根目录: {status.BackupRoot}",
            string.Empty,
            "Rollout 文件:",
            $"  普通会话 sessions: {FormatCounts(status.RolloutCounts.Sessions)}",
            $"  已归档会话 archived_sessions: {FormatCounts(status.RolloutCounts.ArchivedSessions)}",
            string.Empty,
            "SQLite 状态:"
        ];

        if (status.SqliteCounts is null)
        {
            lines.Add("  未找到 state_5.sqlite");
        }
        else
        {
            lines.Add($"  普通会话 sessions: {FormatCounts(status.SqliteCounts.Sessions)}");
            lines.Add($"  已归档会话 archived_sessions: {FormatCounts(status.SqliteCounts.ArchivedSessions)}");
        }

        return string.Join(Environment.NewLine, lines);
    }

    public static string FormatSyncResult(SyncResult result, string label)
    {
        List<string> lines =
        [
            $"{label}提供方: {result.TargetProvider}",
            $"Codex 目录: {result.CodexHome}",
            $"备份目录: {result.BackupDir}",
            $"已更新 Rollout 文件: {result.ChangedSessionFiles}",
            $"已更新 SQLite 行: {result.SqliteRowsUpdated}{(result.SqlitePresent ? string.Empty : "（未找到 state_5.sqlite）")}"
        ];

        if (result.SkippedLockedRolloutFiles.Count > 0)
        {
            string preview = string.Join(", ", result.SkippedLockedRolloutFiles.Take(5));
            int extraCount = result.SkippedLockedRolloutFiles.Count - Math.Min(result.SkippedLockedRolloutFiles.Count, 5);
            lines.Add($"已跳过被占用的 Rollout 文件: {result.SkippedLockedRolloutFiles.Count}");
            lines.Add($"被占用文件: {preview}{(extraCount > 0 ? $"（另有 {extraCount} 个）" : string.Empty)}");
        }

        if (result.AutoPruneResult is not null)
        {
            lines.Add(
                $"备份清理: 已删除 {result.AutoPruneResult.DeletedCount} 份，剩余 {result.AutoPruneResult.RemainingCount} 份，释放 {FormatBytes(result.AutoPruneResult.FreedBytes)}");
        }

        if (!string.IsNullOrWhiteSpace(result.AutoPruneWarning))
        {
            lines.Add($"备份清理警告: {result.AutoPruneWarning}");
        }

        return string.Join(Environment.NewLine, lines);
    }

    public static string FormatRestoreResult(RestoreResult result)
    {
        List<string> lines =
        [
            $"已从以下目录恢复备份: {result.BackupDir}",
            $"Codex 目录: {result.CodexHome}",
            $"备份时提供方: {result.TargetProvider}",
            $"已备份 Rollout 文件数: {result.ChangedSessionFiles}"
        ];

        if (result.CreatedAt is not null)
        {
            lines.Add($"备份创建时间: {result.CreatedAt:O}");
        }

        return string.Join(Environment.NewLine, lines);
    }

    public static string FormatBackupPruneResult(BackupPruneResult result)
    {
        List<string> lines =
        [
            $"备份根目录: {result.BackupRoot}",
            $"已删除备份: {result.DeletedCount}",
            $"剩余备份: {result.RemainingCount}",
            $"释放空间: {FormatBytes(result.FreedBytes)}"
        ];

        return string.Join(Environment.NewLine, lines);
    }

    public static string FormatProviderSources(ProviderOption option)
    {
        return string.Join(", ", option.Sources.Select(source => source switch
        {
            ProviderSource.Config => "配置",
            ProviderSource.Rollout => "Rollout 文件",
            ProviderSource.Sqlite => "SQLite",
            ProviderSource.Manual => "手动",
            _ => source.ToString()
        }));
    }

    private static string FormatCounts(Dictionary<string, int> counts)
    {
        return counts.Count == 0
            ? "（无）"
            : string.Join(", ", counts.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => $"{pair.Key}: {pair.Value}"));
    }

    private static string FormatBytes(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double value = bytes;
        int unitIndex = 0;
        while (value >= 1024 && unitIndex < units.Length - 1)
        {
            value /= 1024;
            unitIndex += 1;
        }

        return unitIndex == 0 ? $"{bytes} B" : $"{value:0.##} {units[unitIndex]}";
    }
}
