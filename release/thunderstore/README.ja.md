# LWF Pinned Slots（Thunderstore 用 README の日本語対訳）

同梱しない。英語版 `README.md` の中身を確認するための控え。

---

# LWF Pinned Slots

**Lazy Witch's Factory** の所持品欄の固定位置を見やすく、ドラッグで入れ替える MOD。

2.0 から（ゲーム本体 ver0.31 以降）:

- 場所の固定は本体の機能（設定 → 一般 → 所持品ホットバー整列 → **固定位置**）
- この MOD は「固定位置」のときだけ働く。足すのは下の 2 つ
- 1.x は ver0.31 でアイコンがキーとずれる。2.0 に更新

## 在庫 0 の枠

- その品目の薄いアイコンと「0」
- 1 個なら「1」

![在庫 0 の枠](動画: pin-keep.webp)

## 入れ替え

- 枠をドラッグして別の枠へ → 固定位置が入れ替わる
- 左詰め中に落とすと、その並びで固定位置に切り替わる

## 1.x から

- 1.x の cfg の固定は、初回起動で本体の固定位置へ写す（本体の整列を変えていれば写さない）

---

設定は `BepInEx/config/kiyonakanata.lwfpinnedslots.cfg`。詳しくは [GitHub](https://github.com/KiyonakaNata/lwf-pinned-slots)。

Lazy Witch's Factory **ver 0.34.1** で動作確認（0.31.0 以降）。非公式のMOD、公式のサポート対象外。
