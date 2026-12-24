# 迷途（MiTu）

Unity 项目「迷途」的 GitHub 仓库备份，基于 Unity `2022.3.9f1`，包含剧情主场景、故事场景与弹幕场景，剧情文本以 JSON/TXT 形式放在 `Assets/Resources/Json/`。本仓库为 **Public（公开）**，可匿名克隆或下载。

## 项目概览

| 项目 | 内容 |
|---|---|
| Unity 版本 | `2022.3.11f1`（revision `d00248457e15`） |
| 仓库地址 | `https://github.com/Ji7Liberty/MiTu` |
| 可见性 | Public |
| 默认分支 | `main` |
| 纳入文件 | 约 1968 个文件，其中 `.meta` 939 个；无 Git LFS 对象 |
| 已启用场景 | `Assets/Scenes/Main.unity`、`Assets/Scenes/MainStory.unity`、`Assets/Scenes/Danmu.unity` |
| 主要依赖 | DOTween / DOTweenPro（随源码提供）、TextMeshPro、Cainos Pixel Art Top Down - Basic 素材包 |

**仓库命名说明**：GitHub 仓库名不接受中文字符，原名称「迷途」在网页创建时会被转为 `-`，故采用拼音英文名 `MiTu`。

根目录包含 `Assets/`、`Packages/`、`ProjectSettings/`、`.gitignore` 与本文件。`Library/`（2425.10 MB）、`Logs/`、`obj/`、`UserSettings/`、`.idea/`、`.plastic/`、IDE 生成文件及 79 个未被 GUID 引用的目录/场景 `.meta` 已通过 `.gitignore` 排除；本地磁盘对应文件均未删除。

## 下载与打开

本项目**没有超过 100 MB 的单文件，不使用 Git LFS**，可直接下载 ZIP：

1. 打开 `https://github.com/Ji7Liberty/MiTu/archive/refs/heads/main.zip` 下载并解压，或执行：

```bash
git clone https://github.com/Ji7Liberty/MiTu.git
```

2. 在 Unity Hub 中使用 **Unity `2022.3.11f1`** 打开包含 `Assets`、`ProjectSettings`、`Packages` 的这一层目录。首次打开会重新生成 `Library/` 等缓存，并自动补全被忽略的目录/场景 `.meta`，属正常现象。

## 场景与资源

Build Settings 中已启用的 3 个场景：

| 场景 | 说明 |
|---|---|
| `Assets/Scenes/Main.unity` | 主场景 |
| `Assets/Scenes/MainStory.unity` | 剧情/故事场景 |
| `Assets/Scenes/Danmu.unity` | 弹幕场景 |

- `Assets/Resources/Json/`：剧情对话文本（`BoyFriend.txt`、`Father.txt`、`Friend.txt`、`Over.txt`、`innermost.json` 等）。
- `Assets/Scripts/`、`Assets/Prefabs/`、`Assets/Sprites/`、`Assets/Animation/`：项目脚本、预制体、美术与动画资源。
- `Assets/Cainos/`、`Assets/Demigiant/`：第三方像素素材包与 DOTween/DOTweenPro 示例，随源码保留。

## 核验清单

| 检查项 | 预期结果 |
|---|---|
| 根目录文件 | `.gitignore`、`Assets/`、`Packages/`、`ProjectSettings/`、`README.md` |
| Build Settings | 3 个场景全部启用且文件存在 |
| 资源引用 | DOTween/DOTweenPro、Cainos 素材随源码提供，无需额外导入 |
| Unity Console | 无 Missing Script / Missing Reference / 包缺失错误 |
| 玩法验证 | `Main` 可正常进入剧情，JSON 对话文本加载正常，弹幕场景显示正常 |

## 注意事项

1. **不要误删 `.meta`**：除已列入 `.gitignore` 的 79 个目录/场景 `.meta` 外，其余 939 个 `.meta` 均保留，删除会导致 GUID 变化、场景与预制体引用失效。
2. **忽略规则锚定**：`.gitignore` 中的 `[Ll]ibrary/`、`[Bb]uild/` 等规则均以 `/` 锚定在仓库根目录，避免误排除 `Assets/` 下的业务子目录。
3. **行尾设置**：项目级已设置 `git config core.autocrlf false`，避免 Unity 文本资产行尾被自动转换。
4. **第三方资源**：`Assets/Cainos/`、`Assets/Demigiant/` 为第三方素材与库，含各自许可文件，商业使用前请核对相应授权。
