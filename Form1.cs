using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Drawing;

namespace laife_arayuz_alternatif
{
    public partial class mainwindow : Form
    {
        [DllImport("user32.dll")]
        static extern bool HideCaret(IntPtr hWnd);

        private string apiKey => Properties.Settings.Default.GroqApiKey;
        private static readonly string apiUrl = "https://api.groq.com/openai/v1/chat/completions";

        // API key giriş ekranı için panel
        private Panel pnl_keyGiris;

        private List<object> gecmis = new List<object>
        {
            new {
                role = "assistant",
                content = "# EDM Bilişim – Şirket ve Ürün Portföyü  
**EDM Bilişim Sistemleri ve Danışmanlık A.Ş.** 2010 yılında kurulmuş, e-dönüşüm çözümleri sunan bir yazılım firmasıdır. İstanbul merkezli olan şirketin İstanbul ve Ankara’da ofisleri bulunur. EDM Bilişim, Gelir İdaresi Başkanlığı (GİB) onaylı e-dönüşüm hizmet sağlayıcısıdır ve **e-Fatura, e-Defter, e-İrsaliye, e-Bilet, e-Serbest Meslek Makbuzu, e-Müstahsil Makbuzu, e-Gider Pusulası, e-Sigorta Komisyon Gider Belgesi, KEP, e-İmza, e-Bordro, Personel Teşvik, Zaman Damgası** ve **EBYS** gibi pek çok elektronik belge hizmeti sunar. Şirketin web sitesindeki ürün listesi, bu hizmetleri görsel menülerle ayrıntılı biçimde tanıtır. Örneğin, “E-Belge Dönüşüm Hizmetleri” altında **e-Fatura/E-Arşiv, E-İrsaliye, E-Bilet, E-SMM, E-Müstahsil** vb., “e-Kayıt ve Arşiv Hizmetleri” altında **e-Defter, EBYS, Bulut Yedekleme** yer alır. Ayrıca EDM, “Yetki Belgeleri” bölümünde e-Fatura, e-Defter, e-Bilet vb. için resmi entegratör sertifikalarına sahip olduğunu belirtir.  

## Ürün Modülleri ve Özellikleri  

### Elektronik Fatura ve Arşiv  
- **E-Fatura:** Yasal yükümlüler için elektronik ortamda fatura düzenleme ve gönderme hizmetidir. GİB onaylı kapalı sistemle çalışır; faturalar GİB’e veya özel entegratöre iletilir. Kurumsal ERP veya muhasebe sistemleriyle tam entegre edilebilir. EDM E-Fatura; kağıt fatura maliyetini ortadan kaldırır, fatura arama, filtreleme, otomatik onay/ret gibi özellikler sunar. EDM’nin E-Fatura sistemi “sabit ücret + kontör” modeline sahiptir; entegrasyon ücretini bir kere ödeyip ömür boyu kullanırsınız, kullanım süresince yalnızca kesilen belge başına küçük bir **kontör ücreti** ödersiniz. EDM, gizli ek ücret veya kota uygulamadığını özellikle vurgular.  
- **E-Arşiv Fatura:** E-Fatura mükellefi olmayan kurumlara yönelik elektronik fatura hizmetidir. E-Fatura sistemine benzer altyapıyla çalışır ancak e-fatura geçmeyen gerçek/tüzel kişilere gönderilen faturaları içerir. EDM sitesinde E-Fatura ile E-Arşiv farkları özetlenmiştir: *“E-Fatura sadece e-faturaya geçmiş mükelleflere gönderilir, E-Arşiv Fatura ise e-faturaya geçmeyen tüm kurumlara ve bireylere gönderilir. E-Fatura gönderimi GİB kapalı çevrimiyle iken, E-Arşiv faturalar elektronik posta veya SMS ile iletilir ve GİB’e ertesi gün bildirilir.”*. E-Arşiv belgeleri de EDM altyapısında 3DS şifreleme ile güvenli saklanır.  
- **İnteraktif E-Arşiv Fatura:** (Web üzerinden belge sorgulama sistemi) Yine GİB onaylıdır, fatura ve diğer e-belgelerin alıcılarla interaktif paylaşımı için kullanılır. EDM’de bu servisin ayrıntıları portal bağlantılarında bulunur.  
- **Ön Muhasebe:** E-Fatura/Arşiv öncesi basit stok ve cari takip modülüdür. EDM “Ön Muhasebe” modülü, perakende satışlar için basit ekstre çıkarabilir, e-belge otomasyonu öncesi önden muhasebe işlemlerini destekler. Tüm EDM e-belge ürünleri ile entegredir.  

### Elektronik Sevk ve Tahsilat Belgeleri  
- **E-İrsaliye:** Mal sevkiyat belgelerini (sevk irsaliyesi) elektronik ortamda düzenleme imkânıdır. Kağıt sevk irsaliyesi ile aynı hukuki geçerliliğe sahiptir. Her işlemin GİB’e raporlanması zorunludur. EDM E-İrsaliye sisteminde belgeler **barkod** içerir; bu sayede yetkililer barkod okutularak mal hareketlerini doğrulayabilir. E-İrsaliye teknik altyapısı e-Fatura ile aynıdır (kapalı sistem). EDM kullanıcılara elektronik basit irsaliye oluşturma, GİB raporlama ve sınırsız arşiv imkânı sunar.  
- **E-Dekont (e-Müstahsil/Dekont):** Banka dekontlarının elektronik ortamda düzenlenmesini sağlar. “E-Dekont” olarak anılan bu hizmette banka işlemleri otomatik e-belgeye dönüşür. EDM E-Dekont altyapısında kurumsal yük dengeleme (load balancer), mesaj kuyruğu (RabbitMQ) ve Luna HSM güvenlik modülü kullanılmıştır; sistem saniyede ~1000 belge işleyebilir. Dekontlar GİB’e elektronik olarak raporlanır ve EDM sunucularında 10 yıl boyunca *4’lü yedekleme* ile 3DS şifreleme kullanılarak güvenle saklanır. Böylece yüksek hacimli bankacılık verisi bile güvenilir şekilde işlenir.  
- **E-Gider Pusulası:** Vergi mükellefi olmayan kişilerden (esnaf veya gerçek kişilerden) yapılan alımlarda düzenlenen gider pusulalarının e-belgesi formudur. Yasal olarak GİB’in teknik kılavuzlarına uygun şekilde oluşturulur; uygulama, bu kağıt gider pusulalarını *elektronik ortamda oluşturma, güvenli iletme, arşivleme ve ibraz* süreçlerine geçirir. Kısaca, e-Fatura düzenlenmesi mümkün olmayan durumlarda (satış karşı tarafı mükellef değilse) GİB’in yayımladığı e-Gider Pusulası kullanılır. EDM E-Gider Pusulası hizmetinde tekli belge oluşturma, dakikalar içinde onaylama ve gönderim mümkündür. Belgeler EDM altyapısında elektronik imza/mali mühürle güvenle saklanır ve yetkisiz erişimlere karşı korunur. Ayrıca ERP ve muhasebe sistemleriyle entegre çalışarak işlem adımlarını otomatikleştirir. EDM, e-Gider Pusulası hizmetiyle kağıt-arşiv maliyetini azaltmayı ve operasyonel verimliliği artırmayı hedefler.  
- **E-Sigorta Komisyon Gider Belgesi:** Sigorta, emeklilik ve reasürans şirketlerinin, sigorta aracılarına (acente/broker) ödediği komisyonların e-belgesi olarak düzenlenir. Kağıt “Sigorta Komisyon Gider Belgesi”yle aynı hukuki niteliktedir. EDMBilisim bu yeni e-Belge için tam uyumlu bir sistem sunar. **Nasıl çalışır:** Sigorta şirketleri veya acenteler yazılım seçiminden veri girişine kadar tüm süreci EDM platformu ile gerçekleştirebilir. Oluşturulan e-belge elektronik imza veya mali mühür ile onaylanır, elektronik veya kağıt olarak muhataba iletilebilir. EDM sistemi gelen irsaliye/fatura verilerini ERP’ye işler, GİB’e ertesi gün saat 24:00’e kadar raporlar, sonrasında 10 yıl çevrimiçi saklar. EDM “Neden EDM e-Sigorta?” bölümünde, ERP ve muhasebe entegrasyonunu öne çıkarır. Özetle, sigorta şirketleri komisyon belgelerini EDM ile dijitalleştirip arşivleyebilir ve muhasebeye otomatik aktarabilir.  
- **e-Serbest Meslek Makbuzu (e-SMM):** (13 Aralık 2017 sonrası) Serbest meslek erbabı (avukat, doktor, mühendis vb.) tarafından düzenlenen makbuzların e-belgesi versiyonudur. Kağıt SMM ile aynı yasal geçerliliğe sahiptir. EDM e-SMM uygulaması ile meslek erbabı dakikalar içinde makbuz oluşturup elektronik ortamda karşı tarafa iletebilir. Tüm e-SMM işlemleri GİB’e ertesi gün raporlanır. EDM e-SMM’de belgeler “4 yedek + 3DS şifreleme” ile güvenle saklanır; istenen anda online erişilebilir. Ayrıca ERP/muhasebe sistemlerine tam entegrasyon imkânı ve 7/24 müşteri destek hizmeti sunulur.  
- **e-Müstahsil Makbuzu:** Çiftçilerden tarımsal ürün satın alan mükellefler için düzenlenen elektronik makbuzdur. Kağıt müstahsil makbuzu ile aynı yasal niteliktedir. Teknik olarak e-Arşiv altyapısını kullanır; tek fark GİB’e her işlem sonrası raporun ertesi gün yapılabilmesidir. EDM e-Müstahsil avantajları arasında, belgelerin elektronik ortamda 10 yıl arşivlenmesi ve 3DS şifreleme ile korunması bulunur. Bu sayede çiftçiler de kağıt makbuz yerine mobil veya bilgisayarlarından e-belge alabilir.  
- **e-Kıymetli Maden Alım/Satım Belgesi:** 1 Mayıs 2023’ten itibaren kıymetli maden ticareti yapan yetkili müesseselerin, altın vb. alım-satım belgelerini elektronik ortamda oluşturmasını sağlayan uygulamadır. Kağıt Kıymetli Maden Alım/Satım Belgesiyle aynı hukuki statüde olup GİB’e raporlanır. EDM e-Kıymetli Maden ile firma içi ERP/muhasebe sistemleri entegre çalışarak alım-satım işlemlerini hızlıca e-belgeye dönüştürebilir; belgeler EDM sisteminde 10 yıl 4 yedekle ve 3DS şifreleme ile arşivlenir. EDM, bu belgelerin mobil ve web erişimlerini de sağladığını vurgular.  
- **e-Döviz Alım/Satım Belgesi:** Döviz büroları için özel e-belge çözümüdür (1.1.2022 itibariyle zorunludur). Türkiye’de faaliyet gösteren tüm döviz büroları e-Döviz belgesi düzenlemekle yükümlüdür. EDM e-Döviz uygulaması, döviz işlemlerini elektronik belgeye dönüştürür; sisteme girilen XML faturalar GİB’e iletilir. E-Döviz belgeleri de 10 yıl boyunca EDM altyapısında 4 yedekli 3DS şifreleme ile saklanır. Ayrıca ERP ve muhasebe sistemleriyle tam entegrasyon imkânı sunulur.  

### Kurumsal ve Sistem Ürünleri  
- **EBYS (Elektronik Belge Yönetim Sistemi):** Kurumsal dokümanların girişinden arşivine kadar tüm aşamaları yöneten pakettir. EDM EBYS’de belgeler kurum içinde oluşturulur, elektronik onaya sunulur, web veya mobil portal üzerinden görüntülenir. Sistem; HTML5/Ajax tabanlı arayüz, WCF web servisleri, profil formları, gelişmiş yetkilendirme, ek dosya ekleme, belgeler arası ilişkiler ve gömme PDF görüntüleme gibi özelliklere sahiptir. Belgeler üzerinde tam metin arama ve indeksleme yapılabilir. Büyük ölçekli senaryolar için dağıtık mimari ve cache desteği vardır. EBYS ile kurum, onay süreçlerini hızlandırıp, iş akışlarını otomatize edebilir.  
- **Bulut Yedekleme:** Kurumsal verilerin (fatura, irsaliye, defter vb.) yedeklerini bulutta tutan hizmettir. EDM, Türkiye’deki veri merkezlerinde 4 yedekli olarak yedekleme sağlar. Örneğin E-Defter saklama modülünde *Turkcell ve Vodafone* veri merkezlerinde 4 kopya tutulur. Bu sayede veriler siber saldırı veya felaket durumunda bile güvence altındadır.  
- **Sektörel Çözümler:** EDM, e-belge altyapısını farklı sektör gereksinimlerine adapte eder. Örneğin **E-Bilet** (sinema, tiyatro, hava/otobüs taşımacılığı için elektronik bilet) ve **E-Adisyon** (restoran-kafe e-adisyon sistemi) bu kapsamdadır. EDM E-Bilet servisiyle taşıma ve etkinlik firmaları elektronik bilet düzenleyebilir; belgeler elektronik/mail ile müşteriye ulaşır. E-Bilet platformunda biletler 4 yedekle ve 3DS şifreleme ile saklanır. E-Adisyon ise restoran, kafe vb. işletmelerde masada imzalanan hesap fişinin elektronik karşılığıdır. EDM E-Adisyon ile hesap açma, sipariş takibi ve fiş oluşturma tamamen dijitalleşir; oluşturulan e-adisyonlar GİB’e gönderilerek e-Fatura veya perakende fişine dönüştürülür. Adisyon sisteminde entegrasyon sayesinde siparişler doğrudan muhasebeye yansır. EDM ayrıca E-Adisyon ile 550+ ERP/muhasebe sistemini (Logo, Parasut vb.) entegre ettiğini belirtir. Yine E-Kasa (perakende mağaza e-kasası) modülü, satış fişlerini anında e-Fatura/e-Arşiv’e dönüştüren bir çözümdür. E-Kasa’da ödeme onayı alındığında EDM web servisi faturayı UBL formatına çevirir ve GİB’e raporlar; bütün işlemler 3DS korumalı saklamaya girdiğinden kağıt fişler ortadan kalkar.  

### Kimlik ve Güvenlik Ürünleri  
- **KEP (Kayıtlı Elektronik Posta):** Resmi yazışmaların güvenli dijital posta ile yapılmasını sağlayan hizmettir. EDM KEP hizmeti üzerinden kurumlar *@kek’tan KEP posta adresi* alabilir ve kanuni öneme haiz yazışmalar yapabilir. İstenirse EDM KEP portalı via oturum açılabilir. Ayrıca **KEP İK (Personel KEP)** modülüyle bordro, iş alım, tebligat gibi süreçlerde KEP entegre kullanımı sağlanır. EDM KEP çözümü e-bildirgelere tam entegre edilebilir (örneğin e-Mutabakat KEP adresiyle otomatik yapılır).  
- **e-İmza ve Mali Mühür:** Kağıt yerine geçen elektronik imza çözümleridir. **e-İmza (GİB mührü)** ve **Mali Mühür (damga)** hizmetleri, şirketlerin e-belge oluştururken belgeleri güvenli hale getirmek için kullandığı sertifikalardır. EDM, TÜBİTAK E-Devlet kapısı üzerinden mali mühür/e-imza başvurusu yapar, belgenin entegrasyonunu gerçekleştirir. EDM’nin e-imza modülü, mobil/PC imza tanıma ve toplu imzalama gibi ek özellikler içerebilir (yalnızca lisanslı).  
- **e-Mühür:** Elektronik imza/e-mühür portali üzerinden kamu veya özel kuruluşların belge mühürleme çözümlerini sunar.  
- **Zaman Damgası:** Elektronik belgelere zaman bilgisini imzalı olarak ekler. EDM entegre zaman damgası servisleriyle belgelerin düzenlenme zamanı doğrulanabilir.  
- **UETS (Ücret Pusulası, Çizelge):** Ücret pusulası ve çizelgelerinin e-belge versiyonudur. Gelir Vergisi’ne tabi ödeme bilgilerinin KEP veya e-İmza ile uzaktan iletilmesini sağlar. EDM UETS, entegre e-arşiv olarak hazırlanabilir.  
- **Personel Teşvik Sistemi:** 2022’de başlayan işçi ve çalışan teşviklerinin takibi için geliştirilen bir çözümdür. EDM bu modülle SGK bildirgelerini ve teşvik raporlarını entegre biçimde yönetir. Şirketlerin istihdam teşviklerini kullanabilmesi için gerekli e-Form ve onay süreçlerini basitleştirir.  

## Teknik Mimari, Entegrasyon ve Belgeler  
- **Altyapı Mimarisi:** EDM çözümleri yüksek ölçek için çok katmanlıdır. Örneğin **E-Dekont** servisi, **yük dengeleme (load-balancer)**, **RabbitMQ** gibi mesajlaşma altyapısı ve **Luna HSM** donanımları ile çalışır; böylece *saniyede 1.070 dekont* işleme kapasitesi sağlanmıştır. Tüm e-belgeler, Türkiye’deki yedekli veri merkezlerinde (Turkcell/Vodafone altyapısında) saklanır. Belgeler **4 kopya** halinde tutulur ve *3DS güvenlik şifrelemesi* ile koruma altına alınır. Örneğin EDM E-Fatura/E-Arşiv platformunda faturalar 10 yıl boyunca (kanuni süre) bu yöntemle muhafaza edilir.  
- **API ve Entegrasyon:** EDM, e-belge çözümlerini web servisleri (SOAP) üzerinden entegre eder. Geliştiriciler için **EDM E-Fatura Geliştirici Kılavuzu** (v4.2.1) yayımlanmıştır. Bu kılavuzda WCF (SOAP 1.1/1.2) tabanlı servis uç nokta adresleri, `AddDocument`, `LoginUser` gibi metodlar yer alır. EDM ayrıca .NET, PHP, Delphi vb. örnek kodlar sağlar. Sonuç olarak, kurumların kendi ERP veya muhasebe yazılımlarından EDM servisine belge gönderimi-görüntüleme yapılması mümkündür. EDM ürünleri (örn. E-Fatura, E-Defter, E-İrsaliye vb.) toplu çalışabilir; birçok ürün ortak bir portal üzerinden yönetilir. Örneğin **EBYS**’de web ve mobil portal (HTML5/Ajax) ile WCF servisleri bir arada çalışır, kullanıcılar belge üzerinde profil formu, ilişkilendirme, tam metin arama gibi özelliklerden yararlanır. Belgeler gerektiğinde KEP/e-İmza ile imzalanabilir.  
- **Entegratör ve Sertifikalar:** EDM, GİB tarafından onaylı *entegratör* firmadır ve gerekli “Yetki Belgesi”lere sahiptir. E-Fatura, E-Defter, E-Bilet vb. için resmi entegratör sertifikaları (BT Konf. onayı) bulunmaktadır. Bu sayede kurumların e-belge başvuruları ve bağlayıcı imzalama süreçleri EDM üzerinden yürütülebilir. Süreç yönetiminde ITIL uyumlu yaklaşım uygulanır.  
- **Destek ve Eğitim:** EDM, ürünleri için 7/24 müşteri destek hizmeti sunar. Her müşteriye özel satış ve teknik servis temsilcisi atanır; kurulum, eğitim ve teknik destek bu ekipler aracılığıyla sağlanır. Birçok ürün için anahtar teslim kurulum vaadi vardır: örneğin E-Kıymetli Maden başvuruları onaylandıktan sonra *“30 dakika içinde portal açma ve ERP entegrasyonu”* yapılır. Ayrıca EMS “müşteri memnuniyeti” ve “sayılarla EDM” gibi raporlarla referans ve başarı örnekleri sunar.  

## Lisans, Kullanım Koşulları ve Veri Koruma  
- **Fiyatlandırma ve Lisans:** EDM genelde “bir kerelik entegrasyon ücreti + kontör” modeli uygular. Yıllık veya aylık sabit ücret yerine, entegrasyon ücreti bir defaya mahsus ödenir ve hizmet ömür boyu kullanılabilir. Şirket, **“gizli, aldatıcı tarifeler”** uygulamadığını; kullanılmayan kontörleri ay sonu veya yıl sonunda kullanımdan düşürmediğini, aksine en az 5 yıl süreyle devrettiğini belirtir. Ürün aktivasyonları ücretsizdir. Örneğin E-Adisyon, E-Kasa, E-Sigorta modüllerinde **“Etik Ücretlendirme”** politikası vurgulanır (herhangi bir gizli ücret yok). EDM yazılımları tescilli olup, kaynak kodlar şirket malıdır; kullanıcılar genellikle hizmete erişim (SaaS) şeklinde abone olur. Fiyat listeleri “E-Ürün Fiyatları” sayfalarında gösterilir.  
- **Veri Koruma ve Gizlilik:** EDM’nin web sitesinde yer alan “Kişisel Veri Aydınlatma Metni”ne göre, EDM müşterilerinin kişisel verileri KVKK (6698 sayılı Kanun) kapsamında korunur. Şirket, gerekli haller dışında verileri yurtdışına aktarmamaktadır. E-belge çözümleri kapsamında işlenen veriler (fatura bilgisi, kimlik numaraları vb.) devlet düzenlemelerine uygundur. KEP ve e-İmza kullanımı ayrıca e-Güvenlik yönetmeliği kapsamındadır. Kullanıcıların verilerini EDM bulutuna kaydetmesi, KVKK ve banka düzenlemeleri doğrultusunda güvenli kabul edilir. Ancak, eğitilecek yapay zeka için bu belgeleri toplarken kişisel/vergi bilgilerini dikkatle anonimleştirmek gerekir.  
- **İçerik Kullanım ve Telif:** EDM web sitesi ile geliştirici dokümanları kamuya açık olsa da içerikleri şirketin telif hakkına tabi olabilir. RAG (bilgi tabanı) için bu içeriğin kullanımı (özellikle geniş çapta kopyalama) telif ihlali oluşturabilir. Bu nedenle rapor ve modeli oluştururken EDM’den sağlanan bilgileri özetleyerek veya izin alarak kullanmak önemlidir. Mevcut kamuya açık bilgiler (yasalar, genel teknik kılavuzlar) telif sınırları dışında olsa da EDM’nin özgün tanım ve sloganları korumalıdır. Bu raporda dış alıntılar uygun şekilde referanslandırılmıştır; geliştirilecek asistanda da bu metinleri yeniden üretmek yerine anlama ve soru-cevap yeteneği ön planda tutulmalıdır.  

## RAG Veri Tabanı Hazırlama ve Model Önerileri  
**Bilgi Toplama ve Güncelleme:** EDM ürünleri ve ilgili mevzuat (VUK, GİB tebliğleri) hızla güncellenebileceği için, bilgi tabanı (vektör tabanı) düzenli güncellenmelidir. Resmi web sitesi, GİB duyuruları ve yasal mevzuatlar periyodik olarak taranıp veriler çekilmelidir. İçeriği bölümlere (modül tanımı, kullanım koşulu, API tekniği vb.) ayırıp metin blokları oluşturmak, RAG için etkilidir. Ayrıca EDM’nin desteklediği PDF dokümanlar (ör. geliştirici kılavuzları) ve vektör veritabanı kaynaklarına dahil edilebilir. Toplanan bilgiler metadata (kaynak, tarih) ile etiketlenmeli, değişiklikler izlendiğinde içerik güncellenmelidir.  

**Model Seçimi ve Eğitimi:** Türkçe yanıtlar için, yerel bir LLM tercih edilmelidir. Açık kaynak alternatifler arasında **LLaMA 3 (30B/70B)** gibi Türkçe destekli büyük dil modelleri veya Türkçeye optimize edilmiş **Alphacep, Zemberek** destekli modeller değerlendirilebilir. Ayrıca, **GPT-3.5/4** tarzı büyük modellerin özel sürümleri veya Türkiye’de geliştirilen Türkçe LLM’ler (ör. TRBloom, KUFLAAGPT) seçilebilir. İlk adım olarak önceden eğitilmiş bir model “prompt engineering” ile kullanılıp EDM belgeleri RAG mekanizmasıyla sorgulanabilir. Ardından, gerekirse EDM dökümanları (soru-cevap formatında) ile ek ince ayar (fine-tuning) yapılabilir.  

**Değerlendirme Yaklaşımı:** Modelin doğruluk ve tutarlılığı, önceden hazırlanmış test soruları/cevap anahtarları ile ölçülmelidir. Örneğin her ürün modülü için bilgi soruları hazırlanarak modelin verdiği yanıtların EDM dokümanlarıyla uyumluluğu kontrol edilir. Belge alma (QA) doğruluğu, kullanıcı sorularına verilen cevapların kaynaklarla tutarlılığı ve belirsizliklerde “bilmiyorum” diyebilme yeteneği gözlemlenmelidir. Sürekli iyileştirme için kullanıcı geri bildirimleri, log analizi ve gerçek kullanım senaryolarının modellenmesi önemlidir.  

**Veri Koruma ve Etik:** Asistan geliştirilirken, kullanıcı verileri (ör. gerçek fatura verileri) model eğitiminde kesinlikle kullanılmamalıdır. Sadece genel kurallar ve örnekler üzerinden öğrenme sağlanmalı; kişisel veya gizli bilgiler modelden sakınmalıdır. Telifli dokümanlar için ise geliştirilen model, yanıtlarında kaynakça vermeli veya “asistan tek bilgiyi bu kaynaktan almıştır” gibi şeffaf ifade kullanmalıdır. EDMBilisim içerikleri için açıkça “EDM kaynaklarına dayanılarak oluşturulmuştur” notu eklenebilir.  

**Yapay Zeka Asistanı Uygulama Senaryosu:** Oluşturulacak asistan, EDM ürünleri hakkında teknik bilgi verecek, kurulum/yönetim rehberliği yapacak ve müşterileri yönlendirecek şekilde dizayn edilmelidir. Örneğin “EDM’de e-Defter nasıl arşivlenir?”, “e-İrsaliye için barkod ne işe yarar?” gibi sorulara belgelerden alınan teknik detaylarla yanıt verecektir. RAG tabanlı sistemde kaynakça göstererek güvenilirliği artırmak ve güncel bilgiyi sürekli sağlamlaştırmak hedeflenir.  

**Kaynakça:** Bu raporun içeriği, EDM Bilişim’in resmi web sitesi ve kamuya açık teknik dökümanlarından derlenmiştir. Her ürün ve özelliğin açıklaması ilgili kaynaklardan alınan bilgilere dayanmaktadır. Kamuya açık olmayan bilgiler raporda yer almamaktadır. Her ürün sayfasında belirtilen avantaj, kurulum ve entegrasyon detayları da EDM kaynaklarından derlenmiştir.
"
            }
        };

