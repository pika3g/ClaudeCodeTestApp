# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 製品概要

- `docs/UI/pdl.png` の UI を模倣する（PharmaDoc LeafChecker 風の PDF チェックツール）

## 言語設定

- ユーザーとのやり取りはすべて日本語で行うこと

## プロジェクトの技術スタック

- C# / .NET Framework 4.8（旧形式 .csproj）
- Windows Forms（System.Windows.Forms）
- Visual Studio / MSBuild でビルド

## ビルド・実行コマンド

```bat
build.bat           # デバッグビルド（既定）→ 完了後に exe を自動起動
build.bat Release   # リリースビルド → 完了後に exe を自動起動
```

- ビルドには Visual Studio（MSBuild）が必要。build.bat は vswhere で MSBuild パスを自動検出する
- 出力先: `ClaudeCodeTestApp\bin\{Debug|Release}\ClaudeCodeTestApp.exe`

## アーキテクチャ

- **エントリポイント**: `Program.cs` — `MainForm` を起動する標準的な WinForms スタートアップ
- **メインウィンドウ**: `MainForm.cs` + `MainForm.Designer.cs` — partial class パターン（Designer ファイルはデザイナ生成コード）
- ソリューションにはプロジェクトが1つ（`ClaudeCodeTestApp`）のみ

## UI 仕様リファレンス

- `docs/UI/pdl.png` — 模倣対象の UI スクリーンショット

## コーディング規約

- C# 標準命名規則（PascalCase: クラス・メソッド・プロパティ、camelCase: ローカル変数・引数）
- UI テキストは日本語で記述する

## ディレクトリ構成の方針

- ソリューションファイル（.sln）はリポジトリルートに配置
- プロジェクトごとにサブフォルダを分ける
- UI 仕様画像は `docs/UI/` に配置
