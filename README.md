# Dungreed Free Eating

《Dungreed》的进食 Mod：只要金币足够且符合原版食物持有规则，即使饱食度已满也能继续购买并吃掉食物。

## 行为

- 移除食物商店的饱食度上限拦截。
- 饱食度超过上限时，不再施加消化不良、过食或严重过食减益，并清理已经存在的对应减益与图标。
- 金币不足、同一食物已吃过、已售罄等原版限制保持不变。
- 吃完仍会增加食物对应的饱食度，并保留 Discount（折扣）、治疗、增益与已有饱食度的正确累计。
- 可与 `Dungreed Gold Boon` 同时使用；同时使用时购买食物也会按金币 Mod 的规则增加余额。

## 安装

1. 为 32 位 Mono 版 Dungreed 安装
   [BepInEx 5.4.23.6 x86](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6)。
2. 下载本仓库 GitHub Release 中的 `DungreedFreeEating.zip`，或直接下载
   `dist/DungreedFreeEating.dll`。
3. 将 `DungreedFreeEating.dll` 放入：

   ```text
   Dungreed\BepInEx\plugins\DungreedFreeEating.dll
   ```

4. 启动游戏。`BepInEx\LogOutput.log` 中出现
   `Free Eating enabled` 即表示已加载。

卸载时退出游戏并删除该 DLL。

## 兼容性

- 游戏：Steam Windows 版 Dungreed，AppID `753420`
- 验证版本：游戏 build `12998126`
- 加载器：BepInEx `5.4.23.6`（x86）
- 插件版本：`1.1.0`

这是 BepInEx 代码插件。当前 Dungreed 官方 Steam 创意工坊是
“Custom Costume WorkShop”，客户端上传流程只接受 `metadata.json` 和 PNG 服装资源，
并固定使用 `Costume` 标签；它不会加载或执行插件 DLL。因此本 Mod 只能通过 GitHub
Release 分发，不能作为可执行 Steam 工坊物品上传。若游戏未来开放代码 Mod 工坊，
本仓库的 `dist` 目录仍可作为发布包输入。

## 从源码构建

需要 .NET SDK 8、已安装 BepInEx 的 Dungreed 目录：

```powershell
dotnet build .\DungreedFreeEating.csproj -c Release `
  -p:DungreedDir="D:\steam\steamapps\common\Dungreed" `
  -p:BepInExCoreDir="D:\steam\steamapps\common\Dungreed\BepInEx\core"
```

生成的程序集位于 `bin\Release\netstandard2.0\DungreedFreeEating.dll`。

