# memory-match-unity

神経衰弱（メモリーマッチ）をSPEC駆動・TDD・unity-cliで開発するUnityプロジェクト。

## シーン（`Assets/Scenes/`）

| シーン | 内容 | 仕様 |
|---|---|---|
| `Title.unity` | タイトル・ゲーム選択 | `specs/004-game-select-menu/` |
| `MemoryMatch.unity` | 神経衰弱 4×4 | `specs/001-memory-match/` |
| `CardMatch.unity` | ペアめくりパーティ（24枚・演出） | `specs/002-smb3-card-match/` |
| `ImageCard.unity` | クロック/ヘブンズゲート画像デッキ | `specs/003-image-card-mode/` |

## テスト

`unity-cli test --mode editmode` / `--mode playmode`（テストは `Assets/Tests/`）
