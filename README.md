# bdd-ai-coupon-cs-layered

note の連載「BDD × AI」のサンプルコードです。C#編-④以降の記事で使用します。
Gherkin で記述した仕様（`.feature`）を、C# と Reqnroll で実行します。

C#編-①〜③のコードは [bdd-ai-coupon-cs](https://github.com/fullness-MFurukawa/bdd-ai-coupon-cs)（タグ `v1`〜`v3`）にあります。
本リポジトリは、そのタグ `v3` のコードを層ごとのプロジェクトに分割したものです。

同じ `.feature` を他の言語でも実行します。言語ごとにリポジトリを分けていますが、
受け入れテストの `.feature` の記述はすべて同一です。

| 言語 | リポジトリ |
|------|-----------|
| Java | [bdd-ai-coupon-java](https://github.com/fullness-MFurukawa/bdd-ai-coupon-java) |
| C#（C#編-①〜③） | [bdd-ai-coupon-cs](https://github.com/fullness-MFurukawa/bdd-ai-coupon-cs) |
| C#（C#編-④以降） | bdd-ai-coupon-cs-layered（本リポジトリ） |

---

## 連載記事

| 記事 | タイトル |
|------|---------|
| 第2回 | [仕様がそのまま品質基準になる——AIと作るGherkin（ガーキン）入門](https://note.com/fullness_dev/n/n8afa12c67ee3) |
| C#編-④ | [仕様から実装へ（C#編-④）——単体テストも Gherkin で記述する](https://note.com/fullness_dev/n/nfe4b6496ca55) |

記事の公開時点のコードは、タグから取得できます。記事の手順に沿って実行する場合は、
対応するタグをチェックアウトしてください。タグは、記事の番号に合わせて `v4` から始まります。

```bash
git clone https://github.com/fullness-MFurukawa/bdd-ai-coupon-cs-layered.git
cd bdd-ai-coupon-cs-layered
git checkout v4   # C#編-④の公開時点
```

| タグ | 状態 |
|------|------|
| `v4` | ソリューションを層ごとのプロジェクトに分割。ドメイン層にリポジトリインターフェイスとファクトリを、共有プロジェクトにアダプタインターフェイスを追加。受け入れテスト15件とドメイン層の単体テスト42件の、合計57件のシナリオが成功する |

---

## 題材

ECサイトのクーポン機能を題材としています。購入金額や会員ランク、有効期限、
ポイントとの併用可否によって、クーポンを使えるかどうかと割引額が決まります。

要件とシナリオの詳細は第2回の記事を参照してください。

---

## 実行環境

| 項目 | バージョン |
|------|-----------|
| .NET SDK | 10.0 |
| Reqnroll | 3.3.4 |
| MSTest | 4.0.1 |

### VS Code の拡張機能

| 拡張機能 | 発行元 |
|---------|-------|
| C# Dev Kit | Microsoft |
| Cucumber | Cucumber（CucumberOpen） |

C# Dev Kit には、C# の言語サポート、ソリューションエクスプローラー、テストエクスプローラーが
含まれます。Cucumber の拡張機能は、`.feature` の構文強調と補完を提供します。

---

## 実行方法

すべてのテストを実行する場合は、リポジトリのルートで次のコマンドを実行します。

```bash
dotnet test --logger "console;verbosity=detailed"
```

テストの種類ごとに実行する場合は、テストプロジェクトを指定します。

```bash
dotnet test tests/BDD.AI.Coupons.Acceptance.Specs --logger "console;verbosity=detailed"   # 受け入れテスト（15件）
dotnet test tests/BDD.AI.Coupons.Domain.Specs --logger "console;verbosity=detailed"       # ドメイン層の単体テスト（42件）
```

`--logger` の指定により、`.feature` の各ステップが実行結果とともに表示されます。
`tests/Shared/Tracing/StepResultTracer.cs` は、Reqnroll のトレース出力を差し替えるプラグインで、
各ステップの結果を「✔ 前提 クーポン "SALE2026" が存在する」の形式で1行ずつ表示します。
2つのテストプロジェクトが、このファイルをリンクして使用しています。実行内容には影響しません。

各テストプロジェクトの `reqnroll.json` には、未定義や未実装のステップを含むシナリオを
失敗として扱う設定（`missingOrPendingStepsOutcome: Error`）を記述しています。

共有プロジェクト（`BDD.AI.Coupons.Shared`）は、どのテストプロジェクトからも参照されていないため、
`dotnet test` ではビルドされません。ビルドを確認する場合は `dotnet build` を実行してください。

`.feature` からビルド時に生成される `.feature.cs` は、`obj` の下に出力する設定にしています。
編集しないでください。

---

## ディレクトリ構成

```
bdd-ai-coupon-cs-layered/
├── docs/
│   ├── architecture.md                   設計の規約（層の構成と、各層に配置するクラスの役割）
│   ├── testing.md                        テストの規約（テストの種類と配置、シナリオを作成する手順）
│   ├── glossary.md                       対訳表（ユビキタス言語と実装名の対応）
│   └── decisions.md                      業務上の判断（.feature に無い事項の扱い）
├── src/
│   ├── BDD.AI.Coupons.Domain/            ドメイン層
│   │   ├── Models/                       値オブジェクト・エンティティ
│   │   ├── Services/                     ドメインサービス
│   │   ├── Repositories/                 リポジトリインターフェイス
│   │   ├── Factories/                    ファクトリ（インターフェイスと実装クラス）
│   │   └── Exceptions/                   DomainException
│   └── BDD.AI.Coupons.Shared/            共有プロジェクト（アダプタインターフェイス）
├── tests/
│   ├── BDD.AI.Coupons.Acceptance.Specs/  受け入れテスト
│   │   ├── Features/                     .feature
│   │   ├── Steps/                        ステップ定義
│   │   ├── Hooks/                        インターフェイスの実装を登録するフック
│   │   └── reqnroll.json                 Reqnroll の設定
│   ├── BDD.AI.Coupons.Domain.Specs/      ドメイン層の単体テスト
│   │   ├── Features/                     .feature（9ファイル）
│   │   ├── Steps/                        ステップ定義
│   │   ├── Hooks/                        インターフェイスの実装を登録するフック
│   │   └── reqnroll.json                 Reqnroll の設定
│   └── Shared/Tracing/                   ステップごとの結果を出力するトレーサー
├── CLAUDE.md                             Claude Code への指示（共通の規約）
└── BDD.AI.Coupons.slnx
```

### 設計方針

共通の規約は [CLAUDE.md](CLAUDE.md) に、設計の規約は [docs/architecture.md](docs/architecture.md) に、
テストの規約は [docs/testing.md](docs/testing.md) に記述しています。主な方針は次のとおりです。

- ドメイン層のプロジェクトと共有プロジェクトからは、ほかのプロジェクトを参照しません。
- リポジトリはインターフェイスをドメイン層に定義し、実装クラスはインフラストラクチャ層に作成します。メソッドは非同期とします。
- ファクトリはインターフェイスと実装クラスをドメイン層に配置し、値オブジェクトの生成とエンティティの集約の構築を行います。
- アダプタはインターフェイスを共有プロジェクトに定義し、DTO を定義した層が実装します。
- テストはすべて Gherkin で `.feature` に記述し、テストの種類ごとにテストプロジェクトを分割します。
- 値オブジェクトは `record` で、エンティティは `class` で実装します。
- クーポンを使えないことは業務上の正常な結果として `CouponApplicationResult` で返し、
  業務上の制約に反する値は `DomainException` で報告します。

---

## 対訳表と業務上の判断

ユビキタス言語は日本語、C# のクラス名は英語になります。訳し方が一つに決まらないため、
どの用語をどの名前で実装するかを [docs/glossary.md](docs/glossary.md) にまとめています。

`.feature` に記述されていない事項のうち、業務上の判断として決定したものは
[docs/decisions.md](docs/decisions.md) に記述しています。Claude Code は判断が必要な箇所で
まずこのファイルを参照し、記述が無い場合だけ質問します。

---

## ライセンス

MIT License

本リポジトリのコードは、自由に複製・改変してご利用いただけます。