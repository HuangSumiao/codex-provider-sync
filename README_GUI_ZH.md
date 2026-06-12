# Codex 提供方同步工具 GUI

## 适用场景

这是面向普通 Windows 用户的图形界面版本。

如果你不想装 Node、不想打开 PowerShell，也不想记命令，直接下载发布页里的 `CodexProviderSync.exe` 双击运行即可。

## 它能做什么

- 检测当前 `.codex` 下的根级提供方
- 统计 Rollout 文件和 SQLite 里的提供方分布
- 自动汇总当前可见的全部提供方
- 支持手动补充提供方，并持久化保存
- 选择目标提供方后一键执行同步
- 可选同时改写 `config.toml` 的 root `model_provider`
- 默认自动保留最近 5 份由本工具生成的备份，并支持自定义保留数
- 支持手动清理旧备份
- 支持从备份目录恢复

## 使用方式

1. 打开 `CodexProviderSync.exe`
2. 确认顶部 `.codex 目录` 路径
3. 点击 `刷新`
4. 在中间列表里选择目标提供方
5. 如果你希望同时改写 `config.toml` 根级提供方，勾选右侧复选框
6. 根据需要调整“自动保留最近 N 份备份”
7. 点击 `立即同步`
8. 如需回滚，点击 `恢复备份`
9. 如需立刻清理旧备份，点击 `清理旧备份`

## 持久化位置

- GUI 设置：`%AppData%\codex-provider-sync\settings.json`
- 备份目录：`%USERPROFILE%\.codex\backups_state\provider-sync\`

## 注意事项

- 如果 `state_5.sqlite` 被占用，请先关闭 Codex / Codex App / app-server 再重试
- 如果某个 Rollout 文件仍被活跃会话占用，程序会跳过它并在日志区列出来
- 自动清理和手动清理都只会处理由本工具创建的备份目录
- 手动清理旧备份前会弹确认框
- GUI 不会处理登录、认证或第三方提供方切换，只负责同步可见性相关元数据
