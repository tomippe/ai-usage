# AI Usage 紹介ページ設定

## 公開ステータス

**公開済み**（`status: publish`）。

## URL

- 紹介ページ: https://apps.tomippe.jp/ai-usage/
- プライバシーポリシー: https://apps.tomippe.jp/ai-usage/policy/

## WordPress 投稿 ID

| 用途 | ID |
|------|-----|
| 紹介ページ（app） | **2534** |
| プライバシーポリシー（app・子ページ） | **2535** |

ポリシー本文の正本は [`docs/privacy-policy.html`](privacy-policy.html)。macOS 版と Windows 版の両方を対象とし、公開ページへ同じ内容を反映する。

## キャッチフレーズ（app-cp）

前面の AI の使い方がひと目で分かる
ChatGPT、Cursor、Claude の使用率をメニューバーに

（HTML は中央寄せ 2 行。WordPress ACF `app-cp` に設定。）

## デザイン

| 項目 | 値 |
|------|-----|
| **キー色（app-keycolor）** | `#660066`（アイコンの紫） |
| **KV（app-kvbg）** | メディア ID **2536**。正本 **`mac/kv-background.jpg`**（ユーザー指定のテック／バーチャート系 KV。**Vecteezy 水印入り**の素材をそのまま使用） |
| **app-kvbgaddcss** | `background-color: rgba(0, 0, 0, 0.4);` ＋ **`exclusion`**。必須4行: |
| | `background-repeat: no-repeat;` |
| | `background-position: center;` |
| | `background-size: cover;` |
| | `background-blend-mode: exclusion;` |
| **アイコン意匠** | 正本 **`windows/Assets/app-icon.png`** — 四隅まで塗った正方形のグラデ `#ff3399` → `#660066`、白い三本バー。紹介ページ側で自動角丸。favicon と Apple touch icon は角丸版。メニューバー用 `mac/icon-menubar.svg` は変更しない。 |
| **app-icon** | メディア ID **2687**（512px PNG。ページ側の自動角丸用に角丸加工前の正方形画像） |
| **app-ss01** | メディア ID **2542**（正本 **`ss/app-ss01.png`** 2090×1310） |
| **app-ss01width** | **1600**（ACF 上限。画像本体は 2090px をアップロードして縮小表示） |

## プラットフォーム

- **platform**: `["mac", "win"]`
- **app-macdesc**: `macOS 11+, DMG<br>日本語,English,中文`
- **app-macversion**: `1.1.0`
- **app-macpkg**: `dmg`
- **配布**: Sparkle 直接配布（DMG 公開済み: https://apps.tomippe.jp/ai-usage/）
- **app-windesc**: `Windows 10+, Store<br>日本語,English,中文`
- **app-winurl**: `https://apps.microsoft.com/detail/9n4c1p9hz3vv?hl=ja-JP&gl=JP&mode=direct`（Microsoft Store Web Installer を直接ダウンロード）
- **Windows version**: `windows/version.txt`（現在 `1.0.7`）

## favicon

- `apps.tomippe.jp/ai-usage/favicon.png`（32px）と `apple-touch-icon.png`（180px）は、正方形のアプリアイコンに角丸マスクを適用した版。
- 紹介ページの app-icon には角丸マスクを適用しない（テーマ側で角丸になる）。

## バージョン履歴（app-versions）

- **版列は a.b.c**（例: `v1.0.6`）。**配布したパッチごとに1行**（未配布の版番号は行を作らない）
- 正本 HTML: [docs/app-versions.html](app-versions.html) → WP `app-versions` に反映 → フルビルドまたは `sparkle-release-notes-from-wp.py --version "<今回>"` で HTML / appcast / FTP
- 同じ a.b.c の行があるときは追記・統合（新行を増やさない）

## フィードバック

- Airtable prefill_App: `AI Usage`（紹介ページ `post_title` と一致。`airtable-add-feedback-apps.py "AI Usage"`）

## 拡張ページとの関係

https://apps.tomippe.jp/cursor-usage/ は VS Code / Cursor 拡張のまま。KV・アイコン・キー色は別デザイン。

## メディア再アップロード（アイコン）

```bash
source ~/.wp-env && source .env
curl -s -u "$WP_USER:$WP_APP_PASSWORD" \
  -H "Content-Disposition: attachment; filename=ai-usage-icon.png" \
  -H "Content-Type: image/png" --data-binary @windows/Assets/app-icon.png \
  "$WP_SITE_URL/wp-json/wp/v2/media"
# 返却 ID を app-icon に PATCH
```

Mac `AppIcon.icns` は `./build.sh -app` 実行時に `windows/Assets/app-icon.png` から自動生成（git 管理外）。

## メディア再アップロード（KV）

```bash
source ~/.wp-env && source .env
curl -s -u "$WP_USER:$WP_APP_PASSWORD" \
  -H "Content-Disposition: attachment; filename=ai-usage-kv-background.jpg" \
  -H "Content-Type: image/jpeg" \
  --data-binary @mac/kv-background.jpg \
  "$WP_SITE_URL/wp-json/wp/v2/media"
# 返却 ID を app-kvbg に PATCH（app-kvbgaddcss は上表のとおり）
```
