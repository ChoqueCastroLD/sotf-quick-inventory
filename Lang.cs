using RedLoader;
using UnityEngine.Localization.Settings;

namespace QuickInventory;

static class Lang
{
    static readonly Dictionary<string, string[]> Packs = new()
    {
        ["en"] = new[]
        {
            "INVENTORY|3D mat|Type to search|Craft: make it from your inventory|Left click: use|Right click: secondary|Middle click: drop|Backspace / Del: edit search|Esc: close|Nothing matches \"{0}\"|Nothing here|kept|Craft|Full|Missing|Left click|Right click|Middle click|Drop|Equipped|You can't carry more",
            "All|Weapons|Tools|Clothing|Food|Ammo|Materials|Other|Crafting",
            "Melee|Ranged|Throwables|Attachments|Devices|Outfits|Armor|Gear|Meals|Meat and fish|Berries and mushrooms|Medicine|Cartridges|Arrows and bolts|Basics|Plants|Seeds|Animal parts|Salvage|Documents|Keycards|Trophies|Misc",
            "Equip|Play|Drink|Read|Take|Charge Flashlight|Wear|Eat|Select|Use|Combine|Remove|Unequip|Open",
            "Makes {0}|You can't carry more {0}|Missing {0}|Couldn't use {0}|Couldn't make {0}|Crafted {0}|Crafted {0} {1}",
            "Astrology|Ballet|Cave Lighting|Golf|Government|Mr Puffy Financial|Mr Puffy Will|Painting|Politician|Squeaky Shoes|Personal|Numbers|Stock Price",
            "Right click / drag|Put on the mat|Take one back|Take all back|Wheel|One more / one less|Click|Shift + click|Craft all|Lay it out on the mat|Craft now|Clear the mat",
        },
        ["es"] = new[]
        {
            "INVENTARIO|Inventario 3D|Escribe para buscar|Fabricar: con lo que llevas en el inventario|Clic izq.: usar|Clic der.: acción secundaria|Clic central: soltar|Retroceso / Supr: editar búsqueda|Esc: cerrar|Nada coincide con \"{0}\"|Aquí no hay nada|se queda|Fabricar|Lleno|Falta|Clic izquierdo|Clic derecho|Clic central|Soltar|Equipado|No puedes llevar más",
            "Todo|Armas|Herramientas|Ropa|Comida|Munición|Materiales|Otros|Fabricación",
            "Cuerpo a cuerpo|A distancia|Arrojadizas|Accesorios|Dispositivos|Atuendos|Armaduras|Equipo|Platos|Carne y pescado|Bayas y setas|Medicina|Cartuchos|Flechas y virotes|Básicos|Plantas|Semillas|Partes de animales|Chatarra|Documentos|Tarjetas de acceso|Trofeos|Varios",
            "Equipar|Reproducir|Beber|Leer|Tomar|Cargar linterna|Ponerse|Comer|Seleccionar|Usar|Combinar|Quitar|Desequipar|Abrir",
            "Produce {0}|No puedes llevar más: {0}|Falta: {0}|No se pudo usar {0}|No se pudo fabricar {0}|Fabricado: {0}|Fabricado: {1} x{0}",
            "Astrología|Ballet|Luz de cueva|Golf|Gobierno|Finanzas de Mr Puffy|Testamento de Mr Puffy|Pintura|Político|Zapatos chirriantes|Personal|Números|Bolsa",
            "Clic der. / arrastrar|Poner en la manta|Devolver uno|Devolver todo|Rueda|Uno más / uno menos|Clic|Mayús + clic|Fabricar todo|Colocarlo en la manta|Fabricar ya|Vaciar la manta",
        },
        ["de"] = new[]
        {
            "INVENTAR|3D-Inventar|Tippen zum Suchen|Herstellen: aus deinem Inventar|Linksklick: Benutzen|Rechtsklick: Zweitaktion|Mittelklick: Fallen lassen|Rücktaste / Entf: Suche bearbeiten|Esc: Schließen|Keine Treffer für \"{0}\"|Hier ist nichts|bleibt|Herstellen|Voll|Fehlt|Linksklick|Rechtsklick|Mittelklick|Fallen lassen|Ausgerüstet|Du kannst nicht mehr tragen",
            "Alles|Waffen|Werkzeuge|Kleidung|Nahrung|Munition|Materialien|Sonstiges|Herstellung",
            "Nahkampf|Fernkampf|Wurfwaffen|Aufsätze|Geräte|Outfits|Rüstung|Ausrüstung|Mahlzeiten|Fleisch und Fisch|Beeren und Pilze|Medizin|Patronen|Pfeile und Bolzen|Grundstoffe|Pflanzen|Samen|Tierteile|Fundstücke|Dokumente|Schlüsselkarten|Trophäen|Verschiedenes",
            "Ausrüsten|Abspielen|Trinken|Lesen|Nehmen|Taschenlampe laden|Anziehen|Essen|Auswählen|Benutzen|Kombinieren|Entfernen|Ablegen|Öffnen",
            "Ergibt {0}|Du kannst nicht mehr tragen: {0}|Fehlt: {0}|Konnte {0} nicht verwenden|Konnte {0} nicht herstellen|Hergestellt: {0}|Hergestellt: {1} x{0}",
            "Astrologie|Ballett|Höhlenlicht|Golf|Regierung|Mr Puffys Finanzen|Mr Puffys Testament|Gemälde|Politiker|Quietschende Schuhe|Persönlich|Zahlen|Aktienkurs",
            "Rechtsklick / Ziehen|Auf die Matte legen|Eins zurücknehmen|Alles zurücknehmen|Mausrad|Eins mehr / eins weniger|Klick|Umschalt + Klick|Alle herstellen|Auf der Matte auslegen|Jetzt herstellen|Matte leeren",
        },
        ["fr"] = new[]
        {
            "INVENTAIRE|Inventaire 3D|Tapez pour chercher|Fabrication : avec votre inventaire|Clic gauche : utiliser|Clic droit : action secondaire|Clic molette : jeter|Retour / Suppr : modifier la recherche|Échap : fermer|Aucun résultat pour « {0} »|Rien ici|conservé|Fabriquer|Plein|Manquant|Clic gauche|Clic droit|Clic molette|Jeter|Équipé|Vous ne pouvez pas en porter plus",
            "Tout|Armes|Outils|Vêtements|Nourriture|Munitions|Matériaux|Autres|Fabrication",
            "Corps à corps|À distance|Armes de jet|Accessoires|Appareils|Tenues|Armures|Équipement|Repas|Viande et poisson|Baies et champignons|Médicaments|Cartouches|Flèches et carreaux|Bases|Plantes|Graines|Parties animales|Récupération|Documents|Cartes d'accès|Trophées|Divers",
            "Équiper|Jouer|Boire|Lire|Prendre|Recharger la lampe|Enfiler|Manger|Sélectionner|Utiliser|Combiner|Retirer|Déséquiper|Ouvrir",
            "Produit {0}|Vous ne pouvez pas porter plus : {0}|Manquant : {0}|Impossible d'utiliser {0}|Impossible de fabriquer {0}|Fabriqué : {0}|Fabriqué : {1} x{0}",
            "Astrologie|Ballet|Éclairage grotte|Golf|Gouvernement|Finances de Mr Puffy|Testament de Mr Puffy|Peinture|Politicien|Chaussures grinçantes|Personnel|Chiffres|Cours de bourse",
            "Clic droit / glisser|Poser sur le tapis|Reprendre un|Tout reprendre|Molette|Un de plus / un de moins|Clic|Maj + clic|Tout fabriquer|Disposer sur le tapis|Fabriquer maintenant|Vider le tapis",
        },
        ["it"] = new[]
        {
            "INVENTARIO|Inventario 3D|Scrivi per cercare|Creazione: con ciò che hai nell'inventario|Clic sinistro: usa|Clic destro: azione secondaria|Clic centrale: lascia|Backspace / Canc: modifica ricerca|Esc: chiudi|Nessun risultato per \"{0}\"|Qui non c'è niente|resta|Crea|Pieno|Mancante|Clic sinistro|Clic destro|Clic centrale|Lascia|Equipaggiato|Non puoi portarne altri",
            "Tutto|Armi|Attrezzi|Abbigliamento|Cibo|Munizioni|Materiali|Altro|Creazione",
            "Mischia|A distanza|Da lancio|Accessori|Dispositivi|Completi|Armature|Equipaggiamento|Pasti|Carne e pesce|Bacche e funghi|Medicine|Cartucce|Frecce e dardi|Base|Piante|Semi|Parti animali|Recupero|Documenti|Tessere magnetiche|Trofei|Varie",
            "Equipaggia|Riproduci|Bevi|Leggi|Prendi|Ricarica torcia|Indossa|Mangia|Seleziona|Usa|Combina|Rimuovi|Disequipaggia|Apri",
            "Produce {0}|Non puoi portarne altri: {0}|Mancano: {0}|Impossibile usare {0}|Impossibile creare {0}|Creato: {0}|Creato: {1} x{0}",
            "Astrologia|Balletto|Luci della grotta|Golf|Governo|Finanze di Mr Puffy|Testamento di Mr Puffy|Dipinto|Politico|Scarpe che cigolano|Personale|Numeri|Quotazioni",
            "Clic destro / trascina|Metti sul tappeto|Riprendine uno|Riprendi tutto|Rotellina|Uno in più / uno in meno|Clic|Maiusc + clic|Crea tutto|Disponi sul tappeto|Crea ora|Svuota il tappeto",
        },
        ["pt"] = new[]
        {
            "INVENTÁRIO|Inventário 3D|Digite para buscar|Fabricar: com o que está no inventário|Clique esq.: usar|Clique dir.: ação secundária|Clique do meio: largar|Backspace / Del: editar busca|Esc: fechar|Nada corresponde a \"{0}\"|Nada aqui|fica|Fabricar|Cheio|Faltando|Clique esquerdo|Clique direito|Clique do meio|Largar|Equipado|Você não pode carregar mais",
            "Tudo|Armas|Ferramentas|Roupas|Comida|Munição|Materiais|Outros|Fabricação",
            "Corpo a corpo|À distância|Arremessáveis|Acessórios|Dispositivos|Trajes|Armaduras|Equipamento|Refeições|Carne e peixe|Frutas e cogumelos|Remédios|Cartuchos|Flechas e virotes|Básicos|Plantas|Sementes|Partes de animais|Sucata|Documentos|Cartões de acesso|Troféus|Diversos",
            "Equipar|Tocar|Beber|Ler|Pegar|Carregar lanterna|Vestir|Comer|Selecionar|Usar|Combinar|Remover|Desequipar|Abrir",
            "Faz {0}|Você não pode carregar mais: {0}|Faltando: {0}|Não foi possível usar {0}|Não foi possível fabricar {0}|Fabricado: {0}|Fabricado: {1} x{0}",
            "Astrologia|Balé|Luz da caverna|Golfe|Governo|Finanças do Mr Puffy|Testamento do Mr Puffy|Pintura|Político|Sapatos que rangem|Pessoal|Números|Cotação",
            "Clique direito / arrastar|Pôr no tapete|Devolver um|Devolver tudo|Roda|Um a mais / um a menos|Clique|Shift + clique|Fabricar tudo|Dispor no tapete|Fabricar agora|Esvaziar o tapete",
        },
        ["ru"] = new[]
        {
            "ИНВЕНТАРЬ|3D-инвентарь|Начните вводить для поиска|Создание: из вещей в инвентаре|ЛКМ: использовать|ПКМ: доп. действие|СКМ: выбросить|Backspace / Del: правка поиска|Esc: закрыть|Ничего не найдено: «{0}»|Здесь пусто|остаётся|Создать|Нет места|Не хватает|ЛКМ|ПКМ|СКМ|Выбросить|Экипировано|Больше не унести",
            "Всё|Оружие|Инструменты|Одежда|Еда|Боеприпасы|Материалы|Прочее|Создание",
            "Ближний бой|Дальний бой|Метательное|Модули|Устройства|Наряды|Броня|Снаряжение|Блюда|Мясо и рыба|Ягоды и грибы|Лекарства|Патроны|Стрелы и болты|Основное|Растения|Семена|Части животных|Утиль|Документы|Ключ-карты|Трофеи|Разное",
            "Экипировать|Включить|Выпить|Прочитать|Взять|Зарядить фонарик|Надеть|Съесть|Выбрать|Использовать|Объединить|Снять|Убрать|Открыть",
            "Даёт {0} шт.|Больше не унести: {0}|Не хватает: {0}|Не удалось использовать: {0}|Не удалось создать: {0}|Создано: {0}|Создано: {1} ({0} шт.)",
            "Астрология|Балет|Свет в пещере|Гольф|Правительство|Финансы Mr Puffy|Завещание Mr Puffy|Картина|Политик|Скрипучие туфли|Личное|Числа|Курс акций",
            "ПКМ / перетащить|Положить на коврик|Убрать один|Убрать все|Колесо|На один больше / меньше|Клик|Shift + клик|Создать все|Разложить на коврике|Создать сейчас|Очистить коврик",
        },
        ["pl"] = new[]
        {
            "EKWIPUNEK|Ekwipunek 3D|Pisz, aby szukać|Wytwarzanie: z rzeczy w ekwipunku|LPM: użyj|PPM: akcja dodatkowa|ŚPM: upuść|Backspace / Del: edytuj wyszukiwanie|Esc: zamknij|Brak wyników dla \"{0}\"|Nic tu nie ma|zostaje|Wytwórz|Pełno|Brakuje|LPM|PPM|ŚPM|Upuść|Wyposażone|Nie uniesiesz więcej",
            "Wszystko|Broń|Narzędzia|Ubrania|Jedzenie|Amunicja|Materiały|Inne|Wytwarzanie",
            "Wręcz|Dystansowa|Rzucane|Dodatki|Urządzenia|Stroje|Pancerze|Wyposażenie|Posiłki|Mięso i ryby|Jagody i grzyby|Leki|Naboje|Strzały i bełty|Podstawowe|Rośliny|Nasiona|Części zwierząt|Złom|Dokumenty|Karty dostępu|Trofea|Różne",
            "Wyposaż|Odtwórz|Wypij|Przeczytaj|Weź|Naładuj latarkę|Załóż|Zjedz|Wybierz|Użyj|Połącz|Zdejmij|Odłóż|Otwórz",
            "Daje {0} szt.|Nie uniesiesz więcej: {0}|Brakuje: {0}|Nie udało się użyć: {0}|Nie udało się wytworzyć: {0}|Wytworzono: {0}|Wytworzono: {1} ({0} szt.)",
            "Astrologia|Balet|Oświetlenie jaskini|Golf|Rząd|Finanse Mr Puffy|Testament Mr Puffy|Obraz|Polityk|Skrzypiące buty|Osobiste|Liczby|Kurs akcji",
            "PPM / przeciągnij|Połóż na macie|Zabierz jeden|Zabierz wszystko|Kółko|Jeden więcej / mniej|Klik|Shift + klik|Wytwórz wszystko|Rozłóż na macie|Wytwórz teraz|Wyczyść matę",
        },
        ["ja"] = new[]
        {
            "インベントリ|3Dインベントリ|入力して検索|クラフト：インベントリの素材で作成|左クリック：使う|右クリック：サブ操作|中クリック：捨てる|Backspace / Del：検索を編集|Esc：閉じる|「{0}」に一致するものはありません|何もありません|消費なし|クラフト|満杯|不足|左クリック|右クリック|中クリック|捨てる|装備中|これ以上持てません",
            "すべて|武器|道具|衣類|食料|弾薬|素材|その他|クラフト",
            "近接|遠距離|投てき|アタッチメント|デバイス|衣装|防具|装備品|料理|肉と魚|ベリーとキノコ|薬|銃弾|矢とボルト|基本素材|植物|種|動物素材|回収品|書類|カードキー|トロフィー|雑貨",
            "装備|再生|飲む|読む|取る|ライトを充電|着る|食べる|選択|使う|組み合わせる|取り外す|装備解除|開く",
            "{0}個作成|これ以上持てません：{0}|不足：{0}|{0}を使えませんでした|{0}を作れませんでした|作成しました：{0}|作成しました：{1} x{0}",
            "占星術|バレエ|洞窟の照明|ゴルフ|政府|Mr Puffyの財務|Mr Puffyの遺言|絵画|政治家|きしむ靴|個人|数字|株価",
            "右クリック / ドラッグ|マットに置く|1つ戻す|すべて戻す|ホイール|1つ増やす / 減らす|クリック|Shift + クリック|すべて作成|マットに並べる|今すぐ作成|マットを片付ける",
        },
        ["ko"] = new[]
        {
            "인벤토리|3D 인벤토리|입력하여 검색|제작: 인벤토리 재료로 만들기|좌클릭: 사용|우클릭: 보조 행동|휠 클릭: 버리기|Backspace / Del: 검색어 편집|Esc: 닫기|\"{0}\" 검색 결과 없음|아무것도 없음|소모 안 됨|제작|가득 참|부족|좌클릭|우클릭|휠 클릭|버리기|장착 중|더 이상 들 수 없음",
            "전체|무기|도구|의류|음식|탄약|재료|기타|제작",
            "근접|원거리|투척|부착물|장치|의상|방어구|장비|요리|고기와 생선|베리와 버섯|의약품|탄환|화살과 볼트|기본 재료|식물|씨앗|동물 부위|폐품|문서|키카드|트로피|잡동사니",
            "장착|재생|마시기|읽기|가져가기|손전등 충전|착용|먹기|선택|사용|조합|분리|장착 해제|열기",
            "{0}개 제작|더 들 수 없음: {0}|부족: {0}|사용할 수 없음: {0}|제작할 수 없음: {0}|제작 완료: {0}|제작 완료: {1} x{0}",
            "점성술|발레|동굴 조명|골프|정부|Mr Puffy 재무|Mr Puffy 유언장|그림|정치인|삐걱거리는 신발|개인|숫자|주가",
            "우클릭 / 드래그|매트에 놓기|하나 되돌리기|모두 되돌리기|휠|하나 더 / 하나 덜|클릭|Shift + 클릭|모두 제작|매트에 펼치기|지금 제작|매트 비우기",
        },
        ["zh"] = new[]
        {
            "物品栏|3D物品栏|输入以搜索|制作：使用物品栏中的材料|左键：使用|右键：次要操作|中键：丢弃|Backspace / Del：编辑搜索|Esc：关闭|没有与“{0}”匹配的物品|这里什么都没有|不消耗|制作|已满|缺少|左键|右键|中键|丢弃|已装备|无法携带更多",
            "全部|武器|工具|服装|食物|弹药|材料|其他|制作",
            "近战|远程|投掷|配件|设备|服饰|护甲|装备|餐食|肉和鱼|浆果和蘑菇|药品|子弹|箭和弩箭|基础材料|植物|种子|动物部位|回收品|文件|门禁卡|战利品|杂项",
            "装备|播放|饮用|阅读|拿取|为手电筒充电|穿上|食用|选择|使用|组合|拆下|卸下|打开",
            "产出{0}个|无法携带更多：{0}|缺少：{0}|无法使用：{0}|无法制作：{0}|已制作：{0}|已制作：{1} x{0}",
            "占星术|芭蕾|洞穴照明|高尔夫|政府|Mr Puffy财务|Mr Puffy遗嘱|绘画|政客|吱吱响的鞋|个人|数字|股价",
            "右键 / 拖动|放到垫子上|拿回一个|全部拿回|滚轮|多一个 / 少一个|点击|Shift + 点击|全部制作|摆到垫子上|立即制作|清空垫子",
        },
        ["zh-Hant"] = new[]
        {
            "物品欄|3D物品欄|輸入以搜尋|製作：使用物品欄中的材料|左鍵：使用|右鍵：次要動作|中鍵：丟棄|Backspace / Del：編輯搜尋|Esc：關閉|沒有符合「{0}」的物品|這裡什麼都沒有|不消耗|製作|已滿|缺少|左鍵|右鍵|中鍵|丟棄|已裝備|無法攜帶更多",
            "全部|武器|工具|服裝|食物|彈藥|材料|其他|製作",
            "近戰|遠程|投擲|配件|裝置|服飾|護甲|裝備|餐點|肉和魚|漿果和蘑菇|藥品|子彈|箭和弩箭|基礎材料|植物|種子|動物部位|回收品|文件|門禁卡|戰利品|雜項",
            "裝備|播放|飲用|閱讀|拿取|替手電筒充電|穿上|食用|選擇|使用|組合|拆下|卸下|打開",
            "產出{0}個|無法攜帶更多：{0}|缺少：{0}|無法使用：{0}|無法製作：{0}|已製作：{0}|已製作：{1} x{0}",
            "占星術|芭蕾|洞穴照明|高爾夫|政府|Mr Puffy財務|Mr Puffy遺囑|繪畫|政客|吱吱響的鞋|個人|數字|股價",
            "右鍵 / 拖曳|放到墊子上|拿回一個|全部拿回|滾輪|多一個 / 少一個|點擊|Shift + 點擊|全部製作|擺到墊子上|立即製作|清空墊子",
        },
        ["tr"] = new[]
        {
            "ENVANTER|3D envanter|Aramak için yaz|Üretim: envanterindekilerle yap|Sol tık: kullan|Sağ tık: ikincil eylem|Orta tık: yere at|Backspace / Del: aramayı düzenle|Esc: kapat|\"{0}\" ile eşleşen bir şey yok|Burada bir şey yok|kalır|Üret|Dolu|Eksik|Sol tık|Sağ tık|Orta tık|Yere at|Kuşanılmış|Daha fazla taşıyamazsın",
            "Tümü|Silahlar|Aletler|Giysiler|Yiyecek|Mühimmat|Malzemeler|Diğer|Üretim",
            "Yakın dövüş|Menzilli|Fırlatılabilir|Eklentiler|Cihazlar|Kıyafetler|Zırhlar|Teçhizat|Yemekler|Et ve balık|Meyveler ve mantarlar|İlaçlar|Fişekler|Oklar|Temel|Bitkiler|Tohumlar|Hayvan parçaları|Hurda|Belgeler|Anahtar kartlar|Ganimetler|Çeşitli",
            "Kuşan|Çal|İç|Oku|Al|Feneri şarj et|Giy|Ye|Seç|Kullan|Birleştir|Çıkar|Kaldır|Aç",
            "{0} adet verir|Daha fazla taşıyamazsın: {0}|Eksik: {0}|Kullanılamadı: {0}|Üretilemedi: {0}|Üretildi: {0}|Üretildi: {1} x{0}",
            "Astroloji|Bale|Mağara aydınlatması|Golf|Hükümet|Mr Puffy finans|Mr Puffy vasiyeti|Resim|Politikacı|Gıcırdayan ayakkabılar|Kişisel|Sayılar|Hisse fiyatı",
            "Sağ tık / sürükle|Mindere koy|Birini geri al|Hepsini geri al|Tekerlek|Bir fazla / bir eksik|Tık|Shift + tık|Hepsini üret|Mindere diz|Şimdi üret|Minderi boşalt",
        },
        ["cs"] = new[]
        {
            "INVENTÁŘ|3D inventář|Piš pro hledání|Výroba: z věcí v inventáři|Levé tl.: použít|Pravé tl.: vedlejší akce|Prostřední tl.: zahodit|Backspace / Del: upravit hledání|Esc: zavřít|Nic neodpovídá \"{0}\"|Nic tu není|zůstává|Vyrobit|Plno|Chybí|Levé tlačítko|Pravé tlačítko|Prostřední tlačítko|Zahodit|Vybaveno|Víc už neuneseš",
            "Vše|Zbraně|Nástroje|Oblečení|Jídlo|Munice|Materiály|Ostatní|Výroba",
            "Na blízko|Na dálku|Vrhací|Doplňky|Zařízení|Oděvy|Zbroj|Výbava|Pokrmy|Maso a ryby|Bobule a houby|Léky|Náboje|Šípy a šipky|Základní|Rostliny|Semena|Části zvířat|Šrot|Dokumenty|Přístupové karty|Trofeje|Různé",
            "Vybavit|Přehrát|Vypít|Přečíst|Vzít|Nabít baterku|Obléct|Sníst|Vybrat|Použít|Zkombinovat|Sundat|Odložit|Otevřít",
            "Vyrobí {0} ks|Víc už neuneseš: {0}|Chybí: {0}|Nelze použít: {0}|Nelze vyrobit: {0}|Vyrobeno: {0}|Vyrobeno: {1} ({0} ks)",
            "Astrologie|Balet|Osvětlení jeskyně|Golf|Vláda|Finance Mr Puffyho|Závěť Mr Puffyho|Obraz|Politik|Vrzající boty|Osobní|Čísla|Cena akcií",
            "Pravé tl. / přetáhnout|Položit na podložku|Vzít jeden zpět|Vzít vše zpět|Kolečko|O jeden víc / míň|Klik|Shift + klik|Vyrobit vše|Rozložit na podložku|Vyrobit hned|Vyklidit podložku",
        },
        ["sv"] = new[]
        {
            "INVENTARIE|3D-inventarie|Skriv för att söka|Tillverka: av det du bär på|Vänsterklick: använd|Högerklick: alternativ|Mittenklick: släpp|Backsteg / Del: redigera sökning|Esc: stäng|Inget matchar \"{0}\"|Här finns inget|behålls|Tillverka|Fullt|Saknas|Vänsterklick|Högerklick|Mittenklick|Släpp|Utrustad|Du kan inte bära mer",
            "Allt|Vapen|Verktyg|Kläder|Mat|Ammunition|Material|Övrigt|Tillverkning",
            "Närstrid|Avstånd|Kastvapen|Tillbehör|Enheter|Utstyrslar|Rustningar|Utrustning|Måltider|Kött och fisk|Bär och svamp|Medicin|Patroner|Pilar och bultar|Grundläggande|Växter|Frön|Djurdelar|Skrot|Dokument|Nyckelkort|Troféer|Diverse",
            "Utrusta|Spela|Drick|Läs|Ta|Ladda ficklampa|Ta på|Ät|Välj|Använd|Kombinera|Ta bort|Lägg undan|Öppna",
            "Ger {0} st|Du kan inte bära mer: {0}|Saknas: {0}|Kunde inte använda {0}|Kunde inte tillverka {0}|Tillverkade {0}|Tillverkade {1} x{0}",
            "Astrologi|Balett|Grottbelysning|Golf|Regeringen|Mr Puffys ekonomi|Mr Puffys testamente|Målning|Politiker|Gnisslande skor|Personligt|Siffror|Aktiekurs",
            "Högerklick / dra|Lägg på mattan|Ta tillbaka en|Ta tillbaka alla|Hjul|En till / en mindre|Klick|Skift + klick|Tillverka alla|Lägg ut på mattan|Tillverka nu|Töm mattan",
        },
        ["fi"] = new[]
        {
            "INVENTAARIO|3D-inventaario|Kirjoita hakeaksesi|Valmistus: inventaariosi tavaroista|Vasen klikkaus: käytä|Oikea klikkaus: toissijainen|Keskiklikkaus: pudota|Askelpalautin / Del: muokkaa hakua|Esc: sulje|Ei osumia haulle \"{0}\"|Täällä ei ole mitään|säilyy|Valmista|Täynnä|Puuttuu|Vasen klikkaus|Oikea klikkaus|Keskiklikkaus|Pudota|Varustettu|Et voi kantaa enempää",
            "Kaikki|Aseet|Työkalut|Vaatteet|Ruoka|Ammukset|Materiaalit|Muut|Valmistus",
            "Lähitaistelu|Kaukotaistelu|Heitettävät|Lisäosat|Laitteet|Asut|Panssarit|Varusteet|Ateriat|Liha ja kala|Marjat ja sienet|Lääkkeet|Patruunat|Nuolet ja pultit|Perustarvikkeet|Kasvit|Siemenet|Eläinten osat|Romu|Asiakirjat|Avainkortit|Trofeet|Sekalaiset",
            "Varusta|Toista|Juo|Lue|Ota|Lataa taskulamppu|Pue päälle|Syö|Valitse|Käytä|Yhdistä|Irrota|Laita pois|Avaa",
            "Tuottaa {0} kpl|Et voi kantaa enempää: {0}|Puuttuu: {0}|Ei voitu käyttää: {0}|Ei voitu valmistaa: {0}|Valmistettu: {0}|Valmistettu: {1} ({0} kpl)",
            "Astrologia|Baletti|Luolan valaistus|Golf|Hallitus|Mr Puffyn talous|Mr Puffyn testamentti|Maalaus|Poliitikko|Narisevat kengät|Henkilökohtainen|Numerot|Osakekurssi",
            "Oikea klikkaus / vedä|Laita matolle|Ota yksi takaisin|Ota kaikki takaisin|Rulla|Yksi lisää / vähemmän|Klikkaus|Vaihto + klikkaus|Valmista kaikki|Asettele matolle|Valmista nyt|Tyhjennä matto",
        },
    };

    static readonly Dictionary<string, string> Map = new();
    static string _code;

    public static string L(string en) => Map.TryGetValue(en, out var s) ? s : en;

    public static bool Load()
    {
        var code = LocalizationSettings.SelectedLocale?.Identifier.Code ?? "en";
        if (code == _code) return false;
        _code = code;
        Map.Clear();
        if (!Packs.TryGetValue(code, out var p) && !Packs.TryGetValue(code.Split('-')[0], out p)) return true;
        string[] en = Words(Packs["en"]), t = Words(p);
        if (t.Length != en.Length) RLog.Warning($"[QuickInventory] {code} has {t.Length} strings, expected {en.Length}");
        else for (var i = 0; i < en.Length; i++) Map[en[i]] = t[i];
        return true;
    }

    static string[] Words(string[] p) => string.Join("|", p).Split('|');
}
