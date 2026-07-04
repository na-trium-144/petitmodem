# PetitModem

[PetitModem](http://rei.to/petitmodem.html) をILSpyで逆コンパイルして改変したものです。

* Receive Simplex, Receive w/ ARQ において、受信後に名前をつけて保存ダイアログを表示するのではなく、最初にフォルダ選択ダイアログを1回表示し、自動的にそのディレクトリに保存して次の受信を開始する仕様に変更しています
* 送受信速度の表示を削除し、代わりに推定残り時間を表示するようにしています

## 以下、オリジナルの readme_ja.txt

```
Data Transfer Package between PC and SmileBasic - PetitModem Ver.1.4.1

Phono Transceiver PetitModem Ver. 1.4.1 (for SmileBasic)
LZSS Library For PetitCom Ver. 1.0.2 (for SmileBasic)
Phono Transceiver PetitModemPC Ver. 1.4.1 (for PC)
LZSS for PetitCom Ver. 1.2.6 (for PC)

概要
	PetitModem	(PMODEMxxx.PRG)
	PetitModemPC	(PetitModem.exe)
		PCとプチコン3号の間で、音波でファイルを転送するためのソフトウェアです。
		PC間、プチコン間での転送も可能です。
		300/600/1200/2400bpsの転送速度が選べます。
		プチコン3号のスクリーンショットを用いたプチコン3号からPCへのファイル転送も可能です。
	LZSSLIB	(LZSSLIBxxx.PRG)
		プチコン3号用のLZSS圧縮解凍ライブラリです。
		LZSS for PetitComで圧縮したデータを開く関数の他、
		同様の形式に画像、文字列を圧縮、伸長するための関数が入っています。
	LZSS for PetitCom	(LZSS for PetitCom.exe)
		LZSSLIB用にファイルを圧縮するプログラムです。
		画像ファイルをプチコン用に変換する場合、プチコンで表現できる色数に減色されます。

動作環境
	PetitModemPC
		.Net Framework 4.0以降
			受信するなら音声入力が必須
			送信するなら音声出力が必須
	LZSS for PetitCom
		.Net Framework 4.0以降
	PetitModem
		3DS/new3DS/2DS
		SmileBasic/プチコン3号
	LZSSLIB
		プチコン3号 / SmileBasic
		動作確認はVer.3.2.1

対応規格等
	PetitModem
	PetitModemPC
		音声による転送
		300bps
			1080+-100 Hz FSK
			(ITU-T V.21※)
		600bps
			1500+-200 Hz FSK
			(ITU-T V.23※)
		1200bps
			1700+-400 Hz FSK
			(ITU-T V.23※)
		2400bps
			1800 Hz pi/4 DQPSK
			(ITU-T V.23※)
		half duplex / simplex 
		同期
			調歩同期(StartBit 1,StopBit 1)
		転送プロトコル
			オリジナル(YMODEM-like)
			simplex mode(投げっぱなし)
			with ARQ(Automatic Repeat reQuest) mode 
			To/From WAV file mode 
		エラー検出
			CRC16(Koopman)
		文字コード
			ファイル名はASCIIのみ。
			TXTリソースのプチコン側の保存はUCS-16。PC側の保存はUTF-8。

		スクリーンショットによるファイル転送
			ファイルの圧縮及び1pixel2.5bitのエンコードによるファイル転送
			プチコン3号からPCのみ
		エラー検出
			CRC16(Koopman)	
		圧縮
			下記LZSSLIBを利用。
	LZSSLIB
		圧縮アルゴリズム LZSS
		フォーマット 独自
	LZSS for PetitCom
		対応画像フォーマット
			BMP/GIF/JPG/PNG/TIFF等。
		減色アルゴリズム 切捨て
		圧縮アルゴリズム LZSS

	※参考にした標準規格。周波数とその精度、変調方式のみ準拠。その他は参考程度。
	詳細は一次配布サイト(http://rei.to/petitmodem.html)を参照ください。

インストール方法
	適当な場所に伸長し、そのまま利用してください。

使用方法
	PetitModem
	PetitModemPC
		音声による転送
			ファイルを送信する場合はPC側で「Send w/ ARQ」を選びファイルを選択し、
			3DS側で「Receive w/ ARQ」を選択します。
			ファイルを受信する場合は「Receive w/ ARQ」を、
			3DS側で「Send w/ ARQ」を選択しファイルを選択します。
			PCのマイクとスピーカーの近くに3DSを置くと自動で転送します。

			拡張子が「GRP」のファイルはGRPリソースとして、
			拡張子が「DAT」のファイルはDATリソースとして、
			それ以外はDATリソースとして、保存されます。
			TXTリソースはPC側ではUTF-8、改行コードLFまたはCRとして保存してください。
			プチコン側ではUTF-16に変換されます。

		スクリーンショットによるファイル転送
			PetitModemから「SCREENSHOT TRANSFER」を選び、転送したいファイルを選びます。
			読込、圧縮後、画像に変換されるのでスクリーンショットを撮影。
			容量が大きい場合は複数枚になることもあります。
			何らかの手段でPCに送ります。画質が変わる場合は変換できなくなります。
			PetitModemPCの「File」->「Convert ScreenShot」から「Convert ...」ウィンドウを開きます。
			ドラッグドロップするか、Openからファイルを選びます。
			変換したいファイル全てを選ぶ必要があります。
			保存したいフォルダを選択し、Convertを押すと変換されます。
			転送できない場合があるかもしれません。(10^-5程度の割合と思われます。)
			生成される画像は毎回異なるので、ダメな場合はもう一度スクリーンショットを撮影してください。

	LZSS for PetitCom
		圧縮・伸長したいファイルをドロップします。
		拡張子に応じて圧縮・伸長されたファイルがドロップしたファイルと同じフォルダに保存されます。
			PZG -> PNGに伸長
			PZT -> TXTに伸長
			PDA -> DATに伸長
			BMP/PNG/JPG -> PZGに圧縮
			TXT -> PZTに圧縮
			DAT -> PDAに圧縮
		
		画像は表示したいサイズにリサイズした後圧縮してください。
		圧縮率は50%程度です。

	詳細は一次配布サイト(http://rei.to/petitmodem.html)を参照ください。

アンインストール方法
	レジストリなどは使わないのでフォルダごと削除します。

ライセンス・利用料・寄付
	このソフトは無料で利用して構いません。今後有料化の予定もありません。ご自由にお使いください。 
	2次配布、商用利用、改造、リバースエンジニアリングなどもご自由にどうぞ。
	ソースコードは置いていませんが、欲しい人にはお渡しできます。 
	また、寄付を受け付けています。詳細は一次配布サイト(http://rei.to/petitmodem.html)を参照ください。

連絡先・著作者・一次配布サイト
	http://rei.to/petitmodem.html
	Rei HOBARA reichan@white.plala.or.jp
	連絡をする場合、件名に「PetitModem」の文字列が含まれるようにしてください。

ファイル構成
	PMODEMxxx.PRG
		「PetitModem」ソース
	PetitModem.exe
		「PetitModemPC」の版実行形式
	LZSS for PetitCom.exe
		「LZSS for PetitCom」の実行形式
	LZSSLIBxxx.PRG
		「LZSSLIB」ソース
	readme_ja.txt
		説明書き。このファイル。日本語。

注意事項
	http://rei.to/petitmodem.html を参照してください。
```
