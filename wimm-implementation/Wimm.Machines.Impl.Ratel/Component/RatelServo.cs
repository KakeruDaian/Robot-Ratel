using Wimm.Machines.Component;
using Wimm.Machines.Impl.Ratel.I2C;
using Wimm.Common;

namespace Wimm.Machines.Impl.Ratel.Component
{
    /// <summary>
    /// I2Cフレームの十字キーバイト (index 5) にベッド上下制御値を書き込むモジュール。
    ///
    /// TVRC_main2 は data[5](十字キー) の値で以下を判定する:
    ///   0    → ベッド角度+1 (上方向)
    ///   80   → ベッド角度-1 (下方向)
    ///   0xFF → 変化なし (ニュートラル)
    ///
    /// RatelControlProcess 開始時に ResetToDefault() で 0xFF にリセットされるため、
    /// このモジュールが呼ばれない制御サイクルは自動的にニュートラルになる。
    /// </summary>
    internal class RatelServo : Motor
    {
        private RatelI2CFrame I2CFrame { get; }

        public RatelServo(
            string name,
            string description,
            RatelI2CFrame frame
        ) : base(name, description)
        {
            I2CFrame = frame;
        }

        private void RotationImpl(double speed)
        {
            // speed > 0 → 上 (0), speed < 0 → 下 (80), それ以外 → ニュートラル (0xFF)
            if (speed > 0.1)
                I2CFrame.Data[RatelI2CIndex.DPad] = 0;
            else if (speed < -0.1)
                I2CFrame.Data[RatelI2CIndex.DPad] = 80;
            else
                I2CFrame.Data[RatelI2CIndex.DPad] = 0xFF;
        }

        public override Feature<Action<double>> RotationFeature => new(
            Motor.RotationFeatureName,
            "ベッドを上下させます。\n\n[引数]\n- double speed - 正値で上昇、負値で下降、0でニュートラル",
            RotationImpl
        );

        public override string ModuleName => "ラーテル ベッド制御";
        public override string ModuleDescription => "ラーテルのベッド上下をI2C経由で制御するモジュール";
    }
}
