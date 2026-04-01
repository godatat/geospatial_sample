# geospatial_sample

google geospatial apiのサンプル

## demo

天王洲で球体を落とすサンプルアプリ

位置合わせの精度を確認する目的で作成した

[6.webm](https://github.com/user-attachments/assets/1216abe5-4770-435c-9fc8-198bed813189)

## geospatial creator

geospatial apiを直接使うよりも、geospatial creatorを使った方が3DTilesを使って位置合わせがやりやすい。

このような感じでUnityのSceneViewで現実を見ながらオブジェクトを配置できる。

![](./docs/1.png)

![](./docs/2.png)

今回は3DTileとPlateauの位置を合わせて球体の当たり判定とした。

![](./docs/5.png)


設定はこちらの通り。

https://developers.google.com/codelabs/arcore-unity-geospatial-creator?hl=ja#0

```
1. GoogleCloudAPIでARCoreAPIと3DTilesAPIを有効にする。
2. APIキーを取得する。
3. Unityで通常ARのセットアップを行う。
4. ARCoreExtensionsをインポートする。
5. Geospatialを有効にする。
6. Geospatial Creatorを有効にする。
7. シーンをセットアップする。
8. 配置を行いたい場所の緯度経度をGoogleMapで調べる。
9. Anchorを配置する。
10. 実機で確認する。
```


## geospatialへの所感

geospatialは屋外のARにおいては一番最初に検討した方がよさそう。

googleMapのストリートビューや航空写真に風景が乗っているかどうかである程度対応エリアを読むことができるし、実際に位置合わせができるできないかもサンプルを動かしてみれば実際に検証することができる。

```
Orientation Yaw Accuracyが3度以内であればVPSが機能していると言える。
```

![](./docs/3.png)

geospatialが不向きな場所として以下のポイントがあげられる。

```
1. 未開発な場所（ストリートビューに情報が反映されていない）

2. 屋内

3. 建造物が少ない森林や田舎
```

![](./docs/4.png)

```
基本的には変わることのない建物を特徴に合わせていることを話している。
植物や車、人間といったノイズは学習の際に切り捨てられる。

つまり、建物の多い都市部の方が相性がいい。
```

## geospatialの精度について

ビタっと合うときもあれば、合わないときは数メートル単位でずれる。（ビルの頭１個分くらい）

初回の位置合わせでずれると以降はずっとそんな感じになる。

性質上、街スケールのARに使われやすく遠方の景色で比べられてしまうので少しの誤差でも大きくみえてしまう。
