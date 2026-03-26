# ps.exe - ウィンドウなしランチャー

Win+R などから各種アプリをコマンドウィンドウなしで起動するツール。
`WinExe` としてビルドするため、cmd.exe を経由せず実行される。

## 動作要件

- Windows 10/11
- ビルド時: [.NET SDK](https://dotnet.microsoft.com/download) 10.0 以上

## ビルド

### 方法A: 依存あり（小サイズ / .NET ランタイムが必要）

```cmd
cd ps_launcher
dotnet publish -c Release -r win-x64 --self-contained false -o .\ps_out
```

出力: `ps_out\` フォルダ（`ps.exe`, `ps.dll`, `ps.deps.json`, `ps.runtimeconfig.json`）
**フォルダごと**配置先にコピーすること。

### 方法B: 単一ファイル（大サイズ / ランタイム不要）

```cmd
cd ps_launcher
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o .\ps_single
```

出力: `ps_single\ps.exe` 単体（約36MB）
`ps.exe` 1ファイルだけ配置先にコピーすればよい。

## インストール（PATH への追加）

ビルド後、exe を PATH の通ったフォルダに配置する。

例: `C:\tools\` を PATH に追加している場合

**方法A の場合:**
```cmd
xcopy /E /I ps_out C:\tools\ps_out
```
※ `ps_out\ps.exe` を実行するようにショートカットや呼び出し元を設定する。

**方法B の場合:**
```cmd
copy ps_single\ps.exe C:\tools\ps.exe
```

## 実行方法

### Win+R から

```
ps code "E:\path\to\file"
```

コマンドウィンドウが表示されずに VS Code が開く。

### コマンドプロンプト / PowerShell から

```cmd
ps code "E:\path\to\file"
```

### 対応コマンド

| 引数 | 動作 |
|------|------|
| `code <パス>` | 指定パスを VS Code で開く |

## ファイル構成

```
ps_launcher/
├── Program.cs        # エントリポイント
├── ps.csproj         # プロジェクト設定（OutputType: WinExe）
└── README.md         # このファイル
```
