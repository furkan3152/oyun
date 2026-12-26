# 1 WATCHING — Oyun Tasarımı

> "Smile! You're on camera."

Başlık, canlı yayınlardaki "1 watching" (1 kişi izliyor) sayacıdır. O bir kişi önce kimse, sonra anne, en sonda oyuncunun kendisidir. Sayaç bir yay çizer: 3 → 40 → 900 → **1** (iki saat boyunca) → anne yola çıkınca **0**.

> Uygulanacak sahne sahne plan: [`02-beat-sheet.md`](02-beat-sheet.md). Çelişki olursa sahne planı geçerlidir.

Tür: Hikâye odaklı korku · Süre hedefi: ilk oynanış 2–3 saat · Platform: masaüstü (Windows öncelikli, Linux; Unity 6.7 LTS, URP) · Dil: İngilizce seslendirme + altyazı, küresel pazar (metinler çeviriye hazır: CSV/JSON anahtarlı)

---

## 1. Tek cümlede oyun

312 abonesi olan bir YouTuber, tanınmak için kapanan bir AVM'de 24 saat geçirir; orada **bakılmak için ölmüş** insanlarla ve bakıldıkça yaklaşan sarı bir maskotla baş başa kalır.

## 2. Yüzeyde ne var, altta ne var?

| Katman | Oyuncu ne görür | Aslında ne anlatılır |
|---|---|---|
| 1. İlk bakış | Sevimli-korkunç sarı peluş, canlanan mankenler, kovalamaca | Eğlenceli korku oyunu |
| 2. Oyun ortası | 1996'daki "The Living Window" yarışması: 24 saat kıpırdamayan ünlü olur | YouTube'dan önce de insanlar görülmek için kendini tüketiyordu |
| 3. Oyun sonu | Kalabalık, vitrinde ölen kızı gösteri sanıp alkışlamış | **İzlemek, yardım etmek değildir** |
| 4. Annenin mesajı | Tehditkâr görünen `user_4471829` = Danny'nin annesi | **Görülmek ile sevilmek aynı şey değildir** |
| 5. İkinci oynanış | Üçüncü şahıs kamerayı kim tutuyordu? İki eşit kuram: Peeky (kamera 2,7 m yükseklikte) ya da sen | Onu orada tutan bakış oyuncunun bakışıydı |
| 6. En dip (Reddit) | 1996'da gelmeyen **8 numaralı yarışmacı** annesi miydi? | Korkup yemeğe giden kız yaşadı. Asla doğrulanmaz |

**Kural:** Mesaj hiçbir zaman karakter ağzından açıkça söylenmez. Oyuncu mekanikle yaşar, kendisi bulur.
Yasak cümleler: "Sosyal medya kötüdür", "Şöhret boştur" ve benzeri vaazlar.

## 3. Mekanik = Mesaj

1. **Vitrin mankenleri: bakınca donar, bakmayınca gelir.** Görüşün ±40° içinde ve önü açıksa donar (ekran genişliğinden bağımsız). 3. bölümden itibaren ayrıca **ışıkta** olmaları gerekir. Her adımda aynı porselen sürtünme sesi duyulur; ölüm hep "duymuştum" dedirtir.
2. **PEEKY: bakınca gelir, bakmayınca kaybeder.** Yalnız bakışın tam ortası (±12°, yaklaşık 0,6 sn) onu besler. Oyuncunun refleksi ("korktuğum şeye gözümü dikerim") burada öldürür. Kural hiç yazıyla açıklanmaz; üç kez, önce zararsız öğretilir: gündüz maskotla selfie → annenin dolap mesajı → öldürmeyen ilk gece karşılaşması. *"Don't look at it, honey. It gets bored if you don't look."*
3. **Yere bakmak çözüm değildir.** 20 sn yok sayılan Peeky ilgi ister: cama vurur, telefonun titreşimini taklit eder, tek kez alkışlar, Danny'nin açılışını Danny'nin sesiyle söyler. Bu öldürmez, bakmaya kışkırtır.
4. **İkisi aynı odada:** İkisini de görüş alanında tut, hiçbirini ortalama. *"Corner of your eye."* Oyunun imza gerilimi; tam hâliyle en çok üç kez.
5. **AKIL ↔ İZLENME.** Dehşeti telefona çekersen 1 izleyici bir anda binlere çıkar, sohbet dolar, pil gelir. **Akıl çubuğu gösterilmez**; bedel sonra ve yandan gelir (şakalar kısalır, Danny arkasından önce sayaca bakar). Bir iki çekim hiçbir sonu kapatmaz.
6. **POSE.** Vitrinde donarsın, nefesini tutarsın, yalnız müzik örterken bırakırsın. En çok 20 sn. Dört kullanım, dört ihanet: açılış sahnesi → çeneni düzelten porselen el → seni manken sanan polis → çalan telefon (Anne).
7. **Üçüncü şahıs → birinci şahıs.** Kamera bozulana kadar Danny'ye biraz fazla yüksekten bakarız. Kamera ölünce kafasının içinde kalırız.
8. **NEFES.** Panik anında basılı tutup ritimle bırakılan nefes paniği indirir.
9. **[Film] tuşu = kaydı başlat / durdur.** 1. bölümde "Okay, cut." ile öğretilir; durdurma işlevi bir daha hiç anılmaz. Son kapıda basılırsa 8. son açılır.

