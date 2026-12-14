# Upload without pre-check

> [!WARNING]
> VRChat SDK 3.8.1以降、アバターがビルド前チェックの時点でHard Limitに引っ掛かっていても、そのままアップロードを試みることが出来るようになりました。\
> また、SDK 3.9.0未満からの新規アバターのアップロードは制限されました。(2025/12/13時点)\
> そのため、このツールはもはやメンテナンスされておらず、利用は非推奨です。\
> (Upload without pre-check v1.1.0ではアップロード機能が削除されています)
>
> Since VRChat SDK 3.8.1, attempts to upload are now possible even if the avatar is over the Hard Limit at pre-build check.\
> Also, uploading new avatars from SDK versions prior to 3.9.0 is restricted. (As of 2025/12/13)\
> Therefore, this tool is no longer maintained and its use is not recommended.\
> (Upload function has been removed in Upload without pre-check v1.1.0)

## 日本語説明
VRCSDKのビルド前チェックをスキップしてアバターをアップロードするためのメニュー項目を追加するツールです。

Android向けにビルドしたい場合などにおいて、AAO等の非破壊改変ツールによってPB等のHard Limitを下回るにも関わらず、ビルド前チェックの時点でHard Limitに引っ掛かってアップロードが行えなくなる問題を解決します。\
なお、VRCSDKにはビルド後チェック(アップロード直前のチェック)の仕組みもあるため、制限を超過している場合にはアップロードに失敗します。

### 導入方法
(VPMリポジトリが追加済みの場合、VCCやALCOMからそのまま追加出来ます。)
1. https://sayabeans.github.io/vpm にアクセスします。
2. "Add to VCC"をクリックしてVCCやALCOMにVPMリポジトリを登録します。
3. VCCやALCOMからプロジェクトにパッケージを追加します。

### 使い方
1. VRCSDKのコントロールパネルを開きます
2. (新しいアバターをアップロードする場合は、コントロールパネルで対象のアバターを選択して情報を入力します)
3. ヒエラルキーでアバターを選択します
4. アバターのオブジェクトを右クリックしてメニューを開きます
5. `[VRChat] Upload without pre-check`をクリックします

> [!NOTE]
> アップロード処理中の進捗は表示されません。処理が完了するとダイアログが表示されます。

### なぜこのツールが存在するのですか?
以下をご覧ください。
- https://github.com/bdunderscore/ndmf/issues/88
- https://feedback.vrchat.com/sdk-bug-reports/p/feedback-please-provide-way-for-official-control-panel-to-avoid-pre-check

NDMFかVRCSDKに同様の機能が追加された場合、このパッケージは非推奨になります。

---
---
## English Description
Add a menuitem to Upload an avatar without pre-check.

### How To Install
(If you had added my VPM repository, you can already add this package with VCC/ALCOM.)
1. Go to https://sayabeans.github.io/vpm .
2. Click "Add to VCC" button and add VPM repository to VCC/ALCOM.
3. Add the package with VCC/ALCOM to your project.

### How To Use
1. Open the VRCSDK Control Panel
2. (If you want to upload a new avatar, select it on the Control Panel and enter the avatar information)
3. Select your avatar in Hierarchy
4. Right-click the avatar GameObject to open menu
5. Click `[VRChat] Upload without pre-check`

> [!NOTE]
> There is no progress indicator for the upload process, but a dialog will appear when the process is complete.

### Why does this tool exist?
See below.
- https://github.com/bdunderscore/ndmf/issues/88
- https://feedback.vrchat.com/sdk-bug-reports/p/feedback-please-provide-way-for-official-control-panel-to-avoid-pre-check

If NDMF or VRCSDK adds similar feature, this package will be deprecated.
