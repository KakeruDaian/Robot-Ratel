using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using Wimm.Common;
using Wimm.Common.Setting;
using Wimm.Machines.Extension;
using Wimm.Machines.Impl.Ratel.Component;
using Wimm.Machines.Impl.Ratel.I2C;
using Wimm.Machines.TpipForRasberryPi;
using Wimm.Machines.TpipForRasberryPi.Import;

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
    public class Ratel : Machine, IPowerVoltageProvidable
    {
        public override string Name => "ラーテル";
        public override string ControlSystem => "Tpip4RP";
        public override ConnectionState ConnectionStatus => TPJT4.NativeMethods.get_com_mode() switch
        {
            0 => ConnectionState.Offline,
            1 => ConnectionState.ConnectionReady,
            2 or 3 => ConnectionState.Connecting,
            4 => ConnectionState.Online,
            _ => ConnectionState.Unknown
        };

        public IPowerVoltageProvidable.VoltageInfo[] Voltages
        {
            get
            {
                var data = new TPJT4.INP_DT_STR[1];
                TPJT4.NativeMethods.get_sens(data, Marshal.SizeOf<TPJT4.INP_DT_STR>());
                return [new IPowerVoltageProvidable.VoltageInfo("Control", data[0].batt / 1000.0, 0, 30)];
            }
        }

        private bool TpipInitialized { get; }
        private HwndSource? Hwnd { get; }

        // I2Cフレーム (20バイト) : 全モジュールがこのフレームを共有して書き込む
        private RatelI2CFrame I2CFrame { get; } = new RatelI2CFrame();

        public Ratel(MachineConstructorArgs? args) : base(args)
        {
            MachineConfig.AddRegistries(
                new ConfigItemRegistry("TPIP4RP_IP_Address", "192.168.0.200")
            );
            TpipInitialized = false;
            if (args is not null)
            {
                Hwnd = HwndSource.FromHwnd(args.HostingWindowHandle);
                var ipAddress = MachineConfig.GetValueOrDefault("TPIP4RP_IP_Address") as string ?? string.Empty;
                args.Logger.Info($"接続先IPアドレス:{ipAddress}");
                TPJT4.NativeMethods.init(ipAddress, Hwnd.Handle);
                TpipInitialized = true;
            }
            Camera = new Tpip4Camera(Hwnd, "フロント", "バック");
            StructuredModules = CreateStructuredModules(() => SpeedModifier);
        }

        public override void Dispose()
        {
            GC.SuppressFinalize(this);
            if (TpipInitialized) TPJT4.NativeMethods.close();
            Hwnd?.Dispose();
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
                            new RatelServo(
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
