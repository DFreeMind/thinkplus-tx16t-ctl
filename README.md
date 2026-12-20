# thinkplus TX16T Control (`ThinkTX16TControl` v2)

专为 **联想 thinkplus TX16T (`Lenovo TX16T` / `MLJ1600`)** 便携显示器打造的单文件、零依赖 Windows 硬件与显示控制中心（编译产物约 **192 KB**）。

直接基于 Windows 内置 `.NET Framework 4.x` 与原生 `DDC/CI`、显示设置及音频接口构建，无需安装额外运行时，同时提供 **桌面 4 标签控制面板（亮色 / 深色双主题）** 与 **内置 IPv4/IPv6 双栈 Web 控制台（支持局域网手机遥控与 SSE 实时双向同步）**。

---

## 界面预览

### 桌面原生控制面板（亮色 / 深色双主题）

| Studio Light 亮色主题                                                                | Midnight Dark 深色主题                                                              |
|:--------------------------------------------------------------------------------:|:-------------------------------------------------------------------------------:|
| <img src="docs/screenshots/desktop-light.png" width="320" alt="桌面控制面板 - 亮色主题" /> | <img src="docs/screenshots/desktop-dark.png" width="320" alt="桌面控制面板 - 深色主题" /> |

### 内置 Web 控制台（本机直连 / 手机遥控）

<p align="center">
  <img src="docs/screenshots/web-console.png" width="760" alt="内置 Web 控制台" />
</p>

---

## 快速开始

### 1. 环境要求

- **操作系统**：Windows 10 / Windows 11
- **编译环境**：系统自带 `.NET Framework 4.x` 编译器（`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`），**无需安装 Visual Studio 或 .NET SDK**。

### 2. 从源码构建

项目根目录下同时提供 `build.bat` 与 `build.ps1`，构建后会生成单文件可执行程序 `ThinkTX16TControl.exe`（并将 `web/index.html` 与自动生成的程序图标 `src/app.ico` 内嵌进可执行文件）。

#### 方式一：一键构建（推荐，无需修改系统策略）

在资源管理器中双击 `build.bat`，或在终端（CMD / PowerShell）中执行：

```bat
.\build.bat
```

`build.bat` 内部会自动使用 `-ExecutionPolicy Bypass` 调用 `build.ps1`，可彻底绕过 Windows 默认的 PowerShell 脚本执行限制。

#### 方式二：直接使用 PowerShell 脚本

