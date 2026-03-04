# Windows環境での.NETプロジェクト ビルド・デプロイ手順

このドキュメントでは、Windows環境において `dotnet-install.ps1` を使用して.NET SDKをインストールし、本リポジトリの `Minimal9` プロジェクトをビルドしてデプロイするまでの手順を解説します。

## 推奨する.NETのバージョンとその理由

本手順では **.NET 9.0** を選択・推奨します。

**理由:**
1. **プロジェクトの依存関係**: 本リポジトリのプロジェクト (`Minimal9.csproj`) がすでに `<TargetFramework>net9.0</TargetFramework>` を指定して構成されているためです。
2. **ASP.NET Coreの大幅な機能強化**: .NET 9ではASP.NET Core周りに大きな変更・改善が入っています。例えば、ビルトインのOpenAPIドキュメント生成サポート（外部のSwagger依存からの脱却）、AOT（Ahead-Of-Time）コンパイルのさらなる最適化、パフォーマンスの向上などが挙げられます。
3. .NET 8はLTS（長期サポート）ですが、最新のASP.NET Coreの機能とプロジェクトの既存設定を最大限に活かすためには、STS（標準期間サポート）の.NET 9が最適です。

---

## 1. .NET SDK のインストール (`dotnet-install.ps1`)

Windows環境でPowerShellスクリプトを使用して.NET SDKをインストールします。
PowerShellを開き（必要に応じて管理者権限で実行し）、以下のコマンドを順に実行してください。

```powershell
# 1. dotnet-install.ps1 スクリプトのダウンロード
Invoke-WebRequest -Uri "https://dot.net/v1/dotnet-install.ps1" -OutFile "dotnet-install.ps1"

# 2. スクリプトの実行（.NET 9.0 の最新SDKをインストール）
# ※ 実行ポリシーの制限でスクリプトが実行できない場合は `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass` を実行してから行ってください。
.\dotnet-install.ps1 -Channel "9.0"

# 3. 環境変数 PATH への追加
# インストール先はデフォルトで "$env:USERPROFILE\AppData\Local\Microsoft\dotnet" となります。
$dotnetPath = "$env:USERPROFILE\AppData\Local\Microsoft\dotnet"
$currentPath = [Environment]::GetEnvironmentVariable("PATH", "User")
if ($currentPath -notmatch [regex]::Escape($dotnetPath)) {
    [Environment]::SetEnvironmentVariable("PATH", "$currentPath;$dotnetPath", "User")
    Write-Host "PATH環境変数を更新しました。新しい設定を反映するため、PowerShellを再起動してください。"
}
```

PowerShellを再起動後、以下のコマンドでインストールが正しく完了したか確認します。

```powershell
dotnet --version
# 出力例: 9.0.100 など
```

---

## 2. プロジェクトのビルド

コマンドプロンプトまたはPowerShellで、リポジトリの `Minimal9` ディレクトリに移動し、ビルドを行います。

```powershell
# プロジェクトのディレクトリに移動
cd Minimal9

# パッケージ（依存関係）の復元
dotnet restore

# プロジェクトのビルド (Release ビルド)
dotnet build --configuration Release
```

エラーなくビルドが完了すれば成功です。

---

## 3. プロジェクトのデプロイ (発行)

Windowsマシン上で実行するためのデプロイモジュール（発行ファイル）を作成します。

### 3.1. フレームワーク依存 (Framework-Dependent) の発行
デプロイ先のWindowsマシンに.NET 9ランタイムがインストールされている場合は、こちらの方法が適しています。出力サイズが小さくなります。

```powershell
dotnet publish --configuration Release --output .\publish
```

### 3.2. 自己完結型 (Self-Contained) の発行
デプロイ先のWindowsマシンに.NETランタイムがインストールされていない場合や、ランタイムのバージョンに依存したくない場合は、自己完結型として発行します（出力サイズは大きくなります）。

```powershell
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output .\publish
```

---

## 4. デプロイ済みアプリケーションの実行

発行されたファイルをWindowsマシンに配置し（上記手順の場合は `publish` フォルダ内）、実行します。

```powershell
# 発行フォルダに移動
cd .\publish

# 実行ファイル (.exe) を起動
.\Minimal9.exe
```

アプリケーションが起動し、コンソールに待ち受けURL（例: `http://localhost:5000`）が表示されます。ブラウザなどでアクセスして動作を確認してください。
