-- ラーテル ボタンマッピング
-- map({keys}, {buttons}, action) : ボタンを押している間 action を毎ティック呼び出す
--
-- buttons 参照: https://github.com/amerkoleci/Vortice.Windows/blob/main/src/Vortice.XInput/GamepadButtons.cs

-- 十字キー上下: ベッド上下制御
map({}, {buttons.DPadUp},   bed_up)
map({}, {buttons.DPadDown}, bed_down)

-- B ボタン: ベッド自動/手動切替
-- 押している間 0x80 を送信 → 離した瞬間に TVRC_main2 がトグルを検知
map({}, {buttons.B}, bed_auto_toggle)

-- 右スティック押し込み: 移動/アームモード切替
-- 押している間 0x80 を送信 → 離した瞬間に TVRC_main2 がトグルを検知
map({}, {buttons.RightThumb}, mode_switch)
