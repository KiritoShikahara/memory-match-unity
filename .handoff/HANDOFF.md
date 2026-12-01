# 引き継ぎ (2026-12-01 / main)

次の一手: Unity で `Assets/Scenes/CardMatch.unity` を Play し、目視・効果音を確認する

## 完了
- specs 001〜004 を Spec Kit/TDD で実装（tasks.md 全項目完了、最新 8af5c68）
  - 001 神経衰弱 4×4（MemoryMatch.unity）
  - 002 ペアめくりパーティ 24枚・演出（CardMatch.unity）
  - 003 クロック/ヘブンズゲート画像デッキ（ImageCard.unity）
  - 004 タイトル・ゲーム選択画面（Title.unity）

## 残り（手動確認のみ）
- CardMatch.unity の実機プレイ目視（specs/002-smb3-card-match/verification.md:14）
- 効果音の聞こえ方（specs/002-smb3-card-match/verification.md:26）
- ゲーム選択画面の目視（specs/004-game-select-menu/verification.md:8）

## 再開に必要なもの
- Unity Editor、akiojin/unity-cli（Bridge と版一致を確認）
- `gh` ログイン済みであること
