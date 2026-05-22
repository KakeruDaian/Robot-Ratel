# wimm-script

Wimm がラーテルを制御する際に使用する Lua スクリプト群です。
操作のカスタマイズはここを編集します。

## ファイル一覧

| ファイル | タイミング | 役割 |
|----------|-----------|------|
| `definition.neo.lua` | 制御開始時に読み込み | 関数定義・グローバル変数。操作関数を追加・変更するときはここを編集する |
| `initialize.neo.lua` | 制御開始時に一度だけ実行 | 初期化処理 |
| `control_map.neo.lua` | 毎ティック (50ms) | ボタン押下と関数のマッピング。ボタン割り当てを変えるときはここを編集する |
| `on_control.neo.lua` | 毎ティック (50ms) | アナログスティックなど複雑な入力処理 |

## 編集のポイント

**ボタン割り当てを変えたい** → `control_map.neo.lua`
```lua
map({}, {buttons.DPadUp}, bed_up)   -- 十字キー上 → ベッド上昇
```

**操作の挙動を変えたい** → `definition.neo.lua` の関数を編集
```lua
function bed_up()
    modules.bed.angle.rotate(1)
end
```

**アナログスティックの感度を変えたい** → `on_control.neo.lua`
```lua
local THUMB_MAX = 32767.0   -- この値を小さくすると感度が上がる
```

## 利用できる変数 (on_control / control_map)

| 変数 | 型 | 内容 |
|------|----|------|
| `gamepad` | Vortice.XInput.Gamepad | スティック・ボタン入力 |
| `input` | InputSupporter | IsLeftThumbUp() などのヘルパー |
| `modules` | ModuleGroup | ラーテルの各モジュール |
| `buttons` | GamepadButtons | ボタン定数 (buttons.A, buttons.DPadUp 等) |

## モジュール一覧

| モジュール | 操作 |
|-----------|------|
| `modules.crawlers.forward` | 前後進 |
| `modules.crawlers.turn` | 旋回 |
| `modules.camera.head` | カメラ水平 |
| `modules.bed.angle` | ベッド上下 |
| `modules.bed.auto` | ベッド自動/手動切替 |
| `modules.mode.switch` | 移動/アームモード切替 |