## 4. Karakterler

- **Danny (22)** — Kanal: *DannyIsHere*. Açılışı: "Hey! It's Danny, and... I'm here!" Kamerada enerjik, kamera kapanınca sessiz. Komik; korkunca şaka yapar, şakalar azaldıkça korku anlaşılır. Kırmızı kapüşonlu, sırt çantası. Babası öldüğünden beri annesiyle yaşar. Aradığı şey kalabalık değil, **eskiden kamerayı tutan kişidir**: kilitli "Normal" albümünde babanın yalnız sesi vardır: *"I got you, bud. Keep going."*
- **Mom** — Yalnız sesi var. Mesajları önce komik/bunaltıcı, sonra oyunun kalbi. `user_4471829` odur. Bunu söylemez; son mesajının arkasında Danny'nin az önceki sözleri kendi bilgisayarından duyulur. Neden gelmiyor? Çünkü Danny söz verdirdi: "Do not come down here." Polisi arar; polis gösteri sanır.
- **`user_4471829`** — Her yorumu ilk oynanışta sapık, ikincide anne gibi okunur: `you looked tired at 6:12`, `are you by yourself`, `i can see a door behind you`, `why did you stop talking`.
- **PEEKY** — Merryfield Mall'un 1996'dan kalma, elde dikilmiş gerçek maskot kostümü; içindeki şey kostüme uymuyor. Görünümü `05-art-direction.md` bölüm 2'de. (Eski tarifin görünümle ilgili kısmı geçersiz.) <!-- eski: **PEEKY** — Merryfield Mall'un 1996 maskotu. 2,7 m, hardal sarısı peluş, krem karın, dikişle gerilmiş kocaman gülümseme, içinde gerçek diş sıraları. Gözleri **kamera merceği**, içinde kırmızı REC ışığı. Kolları yere değer, elleri beyaz porselen manken eli. Yürürken eski AVM müziği detone çalar. Emoji kadar basit siluet = kapak resmi. Gündüz ağzı kapalı, ışığı sönüktür; sonradan görev çizelgesinde okunur: *MASCOT: position eliminated 1997.* 5. bölümden önce tam boy görünmesi toplam 4 dakikayı geçmez. -->
  Kostümün içindeki kişi **Sam**, Nell'in ağabeyi. Buğulanmış mercekten kardeşinin öldüğünü göremedi; alkış sandı, dansa devam etti.
- **Nell (19)** — 7 numaralı yarışmacı. Yakasında nergis (daffodil → Narkissos), konuşan oyuncak bebeğin adı *Little Echo* (Ekho). İkisi de bilinçli ve hiç açıklanmaz. Bebek onun fısıldadığını tekrarlar: *"Hello! Good luck!"* Üçüncü cümle son kasete kadar anlaşılmaz: *"Sammy? I don't feel good."* Kalabalık bebekten geldiği için gülmüştür.
- **Sunucu (Ricky Valentine)** — Yalnız kasetlerde. Neşeli, parlak, korkunç. "Give it up, folks!"
- **Sohbet** — 900 kişilik canlı sohbet 1996 seyircisidir. Adları stüdyodaki katılım kâğıdıyla aynıdır; hiç söylenmez.
- **Vitrin mankenleri (1–6)** — Öbür yarışmacılar. Ayaklarında yarışma numarası. 8 numaralı kaide boştur.
- **Zoe (co-op)** — Kanal: *ZoeAfterDark*. Danny'den bir tık daha ünlü (4.100 abone). İkisi de bunu unutmaz.

## 5. Mekân: MERRYFIELD MALL (slogan: "Smile! You're at Merryfield!")