- **单次运行（不更改系统配置）**：
  
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\build.ps1
  ```
- **永久允许当前用户运行本地 PowerShell 脚本**（执行一次即可，之后可直接运行 `.\build.ps1`）：
  
  ```powershell
  Set-ExecutionPolicy -Scope CurrentUser RemoteSigned
  .\build.ps1
  ```

### 3. 运行与启动参数

构建完成后，直接双击 `ThinkTX16TControl.exe` 即可运行：

- **常规启动**：首次运行会在桌面弹出控制面板并驻留系统托盘；若程序已在托盘运行，再次双击或启动会直接打开本机 Web 控制台。
- **`--minimized`**：静默启动并最小化到系统托盘（开启“开机自启”时默认附带此参数）。
- **`--web`**：启动后立即在默认浏览器中打开 Web 控制台。

---

## 核心功能

### 1. 桌面 4 标签原生控制中心

支持一键切换 **亮色 / 深色主题** 与 **窗口置顶**：

- **常用调节**
  - 一键切换 4 组情景预设（`标准办公` / `夜间护眼` / `影音高透` / `sRGB 设计`），支持在 Web 端保存或删除自定义预设。
  - 实时调节屏幕硬件背光亮度 (`0–100%`)、对比度 (`0–100%`)、便携屏硬件功放音量 (`0–100%`) 及 Windows 系统输出音量 / 静音。
  - 提供 **夜间极暗叠加遮罩**（突破硬件 0% 最低亮度限制）与 **软件防蓝光暖色滤镜**（全屏鼠标穿透，不影响正常点击操作）。
- **显示与高刷**
  - **刷新率一键切换**：支持 `60 Hz / 75 Hz / 100 Hz / 120 Hz` 即点即切，释放 TX16T 原生 120Hz 高刷。
  - **分辨率管理**：自动枚举当前显示器支持的 32 位高清分辨率，并标记 `2560 × 1600 (16:10) · 原生推荐`。
  - **Windows DPI 缩放**：实时切换 `100% / 125% / 150% / 175% / 200% / 225% / 250%`。
  - **横竖屏一键旋转**：支持 `横屏 0° / 竖屏 90° / 翻转 180° / 竖屏 270°`，自动处理宽高交换，方便配合便携支架竖屏阅读或编码。
  - **多屏投影模式**：一键切换 `扩展屏幕 / 复制屏幕 / 仅主屏 / 仅副屏`。
- **色彩画质**
  - 支持 TX16T 固件内置的 6 种硬件色温（`sRGB / 5000K 暖护眼 / 6500K 标准 / 7500K 清透 / 9300K 冷白 / 自定义 RGB`）。
  - 支持 5 档硬件边缘锐度（`0–4`）、R/G/B 三色增益校准，以及一键复位亮度 / 色彩设置。
- **设备与系统**
  - 受控显示器与受控音频输出设备切换。
  - 视频信号源切换（`Type-C 1 / Type-C 2 / Mini-HDMI`）。
  - 机身物理按键防误触锁（OSD 锁定）、**屏幕触控一键开关（禁用/启用 HID 触控屏防误触，按需提权）**、防误唤醒延迟息屏待机。
  - **智能自动息屏**：支持无操作定时息屏（`关闭 / 1 / 3 / 5 / 10 / 15 / 30 分钟`，直接熄灭屏幕背光且不跳欢迎页）、**锁屏后自动灭屏**（进入 Windows 锁屏/欢迎页后延迟 5 秒熄屏）与 **全屏防打扰**（观影/演示全屏时不自动息屏）。
  - 开机自启开关、全局快捷键开关、Web 端与局域网手机遥控地址一键复制。

### 2. 内置 IPv4/IPv6 双栈 Web 控制台

- **本机免代理直连**：默认监听 `http://127.0.0.1:16160/`，直接访问环回地址可自动绕过 v2rayN / Clash / SwitchyOmega 等系统或浏览器代理规则（若 `16160` 端口被占用，将自动向后探测最多 16 个可用端口）。
- **同 Wi-Fi 手机遥控**：启用局域网访问后，可直接在手机浏览器访问面板显示的 `http://<电脑局域网IP>:16160/` 进行遥控。
- **毫秒级实时同步**：桌面端与所有已连接的 Web 页面通过 Server-Sent Events (`/api/events`) 双向同步状态（包括亮暗主题、窗口置顶状态与硬件参数）。

---

## 全局快捷键

程序在后台驻留且开启全局快捷键后，可在任意应用中直接使用：

| 功能                 | 快捷键                          |
| ------------------ | ---------------------------- |
| 便携屏硬件亮度 ±5%        | `Ctrl + Alt + ↑ / ↓`         |
| 便携屏硬件功放音量 ±5%      | `Ctrl + Alt + ← / →`         |
| Windows 系统输出音量 ±5% | `Ctrl + Alt + Shift + ↑ / ↓` |
| 一键静音 / 恢复声音        | `Ctrl + Alt + M`             |
| 快速切换情景预设 1 ~ 4     | `Ctrl + Alt + 1 ~ 4`         |

---

## 命令行调用

支持通过命令行参数直接读取状态或调节设备参数，方便配合脚本、快捷方式或 Stream Deck 等自动化工具使用：

