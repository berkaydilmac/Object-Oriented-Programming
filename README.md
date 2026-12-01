HAFTA 1 İÇERİSİNDE KULLANDIĞIMIZ CLASS YAPISI NASIL DEĞİŞTİ ?

İlk hafta yapmış olduğumuz Class sınıfı oldukça basic bir yapıda yanında enum yapısı ile birlikte tasarlanmış,farklı ve ayrı özellikler net bir şekilde belirtilmemişti.
  Mevcut durumda her cihaz türü için ortak olan ve olmayan özellikler dahil edildiği için daha kapsamlı ve daha rahat ayırt etmemiz gerekti.
  Bu sebepten ötürü aynı zamanda özellikler ile birlikte davranışlar da gelince daha kapsamlı bir class yapısı olan abstract class yapısını kullanarak değişim sağladık.,
  Kalıtıma da başvurarak değerleri protected olarak güncelledik ve enum veri tipi benzeri yapımızı da kaldırmış olduk.
  Bu sayede ortak özelliğe sahip olan yapılar ilgili özellikleri edindi ve karışıklığın önüne geçildi.

  
LAMBA,KLİMA VE GÜVENLİK SİSTEMİ CİHAZLARI NEDEN FARKLI CLASS YAPILARINA AYRILDI??

 Bu üç cihaz türünün de ayrı sınıflara ayrılma nedeni çeşitli karakteristik özellik ve davranışlardır.
  Arayüz özelinde güvenlik sisteminin bu özelliğe sahip olmaması gerekiyor fakat diğer iki ihaz bu özelliği içermeliydi.
  Karışıklığın önüne geçebilmek amacıyla her biri farklı classlara ayırdık ki hem almamız gereken özellikleri daha rahat alalım,
  hem de almamamız gereken özellikleri hiç almayalım,karışıklık olmasın.
  Temel anlamda karışıklığı önleyip detayları arttırmak amacıyla farklı class yapısı kullanıldığını söyleyebiliriz.



  IAYARLANABİLİR YAPISININ YALNIZCA LAMBA VE KLİMA ÖZELİNDE KULLANILMASININ SEBEİ NEDİR ?
  
 Bunun sebebi ise güvenlik sistemi dışındaki olan cihazlarımız yani klima ve lambada değişken olan ve ayrı ayrı ayar yapılabilen...
  sıcaklık ve parlaklık gibi değerlerin olmasıdır.Güvenlik sistemi içerisinde bu şekilde değişken bir yapı yoktur.
  Yalnızca açılma ve kapanma durumu vardır.
  Ama özellikle son revize ile eklemiş olduğumuz parlaklık ve sıcaklık ayarları ile bir interface yapısı klima ve lamba cihazları için gerekli hale dönüştü.
  İleriki revize zamanlarında güvenlik sistemi içerisinde bizden bir değişken istenirse tıpkı lamba ve klimada olduğu gibi o zaman düşünülebilir.
  Fakat o da zaten güvenlik sistemi mantığına ters düşebilir.
 * Özetle içerisinde ayarlanabilen cihazlar arayüzü kullandı diğer kalan cihazlar(güvenlik sistemi) bu arayüzü kullanmadı.