**Zemin kat:** Ana giriş · Atrium (cam zemin, altında tarihi şapel kalıntısı) · Danışma · Fotoğraf kabini · Bellamy's giyim (mankenler) · Toy Kingdom · VoltHouse (TV duvarı, robot süpürgeler) · Kahve köşesi
**Birinci kat:** Yemek katı · Atari salonu · Peeky's Playhouse (top havuzu) · Sinema · Güvenlik odası · Acil çıkış koridoru
**Bodrum:** Servis koridorları · Elektrik/jeneratör · Manken deposu · Living Window stüdyosu (1996) · Şapel

**Ev:** Yalnız Danny'nin odası, tek webcam açısı (0. bölüm, sahte sabah ve üç son aynı seti kullanır). Mutfak yapılmaz; kapının altından ışığı ve sesi gelir.

Cam zemin üç kez kullanılır: (1) üstünden aşağıdaki şapele bakarsın, (2) şapelden yukarı bakınca camın üstünde Peeky durur, (3) finalde cam kırılır.

## 6. Bölümler

Toplam hedef ≈ 2 saat 30 dk (tahmin; oyuncu testiyle doğrulanacak). Ayrıntı: `02-beat-sheet.md`.

### 0 · "11 Views" (≈5 dk)
**Soğuk açılış, oynanabilir, 60 sn:** Parlak bir vitrindesin, kalabalık alkışlıyor: *"Don't move, sweetheart. You're doing great."* Işıklar söner, alkış tek çift ele iner, camda beyaz bir el ve kırmızı nokta. `1 watching`. Kesme: Danny sayfayı yeniler, 11 görüntüleme.
- Anne kapıyı yüklemeden önce çalar. Sapık yorum sonra gelir. Analitik sayfasının altı görünür ama kaydırılmaz.
- Masadaki fotoğrafta tarih; ekranda annenin el yazısıyla not. Rakip kanalın videosu 2,1M. Karar.

### 1 · "Recording" (≈26–30 dk, üçüncü şahıs, REC çerçevesi)
AVM açık, kalabalık, sıcak ışık, neşeli müzik. Intro (3 deneme) ve [Film] ile kes. Maskotla selfie zorunlu; dev burger, mankenle yarışma, atari, cam zeminden **ikisi** seçilir. Her biri sonraki bir mekaniği gizlice öğretir.
- **İyi son kapısı açık:** Anne arar. Kapıdan çıkmak ikinci bir kararlı itiş ister → *Dinner*.
- Kapanış, saklanma, sonra AVM senin: popcorn, top havuzu, scooter (parkur = final kovalamacasının tersi). İzleyici 3 → 40 → 900.
- Yaklaşık her 3 dakikada bir inkâr edilebilir yanlış ayrıntı. Sohbet: "**wait who's filming**". Danny: "It's an auto-follow rig. Forty bucks. Do not buy it."
- Kamera %84 şarjla ölür. Siyah. Nefes. Birinci şahıs. (Yansımadaki siluet ve ikinci ayak sesi **ikinci oynanışa** saklanır.)

### 2 · "Good Luck" (≈33 dk)
Yayın telefona düşer: 900 → **1**. Acil çıkış kilitli. Üç pano, üç ayrı korku: **Bellamy's** (sırtın dönük), **Atari** (gürültü duyman gerekeni örter), **Sinema** (90 sn boyunca *hiçbir şey olmaz*).
- Dolap mesajı, Peeky'nin ilk gece görünüşünden önce, güvenli koridorda çalar. İlk karşılaşma öldürmez.
- Başarının bedeli vardır: güç gelince müzik ve vitrin ışıkları da gelir.
- 911 aranabilir: "The alarm company shows that building as empty."

### 3 · "The Living Window" (≈35 dk)
Bodrum. Yeni kural: **ışığın bakışındır**; karanlıktaki manken yürür. Depoda sayım: listede 60, odada 61. Oynanabilir 1996 kasetleri: kalabalığın içinde tek fiilin `[E] Clap`.
- **Şapel:** "Sit a minute / Keep moving." *"I don't really know how this works. ...Hi."* Her durumda bir mum yanar. Burada çekim yapılamaz. Oyun yorum yapmaz.
- Camın üstünde Peeky. Jeneratör; ışık gelir ve ne kadar yakında oldukları görülür.
- Pose, Nell'in vitrininde. Son zorunlu kasette kalabalığın neye güldüğü duyulur.

