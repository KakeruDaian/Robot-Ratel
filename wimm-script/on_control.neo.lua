-- ラーテル 毎制御ティック処理 (50ms ごとに呼び出される)
-- アナログスティック入力はここで処理する
--
-- 利用可能な変数:
--   gamepad : Vortice.XInput.Gamepad  (スティック値は -32768〜32767)
--   input   : Wimm.Model.Control.Script.InputSupporter
--   modules : StructuredModules のルート

local THUMB_MAX = 32767.0

-- 左スティックY: 前後進
-- TVRC_main2 の加速ランプ (count/accel_time) はファームウェア側で処理される
local forward = gamepad.LeftThumbY / THUMB_MAX
modules.crawlers.forward.rotate(forward)

-- 左スティックX: 旋回
-- TVRC_main2 が X/Y の組み合わせで信地旋回・超信地旋回を自動判定する
local turn = gamepad.LeftThumbX / THUMB_MAX
modules.crawlers.turn.rotate(turn)

-- 右スティックX: カメラ水平 (rate制御、TVRC_main2 が角度に積分)
local camera = gamepad.RightThumbX / THUMB_MAX
modules.camera.head.rotate(camera)
