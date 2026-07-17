using Wimm.Machines.TpipForRasberryPi.Import;

namespace Wimm.Machines.Impl.Ratel.I2C
{
    /// <summary>
    /// TPIP4ボードからArduino Nano (I2Cスレーブアドレス: 0x55) へ送信する20バイトのデータフレーム。
    /// Arduino NanoはこのデータをSerialに変換してTVRC_main2へ転送する。
    ///
    /// データフォーマットの詳細は仕様書.mdを参照。
    /// </summary>
    internal class RatelI2CFrame
    {
        /// <summary>Arduino NanoのI2Cスレーブアドレス</summary>
        public const int SlaveAddress = 0x55;

        /// <summary>送信データのバイト数</summary>
        public const int DataLength = 20;

        /// <summary>
        /// Send_I2Cdata の第1引数(ボード番号)。
        /// 動作実績のあるRRC(レスコン)側の手書きI2C送信が -1 を渡しているため、それに合わせる。
        /// (以前は 0 だったが実機が無反応だった。RRC: TPJT_Send_I2Cdata(-1, buf, 0x55, 20))
        /// </summary>
        public const int TpipBoardNumber = -1;

        /// <summary>送信データバッファ</summary>
        public byte[] Data { get; } = new byte[DataLength];

        /// <summary>
        /// データを各軸のニュートラル状態にリセットする。
        /// ControlProcessの開始時に呼び出すこと。
        /// </summary>
        public void ResetToDefault()
        {
            Array.Clear(Data, 0, DataLength);
            // 十字キーは 0(上)/80(下) 以外がニュートラルなので 0xFF に設定
            Data[RatelI2CIndex.DPad] = 0xFF;
        }

        /// <summary>
        /// DataバッファをTPIP4ボード経由でArduino NanoにI2C送信する。
        /// </summary>
        /// <returns>送信成功でtrue</returns>
        public bool Send()
        {
            return TPJT4.NativeMethods.Send_I2Cdata(TpipBoardNumber, Data, SlaveAddress, DataLength) != 0;
        }
    }

    /// <summary>
    /// I2Cデータフレームの各バイトのインデックス定義。
    /// TVRC_I2CtoSrl.ino と TVRC_main2.ino のデータマッピングに基づく。
    /// </summary>
    internal static class RatelI2CIndex
    {
        /// <summary>左スティックX軸 → 旋回制御 (signed: -127=左旋回, +127=右旋回)</summary>
        public const int LeftStickX = 0;

        /// <summary>左スティックY軸 → 前後進制御 (signed: -127=後退, +127=前進)</summary>
        public const int LeftStickY = 1;

        public const int LT = 2;

        /// <summary>右スティックX軸 → カメラ水平制御 (signed, rate制御: TVRC_main2が角度に積分)</summary>
        public const int RightStickX = 3;

        public const int RightStickY = 4;

        /// <summary>十字キー → ベッド上下制御 (0=上, 80=下, その他=ニュートラル)</summary>
        public const int DPad = 5;

        public const int ButtonA = 6;

        /// <summary>Bボタン → ベッド自動/手動切替 (128の変化でトグル)</summary>
        public const int ButtonB = 7;

        public const int ButtonX = 8;
        public const int ButtonY = 9;
        public const int LB = 10;
        public const int RB = 11;
        // 12, 13: 未使用
        public const int LeftStickPress = 14;

        /// <summary>右スティック押し込み → 移動/アームモード切替 (128の変化でトグル)</summary>
        public const int RightStickPress = 15;
        // 16-19: 未使用
    }
}