### 4 · "Don't Look" (≈34 dk)
Hedef: güvenlik odasından gece kilidini aç. VoltHouse TV duvarında Danny'nin **şu anki** görüntüsü. Televizyondaki Peeky'ye bakmak da onu besler.
- Güvenlik odası: kayıtlarda Danny yok, yalnız sallanan bir fener. Dört ekrandan yol ezberle, sonra karanlıkta yürü.
- **Tek sabotaj, gözünün önünde:** porselen bir el şalteri sakince indirir.
- Polis içeri girer; feneri vitrini tararken Peeky arkandadır, kıpırdayamazsın. Çıkarken kepengi indirirler.
- **Tek sahte son:** sabah, oda, jenerik. Fareyi oynatınca bütün jenerik kıpırdar: VoltHouse'ta bir televizyondadır.
- Sonra üç dakika hiçbir tehdit: Danny yerde kraker yer. Çantada takip cihazı hâlâ ambalajında. Annenin son mesajı ve tek cevap hakkı.

### 5 · "Hour 24" (≈15 dk)
Kovalamaca → kırılan cam → sessiz şapel → sekiz kaide → kapı. Yakalanmanın ilk ikisi geri yükler, üçüncüsü sondur. Karar sessizce, oyuncunun yaptıklarıyla verilir.

### Epilog · "No Footage" (≈2 dk)
Yalnız kanıt ekranı ve iki memurun sesi. "How tall is whoever's holding this?" "...Nine feet?" Kesme. Menü.

## 7. Sonlar

| # | Ad | Koşul | Duygu |
|---|---|---|---|
| 1 | **Dinner** | 1. bölümde kapıdan çıkıp eve git | Sıcak ve tam. Danny dizüstünü üstümüze kapatır; yalnız sesleri duyarız. "Continue" yanık kalır: "It'll get cold." |
| 2 | **Closet** | 2. bölümden sonra, tehdit yokken saklandığın yerde 4 dk kal | Absürt komedi: manken kapıyı açar, nazikçe kapatır. "...Occupied." |
| 3 | **Number 8** | Finalde 3. yakalanış / akıl sıfır | Kaide artık boş değil. Bu kez kıpırdamaması gereken sensin |
| 4 | **The Red Light** | Kaç, başka hiçbir koşul tutmazsa | Evde, güvende. "Could you turn off the red light, please?" "Honey, there isn't one." |
| 5 | **Viral** | Kaç, 10 gece çekiminden en az 7'si | Annesine kapıyı üç kez yeniden çaldırır; REC'e **oyuncu** basar |
| 6 | **Morning** | Kaç, akıl ≥ 60 ve anneye `can you come get me` | Sayaç 0. Farlar. "I'm here. I'm here." |
| 7 | **Take His Hand** | 7 kaset + Peeky'ye bakmadan elini tut | Gerçek son |
| 8 | **The Viewer** | Son kapıda [Film] (kaydı kes) ya da uzun süre hiçbir şey yapma | Danny kurtulur, sen göremezsin. Menü: **0 WATCHING** |

Her son Danny'nin açılışını ("I'm here!") bükerek kullanır. "I wish I'd never done this" yalnız iki kez geçer: burger şakasında ve *Number 8*'de bebeğin ağzından.

**Yeniden oynama:** Menü sekiz kaidedir; her son birini doldurur. Danny'nin sayfası artık **12 views, 2 unique** gösterir: "Twelve. Huh. Somebody new." Oyun oyuncunun *ne yaptığını* hatırlar: "Weird question. Did we already do the burger?" Menüde **"Wipe My Memory"** düğmesi vardır; basınca Danny ekrana bakar: "Hey. First time here?"

## 8. Modlar

