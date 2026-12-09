# 影忍榨夜 (Shadow Ninja: Milk Night) — Unity 3D Stealth & Action Core Scripts

[中文](#-中文说明) | [日本語](#-日本語ドキュメント) | [English](#-english-documentation)

---

# 🇨🇳 中文说明

本项目最初是为了开发一款 **3D 忍者潜行动作 + 反向猎杀榨取** 独立游戏原型而编写的完整 C# 核心代码库。现将全部自研逻辑脚本整理开源，供独立游戏开发者参考其系统架构、玩法循环设计与 Unity 实战工程方案。

## 一、 项目初衷：它原本是为了做什么？

传统的忍者潜行游戏遵循的是**“潜入 -> 躲避守卫 -> 暗杀目标”**的路线，而《影忍榨夜》从立项之初就想做一个反向设定的玩法闭环：

1. **“潜行渗透 + 反向榨取”的核心循环**
   玩家扮演潜入敌方据点的女忍者，核心目标不是击杀守卫，而是利用潜行、掩体、声东击西与道具辅助避开正面冲突，寻找落单目标发动偷袭并**榨取精液（`totalSemen`）**；一旦潜行暴露被捕，或在交锋中没能控制住自身敏感度而提前绝顶，就会战败并触发惩罚陷阱/地牢剧情。
2. **“风险换收益”的装备与调教改装经济**
   榨取获得的精液可以在商店中兑换为资金，用于购买新服装、情趣/束缚道具（如遥控跳蛋、口球、眼罩、项圈、塞具等）以及各类药品（对自己使用或对 NPC 使用）。这些装备构成了一个经典的**风险-收益权衡（Risk-Reward）**：穿戴重度道具会带来更高的榨取倍率与固定加成，但同时也会提高敏感度增长速度、降低移动速度，甚至因跳蛋震动发出噪音引来附近守卫。
3. **让互动战斗具备真正的动作与博弈手感**
   在开发过程中，针对玩家反馈持续迭代了战斗与操作体验：将原本单调的按键连打升级为**“边缘试探（Edging）动态倍率 + 对手随机锁精忍耐反击”**的攻防博弈；同时打通了第一/三人称与互动场景自由环绕视角、键鼠与手柄双端无缝切换及双马达触觉震动。

## 二、 完整功能模块全览

### 1. 潜行渗透、NPC 警戒与场景交互
- **多姿态潜行移动（`PlayerController`）**：支持正常行走、冲刺奔跑以及潜行蹲爬（键盘 `C` / 手柄 `R3` 切换）。进入潜行状态后会压低移速、锁定奔跑输入，并与 Animator 的站姿/蹲姿状态机实时同步（包括不同姿态下的受击与绝顶动作分流）。
- **NPC 巡逻、警戒与噪音吸引（`NPCMovement`）**：守卫具备视线与警戒条累积机制，装备移动速度惩罚或警戒倍率加成会直接影响潜行难度；携带发声/震动类道具（如跳蛋）时，会根据 `vibrationNoiseRadius` 产生噪音半径吸引周边守卫。
- **世界空间悬浮交互提示（`WorldSpacePrompt`）**：基于 World-Space `CanvasGroup` 的自适应朝向提示牌，能根据玩家当前使用的是键鼠还是手柄动态切换按键图标，并在角色处于交互、战斗或菜单状态时自动隐藏。

### 2. 双向拉锯与高风险博弈战斗系统（`SimpleBattle` / `Sexcode`）
- **常规对战模式**：模拟双方体力与快感的拉锯战——玩家主动进攻可推进胜利进度（榨取条），但同时会推高女方敏感度（风险条）；按住忍耐键可降低敏感度并放缓动作节奏，若男方进度跌至 0（兴致全无）或女方敏感度达到 100（先一步绝顶）均判为战败。
- **边缘试探倍率（Edging）**：解决“想赢就只能按住忍耐慢慢磨”的体验痛点。敏感度处于低位时进攻收益极低（`x0.4`），只有主动放开压制、将敏感度推入高危区间（`x1.5` ~ `x2.0` 以上），才能在高速激烈的动画节奏中打出爆发进度，同时视觉动画速度与 UI 进度条颜色、倍率数字实时联动。
- **男方锁精忍耐与四角红边预警**：对手会按随机冷却触发短暂的防守/忍耐状态。忍耐期间屏幕四角通过 `CanvasGroup` 平滑淡入血红色渐变警示，此时若继续盲目连打，胜利收益会大幅削减且敏感度暴增，迫使玩家在输出与收手之间做出节奏判断。
- **家具惩罚陷阱模式与战绩统计**：被抓捕进入惩罚设施时自动切换为被动模式（无胜利条，敏感度持续被动上升，只能靠忍耐挣扎）；全局自动记录总交锋次数、绝顶次数、成功榨取次数与战败次数。

### 3. 商店经济、多槽位装备与套装组合技（`ShopManager` / `InventoryManager` / `InventoryUIManager`）
- **精液兑换与商店系统（`ShopManager`）**：支持按分类浏览商品、精液量兑换货币、购买物品并自动入库，支持多语言文本配置。
- **数据驱动的物品与套装配置（`ShopItemSO` / `ItemSetSO`）**：使用 `ScriptableObject` 统一管理服装（`Clothing`）、调教用品（`Buff`）、消耗药品（`Drug`）以及多件套组合技。支持配置榨精倍率、固定增量、敏感度倍率、被动发情速率、索敌速度倍率及特殊状态（如视界剥夺、强制魅惑等）。
- **物理限制与特殊机制联动**：
  - **部位安检限制**：针对特定道具设置了唯一佩戴或物理双洞数量上限，防止逻辑冲突。
  - **遥控跳蛋外部部署**：支持将跳蛋遥控器交出或丢弃在场景中（`isRemoteDeployed`），遥控器未收回前禁止强行卸下跳蛋，并会触发随机突袭震动刺激。
  - **药品独立计时协程**：区分“对自己使用（`E` / 十字键左）”与“对范围内最近 NPC 使用（`R` / 十字键右）”，每个激活药效拥有独立的剩余时间追踪器与协程，支持安全清空与读档恢复。
  - **最低移速保底**：在属性汇总末尾对最终移速倍率进行 `Mathf.Clamp` 兜底，防止玩家穿满重度减速装备后移速趋近于 0 导致卡死在原地。

### 4. 动态相机与双端输入体验（`CameraSwitcher` & `PlayerController`）
- **多视角平滑过渡**：支持大地图第一人称与第三人称自由切换；进入潜行蹲伏时自动压低相机轨道高度、拉近视距并收窄 FOV，强化隐蔽紧迫感；进入互动场景后支持将相机绑定至互动中心，允许玩家通过鼠标/右摇杆 360 度旋转与滚轮缩放。
- **手柄深度适配**：基于 Unity Input System 实现键鼠与手柄无缝切换，针对手柄扳机（R2）做了半程触发防误触连打优化，并提供左右马达分频脉冲震动反馈。

### 5. 存档系统与外围设置管理（`SettingsUIManager` & 存档模块）
- **状态持久化**：支持保存与读取玩家货币、累计精液量、战绩统计、背包库存、已穿戴槽位以及正在生效的药效剩余时间。
- **自适应显示与环境控制**：启动时自动读取 `Screen.resolutions` 生成当前显示器支持的完整分辨率列表，并默认以无边框全屏（`FullScreenWindow`）启动；暂停菜单采用 `CanvasGroup` 隐显其他面板，避免直接 `SetActive(false)` 破坏后台计时协程；同时提供一键切换全场景植被风力晃动（`BroccoTreeController`）的画质开关。

## 三、 这份代码可以用来干什么？

1. **直接复用潜行 + 互动原型框架**：如果你正在制作包含潜行、抓捕、QTE 审讯/推演或状态管理的 3D 动作游戏，可以直接参考其角色状态机、警戒检测与场景交互流转设计。
2. **移植“边缘试探 + 反击预警”的 QTE 战斗模型**：`SimpleBattle` 展示了一种脱离“纯拼手速”的数值博弈思路——用风险区间倍率鼓励玩家主动冒进，用对手反击窗口与屏幕边缘渐变制造收手节奏，非常适合改造为各类高张力小游戏。
3. **拆解中小型 RPG/动作游戏的商店与装备数值系统**：`ShopItemSO` + `ItemSetSO` + `InventoryManager` 是一套非常完整的属性汇总模板，涵盖加算/乘算混合叠加、套装覆盖优先级、限时 Buff 协程管理与数值安全钳制，可直接套用到其他题材项目中。
4. **作为 Unity 通用功能模块库**：包含动态显示器分辨率读取、无边框全屏切换、手柄扳机连打优化、双马达震动封装、World-Space 提示牌等高频实用功能脚本。

## 四、 开源说明与依赖环境

- **仓库内容**：本仓库仅包含项目自研的 C# 核心脚本与文档，不含 3D 角色/场景模型、动画切片、贴图音效及第三方商业插件源码。重新搭建场景时需自行挂载组件并绑定对应的 UI 与 `ScriptableObject` 资源。
- **推荐环境**：Unity 2021.3 LTS / 2022.3 LTS 或更高版本，依赖官方 `Cinemachine`、`Input System`、`TextMeshPro` 与 `Post Processing` 包（树叶风力开关部分依赖 `Broccoli Tree Creator`，未安装时可注释相关方法）。
- **开源协议**：采用 **MIT License** 开源，允许自由学习、修改、分发与二次开发；请使用者自行确保衍生内容符合当地法律法规与发布平台规范。

---

# 🇯🇵 日本語ドキュメント

本プロジェクトは、**3D 忍者ステルスアクション ＋ 逆転ハンティング搾精** をテーマとしたインディーゲームのプロトタイプ開発のために制作された C# コアスクリプト集です。システム設計、ゲームサイクルの構築、Unity における実践的な実装リファレンスとして、自作のロジックスクリプトをすべてオープンソースとして公開します。

## 一、 開発の経緯と目的： originally 何を作るためのプロジェクトだったのか？

従来の忍者ステルスゲームは「潜入 → 警備の回避 → ターゲットの暗殺」という流れが一般的ですが、『影忍搾夜』では企画当初から**逆転の発想によるゲームサイクル**の構築を目指しました。

1. **「ステルス潜入 ＋ 逆転搾精」のコアループ**
   プレイヤーは敵拠点に潜入するくノ一となり、正面戦闘を避けながら物陰や陽動、アイテムを駆使して孤立したターゲットを奇襲し、**精液（`totalSemen`）を搾取**することが目的です。潜入がバレて捕獲されたり、交戦中に自身の感度を制御できず先に絶頂してしまうと敗北となり、拘束・調教トラップ（地下牢）イベントへと移行します。
2. **「ハイリスク・ハイリターン」の装備・調教カスタマイズ経済**
   搾取した精液はショップで資金に換金でき、衣装、拘束・調教アイテム（リモコンローター、ボールギャグ、アイマスク、首輪、プラグなど）、および各種薬品（自己使用・NPC使用）を購入できます。これらの装備は**リスクとリターンのトレードオフ**を生み出します。過激な装備を身に着けるほど搾取倍率や固定ボーナスが上昇する一方、感度上昇速度の増加、移動速度の低下、さらにはローターの振動ノイズによる周囲の警備兵の誘引といったデメリットが発生します。
3. **インタラクティブ戦闘におけるアクション性と駆け引きの追求**
   プレイヤーからのフィードバックをもとに、単調なボタン連打から**「寸止め（エッジング）による動的倍率システム ＋ 相手のランダム我慢（防御）反撃」**による攻防の駆け引きへと進化させました。また、一人称／三人称視点やイベントシーンでの自由なカメラ操作、キーボード・マウスとゲームパッドのシームレスな切り替え、デュアルモーター振動フィードバックにも対応しています。

## 二、 主な機能・システム一覧

### 1. ステルス潜入・NPC 警戒・ワールドインタラクション
- **マルチ姿勢ステルス移動（`PlayerController`）**：通常歩行、ダッシュ、しゃがみ・匍匐移動（キーボード `C` / ゲームパッド `R3` で切替）に対応。潜行状態では移動速度を制限しダッシュ入力をロックするとともに、Animator の立ち／しゃがみステート（姿勢ごとの被弾・絶頂アニメーション分岐を含む）とリアルタイムに同期します。
- **NPC 巡回・警戒・ノイズ誘引（`NPCMovement`）**：警備兵は視界と警戒ゲージの蓄積ロジックを持ち、装備による移動速度ペナルティや警戒上昇倍率がステルス難易度に直結します。振動系アイテム装備時は `vibrationNoiseRadius` に応じたノイズ半径が発生し、壁越しでも周囲の NPC を引き寄せます。
- **ワールド空間フローティングプロンプト（`WorldSpacePrompt`）**：World-Space `CanvasGroup` を用いたビルボード型ガイド UI。キーボード・マウスとゲームパッドの入力を自動判別して操作アイコンを切り替え、イベント中やメニュー表示中は自動的に非表示になります。

### 2. 双方向綱引き ＆ ハイリスク駆け引きバトル（`SimpleBattle` / `Sexcode`）
- **通常対戦モード**：双方のスタミナと快感の綱引きをシミュレート。能動的な攻めで勝利ゲージ（搾取進行度）を伸ばすと同時に自身の感度（リスクゲージ）も上昇し、我慢ボタン長押しで感度を下げつつモーション速度を抑えます。相手のゲージが 0（興ざめ）になるか、自身の感度が 100 に達する（先に絶頂）と敗北となります。
- **寸止め（エッジング）倍率システム**：「勝つために我慢し続けてテンポが遅くなる」問題を解消するため、低感度帯での攻撃効率を大幅に下げ（`x0.4`）、あえて危険領域（`x1.5` 〜 `x2.0` 以上）まで感度を上げることで激しい高速モーションとともに爆発的な進行度を得られる設計です。アニメーション速度・UI ゲージ色・倍率テキストがリアルタイムに連動します。
- **相手の我慢（ロック）反撃 ＆ 画面四隅の赤色グラデーション警告**：相手はランダムなクールタイムで一時的な防御・我慢状態に入ります。我慢中は `CanvasGroup` により画面四隅に赤いビネット（グラデーション）が滑らかに浮かび上がり、この間に無闇に連打すると進行度効率が激減して感度が急上昇するため、攻めと引き際の見極めが求められます。
- **拘束トラップモード ＆ 戦績トラッキング**：拘束設備に捕らわれると自動的にパッシブモード（勝利ゲージなし・感度が自動で上昇し続け我慢のみで抵抗）へ切り替わります。また、総交戦回数・絶頂回数・搾取成功数・敗北数をグローバルに記録します。

### 3. ショップ経済・マルチスロット装備・セット効果（`ShopManager` / `InventoryManager` / `InventoryUIManager`）
- **精液換金 ＆ ショップシステム（`ShopManager`）**：カテゴリ別アイテム閲覧、精液量の通貨換金、購入およびインベントリ自動格納、多言語テキスト表示に対応。
- **データ駆動型アイテム ＆ セット効果（`ShopItemSO` / `ItemSetSO`）**：`ScriptableObject` により衣装（`Clothing`）、調教アイテム（`Buff`）、消費薬品（`Drug`）、および複数装備によるセットコンボを一元管理。搾取倍率、固定ボーナス、感度倍率、自然発情速度、索敵速度倍率、特殊効果（視界奪取、強制魅了など）を柔軟に設定可能です。
- **物理制約 ＆ 特殊ギミック連携**：
  - **装着部位・数量制限**：特定のアイテムに対し、重複装着不可や物理的な装着上限数をチェックして矛盾を防止します。
  - **リモコンローター外部配置ギミック**：リモコンを手放したりマップ上に配置（`isRemoteDeployed`）でき、回収するまでローターの取り外しがロックされるほか、ランダムな突発振動が発生します。
  - **薬品効果の独立コルーチン管理**：自己使用（`E` / 十字キー左）と最寄り NPC への使用（`R` / 十字キー右）を区別し、有効な薬品ごとに独立した残り時間トラッカーとコルーチンを管理（全クリア・セーブデータからの復元にも対応）。
  - **最低移動速度の保証（クランプ処理）**：ステータス集計の最終段階で移動速度倍率に `Mathf.Clamp` の下限値を設け、複数の減速装備を重ね着しても移動速度が 0 近くになって動けなくなる事態を防ぎます。

### 4. ダイナミックカメラ ＆ デュアル入力体験（`CameraSwitcher` & `PlayerController`）
- **マルチ視点のスムーズな遷移**：フィールド上での一人称／三人称視点の自由切り替えに対応。しゃがみ潜行時はカメラ軌道の高さと距離を下げ FOV を狭めることで隠密の緊張感を演出します。イベントシーンではカメラをターゲット中心にバインドし、マウス／右スティックによる 360 度回転およびホイールズームが可能です。
- **ゲームパッドの高度な最適化**：Unity Input System によりキーボード・マウスとコントローラーをシームレスに統合。R2 トリガーの半押し判定による連打最適化や、左右モーターの周波数別パルス振動フィードバックを実装しています。

### 5. セーブシステム ＆ 環境設定管理（`SettingsUIManager` ほか）
- **ゲーム状態の永続化**：所持金、累計精液量、戦績統計、インベントリ内容、装備スロット状態、および発動中の薬品の残り時間を保存・復元可能。
- **解像度自動検出 ＆ 環境スイッチ**：起動時に `Screen.resolutions` からモニターがサポートする全解像度を自動取得してドロップダウンを生成し、デフォルトでボーダレスフルスクリーン（`FullScreenWindow`）を適用します。ポーズメニュー展開時は `CanvasGroup` で他 UI を非表示化することで、バックグラウンドで動作中のコルーチン停止を防止。さらにシーン内の全樹木（`BroccoTreeController`）の風揺れを一括で ON/OFF できる描画設定スイッチも備えています。

## 三、 このコードの活用方法

1. **ステルス ＋ インタラクションゲームの原型フレームワークとして**：ステルス潜入、捕獲、QTE 尋問・駆け引き、状態異常管理を含む 3D アクションゲームのベース構造としてそのまま参考にできます。
2. **「寸止め ＋ 反撃警告」型 QTE バトルモデルの移植**：`SimpleBattle` は単なる「連打ゲー」から脱却するための数値デザイン例です。リスク帯による倍率変化と敵の防御ウィンドウ・画面端の視覚警告を組み合わせた仕組みは、あらゆる高緊張ミニゲームに応用できます。
3. **中小規模 RPG / アクション向けの装備・バフ集計システム**：`ShopItemSO` + `ItemSetSO` + `InventoryManager` は、加算・乗算の複合計算、セット効果の優先度上書き、時限バフのコルーチン制御、下限値セーフティを網羅した汎用テンプレートとして他ジャンルにも流用可能です。
4. **Unity 汎用ユーティリティモジュール集として**：モニター解像度の自動列挙、ボーダレス全画面切替、トリガー連打判定最適化、ゲームパッド振動制御、ワールド空間プロンプトなど、実戦でそのまま使える小機能パーツを切り出して活用できます。

## 四、 オープンソースライセンスと動作環境

- **リポジトリ内容**：本リポジトリには自作の C# コアスクリプトおよびドキュメントのみが含まれており、3D モデル、アニメーションクリップ、テクスチャ、音声素材、ならびにサードパーティ製商用アセットのソースコードは含まれていません。新規プロジェクトへ導入する際は、各コンポーネントや UI、`ScriptableObject` の参照を再割り当てしてください。
- **推奨環境**：Unity 2021.3 LTS / 2022.3 LTS 以降。公式パッケージの `Cinemachine`、`Input System`、`TextMeshPro`、`Post Processing` に依存します（葉の風揺れ切替機能のみ `Broccoli Tree Creator` に依存しているため、未導入の場合は該当メソッドをコメントアウトしてください）。
- **ライセンス**：**MIT License** のもとで公開されています。学習、改変、再配布、商用・非商用プロジェクトへの組み込みを自由に行えます。二次利用にあたっては、各地域の法令および配信プラットフォームのガイドラインを遵守してください。

---

# 🇺🇸 English Documentation

This repository contains the complete core C# script library originally developed for **Shadow Ninja: Milk Night**, an indie **3D stealth-action and reverse-hunting extraction** game prototype. All custom gameplay logic scripts have been organized and open-sourced as an architectural reference and reusable code template for indie game developers.

## 1. Project Vision & Origin: What Was This Built For?

While traditional ninja stealth games follow the classic loop of **"Infiltrate -> Evade Guards -> Assassinate Target,"** *Shadow Ninja: Milk Night* was designed from day one around an inverted gameplay loop:

1. **Core Loop of "Stealth Infiltration + Reverse Extraction"**
   Players take on the role of a kunoichi infiltrating enemy strongholds. Instead of eliminating guards, the primary objective is to use stealth, cover, distractions, and tools to avoid direct confrontation, ambush isolated targets, and **extract semen (`totalSemen`)**. Getting spotted and captured—or failing to control one's own sensitivity during an encounter and climaxing first—results in defeat and triggers punishment trap/dungeon sequences.
2. **Risk-Reward Equipment & Restraint Economy**
   Extracted semen can be exchanged for currency in the shop to purchase outfits, restraint/adult gear (such as remote-controlled rotors, ball gags, blindfolds, collars, and plugs), and consumable drugs (usable on oneself or on NPCs). These items create a classic **Risk-Reward trade-off**: equipping heavy gear grants higher extraction multipliers and flat bonuses, but simultaneously accelerates sensitivity buildup, slows movement speed, and even emits vibration noise that attracts nearby guards.
3. **Giving Interactive Encounters True Action & Tactical Depth**
   Iterative updates driven by player feedback transformed basic button-mashing into a tactical back-and-forth featuring **dynamic "Edging" risk multipliers** and **randomized opponent resistance counter-windows**, paired with free-orbit H-scene cameras, seamless keyboard/mouse and gamepad switching, and dual-motor haptic rumble.

## 2. Core Systems & Features

### 1. Stealth Movement, Guard Alertness & World Interaction
- **Multi-Stance Stealth Movement (`PlayerController`)**: Supports walking, sprinting, and crouch/crawling (toggled via `C` on keyboard or `R3` on gamepad). Entering stealth caps movement speed, locks out sprint inputs, and synchronizes standing/crouching states with the Animator (including posture-specific hit and climax branches).
- **Guard Patrols, Detection & Noise Attraction (`NPCMovement`)**: Guards feature line-of-sight and alertness accumulation mechanics directly affected by equipped speed penalties and detection multipliers. Equipping vibrating items generates a spatial noise radius (`vibrationNoiseRadius`) that lures nearby guards.
- **Dynamic World-Space Prompts (`WorldSpacePrompt`)**: Billboarded world-space `CanvasGroup` prompts that dynamically swap button icons between keyboard/mouse and gamepad inputs, automatically hiding whenever the player is busy in menus, interactions, or combat.

### 2. Tug-of-War & High-Risk Tactical Combat (`SimpleBattle` / `Sexcode`)
- **Standard Encounter Mode**: Simulates a tug-of-war between stamina and arousal. Active strokes advance the victory bar (extraction progress) while raising the heroine's sensitivity (risk bar); holding the endure input lowers sensitivity and slows animation playback. Reaching 0 on the male bar (loss of interest) or 100 on the sensitivity bar (premature climax) results in defeat.
- **Edging Multiplier System**: Solves the pacing flaw where playing safely forces slow, tedious animations. Attacking at low sensitivity yields minimal progress (`x0.4`), incentivizing players to let sensitivity climb into high-danger zones (`x1.5` to `x2.0+`) for massive progress bursts accompanied by intense animation speeds, dynamic bar color shifts, and live multiplier readouts.
- **Opponent Resistance Counter-State & Vignette Warning**: Opponents periodically enter a randomized "locking/resisting" state. During this window, a crimson screen-edge vignette smoothly fades in via `CanvasGroup`; blindly spamming attacks while resisted slashes victory gains and spikes sensitivity, forcing players to read the tempo and pull back.
- **Punishment Trap Mode & Career Stats**: Automatically switches to passive survival mode when caught in punishment contraptions (no victory bar; sensitivity rises passively while the player struggles to endure). Globally tracks total encounters, climaxes, successful extractions, and defeats.

### 3. Shop Economy, Multi-Slot Gear & Set Bonuses (`ShopManager` / `InventoryManager` / `InventoryUIManager`)
- **Semen Exchange & Shop (`ShopManager`)**: Supports category filtering, converting extracted semen into currency, purchasing items directly into inventory, and multi-language text localization.
- **Data-Driven Items & Set Synergies (`ShopItemSO` / `ItemSetSO`)**: Uses `ScriptableObject` assets to configure clothing (`Clothing`), restraint gear (`Buff`), consumables (`Drug`), and multi-piece set bonuses (`ItemSetSO`), defining extraction multipliers, flat bonuses, sensitivity scaling, passive arousal rates, enemy detection multipliers, and special status effects (e.g., vision deprivation, forced charm).
- **Physical Constraints & Special Mechanics**:
  - **Slot & Anatomical Limits**: Enforces unique-item rules and physical slot caps to prevent conflicting gear combinations.
  - **Deployable Remote Rotor**: Supports handing over or dropping the rotor remote in the scene (`isRemoteDeployed`), locking unequip actions until the remote is retrieved while triggering random surprise vibration spikes.
  - **Independent Drug Coroutines**: Differentiates self-use (`E` / D-Pad Left) from nearest-NPC use (`R` / D-Pad Right), tracking each active buff with its own timer coroutine that supports clean resets and save/load restoration.
  - **Minimum Speed Floor**: Applies `Mathf.Clamp` at the end of stat aggregation to guarantee a minimum movement speed floor, preventing stacked debuffs from immobilizing the player.

### 4. Dynamic Camera & Dual-Input Polish (`CameraSwitcher` & `PlayerController`)
- **Smooth Multi-View Transitions**: Supports seamless toggling between First-Person and Third-Person perspectives. Crouching dynamically lowers camera orbit height, tightens distance, and narrows FOV for heightened stealth tension. Interactive scenes bind a free-look orbit camera to the encounter center, allowing full 360-degree rotation and scroll-wheel zooming.
- **Deep Gamepad Integration**: Built on the Unity Input System with seamless device switching, half-pull R2 trigger reset optimization for comfortable rapid inputs, and dual-motor frequency-split haptic feedback.

### 5. Save Persistence & Environment Settings (`SettingsUIManager` & Save System)
- **State Persistence**: Saves and restores currency, cumulative semen extracted, combat statistics, inventory counts, equipped gear slots, and remaining durations for active drugs.
- **Adaptive Display & Foliage Wind Toggle**: Automatically queries `Screen.resolutions` at startup to populate native display resolutions and defaults to Borderless Fullscreen (`FullScreenWindow`). The pause menu hides active HUD panels via `CanvasGroup` rather than `SetActive(false)` so background buff coroutines continue uninterrupted, and includes a one-click global toggle to disable or enable scene-wide foliage wind animation (`BroccoTreeController`).

## 3. What Can You Build With This?

1. **Stealth + Interactive Prototype Foundation**: Use the character state machine, guard alertness detection, and interaction flow as a starting architecture for 3D stealth, capture, or interrogation/QTE games.
2. **Tactical "Edging + Counter-Window" QTE Model**: `SimpleBattle` offers a blueprint for moving beyond mindless button-mashing—using risk-zone multipliers to reward bold play and enemy defense states with vignette cues to create rhythmic push-and-pull tension.
3. **Modular RPG / Action Inventory & Stat Aggregator**: `ShopItemSO` + `ItemSetSO` + `InventoryManager` provide a clean, reusable pattern for additive/multiplicative stat stacking, set-bonus priority overrides, timed buff coroutines, and safety clamping.
4. **Drop-In Unity Utility Scripts**: Extract standalone helpers for native resolution enumeration, borderless window initialization, trigger debounce optimization, gamepad rumble wrappers, and world-space UI prompts.

## 4. Open-Source Notes & Requirements

- **Repository Contents**: This repository contains only custom C# source scripts and documentation. It does **not** include 3D character/environment models, animation clips, textures, audio assets, or third-party commercial plugin source files. Rebuilding a playable scene requires reassigning UI references, Animators, and `ScriptableObject` assets.
- **Recommended Environment**: Unity 2021.3 LTS / 2022.3 LTS or newer, requiring official `Cinemachine`, `Input System`, `TextMeshPro`, and `Post Processing` packages (the global foliage wind toggle references `Broccoli Tree Creator`, which can be commented out if unused).
- **License**: Released under the **MIT License**. You are free to study, modify, distribute, and build upon this code for personal or commercial projects; please ensure any derivative works comply with applicable local laws and platform guidelines.
