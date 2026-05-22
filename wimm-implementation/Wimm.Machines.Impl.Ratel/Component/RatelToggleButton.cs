using Wimm.Machines.Component;
using Wimm.Machines.Impl.Ratel.I2C;
using Wimm.Common;

namespace Wimm.Machines.Impl.Ratel.Component
{
    /// <summary>
    /// ボタン押下中に 0x80(128) を送信し続けるモジュール。
    ///
    /// TVRC_main2 はあるバイトの値が「前フレームと比べて128減った」ときにトグルを検知する。
    ///   例: 押している間 → 0x80 / 離した瞬間(フレームリセットで0に戻る) → 128-0=128 → トグル発火
    ///
    /// 対応する操作:
    ///   - 移動/アームモード切替 (RightStickPress)
    ///   - ベッド自動/手動切替   (ButtonB)
    /// </summary>
    internal class RatelToggleButton : Motor
    {
        private RatelI2CFrame I2CFrame { get; }
        private int I2CIndex { get; }

        public RatelToggleButton(
            string name,
            string description,
            RatelI2CFrame frame,
            int i2cIndex
        ) : base(name, description)
        {
            I2CFrame = frame;
            I2CIndex = i2cIndex;
        }

        private void ActivateImpl(double _)
        {
            // 呼ばれている間(ボタン押下中) 0x80 を保持する。
            // ControlProcess リセット時に 0 へ戻るので、
            // TVRC_main2 はボタンを離した瞬間の 128→0 変化でトグルを検知する。
            I2CFrame.Data[I2CIndex] = 0x80;
        }

        public override Feature<Action<double>> RotationFeature => new(
            Motor.RotationFeatureName,
            "ボタン押下中に 0x80 を送信します。TVRC_main2 のトグル検知用。",
            ActivateImpl
        );

        public override string ModuleName => "ラーテル トグルボタン";
        public override string ModuleDescription => "TVRC_main2のトグル検知に使用するボタンモジュール";
    }
}
