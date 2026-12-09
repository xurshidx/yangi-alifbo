# v3.4.0 — qo'lda tekshiruv (egasi, Windows + Office 2007)

Avval `build.cmd release` bilan quring va MSI ni o'rnating (Office oddiy huquqda ochilsin).

## Rasmiy format (Word)
1. Word'da yangi hujjat: sarlavha (o'rtada, qalin), 3–4 abzats (oddiy matn), bitta ro'yxat, bitta jadval, 2+ betga yetadigan matn yozing.
   Shriftni Calibri 11, hoshiyalarni 25 mm qilib qo'ying.
2. «Rasmiy format» tugmasi (Надстройки → Yangi Alifbo) → natija oynasi chiqadi: o'zgargan satrlar to'q sariq, «O'zgartirildi».
3. Tekshiring: A4 tik; File → Page Setup: 30/20/20/20 mm; matn Times New Roman 14; oddiy abzatslar boshida 1,27 sm;
   **sarlavha o'rtada qolgan**, ro'yxat va jadval abzatslari surilmagan; qator oralig'i yakka.
4. Sahifa raqami: 2-betdan yuqorida o'rtada, 1-betda yo'q.
5. Tugmani yana bosing → hamma satr «Mos edi».
6. Bir betli hujjatda bosing → sahifa raqami «Shart emas (1 bet)».
7. Yuqori kolontitulda matn bor hujjat → sahifa raqami qo'yilmaydi, oynada izoh chiqadi, qolgani bajariladi.
8. Ctrl+Z (bir necha marta) → asl holatga qaytadi.
9. Excel va PowerPoint lentasida «Rasmiy format» tugmasi **ko'rinmasligi** kerak.
10. Tugma ikonkasi chiqdimi? (imageMso: SymbolInsert, PageSetupDialog — Office 2007 da bo'lmasa bo'sh chiqadi, xabar bering.)

## Apostrof tuzatish (Word, Excel, PowerPoint)
1. Matn: `o'zbek g`alla O’zbekiston ma'no ta`lim e’lon Is'hoq` → tugma → `oʻzbek gʻalla Oʻzbekiston maʼno taʼlim eʼlon Isʼhoq`; xabar: «N ta sözda apostrof tuzatildi».
2. Qayta bosish → «Tuzatiladigan apostrof topilmadi».
3. Inglizcha `Microsoft's` o'zgarmasligini tekshiring.
4. Excel: matnli kataklarda ishlaydi, raqam/formulaga tegmaydi.

## Litsenziya
- Sinov muddati tugagan bo'lsa yangi tugmalar ham litsenziya oynasini ochadi (boshqa tugmalar kabi).
