# AGENTS.md

本项目为 **thinkplus TX16T Control (`ThinkTX16TControl`)**：专为联想 `thinkplus TX16T`（`Lenovo TX16T` / `MLJ1600`）便携显示器打造的单文件、零依赖 Windows 硬件与显示控制中心，包含原生 WPF 桌面控制面板与内嵌 IPv4/IPv6 HTTP/SSE Web 控制台。

## 1. 编译器与零依赖硬约束（必守）

- **C# 5 语法限制**：构建脚本调用 Windows 内置 `.NET Framework 4.x` 编译器（`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`），**严禁使用 C# 6+ 语法**，包括但不限于：
  - 空条件运算符 `?.` / `?[]`
  - 字符串插值 `$"..."`（请用 `string.Format` 或 `+` 拼接）
  - `nameof(...)`、`out var`、表达式体成员 `=>`、目标类型 `new()`
- **零外部依赖**：禁止引入 NuGet 包或外部运行时；只引用 Windows `.NET Framework 4.x` / WPF 内置程序集。
- **Web 前端零 CDN**：[web/index.html](web/index.html) 会作为嵌入资源编译进单文件 EXE，必须保持**单文件自包含**，**禁止引入任何外部 CDN 字体、图标库或 JS/CSS 框架**，确保离线与局域网手机秒开。

## 2. 构建、验证与提交规范

- **统一构建命令**：
  - 推荐（绕过 PowerShell 执行策略）：`.\build.bat`
  - PowerShell 直接构建：`powershell -ExecutionPolicy Bypass -File .\build.ps1`
- **改后必验**：每次修改代码后，必须完成：
  1. `cmd /c build.bat` 编译退出码为 `0`；
  2. `.\ThinkTX16TControl.exe --status` 输出合法 JSON 且新增/修改字段值正确；
  3. 涉及 Web 前端布局改动时，在桌面与窄屏下确认无重叠、无裁切。
- **验收后即提交**：每轮开发与测试验证无误后，及时创建一次描述清晰的 Git 提交。
- **Git 卫生**：遵守 `.gitignore`，**严禁提交 `*.exe`、`src/app.ico` 等构建产物**或临时截图/备份文件。

## 3. 桌面端 WPF UI 规范（[src/TrayAndFlyoutUI.cs](src/TrayAndFlyoutUI.cs)）

- **固定窗口高度与防拥挤**：4 个标签页共用同一个 Grid 单元格，新增或调整控件不得撑大窗口高度；卡片分组需语义清晰、保持舒适留白。
- **双主题适配**：所有新增或修改的控件都必须接入 `ApplyThemePalette(UiPalette)`，确保 `Studio Light` 亮色与 `Midnight Dark` 深色主题配色协调。
- **统一下拉控件**：桌面端所有下拉菜单必须使用自定义 `StudioDropdown`，**禁止引入未样式化的原生 WPF `ComboBox`**。
- **异步防卡顿**：任何可能阻塞 UI 线程的操作（UAC 提权、`pnputil.exe` 调用、DDC/CI 批量读写等）必须在 `ThreadPool.QueueUserWorkItem` 等后台线程执行，并通过 `Dispatcher.BeginInvoke` 更新界面提示。

## 4. Web 控制台与双端实时同步规范

- **双形态响应式设计**（[web/index.html](web/index.html)）：
  - PC 宽屏：保持左侧吸顶预览/预设栏 + 右侧均衡 Bento 仪表盘，支持顶部分类切换胶囊一屏直达。
  - 手机窄屏（`<= 860px`）：自动切换为底部固定导航栏的单手遥控器布局。
- **状态单一事实来源**：所有硬件与设置修改必须经由 `HardwareController` → `WebServer` HTTP API → SSE (`/api/events`) 广播，保证桌面端与所有已连接的 Web 页面实时双向同步。
- **配置向后兼容**：用户配置统一持久化在 `%APPDATA%\ThinkTX16TControl\config.json`；新增字段必须在 `AppConfig` 构造函数中提供合理默认值，并在 `Load()` 中进行范围校验，兼容旧版配置文件。

## 5. 硬件与系统安全边界

- **DDC/CI 容错**：物理显示器句柄操作与 VCP 读写必须包裹重试与 `try/catch`，避免显示器热插拔或瞬时忙状态导致崩溃。
- **按需提权与取消处理**：禁用/启用 HID 触控屏（`pnputil.exe`）等需要管理员权限的操作仅在用户点击时按需触发 UAC；必须捕获 `Win32Exception` 并优雅处理 `NativeErrorCode == 1223`（用户取消授权）。
- **资源释放**：在 `HardwareController.Dispose()` 中必须取消订阅 `SystemEvents`（如 `SessionSwitch`），并释放所有 `Timer`、线程信号量与物理显示器句柄。