        public mainwindow()
        {
            InitializeComponent();
            SetupChatScreen();
        }

        private void SetupChatScreen()
        {
            HideCaret(chat_ekran.Handle);
            this.Load += (s, e) => HideCaret(chat_ekran.Handle);
            chat_ekran.Click += (s, e) => HideCaret(chat_ekran.Handle);
            chat_ekran.MouseDown += (s, e) => HideCaret(chat_ekran.Handle);
            chat_ekran.GotFocus += (s, e) => HideCaret(chat_ekran.Handle);
            chat_ekran.TextChanged += (s, e) => HideCaret(chat_ekran.Handle);
        }

        private void mainwindow_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Properties.Settings.Default.GroqApiKey))
            {
                // Her şeyi gizle
                sidebar.Visible = false;
                chat_panel.Visible = false;
                panel_settings.Visible = false;
                panel_credits.Visible = false;
                text_mesaj.Visible = false;
                btn_gonder.Visible = false;
                chat_ekran.Visible = false;

                // Formun üzerine yeni bir panel oluştur
                AnaEkranaKeyPaneliEkle();
            }
            else
            {
                // Key kayıtlı — giriş kontrollerini gizle kral ;)
            }
        }

        private void AnaEkranaKeyPaneliEkle()
        {
            int ortaX = this.ClientSize.Width / 2;
            int ortaY = this.ClientSize.Height / 2;

            // Ana panel
            pnl_keyGiris = new Panel();
            pnl_keyGiris.Size = new Size(360, 160);
            pnl_keyGiris.Location = new Point(ortaX - 180, ortaY - 80);
            pnl_keyGiris.BackColor = Color.FromArgb(20, 20, 60);
            this.Controls.Add(pnl_keyGiris);
            pnl_keyGiris.BringToFront();

            // Başlık
            Label lbl_baslik = new Label();
            lbl_baslik.Text = "Groq API Key'inizi Girin";
            lbl_baslik.ForeColor = Color.White;
            lbl_baslik.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lbl_baslik.AutoSize = true;
            lbl_baslik.Location = new Point(20, 15);
            pnl_keyGiris.Controls.Add(lbl_baslik);

            // TextBox
            TextBox txt_key = new TextBox();
            txt_key.Width = 320;
            txt_key.Height = 30;
            txt_key.Location = new Point(20, 50);
            txt_key.BackColor = Color.FromArgb(42, 42, 115);
            txt_key.ForeColor = Color.White;
            txt_key.Font = new Font("Segoe UI", 10);
            txt_key.BorderStyle = BorderStyle.FixedSingle;
            txt_key.PasswordChar = '*';
            pnl_keyGiris.Controls.Add(txt_key);

            // Kaydet butonu
            Button btn_key_kaydet = new Button();
            btn_key_kaydet.Text = "Kaydet ve Başla";
            btn_key_kaydet.Size = new Size(130, 32);
            btn_key_kaydet.Location = new Point(20, 90);
            btn_key_kaydet.BackColor = Color.FromArgb(80, 120, 180);
            btn_key_kaydet.ForeColor = Color.White;
            btn_key_kaydet.FlatStyle = FlatStyle.Flat;
            btn_key_kaydet.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn_key_kaydet.Cursor = Cursors.Hand;
            pnl_keyGiris.Controls.Add(btn_key_kaydet);

            // Bilgi notu
            Label lbl_not = new Label();
            lbl_not.Text = "console.groq.com adresinden ücretsiz alabilirsiniz.";
            lbl_not.ForeColor = Color.Gray;
            lbl_not.AutoSize = true;
            lbl_not.Location = new Point(20, 132);
            lbl_not.Font = new Font("Segoe UI", 8);
            pnl_keyGiris.Controls.Add(lbl_not);

            // Enter ile de kaydet
            txt_key.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btn_key_kaydet.PerformClick();
                }
            };

            // Kaydet butonuna tıklanınca
            btn_key_kaydet.Click += (s, e) =>
            {
                string key = txt_key.Text.Trim();
                if (string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("Lütfen bir API key girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Properties.Settings.Default.GroqApiKey = key;
                Properties.Settings.Default.Save();

                // Giriş panelini kaldır, chat'i aç
                pnl_keyGiris.Visible = false;
                this.Controls.Remove(pnl_keyGiris);

                sidebar.Visible = true;
                chat_panel.Visible = true;
                text_mesaj.Visible = true;
                btn_gonder.Visible = true;
            };
        }

        string mesaj;
        private async void btn_gonder_Click(object sender, EventArgs e)
        {
            mesaj = text_mesaj.Text.Trim();
            if (string.IsNullOrWhiteSpace(mesaj)) return;

            text_mesaj.Clear();
            chat_ekran.Visible = true;

            chat_ekran.Text = chat_ekran.Text + "Sen: " + mesaj + "\n";
            gecmis.Add(new { role = "user", content = mesaj });

            chat_ekran.SelectionStart = chat_ekran.Text.Length;
            chat_ekran.ScrollToCaret();

            string yanit = await AIYanit(mesaj);
            chat_ekran.Text = chat_ekran.Text + "LAIfe: " + yanit + "\n";

            gecmis.Add(new { role = "assistant", content = yanit });

            chat_ekran.SelectionStart = chat_ekran.Text.Length;
            chat_ekran.ScrollToCaret();
        }

        private async Task<string> AIYanit(string prompt)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var requestBody = new
                {
                    model = "llama-3.3-70b-versatile",
                    messages = gecmis,
                    temperature = 0.5,
                    max_tokens = 999
                };

                string json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                string jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        return "❌ API key geçersiz! Lütfen programı yeniden başlatıp doğru key'i girin.";
                    return $"Hata: {response.StatusCode}";
                }

                var jsonDoc = JsonDocument.Parse(jsonResponse);
                return jsonDoc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString() ?? "Yanıt alınamadı.";
            }
        }

        private void text_mesaj_KeyDown(object sender, KeyEventArgs e)
        {
            mesaj = text_mesaj.Text.Trim();

            if (chat_ekran.Text == "" && text_mesaj.Text == "")
                chat_ekran.Visible = false;
            else
            {
                chat_ekran.Visible = true;
                if (!string.IsNullOrEmpty(mesaj) && e.KeyCode == Keys.Enter)
                {
                    btn_gonder.PerformClick();
                    e.SuppressKeyPress = true;
                }
            }
        }

        private void btn_newChat_Click(object sender, EventArgs e)
        {
            chat_ekran.Text = "";
            chat_ekran.Visible = false;
            gecmis.Clear();
            gecmis.Add(new
            {
                role = "assistant",
                content = "Selam! Ben LAIfe. Türk yapay zeka geliştiricileri olan Arda Eren Şahin, Furkan Erduvan, Efe Aydın Aksoy ve Mustafa Berk tarafından üretildim. Yapay zeka olabilirim ama bu, sıcak ve eğlenceli olamayacağım anlamına gelmez! Kısa, öz ve samimi konuşurum. Bana her şeyi sorabilirsin, ama sıkıcı teknik cevaplar bekleme. Bazen espri yaparım, bazen ciddi olurum. Yani tıpkı senin gibi bir sohbet arkadaşıyım! Kısa cevaplar veririm lafı uzatmam. Hadi bakalım, ne hakkında konuşmak istersin?"
            });
        }

        // ===================== AYARLAR PANELİ =====================

        private void btn_ayarlar_Click(object sender, EventArgs e)
        {
            if (panel_credits.Visible == true)
                panel_credits.Visible = false;

            panel_settings.Visible = !panel_settings.Visible;
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            // Bu buton artık sidebar'daki eski buton — kullanılmıyor
        }

        private void btn_keySil_Click(object sender, EventArgs e)
        {
            var sonuc = MessageBox.Show("API key'i silmek istediğinize emin misiniz?", "Emin misiniz?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (sonuc == DialogResult.Yes)
            {
                Properties.Settings.Default.GroqApiKey = "";
                Properties.Settings.Default.Save();
                MessageBox.Show("Key silindi. Programı yeniden başlatın.");
            }
        }

        // ===================== HOVER EFEKTLERİ =====================

        private void btn_newChat_MouseMove(object sender, MouseEventArgs e)
        {
            btn_newChat.BackColor = cb_tema.Checked ? Color.DarkSlateBlue : Color.FromArgb(80, 120, 180);
        }
        private void btn_newChat_MouseLeave(object sender, EventArgs e)
        {
            btn_newChat.BackColor = Color.Transparent;
        }

        private void btn_ayarlar_MouseMove(object sender, MouseEventArgs e)
        {
            btn_ayarlar.BackColor = cb_tema.Checked ? Color.DarkSlateBlue : Color.FromArgb(80, 120, 180);
        }
        private void btn_ayarlar_MouseLeave(object sender, EventArgs e)
        {
            btn_ayarlar.BackColor = Color.Transparent;
        }

        private void btn_credits_MouseMove(object sender, MouseEventArgs e)
        {
            btn_credits.BackColor = cb_tema.Checked ? Color.DarkSlateBlue : Color.FromArgb(80, 120, 180);
        }
        private void btn_credits_MouseLeave(object sender, EventArgs e)
        {
            btn_credits.BackColor = Color.Transparent;
        }

        private void btn_credits_Click(object sender, EventArgs e)
        {
            if (panel_settings.Visible == true)
                panel_settings.Visible = false;

            panel_credits.Visible = !panel_credits.Visible;
        }

        // ===================== TEMA =====================

        private void cb_tema_CheckedChanged(object sender, EventArgs e)
        {
            if (!cb_tema.Checked)
            {
                Color yazi = Color.FromArgb(0, 0, 64);
                btn_ayarlar.ForeColor = yazi; btn_credits.ForeColor = yazi;
                btn_newChat.ForeColor = yazi; btn_gonder.ForeColor = yazi;
                chat_ekran.ForeColor = yazi; chat_panel.ForeColor = yazi;
                gb_gorunum.ForeColor = yazi; panel_credits.ForeColor = yazi;
                panel_settings.ForeColor = yazi; text_mesaj.ForeColor = yazi;
                lbl_desc.ForeColor = yazi;

                this.BackColor = Color.Silver;
                chat_ekran.BackColor = Color.FromArgb(120, 170, 240);
                chat_panel.BackColor = Color.FromArgb(120, 170, 240);
                panel_credits.BackColor = Color.FromArgb(100, 140, 200);
                panel_settings.BackColor = Color.FromArgb(100, 140, 200);
                sidebar.BackColor = Color.FromArgb(100, 140, 200);
                text_mesaj.BackColor = Color.FromArgb(100, 140, 200);
                btn_gonder.BackColor = Color.FromArgb(100, 140, 200);
            }
            else
            {
                Color yazi = Color.FromArgb(192, 192, 255);
                btn_ayarlar.ForeColor = yazi; btn_credits.ForeColor = yazi;
                btn_newChat.ForeColor = yazi; btn_gonder.ForeColor = yazi;
                chat_ekran.ForeColor = yazi; chat_panel.ForeColor = yazi;
                gb_gorunum.ForeColor = yazi; panel_credits.ForeColor = yazi;
                panel_settings.ForeColor = yazi; text_mesaj.ForeColor = yazi;
                lbl_desc.ForeColor = yazi;

                this.BackColor = Color.FromArgb(0, 0, 35);
                chat_ekran.BackColor = Color.FromArgb(0, 0, 20);
                chat_panel.BackColor = Color.FromArgb(0, 0, 20);
                panel_credits.BackColor = Color.FromArgb(42, 42, 115);
                panel_settings.BackColor = Color.FromArgb(42, 42, 115);
                sidebar.BackColor = Color.FromArgb(0, 0, 35);
                text_mesaj.BackColor = Color.FromArgb(42, 42, 115);
                btn_gonder.BackColor = Color.FromArgb(42, 42, 115);
            }
        }
    }
}
