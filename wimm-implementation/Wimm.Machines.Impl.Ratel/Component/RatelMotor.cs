using Wimm.Machines.Component;
using Wimm.Machines.Impl.Ratel.I2C;
using Wimm.Common;

namespace Wimm.Machines.Impl.Ratel.Component
{
    /// <summary>
    /// I2Cフレームの特定バイトに速度値を書き込むモーターモジュール。
    /// 速度値(-1.0〜1.0)をsigned byte (-127〜127)に変換してフレームに書き込む。
    /// 実際のI2C送信はRatelControlProcess.Dispose()でまとめて行われる。
    /// </summary>
    internal class RatelMotor : Motor
    {
        private RatelI2CFrame I2CFrame { get; }

        /// <summary>書き込み先のI2Cデータフレームインデックス (RatelI2CIndexの定数を使用)</summary>
        private int I2CIndex { get; }

        private Func<double> SpeedModifierProvider { get; }

        public RatelMotor(
            string name,
            string description,
            RatelI2CFrame frame,
            int i2cIndex,
            Func<double> speedModifierProvider
        ) : base(name, description)
        {
            I2CFrame = frame;
            I2CIndex = i2cIndex;
            SpeedModifierProvider = speedModifierProvider;
        }

        private void RotationImpl(double speed)
        {
            speed = Math.Clamp(speed, -1, 1) * SpeedModifierProvider();
            // -1.0〜1.0 を signed byte (-127〜127) に変換し、unsigned byte として格納
            I2CFrame.Data[I2CIndex] = (byte)(sbyte)(speed * 127);
        }

        public override Feature<Action<double>> RotationFeature => new(
            Motor.RotationFeatureName,
            "モーターを回転させます。\n\n[引数]\n- double speed - 範囲 -1 ~ 1 です。",
            RotationImpl
        );

        public override string ModuleName => "ラーテル モーター";
        public override string ModuleDescription => "ラーテル I2C通信によるモーター制御モジュール";
    }
}
