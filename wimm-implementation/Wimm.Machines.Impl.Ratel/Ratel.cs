using Wimm.Machines.TpipForRasberryPi;
using System.Collections.Immutable;
using Wimm.Machines.Impl.Ratel.Component;
using Wimm.Machines.Impl.Ratel.I2C;
using Wimm.Common;

namespace Wimm.Machines.Impl.Ratel
{
    /// <summary>
    /// ラーテルのWimm Machine実装。
    ///
    /// 通信経路:
    ///   PC → TPIP4 → I2C (0x55) → Arduino Nano → Serial → Arduino (TVRC_main2)
    ///
    /// Wimmの制御ループ(50ms周期)ごとに:
    ///   1. RatelControlProcess生成時にI2Cフレームをニュートラルにリセット
    ///   2. Luaスクリプトが各モジュールのfeatureを呼び出してフレームに値をセット
    ///   3. RatelControlProcess.Dispose()でフレームをI2C送信
    /// </summary>
    [LoadTarget]
    public class Ratel : TpipForRasberryPiMachine
    {
        public override string Name => "ラーテル";

        // I2Cフレーム (20バイト) : 全モジュールがこのフレームを共有して書き込む
        private RatelI2CFrame I2CFrame { get; } = new RatelI2CFrame();

        public Ratel(MachineConstructorArgs? args) : base(args)
        {
            Camera = new Tpip4Camera("フロント", "バック");
            if (args is not null && Camera is Tpip4Camera camera) { Hwnd?.AddHook(camera.WndProc); }
            StructuredModules = CreateStructuredModules(() => SpeedModifier);
        }

        private ModuleGroup CreateStructuredModules(Func<double> speedModifierProvider)
        {
            return new ModuleGroup("modules",
                ImmutableArray.Create(
                    // 足回り: 左スティックX=旋回, Y=前後進
                    new ModuleGroup("crawlers",
                        [],
                        [
                            new RatelMotor(
                                "forward", "前後進",
                                I2CFrame, RatelI2CIndex.LeftStickY,
                                speedModifierProvider
                            ),
                            new RatelMotor(
                                "turn", "旋回",
                                I2CFrame, RatelI2CIndex.LeftStickX,
                                speedModifierProvider
                            ),
                        ]
                    ),
                    // カメラ: 右スティックXでrate制御 (TVRC_main2が角度に積分)
                    new ModuleGroup("camera",
                        [],
                        [
                            new RatelMotor(
                                "head", "カメラヘッド水平",
                                I2CFrame, RatelI2CIndex.RightStickX,
                                speedModifierProvider
                            ),
                        ]
                    ),
                    // ベッド: 十字キーで上下制御、Bボタンで自動/手動切替
                    new ModuleGroup("bed",
                        [],
                        [
                            new RatelBedControl(
                                "angle", "ベッド上下",
                                I2CFrame
                            ),
                            new RatelToggleButton(
                                "auto", "ベッド自動/手動切替",
                                I2CFrame, RatelI2CIndex.ButtonB
                            ),
                        ]
                    ),
                    // モード切替: 移動モード ⇔ アームモード
                    new ModuleGroup("mode",
                        [],
                        [
                            new RatelToggleButton(
                                "switch", "移動/アームモード切替",
                                I2CFrame, RatelI2CIndex.RightStickPress
                            ),
                        ]
                    )
                ),
                []
            );
        }

        protected override ControlProcess StartControlProcess()
        {
            return new RatelControlProcess(this);
        }

        /// <summary>
        /// 1制御サイクルを表すクラス。
        /// 生成時にI2Cフレームをリセットし、Dispose時にI2C送信する。
        /// </summary>
        private class RatelControlProcess : ControlProcess
        {
            private Ratel Ratel { get; }

            public RatelControlProcess(Ratel ratel)
            {
                Ratel = ratel;
                // サイクル開始時にフレームをニュートラル状態にリセット
                Ratel.I2CFrame.ResetToDefault();
            }

            public override void Dispose()
            {
                // Luaスクリプトによる書き込みが完了した後、フレームをI2C送信
                Ratel.I2CFrame.Send();
                base.Dispose();
            }
        }
    }
}