- **Hikâye** — 3 zorluk: *Viewer* (görev listesi + işaret, geniş tolerans), *Creator* (görev listesi), *Lost* (hiçbiri; tamirler yalnız burada bozulur). Ölünce ekran gerçek ölüm karesinden **clickbait kapak resmi** yapar: "HE WAS RIGHT BEHIND ME (NOT CLICKBAIT)", 3 views. Kaydedilebilir.
- **Yayıncı Modu** (co-op'tan önce gelir) — Sohbet *ilgidir*: Peeky ekrandayken adını ya da "look" yazan her mesaj onu besler. Yayıncı sohbete susması için yalvarır. "Killed by 214 people watching." İzleyici sayısına göre ölçeklenir; küfür/isim süzgeci, gecikme ayarı, kapatma düğmesi. Telifli müzik yok.
- **İki Kişi** — oda kodu; Danny + Zoe, 4 perde, ≈50 dk, yalnız iki kişiyle çözülen görevler. Finalde gizli seçim: *Wait / Run*. Epilog her oyuncuya diğeri için söyler: "You keep saying 'we.' There's one person on this footage." Böylece "Danny tek başınaydı" bozulmaz.
- **Speedrun** — sayaç, ara sahne yok, bölüm dereceleri, en iyi süre.

## 9. Oyuncu psikolojisi haritası

| An | Oyuncu ne düşünür | Biz ne yaparız |
|---|---|---|
| İlk 60 sn | "Menü, yürüme, eğitim…" | Vitrinde, kıpırdayamaz hâlde başlar |
| İlk manken | "Bakmayınca gelecek, klasik" | İki kablo boyunca gelmez. Üçüncüde yanında, Danny'nin çömelişini taklit ediyor |
| Karanlık koridor sonu | "Jumpscare gelecek" | Gelmez; arkasındaki kapı yavaşça kapanır |
| Peeky ilk gece | "Gözümü ayırmayayım" | Yaklaşır ama öldürmez; kuralı sohbet oyuncudan önce çözer |
| "Yere bakarım, biter" | "Oyunu çözdüm" | Peeky ilgi çekmeye başlar |
| Üçüncü pano | "Burada kesin bir şey olacak" | Hiçbir şey olmaz |
| Işık gelince | "Bitti, güvendeyim" | Işık yalnızca ne kadar yakında olduklarını gösterir |
| Kaset izlerken | "Ara sahne, güvenli" | İkinci kasette kalabalıktan biri dönüp ona bakar |
| `user_4471829` | "Bu adam onu öldürecek" | Annesidir; şüphe suçluluğa döner |
| Jenerik | "GG, bitti" | Fareyi oynatır; jenerik televizyondadır |
| Pose sırasında telefon | "Aç! Hayır, açma!" | Doğru hareket annenin aramasını çaldırmaktır |
| Kaydet düğmesi | "Bedava pil" | Bedeli yandan ve geç gelir |
| Hiçbir şey yapmazsa | "Oyun beni zorlayacak" | Oyun bekler. Beklemek de bir sondur |

Kural: ucuz jumpscare en fazla **5**; her birinin öncesinde en az 40 sn sessizlik ya da kahkaha olur. Sahte son en fazla **1**. Sahte çökme, silinen kayıt, sahte işletim sistemi penceresi **yok**.

## 10. Hassas konular
Danny'nin kendine zarar verdiği yalnız ima edilir (sargı bezi, yarım cümle); eylem, yöntem, yara gösterilmez. Ölüm ekranı (kapak resmi) hiçbir zaman bu çağrışımların yanında kullanılmaz. Akıl hastanesi klişesi yok. Şapelde çekim yapılamaz ve orada kimse ölmez. Açılışta içerik uyarısı ve "hassas içeriği azalt" ayarı vardır. Dini semboller alay konusu değildir; oyun yanıt da vermez, yalan da demez.

## 11. Sanat yönü
- Gerçekçi, ağırbaşlı görünüm: gerçek oranlı insanlar, gerçek malzeme, karakter ile mekân aynı fotoğraftan çıkmış gibi. Oyuncaksı tasarım yok. Ayrıntı ve bağlayıcı kurallar: `05-art-direction.md`.
- Renk dili: **sarı = bakış**, kırmızı = kayıt, yeşil = çıkış, soğuk mavi = yalnızlık, sıcak turuncu = anne/ev.
- Gündüz AVM'si gerçekten güzel olmalı; oyuncu onu özlemeli.

## 12. Ses yönü
- AVM müziği (özgün, 90'lar) oyunun her yerinde geri gelir: normal → yavaş → tek nota → müzik kutusu → alkışın içinde.
- Sessizlik bir enstrümandır. Peeky yaklaşırken **sesler azalır**.
- Alkış sesi en korkunç sestir; ilk duyulduğunda mutlu bir sestir.

## 13. Uzman eleştirisinden sonra değişen kararlar
- "I wish I'd never done this" her sondan çıkarıldı; ortak cümle "I'm here!" oldu (madde 7).
- *Koğuş 24* → *The Red Light*; hastane yerine Danny'nin odası. Kırmızı ışık cümlesi korundu.
- *Elini Tut* → *Take His Hand*. *İzleyici* artık ilk oynanışta da görülebilir ve oyunu kapatmayı gerektirmez.
- Şapelde "Pray / Don't" ve "I'm wasting my time" yerine daha saygılı bir an.
- Tamirlerin sürekli bozulması ve birden fazla sahte son çıkarıldı.
- Reddedilenler: 3:12 yüklemesi, "nine hours earlier" yazısı, bütün gece otoparkta bekleyen anne, izleyici sayısına bağlı eski "you again" sohbeti (yerine 12 görüntüleme).
