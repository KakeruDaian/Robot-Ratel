# wimm-implementation

ラーテルの Wimm Machine 実装 (C#) です。
ビルドして生成された DLL を Wimm に読み込ませることで、Wimm からラーテルを操作できるようになります。

## プロジェクト構成

```
Wimm.Machines.Impl.Ratel/
├ Ratel.cs              ← Machine 本体。モジュール構成と制御ループを定義
├ Component/            ← 各モジュールの実装
│  ├ RatelMotor.cs      ← 連続軸制御 (前後進・旋回・カメラ)
│  ├ RatelServo.cs      ← ベッド上下制御 (0/80/0xFF の3値)
│  └ RatelToggleButton.cs ← モード切替・ベッド自動切替 (0x80トグル)
└ I2C/
   └ RatelI2CFrame.cs   ← 20バイト I2C フレームとインデックス定数の定義
```

## 依存 DLL

`dll/` フォルダに格納されており、ビルド時に自動で参照される。

| DLL | 役割 |
|-----|------|
| `Wimm.Common.dll` | Wimm 共通ライブラリ |
| `Wimm.Machines.dll` | Machine / Motor / ServoMotor などの基底クラス |
| `Wimm.Machines.TpipForRasberryPi.dll` | TPIP4 接続管理・I2C/CAN 送信 API |

これらは `C:\Projects\Wimm` のビルド成果物です。Wimm 本体を更新した場合は `dll/` を差し替えること。

## ビルド

`Wimm.Machines.Impl.Ratel.sln` を Visual Studio で開いてビルドする。
配置手順はリポジトリルートの [README.md](../README.md) を参照。