| 参数                     | 说明                                               | 示例                                         |
| ---------------------- | ------------------------------------------------ | ------------------------------------------ |
| `--status`             | 以 JSON 格式输出当前设备状态快照                              | `.\ThinkTX16TControl.exe --status`         |
| `--brightness <0-100>` | 设置屏幕硬件背光亮度                                       | `.\ThinkTX16TControl.exe --brightness 45`  |
| `--contrast <0-100>`   | 设置屏幕对比度                                          | `.\ThinkTX16TControl.exe --contrast 50`    |
| `--hw-volume <0-100>`  | 设置便携屏硬件功放音量                                      | `.\ThinkTX16TControl.exe --hw-volume 70`   |
| `--sys-volume <0-100>` | 设置 Windows 系统输出音量                                | `.\ThinkTX16TControl.exe --sys-volume 35`  |
| `--hz <频率>`            | 切换屏幕刷新率（如 `60` / `120`）                          | `.\ThinkTX16TControl.exe --hz 120`         |
| `--preset <预设ID>`      | 应用情景预设（内置：`office`、`eyecare`、`cinema`、`present`） | `.\ThinkTX16TControl.exe --preset eyecare` |
| `--touch <on\|off\|toggle>` | 开启/关闭/切换屏幕触控（HID 设备层，切换时按需提权） | `.\ThinkTX16TControl.exe --touch off` |

支持在同一条命令中组合多个调节参数：

```powershell
.\ThinkTX16TControl.exe --brightness 45 --contrast 50 --hz 120
.\ThinkTX16TControl.exe --hw-volume 70 --sys-volume 35
```

---

## 配置存储与项目结构

### 配置与自启位置

- **配置文件**：`%APPDATA%\ThinkTX16TControl\config.json`（保存端口、主题、置顶状态、首选显示器/音频设备及自定义预设）。
- **开机自启注册表项**：`HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 下的 `ThinkTX16TControl`。

### 仓库目录结构

```text
thinkplus-tx16t-ctl/
├── build.bat                   # Windows 一键构建入口（自动绕过执行策略）
├── build.ps1                   # PowerShell 构建脚本（生成图标并调用 csc.exe 编译）
├── README.md                   # 项目说明文档
├── docs/
│   └── screenshots/            # 桌面端与 Web 端界面截图
├── src/
│   ├── Program.cs              # 程序入口、单实例互斥与 CLI 参数处理
│   ├── AppConfig.cs            # 配置持久化、默认预设与开机自启注册表管理
│   ├── HardwareController.cs   # DDC/CI 通信、显示模式/DPI/旋转、音频与软件遮罩引擎
│   ├── TrayAndFlyoutUI.cs      # WPF 4 标签控制面板、托盘图标、OSD 与全局快捷键
│   └── WebServer.cs            # 内置 IPv4/IPv6 HTTP 与 SSE 实时推送服务
└── web/
    └── index.html              # 内嵌于 EXE 中的单页 Web 控制台前端
```

---

## 常见问题（FAQ）

1. **运行 `.\build.ps1` 时提示“在此系统上禁止运行脚本”怎么办？**
   
   - 直接运行 `.\build.bat` 即可完成构建，无需修改系统设置。
   - 如需在 PowerShell 中直接调用 `.\build.ps1`，请执行一次 `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`。

2. **DDC/CI 亮度、对比度或功放音量调节无响应怎么办？**
   
   - 请在便携屏本身的 OSD 菜单中确认已开启 **DDC/CI** 功能。
   - 若通过扩展坞或转接线连接，部分廉价转接芯片会屏蔽 DDC/CI I2C 通道，建议使用全功能 Type-C 直连线或标准 HDMI 线材。

3. **手机和电脑在同一 Wi-Fi 下，但无法打开局域网遥控地址？**
   
   - 请确认当前网络配置为 **专用网络**，或检查 Windows Defender 防火墙是否拦截了 `ThinkTX16TControl.exe` 的入站连接（TCP `16160` 端口）。
   - 若电脑同时开启了虚拟机网卡或代理虚拟网卡（TUN/TAP），请确认使用的是电脑真实局域网网卡对应的 IP（如 `192.168.x.x`）。
