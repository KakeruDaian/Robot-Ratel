-- ラーテル 関数定義ファイル
-- 制御スクリプトから呼び出す関数をここに定義する

-- ---- 走行 ----

-- 前進 (speed: 0〜1)
function go_straight(speed)
    modules.crawlers.forward.rotate(speed or 1)
end

-- 後退 (speed: 0〜1)
function go_back(speed)
    modules.crawlers.forward.rotate(-(speed or 1))
end

-- 右旋回 (speed: 0〜1)
function turn_right(speed)
    modules.crawlers.turn.rotate(speed or 1)
end

-- 左旋回 (speed: 0〜1)
function turn_left(speed)
    modules.crawlers.turn.rotate(-(speed or 1))
end

-- ---- ベッド ----

-- ベッド上昇
function bed_up()
    modules.bed.angle.rotate(1)
end

-- ベッド下降
function bed_down()
    modules.bed.angle.rotate(-1)
end

-- ベッド自動/手動切替
-- ボタンを押し続けている間 0x80 を送信し、離した瞬間に TVRC_main2 がトグルを検知する
function bed_auto_toggle()
    modules.bed.auto.rotate(1)
end

-- ---- モード ----

-- 移動モード / アームモード 切替
-- ボタンを押し続けている間 0x80 を送信し、離した瞬間に TVRC_main2 がトグルを検知する
function mode_switch()
    modules.mode.switch.rotate(1)
end
