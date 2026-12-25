[English](README.en.md)

# LWF Pinned Slots

**Lazy Witch's Factory** 所持品欄の固定位置を見やすく、ドラッグで入れ替える MOD

![LWF Pinned Slots](img/icon.png)

**[最新版をダウンロード](https://github.com/KiyonakaNata/lwf-pinned-slots/releases/latest)** ／ **[Thunderstore](https://thunderstore.io/c/lazy-witchs-factory/p/KiyonakaNata/LwfPinnedSlots/)**（MOD管理ソフトでお手軽導入）

> **2.0 から**（ゲーム本体 ver0.31 以降）
> - 場所の固定は本体の機能（設定 → 一般 → 所持品ホットバー整列 → **固定位置**）
> - この MOD は「固定位置」のときだけ働く。足すのは下の 2 つ
> - 1.x は ver0.31 でアイコンがキーとずれる。2.0 に更新

---

## できること

### 在庫 0 の枠

![在庫 0 の枠](img/pin-keep.webp)

- その品目の薄いアイコンと「0」
- 1 個なら「1」

### 入れ替え

- 枠をドラッグして別の枠へ → 固定位置が入れ替わる
- 左詰め中に落とすと、その並びで固定位置に切り替わる

### 1.x から

- 1.x の cfg の固定は、初回起動で本体の固定位置へ写す（本体の整列を変えていれば写さない）

---

## 入れかた（手で入れる場合）

1. **BepInEx 5** を入れる — [配布元](https://github.com/BepInEx/BepInEx/releases)
   - `BepInEx_win_x64_5.4.x.zip` を落とす
   - 中身をゲームのフォルダ（`LazyWitchsFactory.exe` と同じ場所）へ展開する

     > **ゲームのフォルダの場所**（Steam）
     > ライブラリでゲームを右クリック → 管理 → ローカルファイルを閲覧

2. 一度ゲームを起動して終了すると、`BepInEx/plugins` などが作られる
3. このMODの zip の中の `LwfPinnedSlots.dll` を **`BepInEx/plugins/` に入れる**
4. ゲームを起動し、設定 → 一般 → 所持品ホットバー整列 → 整列方法 を **固定位置** にする

## 消しかた

**このMODだけ消す**

- `BepInEx/plugins/LwfPinnedSlots.dll`
- 設定も消すなら `BepInEx/config/kiyonakanata.lwfpinnedslots.cfg`

**BepInEx ごと消す**（他のMODも全部止まる）

- `BepInEx` フォルダ
- ゲームのフォルダにある `winhttp.dll`、`doorstop_config.ini`、`.doorstop_version`

---

## 設定

`BepInEx/config/kiyonakanata.lwfpinnedslots.cfg`（ゲームを一度起動すると作られる）

枠の順は本体の設定。cfg にはない

**[1. General]**

| 項目 | 既定 | 値 |
|---|---|---|
| Enabled | `true` | |

**[3. View]**

| 項目 | 既定 | 値 |
|---|---|---|
| Show 0 and 1 on pinned slots | `true` | |
| Empty pinned slot icon brightness (%) | `35` | 0〜100 |

---

## 動作の条件

| | |
|---|---|
| Lazy Witch's Factory | **ver 0.34.1** で動作確認（0.31.0 以降） |
| BepInEx | **5.4.23.5** で確認（5.4.x なら動くはず） |

本体の更新で動かなくなったら、このMODの寿命なので消すこと

## うまく動かないとき

まず `BepInEx/LogOutput.log` を見る

| 症状 | いまどうなっているか |
|---|---|
| `[boot] LWF Pinned Slots ...` が無い | **読まれていない** — DLL の置き場所を確認 |
| 薄いアイコンが出ない | 本体の整列が **左詰め**。固定位置にする |

**不具合の報告**には次の2つを添えること

- 画面の写真
- `BepInEx/LogOutput.log`

---

## 免責

- **非公式のMOD** — 公式のサポート対象外
- MODを入れた状態で起きた不具合・クラッシュ・セーブデータの破損などは自己責任
- [公式のMODに関する方針](https://store.steampowered.com/news/app/3971650/view/699897618302503133)に従って作成

ソースコードは MIT ライセンス（`img/` のスクリーンショットはゲーム画面の写しで、権利は開発元に帰属）
