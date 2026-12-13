# Doğa Kahramanı - tüm oyun metinleri (Türkçe / English / Deutsch).
# Düzenledikten sonra: python3 Tools/Localization/build_localization.py
# key: (tr, en, de)
S = {}
def add(k, tr, en, de): S[k] = (tr, en, de)

# ---- Ortak ----
add("common.continue", "Devam", "Continue", "Weiter")
add("common.close", "Kapat", "Close", "Schließen")
add("common.ok", "Onayla", "OK", "OK")
add("common.start", "Başla", "Start", "Los geht's")
add("common.choose", "Seçiniz", "Choose", "Auswählen")
add("common.player", "Oyuncu", "Player", "Spieler")
add("lang.tr", "Türkçe", "Türkçe", "Türkçe")
add("lang.en", "English", "English", "English")
add("lang.de", "Deutsch", "Deutsch", "Deutsch")

# ---- Başlangıç ----
start = [
 ("Merhaba! Ben Nora. Dünya Ekosistem Araştırma Ekibi'ne yeni katıldım.",
  "Hi! I'm Nora. I've just joined the World Ecosystem Research Team.",
  "Hallo! Ich bin Nora. Ich bin neu im Forschungsteam für die Ökosysteme der Welt."),
 ("Son zamanlarda dünyadaki bazı ekosistemlerde büyük sorunlar var.",
  "Lately, some ecosystems around the world have been facing big problems.",
  "In letzter Zeit gibt es in einigen Ökosystemen der Welt große Probleme."),
 ("Besin zincirleri kırılıyor... Enerji doğru akmıyor... Bazı canlılar yok olmanın eşiğinde...",
  "Food chains are breaking... Energy isn't flowing the right way... Some living things are on the brink of extinction...",
  "Nahrungsketten brechen zusammen... Die Energie fließt nicht richtig... Manche Lebewesen sind vom Aussterben bedroht..."),
 ("Doğayı ve canlıları kurtarıp Doğa Kahramanı olabiliriz. Bu yolda bir ortağa ihtiyacım var. İsmin nedir?",
  "Together we can save nature and become Nature Heroes. I need a partner for this journey. What's your name?",
  "Gemeinsam können wir die Natur retten und Naturhelden werden. Dafür brauche ich Unterstützung. Wie heißt du?"),
 ("Merhaba {isim}! Her görevi tamamladığımızda bir unvan ve rozet kazanacağız.",
  "Hi {isim}! Each time we complete a mission, we'll earn a title and a badge.",
  "Hallo {isim}! Für jede erfüllte Mission bekommen wir einen Titel und ein Abzeichen."),
 ("Tüm rozetleri topladığımızda doğanın gerçek kahramanları olacağız.",
  "Once we collect all the badges, we'll be true heroes of nature.",
  "Wenn wir alle Abzeichen gesammelt haben, sind wir echte Naturhelden."),
 ("Bunlar, ziyaret edip sorunlarını çözmemiz gereken yerler.",
  "These are the places we need to visit and help.",
  "Das sind die Orte, die wir besuchen und deren Probleme wir lösen müssen."),
 ("Hadi ilk olarak ormandaki canlılara yardım edelim!",
  "Let's start by helping the living things in the forest!",
  "Lass uns zuerst den Lebewesen im Wald helfen!"),
]
for i,(a,b,c) in enumerate(start): add(f"start.{i}", a, b, c)
add("start.name_placeholder", "İsmini yaz...", "Type your name...", "Gib deinen Namen ein...")

# ---- 1. Etkinlik: giriş ----
intro = [
 ("İlk rozeti kazanmak için hayvanları yok olma tehlikesinden kurtarmalıyız.",
  "To earn our first badge, we must save the animals from the danger of extinction.",
  "Um unser erstes Abzeichen zu bekommen, müssen wir die Tiere vor dem Aussterben retten."),
 ("Bunun için tamamlamamız gereken bir görev var: Canlıları gruplandırmalıyız.",
  "To do that, we have a mission: we need to sort the living things into groups.",
  "Dafür haben wir eine Aufgabe: Wir müssen die Lebewesen in Gruppen einteilen."),
 ("Hayvanları ve diğer canlıları uygun oldukları gruba sürüklemelisin.",
  "Drag the animals and other living things into the group they belong to.",
  "Ziehe die Tiere und anderen Lebewesen in die Gruppe, zu der sie gehören."),
 ("Örneğin yeşil bir bitkiyi Üreticiler rozetine sürükleyerek gruplandırabilirsin.",
  "For example, you can drag a green plant onto the Producers badge.",
  "Du kannst zum Beispiel eine grüne Pflanze auf das Abzeichen „Produzenten“ ziehen."),
 ("Eğer hazırsan başlayalım!",
  "If you're ready, let's begin!",
  "Wenn du bereit bist, legen wir los!"),
]
for i,(a,b,c) in enumerate(intro): add(f"a1.intro.{i}", a, b, c)
add("a1.observe", "Şimdi gözlemlerimizden yaptığımız çıkarımları not alalım.",
    "Now let's write down what we learned from our observations.",
    "Jetzt notieren wir, was wir aus unseren Beobachtungen gelernt haben.")

# ---- 1. Etkinlik: görev göstergesi ve kategori adları ----
cats = {
 "producer":   ("Üreticiler", "Producers", "Produzenten"),
 "herbivores": ("Otçullar", "Herbivores", "Pflanzenfresser"),
 "carnivores": ("Etçiller", "Carnivores", "Fleischfresser"),
 "omnivores":  ("Hepçiller", "Omnivores", "Allesfresser"),
 "deconsumer": ("Ayrıştırıcılar", "Decomposers", "Zersetzer"),
}
tasks = {
 "producer":   ("Üreticileri bul ve rozete sürükle", "Find the producers and drag them to the badge", "Finde die Produzenten und ziehe sie auf das Abzeichen"),
 "herbivores": ("Otçulları bul ve rozete sürükle", "Find the herbivores and drag them to the badge", "Finde die Pflanzenfresser und ziehe sie auf das Abzeichen"),
 "carnivores": ("Etçilleri bul ve rozete sürükle", "Find the carnivores and drag them to the badge", "Finde die Fleischfresser und ziehe sie auf das Abzeichen"),
 "omnivores":  ("Hepçilleri bul ve rozete sürükle", "Find the omnivores and drag them to the badge", "Finde die Allesfresser und ziehe sie auf das Abzeichen"),
 "deconsumer": ("Ayrıştırıcıları bul ve rozete sürükle", "Find the decomposers and drag them to the badge", "Finde die Zersetzer und ziehe sie auf das Abzeichen"),
}
for k,v in cats.items(): add(f"a1.cat.{k}", *v)
for k,v in tasks.items(): add(f"a1.task.{k}", *v)

# ---- 1. Etkinlik: canlı geri bildirimleri (ok = doğru, no = yanlış) ----
TRY = (" Tekrar dene!", " Try again!", " Versuch es noch einmal!")
fb = {
 "tree": (("Evet! Ağaç bir üretici canlıdır.", "Yes! A tree is a producer.", "Richtig! Ein Baum ist ein Produzent."),
          ("Ağaç gibi yeşil bitkiler, güneş ışığıyla kendi besinlerini üretir.", "Green plants like trees make their own food using sunlight.", "Grüne Pflanzen wie Bäume stellen mit Sonnenlicht ihre eigene Nahrung her.")),
 "bush": (("Evet! Çalılar üretici canlılardır.", "Yes! Bushes are producers.", "Richtig! Sträucher sind Produzenten."),
          ("Çalı gibi yeşil bitkiler, güneş ışığıyla kendi besinlerini üretir.", "Green plants like bushes make their own food using sunlight.", "Grüne Pflanzen wie Sträucher stellen mit Sonnenlicht ihre eigene Nahrung her.")),
 "rabbit": (("Evet! Tavşan otçul bir canlıdır.", "Yes! The rabbit is a herbivore.", "Richtig! Der Hase ist ein Pflanzenfresser."),
          ("Tavşanlar ot, yaprak ve sebze gibi bitkilerle beslenir.", "Rabbits eat plants like grass, leaves and vegetables.", "Hasen fressen Pflanzen wie Gras, Blätter und Gemüse.")),
 "turtle": (("Evet! Kaplumbağa otçul bir canlıdır.", "Yes! The tortoise is a herbivore.", "Richtig! Die Schildkröte ist ein Pflanzenfresser."),
          ("Kaplumbağalar ot ve yaprak gibi üretici canlılarla beslenir.", "Tortoises eat producers like grass and leaves.", "Landschildkröten fressen Produzenten wie Gras und Blätter.")),
 "caterpillar": (("Evet! Tırtıllar otçul canlılardır.", "Yes! Caterpillars are herbivores.", "Richtig! Raupen sind Pflanzenfresser."),
          ("Tırtıllar yeşil yapraklar gibi üretici canlılarla beslenir.", "Caterpillars eat producers like green leaves.", "Raupen fressen Produzenten wie grüne Blätter.")),
 "fawn": (("Evet! Geyik yavrusu otçul bir canlıdır.", "Yes! The fawn is a herbivore.", "Richtig! Das Rehkitz ist ein Pflanzenfresser."),
          ("Geyikler ot ve yaprak gibi üretici canlılarla beslenir.", "Deer eat producers like grass and leaves.", "Rehe fressen Produzenten wie Gras und Blätter.")),
 "deer": (("Evet! Geyikler otçul canlılardır.", "Yes! Deer are herbivores.", "Richtig! Hirsche sind Pflanzenfresser."),
          ("Geyikler ot ve yaprak gibi üreticilerle beslenir.", "Deer eat producers like grass and leaves.", "Hirsche fressen Produzenten wie Gras und Blätter.")),
 "squirrel": (("Evet! Sincaplar otçul canlılardır.", "Yes! Squirrels are herbivores.", "Richtig! Eichhörnchen sind Pflanzenfresser."),
          ("Sincaplar fındık, ceviz ve tohum gibi bitkisel besinlerle beslenir.", "Squirrels eat plant foods like hazelnuts, walnuts and seeds.", "Eichhörnchen fressen pflanzliche Nahrung wie Haselnüsse, Walnüsse und Samen.")),
 "snake": (("Evet! Yılanlar etçil hayvanlardır.", "Yes! Snakes are carnivores.", "Richtig! Schlangen sind Fleischfresser."),
          ("Yılanlar fare ve kurbağa gibi küçük hayvanlarla beslenir.", "Snakes eat small animals like mice and frogs.", "Schlangen fressen kleine Tiere wie Mäuse und Frösche.")),
 "wolf": (("Evet! Kurtlar etçil hayvanlardır.", "Yes! Wolves are carnivores.", "Richtig! Wölfe sind Fleischfresser."),
          ("Kurtlar geyik ve tavşan gibi otçul hayvanlarla beslenir.", "Wolves eat herbivores like deer and rabbits.", "Wölfe fressen Pflanzenfresser wie Hirsche und Hasen.")),
 "eagle": (("Evet! Kartallar etçil hayvanlardır.", "Yes! Eagles are carnivores.", "Richtig! Adler sind Fleischfresser."),
          ("Kartallar balık, tavşan ve küçük kuşlar gibi hayvanlarla beslenir.", "Eagles eat animals like fish, rabbits and small birds.", "Adler fressen Tiere wie Fische, Hasen und kleine Vögel.")),
 "vulture": (("Evet! Akbabalar etçil canlılardır.", "Yes! Vultures are carnivores.", "Richtig! Geier sind Fleischfresser."),
          ("Akbabalar ölü hayvanların etiyle (leşle) beslenir. Ana besinleri ettir.", "Vultures feed on the meat of dead animals. Their main food is meat.", "Geier fressen das Fleisch toter Tiere (Aas). Ihre Hauptnahrung ist Fleisch.")),
 "fox": (("Evet! Tilki hepçil bir hayvandır: Hem küçük hayvanlarla hem de meyvelerle beslenir.", "Yes! The fox is an omnivore: it eats small animals and fruit.", "Richtig! Der Fuchs ist ein Allesfresser: Er frisst kleine Tiere und Obst."),
          ("Tilkiler tavşan ve fare gibi küçük hayvanların yanında meyve ve böcek de yer.", "Besides small animals like rabbits and mice, foxes also eat fruit and insects.", "Füchse fressen neben kleinen Tieren wie Hasen und Mäusen auch Obst und Insekten.")),
 "boar": (("Evet! Yaban domuzu hepçil bir canlıdır.", "Yes! The wild boar is an omnivore.", "Richtig! Das Wildschwein ist ein Allesfresser."),
          ("Yaban domuzları hem böcek ve solucan gibi küçük canlılarla hem de meyve ve köklerle beslenir.", "Wild boars eat small animals like insects and worms, as well as fruit and roots.", "Wildschweine fressen kleine Tiere wie Insekten und Würmer, aber auch Früchte und Wurzeln.")),
 "hedgehog": (("Evet! Kirpi hepçil bir hayvandır.", "Yes! The hedgehog is an omnivore.", "Richtig! Der Igel ist ein Allesfresser."),
          ("Kirpiler hem böcek gibi küçük hayvanlarla hem de meyve gibi bitkisel besinlerle beslenir.", "Hedgehogs eat small animals like insects and plant foods like fruit.", "Igel fressen kleine Tiere wie Insekten und pflanzliche Nahrung wie Obst.")),
 "bear": (("Evet! Ayı hepçil bir canlıdır.", "Yes! The bear is an omnivore.", "Richtig! Der Bär ist ein Allesfresser."),
          ("Ayılar hem balık gibi hayvanlarla hem de bal ve meyve gibi besinlerle beslenir.", "Bears eat animals like fish as well as foods like honey and berries.", "Bären fressen Tiere wie Fische, aber auch Honig und Beeren.")),
 "crow": (("Evet! Karga hepçil bir canlıdır.", "Yes! The crow is an omnivore.", "Richtig! Die Krähe ist ein Allesfresser."),
          ("Kargalar hem böcek gibi hayvanlarla hem de tohum gibi bitkisel besinlerle beslenir.", "Crows eat animals like insects and plant foods like seeds.", "Krähen fressen Tiere wie Insekten und pflanzliche Nahrung wie Samen.")),
 "mouse": (("Evet! Fare hepçil bir hayvandır.", "Yes! The mouse is an omnivore.", "Richtig! Die Maus ist ein Allesfresser."),
          ("Fareler hem böcek gibi küçük hayvanlarla hem de tohum ve tahıl gibi besinlerle beslenir.", "Mice eat small animals like insects as well as seeds and grains.", "Mäuse fressen kleine Tiere wie Insekten, aber auch Samen und Getreide.")),
 "bird": (("Evet! Bu kuş hepçil bir hayvandır.", "Yes! This bird is an omnivore.", "Richtig! Dieser Vogel ist ein Allesfresser."),
          ("Bu kuş hem solucan ve böcek gibi küçük hayvanlarla hem de tohum gibi bitkisel besinlerle beslenir.", "This bird eats small animals like worms and insects as well as plant foods like seeds.", "Dieser Vogel frisst kleine Tiere wie Würmer und Insekten, aber auch pflanzliche Nahrung wie Samen.")),
 "mushroom": (("Evet! Mantarlar ayrıştırıcı canlılardır.", "Yes! Mushrooms are decomposers.", "Richtig! Pilze sind Zersetzer."),
          ("Mantarlar ölü bitki ve hayvan atıklarıyla beslenir.", "Mushrooms feed on dead plant and animal remains.", "Pilze ernähren sich von toten Pflanzen- und Tierresten.")),
 "bacteria": (("Evet! Bakteriler ayrıştırıcı canlılardır.", "Yes! Bacteria are decomposers.", "Richtig! Bakterien sind Zersetzer."),
          ("Bakteriler doğadaki ölü canlı atıklarını parçalayarak beslenir.", "Bacteria feed by breaking down the remains of dead living things.", "Bakterien ernähren sich, indem sie die Reste toter Lebewesen zersetzen.")),
}
for k,(ok,no) in fb.items():
    add(f"a1.fb.{k}.ok", *ok)
    add(f"a1.fb.{k}.no", *(no[i] + TRY[i] for i in range(3)))

# ---- 1. Etkinlik: gözlem defteri ----
add("a1.nb.title", "Gözlem Defterim", "My Observation Notebook", "Mein Beobachtungsheft")
add("a1.nb.correct", "Evet, doğru cevapladın!", "Yes, that's correct!", "Richtig, gut gemacht!")
add("a1.nb.wrong", "Cevabın yanlış. Tekrar düşünmelisin.", "That's not right. Think again.", "Das stimmt nicht. Denk noch einmal nach.")
B = "______"
Q = {
 "prod.q1": ((f"Üreticiler, güneş ışığını kullanarak {B} yaparak besinlerini üretir.",
              f"Producers make their own food through {B} using sunlight.",
              f"Produzenten stellen mit Sonnenlicht durch {B} ihre eigene Nahrung her."),
             [("Solunum","Respiration","Atmung"),("Fotosentez","Photosynthesis","Fotosynthese"),("Sindirim","Digestion","Verdauung")], 2),
 "prod.q2": ((f"Kendi besinini kendisi üreten canlılara {B} denir.",
              f"Living things that make their own food are called {B}.",
              f"Lebewesen, die ihre Nahrung selbst herstellen, nennt man {B}."),
             [("Otçullar","herbivores","Pflanzenfresser"),("Üreticiler","producers","Produzenten"),("Ayrıştırıcılar","decomposers","Zersetzer")], 2),
 "prod.q3": ((f"Yeşil bitkiler {B} grubundadır.",
              f"Green plants belong to the {B}.",
              f"Grüne Pflanzen gehören zu den {B}."),
             [("Üreticiler","producers","Produzenten"),("Ayrıştırıcılar","decomposers","Zersetzern"),("Otçullar","herbivores","Pflanzenfressern")], 1),
 "herb.q1": ((f"Sadece üreticilerle (bitkilerle) beslenen canlılara {B} denir.",
              f"Living things that eat only producers (plants) are called {B}.",
              f"Lebewesen, die nur Produzenten (Pflanzen) fressen, nennt man {B}."),
             [("Üreticiler","producers","Produzenten"),("Otçullar","herbivores","Pflanzenfresser"),("Ayrıştırıcılar","decomposers","Zersetzer")], 2),
 "carn.q1": ((f"Kurt, aslan ve yılan gibi başka hayvanları yiyerek beslenen canlılara {B} denir.",
              f"Animals like wolves, lions and snakes that eat other animals are called {B}.",
              f"Tiere wie Wölfe, Löwen und Schlangen, die andere Tiere fressen, nennt man {B}."),
             [("Üreticiler","producers","Produzenten"),("Etçiller","carnivores","Fleischfresser"),("Ayrıştırıcılar","decomposers","Zersetzer")], 2),
 "omni.q1": ((f"Hem bitkilerle hem de hayvanlarla beslenen canlılara {B} denir.",
              f"Living things that eat both plants and animals are called {B}.",
              f"Lebewesen, die sowohl Pflanzen als auch Tiere fressen, nennt man {B}."),
             [("Üreticiler","producers","Produzenten"),("Etçiller","carnivores","Fleischfresser"),("Hepçiller","omnivores","Allesfresser")], 3),
 "omni.q2": ((f"{B} hem et hem de bitki yiyerek beslenen canlılara bir örnektir.",
              f"The {B} is an example of an animal that eats both meat and plants.",
              f"Der {B} ist ein Beispiel für ein Tier, das Fleisch und Pflanzen frisst."),
             [("Ayı","bear","Bär"),("Geyik","deer","Hirsch"),("Kurt","wolf","Wolf")], 1),
 "deco.q1": ((f"Ayrıştırıcı canlılar, ölü bitki ve hayvanları {B} doğaya geri kazandırır.",
              f"Decomposers return dead plants and animals to nature by {B} them.",
              f"Zersetzer geben tote Pflanzen und Tiere an die Natur zurück, indem sie sie {B}."),
             [("parçalayarak","breaking down","zersetzen"),("üreterek","producing","herstellen"),("depolayarak","storing","speichern")], 1),
 "deco.q2": ((f"{B} ve mantarların büyük bir kısmı ayrıştırıcı olarak beslenir.",
              f"Most {B} and fungi feed as decomposers.",
              f"Die meisten {B} und Pilze ernähren sich als Zersetzer."),
             [("Bakterilerin","bacteria","Bakterien"),("Su yosunlarının","algae","Algen"),("Planktonların","plankton","Planktonlebewesen")], 1),
}
QUIZ = {}
for q,(text,opts,correct) in Q.items():
    add(f"a1.nb.{q}", *text)
    keys = ["common.choose"]
    for i,o in enumerate(opts):
        k = f"a1.nb.{q}.o{i+1}"; add(k, *o); keys.append(k)
    QUIZ[q] = (keys, correct)

# ---- 1. Etkinlik: bitiş ----
end = [
 ("Ormandaki tüm canlıları kurtardığın için seni tebrik ederim!",
  "Congratulations on saving all the living things in the forest!",
  "Herzlichen Glückwunsch! Du hast alle Lebewesen im Wald gerettet!"),
 ("İşte rozetimiz, {isim}!", "Here's our badge, {isim}!", "Hier ist unser Abzeichen, {isim}!"),
 ("Kurtarmamız gereken başka biyomlar da var.", "There are other biomes we still need to save.", "Es gibt noch andere Biome, die wir retten müssen."),
]
for i,(a,b,c) in enumerate(end): add(f"a1.end.{i}", a, b, c)

# ======================= 2. ETKİNLİK: SAVANA =======================
add("a2.start", "Orman görevini tamamladık! Şimdi savana gidiyoruz. Burada besin zincirleri birbirine girmiş. Haydi onlara yardım edelim!",
    "We finished the forest mission! Now we're off to the savanna. The food chains here are all mixed up. Let's help them!",
    "Wir haben die Wald-Mission geschafft! Jetzt geht es in die Savanne. Hier sind die Nahrungsketten durcheinandergeraten. Lass uns helfen!")
add("a2.speech.0", "Şimdi savandayız. Merak ettiğin hayvanların üzerine tıklayıp telsizle bilgi alabilirsin.",
    "Now we're in the savanna. You can click on animals you're curious about to get information over the radio.",
    "Jetzt sind wir in der Savanne. Klicke auf Tiere, die dich interessieren, um über Funk mehr zu erfahren.")
add("a2.speech.1", "Burada besin zincirleri birbirine girmiş. Onları düzene sokmalıyız.",
    "The food chains here are tangled. We need to put them in order.",
    "Hier sind die Nahrungsketten durcheinander. Wir müssen sie ordnen.")
add("a2.speech.2", "Köşedeki besin zinciri simgesine tıklayarak ilk karışıklığı çözmeme yardım eder misin?",
    "Can you help me fix the first tangle by clicking the food chain icon in the corner?",
    "Hilfst du mir, das erste Durcheinander zu lösen? Klicke dazu auf das Nahrungsketten-Symbol in der Ecke.")
add("a2.observe.1", "Şimdi gözlemlerimizi not alalım. Köşedeki defter simgesine tıklayarak not almaya başlayabilirsin.",
    "Now let's write down our observations. Click the notebook icon in the corner to start taking notes.",
    "Jetzt notieren wir unsere Beobachtungen. Klicke auf das Heft-Symbol in der Ecke, um anzufangen.")
add("a2.speech.3", "Bir besin zinciri daha birbirine girmiş. Hadi besin zinciri simgesine tıklayarak ona da yardım edelim.",
    "Another food chain is tangled. Let's click the food chain icon and help it too.",
    "Noch eine Nahrungskette ist durcheinander. Klicke auf das Nahrungsketten-Symbol und lass uns auch ihr helfen.")
add("a2.observe.2", "Gözlemlerimizi not alalım. Köşedeki defter simgesine tıklayarak defteri açabilirsin.",
    "Let's write down our observations. Click the notebook icon in the corner to open the notebook.",
    "Lass uns unsere Beobachtungen notieren. Klicke auf das Heft-Symbol in der Ecke, um das Heft zu öffnen.")
add("a2.end", "Artık besin zinciri oluşturma konusunda bir ustayız. İşte rozetimiz!",
    "We're now masters at building food chains. Here's our badge!",
    "Jetzt sind wir Meister im Bauen von Nahrungsketten. Hier ist unser Abzeichen!")
add("a2.info.gazelle", "“Gün boyunca geniş ovalarda dolaşırım. Otlar olmasaydı ben de olmazdım.”",
    "“I roam the wide plains all day. Without grass, I wouldn't exist.”",
    "„Den ganzen Tag ziehe ich über die weiten Ebenen. Ohne Gras gäbe es mich nicht.“")
add("a2.game.title", "Besin zincirini doğru sırayla oluştur", "Build the food chain in the right order", "Baue die Nahrungskette in der richtigen Reihenfolge")
add("a2.lvl.producer", "Üretici", "Producer", "Produzent")
add("a2.lvl.herb", "Otçul\n(1. tüketici)", "Herbivore\n(1st consumer)", "Pflanzenfresser\n(1. Konsument)")
add("a2.lvl.carn", "Etçil\n(2. tüketici)", "Carnivore\n(2nd consumer)", "Fleischfresser\n(2. Konsument)")
add("a2.lvl.c1", "1. tüketici", "1st consumer", "1. Konsument")
add("a2.lvl.c2", "2. tüketici", "2nd consumer", "2. Konsument")
add("a2.lvl.c3", "3. tüketici", "3rd consumer", "3. Konsument")
add("a2.lvl.decomp", "Ayrıştırıcı", "Decomposer", "Zersetzer")
g = {
 "g1.grass": (("Evet! Otlar kendi besinini üreten üreticilerdir; zincirin ilk basamağındadır.", "Yes! Grass is a producer that makes its own food; it's the first link of the chain.", "Richtig! Gras ist ein Produzent und stellt seine Nahrung selbst her; es ist das erste Glied der Kette."),
              ("Otlar güneş ışığıyla kendi besinini üretir. Zincirin ilk basamağındadır.", "Grass makes its own food using sunlight. It belongs at the start of the chain.", "Gras stellt mit Sonnenlicht seine eigene Nahrung her. Es gehört an den Anfang der Kette.")),
 "g1.gazelle": (("Evet! Ceylan otlarla beslenen otçul bir hayvandır; 1. tüketicidir.", "Yes! The gazelle eats grass; it's a herbivore and the 1st consumer.", "Richtig! Die Gazelle frisst Gras; sie ist ein Pflanzenfresser und der 1. Konsument."),
              ("Ceylanlar yalnızca otlarla beslenir.", "Gazelles eat only grass.", "Gazellen fressen nur Gras.")),
 "g1.cheetah": (("Evet! Çita, ceylan gibi otçulları avlayan etçil bir hayvandır; 2. tüketicidir.", "Yes! The cheetah hunts herbivores like gazelles; it's a carnivore and the 2nd consumer.", "Richtig! Der Gepard jagt Pflanzenfresser wie Gazellen; er ist ein Fleischfresser und der 2. Konsument."),
              ("Çitalar ceylan gibi otçul hayvanları avlayarak beslenir.", "Cheetahs feed by hunting herbivores like gazelles.", "Geparden ernähren sich, indem sie Pflanzenfresser wie Gazellen jagen.")),
 "g1.mushroom": (("Evet! Mantar bir ayrıştırıcıdır; ölü canlıları parçalayarak beslenir.", "Yes! The mushroom is a decomposer; it feeds by breaking down dead living things.", "Richtig! Der Pilz ist ein Zersetzer; er ernährt sich, indem er tote Lebewesen zersetzt."),
              ("Mantarlar ölü bitki ve hayvan kalıntılarıyla beslenir.", "Mushrooms feed on the remains of dead plants and animals.", "Pilze ernähren sich von den Resten toter Pflanzen und Tiere.")),
 "g2.tree": (("Evet! Baobab ağacı bir üreticidir; zincirin ilk basamağındadır.", "Yes! The baobab tree is a producer; it's the first link of the chain.", "Richtig! Der Affenbrotbaum ist ein Produzent; er ist das erste Glied der Kette."),
              ("Ağaçlar güneş ışığıyla kendi besinini üretir. Zincirin ilk basamağındadır.", "Trees make their own food using sunlight. They belong at the start of the chain.", "Bäume stellen mit Sonnenlicht ihre eigene Nahrung her. Sie gehören an den Anfang der Kette.")),
 "g2.giraffe": (("Evet! Zürafa ağaç yapraklarıyla beslenir; 1. tüketicidir.", "Yes! The giraffe eats tree leaves; it's the 1st consumer.", "Richtig! Die Giraffe frisst Baumblätter; sie ist der 1. Konsument."),
              ("Zürafalar ağaçların yapraklarıyla beslenir.", "Giraffes eat the leaves of trees.", "Giraffen fressen die Blätter von Bäumen.")),
 "g2.lion": (("Evet! Aslan, zürafa gibi otçulları avlar; 2. tüketicidir.", "Yes! The lion hunts herbivores like giraffes; it's the 2nd consumer.", "Richtig! Der Löwe jagt Pflanzenfresser wie Giraffen; er ist der 2. Konsument."),
              ("Aslanlar zürafa gibi otçul hayvanları avlayarak beslenir.", "Lions feed by hunting herbivores like giraffes.", "Löwen ernähren sich, indem sie Pflanzenfresser wie Giraffen jagen.")),
 "g2.vulture": (("Evet! Akbaba, aslanın avından kalan etle beslenir; bu zincirde 3. tüketicidir.", "Yes! The vulture eats the meat left over from the lion's prey; in this chain it's the 3rd consumer.", "Richtig! Der Geier frisst das Fleisch, das von der Beute des Löwen übrig bleibt; in dieser Kette ist er der 3. Konsument."),
              ("Akbabalar ölü hayvanların etiyle beslenir. Bu zincirde aslandan sonra gelir.", "Vultures eat the meat of dead animals. In this chain they come after the lion.", "Geier fressen das Fleisch toter Tiere. In dieser Kette kommen sie nach dem Löwen.")),
 "g2.mushroom": (("Evet! Mantar bir ayrıştırıcıdır; zincirdeki tüm canlıların kalıntılarını parçalar.", "Yes! The mushroom is a decomposer; it breaks down the remains of every living thing in the chain.", "Richtig! Der Pilz ist ein Zersetzer; er zersetzt die Reste aller Lebewesen der Kette."),
              ("Mantarlar ölü bitki ve hayvan kalıntılarıyla beslenir.", "Mushrooms feed on the remains of dead plants and animals.", "Pilze ernähren sich von den Resten toter Pflanzen und Tiere.")),
}
for k,(ok,no) in g.items():
    add(f"a2.{k}.ok", *ok)
    add(f"a2.{k}.no", *(no[i] + TRY[i] for i in range(3)))
add("a2.nb.title", "Besin Zinciri", "Food Chain", "Nahrungskette")
Q2 = {
 "a2.nb.a.q1": ((f"Bir besin zincirinin ilk basamağını her zaman {B} oluşturur.", f"The first link of a food chain is always made up of {B}.", f"Das erste Glied einer Nahrungskette bilden immer die {B}."),
                [("1. tüketiciler","1st consumers","1. Konsumenten"),("üreticiler","producers","Produzenten"),("ayrıştırıcılar","decomposers","Zersetzer")], 2),
 "a2.nb.a.q2": ((f"Ayrıştırıcılar, besin zincirindeki {B} ölü kalıntılarıyla ve atıklarıyla beslenir.", f"Decomposers feed on the dead remains and waste of {B} in the food chain.", f"Zersetzer ernähren sich von den toten Resten und Abfällen {B} in der Nahrungskette."),
                [("yalnızca üreticilerin","only the producers","nur der Produzenten"),("yalnızca tüketicilerin","only the consumers","nur der Konsumenten"),("bütün canlıların","all living things","aller Lebewesen")], 3),
 "a2.nb.b.q1": ((f"Besin zincirinde üreticilerle beslenen canlılara {B} denir.", f"In a food chain, living things that eat producers are called {B}.", f"In einer Nahrungskette nennt man Lebewesen, die Produzenten fressen, {B}."),
                [("1. tüketici","1st consumers","1. Konsumenten"),("2. tüketici","2nd consumers","2. Konsumenten"),("3. tüketici","3rd consumers","3. Konsumenten")], 1),
 "a2.nb.b.q2": ((f"Otçul zebraları avlayarak beslenen çitalar, besin zincirinin {B} basamağındadır.", f"Cheetahs, which hunt herbivorous zebras, are at the {B} level of the food chain.", f"Geparden, die pflanzenfressende Zebras jagen, stehen auf der Stufe {B} der Nahrungskette."),
                [("1. tüketici","1st consumer","1. Konsument"),("2. tüketici","2nd consumer","2. Konsument"),("3. tüketici","3rd consumer","3. Konsument")], 2),
 "a2.nb.b.q3": ((f"Yılan yiyen kartal gibi, başka bir etçili yiyen canlılara {B} denir.", f"Living things that eat another carnivore, like an eagle eating a snake, are called {B}.", f"Lebewesen, die einen anderen Fleischfresser fressen – wie ein Adler, der eine Schlange frisst –, nennt man {B}."),
                [("1. tüketici","1st consumers","1. Konsumenten"),("2. tüketici","2nd consumers","2. Konsumenten"),("3. tüketici","3rd consumers","3. Konsumenten")], 3),
}
for q,(text,opts,correct) in Q2.items():
    add(q, *text)
    for i,o in enumerate(opts): add(f"{q}.o{i+1}", *o)

# ======================= 3. ETKİNLİK: OKYANUS =======================
add("a3.start", "Denizlerimiz kirlilik tehdidi altında! Atıklar ve zararlı maddeler denizdeki canlılara zarar veriyor. Denizdeki yaşamı korumamız gerek. Haydi oradaki hayvanlara yardım edelim!",
    "Our seas are threatened by pollution! Waste and harmful substances are hurting sea life. We need to protect life in the ocean. Let's go and help the animals there!",
    "Unsere Meere sind durch Verschmutzung bedroht! Abfälle und Schadstoffe schaden den Meereslebewesen. Wir müssen das Leben im Meer schützen. Lass uns den Tieren dort helfen!")
d1 = [
 ("Buradaki hayvanların üzerine tıklayarak onları beslemen gerekiyor.", "You need to feed the animals here by clicking on them.", "Klicke auf die Tiere hier, um sie zu füttern."),
 ("Hayvanları beslerken onlar hakkında çok önemli şeyler keşfedeceksin.", "While feeding them, you'll discover very important things about them.", "Beim Füttern wirst du sehr Wichtiges über sie entdecken."),
 ("Haydi hayvanları gözlemleyelim. İlk olarak en küçük balıktan başlamaya ne dersin?", "Let's observe the animals. How about starting with the smallest fish?", "Lass uns die Tiere beobachten. Wie wäre es, mit dem kleinsten Fisch anzufangen?"),
 ("Hamsiler, otçul canlılar olan krillerle beslenir.", "Anchovies eat krill, which are herbivores.", "Sardellen fressen Krill, der ein Pflanzenfresser ist."),
 ("Üzerine tıklayarak onları gözlemleyebilirsin.", "Click on them to observe them.", "Klicke sie an, um sie zu beobachten."),
]
for i,v in enumerate(d1): add(f"a3.d1.{i}", *v)
d2 = [
 ("Fark ettin mi? Balıkların üzerinde kırmızı lekeler beliriyor.", "Did you notice? Red spots are appearing on the fish.", "Hast du es bemerkt? Auf den Fischen erscheinen rote Flecken."),
 ("Bu kırmızı lekeler, vücutlarında biriktirmeye başladıkları zehirli maddeler (toksinler).", "These red spots are toxic substances (toxins) building up in their bodies.", "Diese roten Flecken sind Giftstoffe (Toxine), die sich in ihrem Körper ansammeln."),
 ("Besin zincirinde ilerlerken bu lekelerin büyüklüğünü gözlemlemeyi unutma.", "As we move along the food chain, don't forget to watch how big these spots get.", "Achte beim Weitergehen in der Nahrungskette darauf, wie groß diese Flecken werden."),
 ("Dilersen şimdi orta boyutta bir balığı gözlemle.", "Now try observing a medium-sized fish.", "Beobachte jetzt einen mittelgroßen Fisch."),
]
for i,v in enumerate(d2): add(f"a3.d2.{i}", *v)
d3 = [
 ("Buradaki görevimizi başarıyla tamamladık. İşte rozetimiz!", "We've completed our mission here. Here's our badge!", "Wir haben unsere Mission hier geschafft. Hier ist unser Abzeichen!"),
 ("Artık sıradaki biyoma gidebiliriz.", "Now we can go to the next biome.", "Jetzt können wir zum nächsten Biom reisen."),
 ("Orada da bize ihtiyacı olan hayvanlar var.", "There are animals there that need us too.", "Auch dort gibt es Tiere, die uns brauchen."),
]
for i,v in enumerate(d3): add(f"a3.d3.{i}", *v)
add("a3.observe.1", "Şimdi ilk gözlemlerimizi not alalım. Köşedeki defter simgesine tıklayarak not almaya başlayabilirsin.",
    "Now let's write down our first observations. Click the notebook icon in the corner to start.",
    "Jetzt notieren wir unsere ersten Beobachtungen. Klicke auf das Heft-Symbol in der Ecke, um anzufangen.")
add("a3.speech.2", "Artık büyük balıkların beslendiklerinde vücutlarında olan değişimleri gözlemleyebiliriz.",
    "Now we can observe the changes in the bodies of big fish when they feed.",
    "Jetzt können wir beobachten, wie sich der Körper großer Fische beim Fressen verändert.")
add("a3.speech.3", "Denizdeki tüm balıkları gözlemledik ve beslenmelerine yardımcı olduk. Şimdi gözlemlerimizi not alalım.",
    "We observed all the fish in the sea and helped them feed. Now let's write down our observations.",
    "Wir haben alle Fische im Meer beobachtet und ihnen beim Fressen geholfen. Jetzt notieren wir unsere Beobachtungen.")
add("a3.nb.title", "Biyolojik Birikim", "Bioaccumulation", "Bioakkumulation")
Q3 = {
 "a3.nb.a.q1": ((f"Bir hamsi, karnını doyurmak için gün boyunca binlerce kril yer. Bu yüzden krillerdeki az miktardaki zehir, hamsinin vücudunda katlanarak {B}.",
                 f"An anchovy eats thousands of krill every day to fill up. So the small amount of poison in krill {B} many times over in the anchovy's body.",
                 f"Eine Sardelle frisst jeden Tag Tausende Krill, um satt zu werden. Deshalb gilt: Die kleine Giftmenge aus dem Krill {B} im Körper der Sardelle."),
                [("değişmez","stays the same","bleibt gleich"),("artar","builds up","steigt um ein Vielfaches"),("azalır","decreases","sinkt")], 2),
 "a3.nb.b.q1": ((f"Besin zincirinde üreticiden son tüketiciye (küçük balıktan büyük balığa) doğru gidildikçe, vücutta biriken zehirli madde miktarı {B}.",
                 f"Moving along the food chain from the producer to the top consumer (from small fish to big fish), the amount of poison built up in the body {B}.",
                 f"Die Giftmenge im Körper {B}, je weiter man in der Nahrungskette vom Produzenten zum Endkonsumenten geht (vom kleinen zum großen Fisch)."),
                [("azalır","decreases","sinkt"),("artar","increases","steigt"),("değişmez","stays the same","bleibt gleich")], 2),
 "a3.nb.b.q2": ((f"Fitoplankton (üretici) → Kril (otçul) → Hamsi (etçil) → Köpek balığı zincirinde biyolojik birikim (zehirli madde miktarı) en fazla {B} görülür.",
                 f"In the chain phytoplankton (producer) → krill (herbivore) → anchovy (carnivore) → shark, bioaccumulation (amount of poison) is highest in {B}.",
                 f"In der Kette Phytoplankton (Produzent) → Krill (Pflanzenfresser) → Sardelle (Fleischfresser) → Hai ist die Bioakkumulation (Giftmenge) bei {B} am höchsten."),
                [("krillerde","krill","Krill"),("köpek balıklarında","sharks","Haien"),("hamsilerde","anchovies","Sardellen")], 2),
}
for q,(text,opts,correct) in Q3.items():
    add(q, *text)
    for i,o in enumerate(opts): add(f"{q}.o{i+1}", *o)

# ======================= 4. ETKİNLİK: ÇÖL / ENERJİ =======================
add("a4.start", "Deniz görevini başarıyla tamamladık. Şimdi çölde yeni bir sorunumuz var: Enerji ölçer bozulmuş! Haydi oradaki canlılara yardım edelim.",
    "We completed the ocean mission. Now there's a new problem in the desert: the energy meter is broken! Let's go and help the living things there.",
    "Wir haben die Meeres-Mission geschafft. Jetzt gibt es ein neues Problem in der Wüste: Das Energiemessgerät ist kaputt! Lass uns den Lebewesen dort helfen.")
for i,v in enumerate([
 ("Merhaba {isim}! Çöl biyomuna hoş geldin. Buradaki yaşam enerjisini hemen kontrol etmemiz gerekiyor.", "Hi {isim}! Welcome to the desert biome. We need to check the life energy here right away.", "Hallo {isim}! Willkommen im Wüstenbiom. Wir müssen sofort die Lebensenergie hier überprüfen."),
 ("Lütfen sağ üst köşedeki Besin Zinciri simgesine tıkla.", "Please click the Food Chain icon in the top right corner.", "Klicke bitte auf das Nahrungsketten-Symbol oben rechts."),
 ("Açılan paneldeki Enerji Ölçer ile canlılar arasındaki enerji akışını gözlemle.", "Use the Energy Meter in the panel to observe how energy flows between living things.", "Beobachte mit dem Energiemessgerät im Fenster, wie die Energie zwischen den Lebewesen fließt."),
 ("Sonuçları dikkatlice incele. Görevini tamamlamanı bekliyorum!", "Look at the results carefully. I'm counting on you to finish the mission!", "Sieh dir die Ergebnisse genau an. Ich zähle darauf, dass du die Mission schaffst!"),
]): add(f"a4.d1.{i}", *v)
for i,v in enumerate([
 ("Çöl biyomundaki enerji krizini çözerken harika iş çıkardın.", "You did a great job solving the energy crisis in the desert biome.", "Du hast die Energiekrise im Wüstenbiom großartig gelöst."),
 ("Tebrikler! İşte rozetimiz.", "Congratulations! Here's our badge.", "Glückwunsch! Hier ist unser Abzeichen."),
]): add(f"a4.d2.{i}", *v)
add("a4.speech.notes", "Şimdi Enerji Ölçer ile yaptığımız gözlemlerden çıkardıklarımızı not alalım.", "Now let's write down what we learned from the Energy Meter.", "Jetzt notieren wir, was wir mit dem Energiemessgerät herausgefunden haben.")
add("a4.speech.more", "Çöldeki enerji krizini çözmek için bir ölçüm daha yapmamız gerekiyor.", "We need to take one more measurement to solve the energy crisis in the desert.", "Um die Energiekrise in der Wüste zu lösen, müssen wir noch eine Messung machen.")
add("a4.speech.3", "Duyduğuma göre enerji ölçer bir ölçümde daha hata vermiş. Köşedeki besin zinciri simgesine tıklayıp yardımcı olabilir misin?", "I heard the energy meter made a mistake in another measurement. Can you help by clicking the food chain icon in the corner?", "Ich habe gehört, dass das Energiemessgerät bei einer weiteren Messung einen Fehler gemacht hat. Kannst du helfen? Klicke auf das Nahrungsketten-Symbol in der Ecke.")
add("a4.speech.3b", "Enerji ölçerin neden olduğu enerji krizini çözdük. Şimdi öğrendiklerimizi not alalım.", "We solved the energy crisis caused by the energy meter. Now let's write down what we learned.", "Wir haben die Energiekrise gelöst, die das Messgerät verursacht hat. Jetzt notieren wir, was wir gelernt haben.")
add("a4.observe", "Şimdi ilk gözlemlerimizi not alalım. Köşedeki defter simgesine tıklayarak not almaya başlayabilirsin.", "Now let's write down our first observations. Click the notebook icon in the corner to start.", "Jetzt notieren wir unsere ersten Beobachtungen. Klicke auf das Heft-Symbol in der Ecke, um anzufangen.")
add("a4.meter.broken", "Enerji ölçer makinemiz bozuldu! Aktarılan enerji değerlerini göstermiyor. Bu değerleri birlikte hesaplayalım.", "Our energy meter is broken! It doesn't show the transferred energy values. Let's calculate them together.", "Unser Energiemessgerät ist kaputt! Es zeigt die weitergegebenen Energiewerte nicht an. Lass sie uns zusammen berechnen.")
add("a4.calc.hint", "İpucu: Her basamağa, bir önceki basamaktaki enerjinin yalnızca %10'u aktarılır. Boş kutulara enerji değerlerini yaz.", "Hint: each level receives only 10% of the energy of the level before it. Write the energy values in the empty boxes.", "Tipp: Jede Stufe erhält nur 10 % der Energie der vorherigen Stufe. Trage die Energiewerte in die leeren Felder ein.")
add("a4.calc.check", "Kontrol Et", "Check", "Prüfen")
add("a4.calc.correct", "Harika! Enerji değerlerini doğru hesapladın.", "Great! You calculated the energy values correctly.", "Super! Du hast die Energiewerte richtig berechnet.")
add("a4.calc.wrong", "Bazı değerler yanlış. %10 kuralını hatırla ve tekrar dene.", "Some values are wrong. Remember the 10% rule and try again.", "Einige Werte stimmen nicht. Denk an die 10-%-Regel und versuch es noch einmal.")
add("a4.nb.title", "Enerji Akışı", "Energy Flow", "Energiefluss")
Q4 = {
 "a4.nb.a.q1": ((f"Canlılar, besinlerden aldıkları enerjinin büyük kısmını yaşamsal faaliyetlerinde (koşma, ısınma vb.) harcar. Bir üst basamağa ise bu enerjinin yalnızca yaklaşık {B} aktarılır.",
                 f"Living things use most of the energy from their food for life activities (running, keeping warm, etc.). Only about {B} of this energy is passed on to the next level.",
                 f"Lebewesen verbrauchen den größten Teil der Energie aus ihrer Nahrung für Lebensvorgänge (Laufen, Wärmen usw.). An die nächste Stufe werden nur etwa {B} dieser Energie weitergegeben."),
                [("%10'u","10%","10 %"),("%90'ı","90%","90 %"),("%100'ü","100%","100 %")], 1),
 "a4.nb.b.q1": ((f"Kaktüsteki enerjinin yalnızca %10'u deveye geçer. Geriye kalan {B} kısım, kaktüsün yaşamsal faaliyetlerinde harcanır.",
                 f"Only 10% of the cactus's energy passes to the camel; the remaining {B} is used up in life activities.",
                 f"Nur 10 % der Energie des Kaktus gehen auf das Kamel über; die übrigen {B} werden für Lebensvorgänge verbraucht."),
                [("%10'luk","10%","10 %"),("%90'lık","90%","90 %"),("%100'lük","100%","100 %")], 2),
 "a4.nb.b.q2": ((f"Bir besin zincirinde ottan zebraya, zebradan aslana doğru gidildikçe bir sonraki canlıya aktarılan enerji miktarı {B}.",
                 f"In a food chain, going from grass to zebra and from zebra to lion, the amount of energy passed to the next living thing {B}.",
                 f"In einer Nahrungskette vom Gras zum Zebra und vom Zebra zum Löwen gilt: Die Energiemenge, die an das nächste Lebewesen weitergegeben wird, {B}."),
                [("artar","increases","steigt"),("azalır","decreases","sinkt"),("değişmez","stays the same","bleibt gleich")], 2),
}
for q,(text,opts,correct) in Q4.items():
    add(q, *text)
    for i,o in enumerate(opts): add(f"{q}.o{i+1}", *o)

# ======================= 5. ETKİNLİK: BATAKLIK / BESİN PİRAMİDİ =======================
add("a5.start", "Çöl görevini başarıyla tamamladık. Şimdi bataklıktayız! Buradaki besin piramidini doğru katmanlarla oluşturup doğal dengeyi yeniden sağlamalıyız.",
    "We completed the desert mission. Now we're in the swamp! We need to build the food pyramid here with the right levels and restore the natural balance.",
    "Wir haben die Wüsten-Mission geschafft. Jetzt sind wir im Sumpf! Wir müssen die Nahrungspyramide mit den richtigen Stufen aufbauen und das natürliche Gleichgewicht wiederherstellen.")
add("a5.speech1", "Burası bataklık biyomu. Buradaki besin piramidinde büyük bir sorun var. Haydi, buradaki canlılara yardım edelim!",
    "This is the swamp biome. There's a big problem with the food pyramid here. Let's help the living things!",
    "Das ist das Sumpfbiom. Mit der Nahrungspyramide hier stimmt etwas nicht. Lass uns den Lebewesen helfen!")
for i,v in enumerate([
 ("Buradaki 12 canlıyı besin piramidindeki doğru basamaklara yerleştirerek ekosistemin dengesini korumalısın.",
  "Place the 12 living things here on the right levels of the food pyramid to protect the balance of the ecosystem.",
  "Setze die 12 Lebewesen auf die richtigen Stufen der Nahrungspyramide, um das Gleichgewicht des Ökosystems zu schützen."),
 ("Bir canlıya dokunduğunda, telsizden onun nasıl beslendiğine dair bir ipucu duyacaksın.",
  "When you tap a living thing, you'll hear a clue on the radio about how it feeds.",
  "Wenn du ein Lebewesen antippst, hörst du über das Funkgerät einen Hinweis, wie es sich ernährt."),
 ("Bu ipuçları, o canlının piramidin hangi basamağında yer alması gerektiğini bulmana yardım edecek.",
  "These clues will help you work out which level of the pyramid each living thing belongs on.",
  "Diese Hinweise helfen dir herauszufinden, auf welche Stufe der Pyramide jedes Lebewesen gehört."),
 ("Kendi besinini üretenleri en alta, bitkiyle beslenenleri onların üzerine, avcıları ise daha üst basamaklara yerleştirmelisin.",
  "Put the living things that make their own food at the bottom, plant-eaters above them, and hunters on the higher levels.",
  "Lebewesen, die ihre Nahrung selbst herstellen, kommen ganz nach unten, Pflanzenfresser darüber und Jäger auf die höheren Stufen."),
 ("Ölü canlıları ayrıştıranları ise piramidin yanındaki koyu yeşil alana bırak.",
  "Drop the living things that break down dead organisms on the dark green strip next to the pyramid.",
  "Lebewesen, die tote Organismen zersetzen, legst du auf den dunkelgrünen Streifen neben der Pyramide."),
 ("Doğal bir düşmanı olmayan en güçlü canlıyı piramidin en tepesine koyman gerekiyor.",
  "The strongest living thing, which has no natural enemy, goes at the very top of the pyramid.",
  "Das stärkste Lebewesen, das keinen natürlichen Feind hat, gehört ganz nach oben auf die Pyramide."),
 ("Tüm canlıları doğru yerlerine ulaştırdığında, onları nesli tükenme tehlikesinden kurtararak görevini tamamlayacaksın.",
  "When every living thing is in the right place, you'll have saved them from extinction and completed your mission.",
  "Wenn alle Lebewesen am richtigen Platz sind, hast du sie vor dem Aussterben gerettet und deine Mission erfüllt."),
]): add(f"a5.d.{i}", *v)
add("a5.info.prompt", "Bir canlıya dokun ve telsizden ipucunu dinle. Sonra onu piramitte doğru basamağa sürükle.",
    "Tap a living thing and listen to the clue on the radio. Then drag it to the right level of the pyramid.",
    "Tippe ein Lebewesen an und hör dir den Hinweis im Funkgerät an. Zieh es dann auf die richtige Stufe der Pyramide.")
add("a5.speech2", "Besin piramidimizi oluşturduk. Şimdi gözlemlerimizi not alabiliriz.",
    "We've built our food pyramid. Now we can write down our observations.",
    "Wir haben unsere Nahrungspyramide gebaut. Jetzt können wir unsere Beobachtungen notieren.")
add("a5.end", "Bu zor görevi başarıyla tamamladın. Artık bir besin piramidi uzmanısın!",
    "You completed this tough mission. You're now a food pyramid expert!",
    "Du hast diese schwierige Mission geschafft. Jetzt bist du Experte für Nahrungspyramiden!")
add("a5.nb.title", "Besin Piramidi", "Food Pyramid", "Nahrungspyramide")

C5 = [
 ("Salyangoz","Snail","Schnecke",
  ("Nemli yerlerde yaşarım. Bitkilerin yapraklarını ve su bitkilerini yiyerek enerji kazanan otçul bir canlıyım.",
   "I live in damp places. I'm a plant-eater that gets energy by eating leaves and water plants.",
   "Ich lebe an feuchten Orten. Ich bin ein Pflanzenfresser und gewinne Energie, indem ich Blätter und Wasserpflanzen fresse."),
  ("Tebrikler! Salyangoz bitkilerle beslendiği için enerjisini doğrudan üreticilerden alır; birincil tüketiciler basamağında doğru yerini aldı.",
   "Well done! The snail eats plants, so it gets its energy directly from producers. It belongs with the primary consumers.",
   "Super! Die Schnecke frisst Pflanzen und bekommt ihre Energie direkt von den Produzenten. Sie gehört zu den Erstkonsumenten."),
  ("Hatalı seçim. Salyangoz bir avcı değildir ve kendi besinini üretemez; beslenmek için bitkilere ihtiyaç duyar.",
   "Not quite. The snail isn't a hunter and can't make its own food; it needs plants to eat.",
   "Leider falsch. Die Schnecke ist kein Jäger und kann keine eigene Nahrung herstellen; sie braucht Pflanzen.")),
 ("Sazlık","Reeds","Schilf",
  ("Sulak alanların kıyılarında büyürüm. Güneş ışığını kullanarak kendi besinimi üretebilirim.",
   "I grow on the shores of wetlands. I can use sunlight to make my own food.",
   "Ich wachse am Ufer von Feuchtgebieten. Mit Sonnenlicht kann ich meine eigene Nahrung herstellen."),
  ("Doğru! Sazlıklar fotosentez yaparak güneş enerjisini ekosisteme kazandıran üreticilerdir.",
   "Correct! Reeds are producers that bring the sun's energy into the ecosystem through photosynthesis.",
   "Richtig! Schilf ist ein Produzent, der durch Fotosynthese Sonnenenergie ins Ökosystem bringt."),
  ("Hatalı yerleştirme. Sazlıklar başka canlılarla beslenmez; besin zincirinin temel enerji kaynağıdır.",
   "Wrong spot. Reeds don't eat other living things; they are the basic energy source of the food chain.",
   "Falscher Platz. Schilf frisst keine anderen Lebewesen; es ist die grundlegende Energiequelle der Nahrungskette.")),
 ("Nilüfer","Water lily","Seerose",
  ("Durgun suların yüzeyinde geniş yapraklarımla dururum. Fotosentez sayesinde kendi besinimi kendim üretirim.",
   "I float on still water with my wide leaves. Thanks to photosynthesis, I make my own food.",
   "Ich schwimme mit meinen breiten Blättern auf stillem Wasser. Durch Fotosynthese stelle ich meine Nahrung selbst her."),
  ("Harika! Nilüfer, güneş ışığıyla kendi besinini üreten bir üreticidir.",
   "Great! The water lily is a producer that makes its own food using sunlight.",
   "Toll! Die Seerose ist ein Produzent, der mit Sonnenlicht seine eigene Nahrung herstellt."),
  ("Maalesef yanlış. Nilüfer bir tüketici değildir; güneş ışığını kullanarak kendi besinini üretir.",
   "Sorry, that's wrong. The water lily isn't a consumer; it makes its own food using sunlight.",
   "Leider falsch. Die Seerose ist kein Konsument; sie stellt mit Sonnenlicht ihre eigene Nahrung her.")),
 ("Mantar","Mushroom","Pilz",
  ("Doğadaki ölü bitki ve hayvan kalıntılarını parçalarım. Maddelerin doğaya geri dönmesini sağlarım.",
   "I break down the remains of dead plants and animals. I help return materials to nature.",
   "Ich zersetze die Reste toter Pflanzen und Tiere. So gebe ich Stoffe an die Natur zurück."),
  ("Mükemmel! Mantarlar ölü canlıları parçalayarak madde döngüsünü tamamlayan ayrıştırıcılardır.",
   "Excellent! Mushrooms are decomposers that break down dead organisms and complete the cycle of matter.",
   "Ausgezeichnet! Pilze sind Zersetzer, die tote Lebewesen abbauen und den Stoffkreislauf schließen."),
  ("Yanlış yerleştirme. Mantarlar bitki değildir; besinlerini ölü canlıları ayrıştırarak elde ederler.",
   "Wrong spot. Mushrooms aren't plants; they get their food by breaking down dead organisms.",
   "Falscher Platz. Pilze sind keine Pflanzen; sie ernähren sich, indem sie tote Lebewesen zersetzen.")),
 ("Su faresi","Water vole","Schermaus",
  ("Su kenarındaki bitkilerin arasında yaşarım. Su bitkilerinin taze filizleri, kökleri ve tohumlarıyla beslenirim.",
   "I live among the plants by the water. I eat the fresh shoots, roots and seeds of water plants.",
   "Ich lebe zwischen den Pflanzen am Wasser. Ich fresse frische Triebe, Wurzeln und Samen von Wasserpflanzen."),
  ("Doğru! Su faresi bitki kökleri ve filizleriyle beslendiği için birincil tüketiciler basamağında yer alır.",
   "Correct! The water vole eats plant roots and shoots, so it belongs with the primary consumers.",
   "Richtig! Die Schermaus frisst Wurzeln und Triebe, deshalb gehört sie zu den Erstkonsumenten."),
  ("Hatalı seçim. Su faresi bir üretici ya da en üst avcı değildir; bitkilerle beslenerek yaşar.",
   "Not quite. The water vole isn't a producer or a top hunter; it survives by eating plants.",
   "Leider falsch. Die Schermaus ist weder Produzent noch Spitzenjäger; sie ernährt sich von Pflanzen.")),
 ("Kurbağa","Frog","Frosch",
  ("Hem suda hem karada avlanabilirim. Yapışkan dilimle uçan böcekleri ve küçük canlıları yakalarım.",
   "I can hunt both in water and on land. I catch flying insects and small creatures with my sticky tongue.",
   "Ich kann im Wasser und an Land jagen. Mit meiner klebrigen Zunge fange ich fliegende Insekten und kleine Tiere."),
  ("Tebrikler! Kurbağalar böceklerle beslenerek enerjiyi bir üst basamağa taşıyan avcılardır.",
   "Well done! Frogs are hunters that eat insects and carry energy up to the next level.",
   "Super! Frösche sind Jäger, die Insekten fressen und die Energie eine Stufe höher bringen."),
  ("Yanlış yerleştirme. Kurbağalar bitki yemez; hareketli avlarla beslenen tüketicilerdir.",
   "Wrong spot. Frogs don't eat plants; they are consumers that feed on moving prey.",
   "Falscher Platz. Frösche fressen keine Pflanzen; sie sind Konsumenten, die bewegliche Beute fressen.")),
 ("Balıkçıl","Heron","Reiher",
  ("Sığ sularda uzun süre kıpırdamadan avımı beklerim. Sivri gagamla balık, kurbağa ve küçük su canlılarını yakalarım.",
   "I stand still in shallow water for a long time, waiting for prey. With my sharp beak I catch fish, frogs and small water animals.",
   "Ich stehe lange still im flachen Wasser und warte auf Beute. Mit meinem spitzen Schnabel fange ich Fische, Frösche und kleine Wassertiere."),
  ("Harika! Balıkçıl, kurbağa ve balık gibi canlıları avlayarak piramidin üst basamaklarında yer alan bir avcıdır.",
   "Great! The heron hunts frogs and fish, so it's a hunter on the upper levels of the pyramid.",
   "Toll! Der Reiher jagt Frösche und Fische und ist ein Jäger auf den oberen Stufen der Pyramide."),
  ("Hatalı seçim. Balıkçıl otçul değildir; alt basamaklardaki canlıları yiyen bir etçildir.",
   "Not quite. The heron isn't a plant-eater; it's a meat-eater that eats animals from lower levels.",
   "Leider falsch. Der Reiher ist kein Pflanzenfresser; er ist ein Fleischfresser, der Tiere der unteren Stufen frisst.")),
 ("Ördek","Duck","Ente",
  ("Su yüzeyinde yüzerek beslenirim. Gagamla sudaki bitkileri ve tohumları süzerek yerim.",
   "I feed while swimming on the water. I filter water plants and seeds with my beak.",
   "Ich fresse, während ich auf dem Wasser schwimme. Mit meinem Schnabel siebe ich Wasserpflanzen und Samen heraus."),
  ("Doğru! Ördekler su bitkileri ve tohumlarla beslenir; bitkilerdeki enerjiyi tüketicilere aktaran birincil tüketicilerdir.",
   "Correct! Ducks eat water plants and seeds; they are primary consumers that pass plant energy on to consumers.",
   "Richtig! Enten fressen Wasserpflanzen und Samen; sie sind Erstkonsumenten, die die Energie der Pflanzen weitergeben."),
  ("Hatalı yerleştirme. Ördekler bu ekosistemde bitkilerle beslenen birincil tüketicilerdir; kendi besinlerini üretemezler.",
   "Wrong spot. In this ecosystem ducks are primary consumers that eat plants; they can't make their own food.",
   "Falscher Platz. Enten sind hier Erstkonsumenten, die Pflanzen fressen; sie können keine eigene Nahrung herstellen.")),
 ("Yosun","Moss","Moos",
  ("Suyun altında ya da nemli yerlerde yayılırım. Klorofilim sayesinde güneş enerjisini besine dönüştürürüm.",
   "I spread under water or in damp places. Thanks to my chlorophyll, I turn sunlight into food.",
   "Ich breite mich unter Wasser oder an feuchten Orten aus. Dank meines Chlorophylls verwandle ich Sonnenlicht in Nahrung."),
  ("Mükemmel! Yosunlar sulak ekosistemlerin temel üreticileridir ve besin zincirinin başlangıç noktasıdır.",
   "Excellent! Mosses are basic producers in wet ecosystems and the starting point of the food chain.",
   "Ausgezeichnet! Moose sind wichtige Produzenten in feuchten Ökosystemen und der Anfang der Nahrungskette."),
  ("Yanlış yerleştirme. Yosunlar tüketici değildir; fotosentez yaparak sistemin enerji ihtiyacına destek olurlar.",
   "Wrong spot. Mosses aren't consumers; they support the ecosystem's energy needs through photosynthesis.",
   "Falscher Platz. Moose sind keine Konsumenten; sie liefern durch Fotosynthese Energie für das Ökosystem.")),
 ("Timsah","Crocodile","Krokodil",
  ("Bataklığın en güçlü avcılarından biriyim. Güçlü çenemle balık, kuş ve memeliler gibi pek çok canlıyı avlarım.",
   "I'm one of the strongest hunters in the swamp. With my powerful jaws I hunt many animals such as fish, birds and mammals.",
   "Ich bin einer der stärksten Jäger im Sumpf. Mit meinen kräftigen Kiefern jage ich viele Tiere wie Fische, Vögel und Säugetiere."),
  ("Tebrikler! Timsahın doğal bir düşmanı yoktur; piramidin en tepesinde yer alan güçlü bir avcıdır.",
   "Well done! The crocodile has no natural enemy; it's a powerful hunter at the very top of the pyramid.",
   "Super! Das Krokodil hat keinen natürlichen Feind; es ist ein starker Jäger ganz oben auf der Pyramide."),
  ("Hatalı seçim. Timsah otçul ya da üretici değildir; piramidin zirvesindeki son tüketicidir.",
   "Not quite. The crocodile isn't a plant-eater or a producer; it's the top consumer at the peak of the pyramid.",
   "Leider falsch. Das Krokodil ist weder Pflanzenfresser noch Produzent; es ist der Endkonsument an der Spitze der Pyramide.")),
 ("Yılan","Snake","Schlange",
  ("Sessizce hareket ederek avımı takip ederim. Küçük kemirgenler, kuşlar ve kurbağalarla beslenen etçil bir canlıyım.",
   "I move silently and follow my prey. I'm a meat-eater that feeds on small rodents, birds and frogs.",
   "Ich bewege mich lautlos und verfolge meine Beute. Ich bin ein Fleischfresser und fresse kleine Nagetiere, Vögel und Frösche."),
  ("Harika! Yılanlar küçük memeliler ve kurbağalarla beslenerek enerjiyi üst basamaklara taşıyan etçillerdir.",
   "Great! Snakes are meat-eaters that feed on small mammals and frogs and carry energy to the higher levels.",
   "Toll! Schlangen sind Fleischfresser, die kleine Säugetiere und Frösche fressen und Energie nach oben weitergeben."),
  ("Maalesef yanlış. Yılanlar bitki yemez; avcı oldukları için piramidin daha üst basamaklarında bulunurlar.",
   "Sorry, that's wrong. Snakes don't eat plants; as hunters they belong on the higher levels of the pyramid.",
   "Leider falsch. Schlangen fressen keine Pflanzen; als Jäger gehören sie auf die höheren Stufen der Pyramide.")),
 ("Yusufçuk","Dragonfly","Libelle",
  ("Havada çok çevik uçarım. Uçan sinekleri ve diğer küçük böcekleri yakalayarak beslenirim.",
   "I'm a very agile flyer. I feed by catching flies and other small insects in the air.",
   "Ich fliege sehr wendig. Ich ernähre mich, indem ich Fliegen und andere kleine Insekten in der Luft fange."),
  ("Doğru! Yusufçuklar küçük böcekleri avlayarak beslenen tüketicilerdir.",
   "Correct! Dragonflies are consumers that feed by hunting small insects.",
   "Richtig! Libellen sind Konsumenten, die kleine Insekten jagen."),
  ("Hatalı yerleştirme. Yusufçuklar üretici değildir; havada avladıkları böceklerle beslenen avcılardır.",
   "Wrong spot. Dragonflies aren't producers; they are hunters that eat insects they catch in the air.",
   "Falscher Platz. Libellen sind keine Produzenten; sie sind Jäger, die Insekten in der Luft fangen.")),
]
for i,(tr,en,de,info,ok,no) in enumerate(C5):
    add(f"a5.c{i}.name", tr, en, de)
    add(f"a5.c{i}.info", *info)
    add(f"a5.c{i}.ok", *ok)
    add(f"a5.c{i}.no", *no)

Q5 = {
 "a5.nb.q1": ((f"Besin piramidinin en alt basamağında, Güneş enerjisini kullanarak kendi besinini üreten {B} bulunur.",
               f"At the bottom of the food pyramid are the {B}, which use the Sun's energy to make their own food.",
               f"Auf der untersten Stufe der Nahrungspyramide stehen die {B}, die mit Sonnenenergie ihre eigene Nahrung herstellen."),
              [("üreticiler","producers","Produzenten"),("tüketiciler","consumers","Konsumenten"),("ayrıştırıcılar","decomposers","Zersetzer")], 1),
 "a5.nb.q2": ((f"Üreticilerle beslenen otçul canlılar, piramidin {B} basamağında yer alır.",
               f"Plant-eaters that feed on producers are found on the {B} level of the pyramid.",
               f"Pflanzenfresser, die sich von Produzenten ernähren, stehen auf der {B} Stufe der Pyramide."),
              [("en alt","bottom","untersten"),("en üst","top","obersten"),("ikinci","second","zweiten")], 3),
 "a5.nb.q3": ((f"Ayrıştırıcılar, besin piramidinin {B} basamağındaki canlıların ölü kalıntılarını ayrıştırır.",
               f"Decomposers break down the dead remains of living things on {B} level of the food pyramid.",
               f"Zersetzer bauen die toten Reste der Lebewesen auf {B} Stufe der Nahrungspyramide ab."),
              [("her","every","jeder"),("yalnızca en alt","only the bottom","nur der untersten"),("yalnızca dördüncü","only the fourth","nur der vierten")], 1),
 "a5.nb.q4": ((f"Doğada başka hayvanlar tarafından avlanmayan yırtıcılar, piramidin {B} basamağında yer alır.",
               f"Predators that are not hunted by other animals are found on the {B} level of the pyramid.",
               f"Raubtiere, die von keinem anderen Tier gejagt werden, stehen auf der {B} Stufe der Pyramide."),
              [("en alt","bottom","untersten"),("en üst","top","obersten"),("üçüncü","third","dritten")], 2),
}
for q,(text,opts,correct) in Q5.items():
    add(q, *text)
    for i,o in enumerate(opts): add(f"{q}.o{i+1}", *o)

# ======================= 6. ETKİNLİK: KUTUP / NÜFUS + OYUN SONU =======================
add("common.back", "Geri", "Back", "Zurück")
add("a6.start", "Şimdi kutup biyomuna gitmeliyiz. Buradaki nüfus ölçer makinesi bozulmuş. Haydi, makineyi tamir edelim ve basamaklardaki canlı nüfusunu doğru ölçerek kutup ekosistemini koruyalım!",
    "Now we must go to the polar biome. The population meter there is broken. Let's fix it, measure the populations on each level correctly and protect the polar ecosystem!",
    "Jetzt müssen wir ins Polarbiom. Das Populationsmessgerät dort ist kaputt. Lass es uns reparieren, die Populationen auf jeder Stufe richtig messen und das Polar-Ökosystem schützen!")
for i,v in enumerate([
 ("Burası kutup biyomu. Burada büyük bir nüfus krizi var.", "This is the polar biome. There's a big population crisis here.", "Das ist das Polarbiom. Hier gibt es eine große Populationskrise."),
 ("Buradaki hayvanlara yardım etmek için nüfus ölçer makinesini tamir etmeliyiz.", "To help the animals here, we need to fix the population meter.", "Um den Tieren hier zu helfen, müssen wir das Populationsmessgerät reparieren."),
 ("İşte besin piramidimiz ve nüfus ölçer makinemiz burada.", "Here are our food pyramid and our population meter.", "Hier sind unsere Nahrungspyramide und unser Populationsmessgerät."),
 ("Nüfus ölçer makinesi, besin piramidindeki canlıların sayısını yanlış gösteriyor.", "The population meter shows the wrong numbers for the living things in the food pyramid.", "Das Populationsmessgerät zeigt falsche Zahlen für die Lebewesen in der Nahrungspyramide."),
 ("Nüfus sorununu çözmek için sayıları doğru basamağa taşımamız gerekiyor.", "To solve the population problem, we need to move the numbers to the right level.", "Um das Populationsproblem zu lösen, müssen wir die Zahlen auf die richtige Stufe bringen."),
 ("Bir basamak ne kadar genişse, oradaki canlıların nüfusu da o kadar fazladır.", "The wider a level is, the larger the population of the living things on it.", "Je breiter eine Stufe ist, desto größer ist die Population der Lebewesen darauf."),
 ("Sağ üstteki nüfus ölçer makinesine tıkla, sonra sayıları piramidin solundaki yuvalara sürükle.", "Click the population meter in the top right, then drag the numbers to the slots on the left of the pyramid.", "Klicke oben rechts auf das Populationsmessgerät und zieh dann die Zahlen in die Felder links neben der Pyramide."),
]): add(f"a6.d.{i}", *v)
add("a6.speech2", "Nüfus ölçer makinesindeki hatayı düzelttik. Şimdi gözlemlerimizi not alabiliriz.",
    "We fixed the population meter. Now we can write down our observations.",
    "Wir haben das Populationsmessgerät repariert. Jetzt können wir unsere Beobachtungen notieren.")
add("a6.end", "Bu görevi de başarıyla tamamladık. Artık bir nüfus planlama uzmanıyız!",
    "We completed this mission too. Now we're population planning experts!",
    "Auch diese Mission haben wir geschafft. Jetzt sind wir Experten für Populationsplanung!")
add("a6.nb.title", "Piramitte Nüfus", "Population in the Pyramid", "Population in der Pyramide")
Q6 = {
 "a6.nb.q1": ((f"Piramidin alt basamağından üst basamağına doğru çıkıldıkça canlıların birey sayısı {B}.",
               f"Going up from the bottom of the pyramid to the top, the number of individuals {B}.",
               f"Von der untersten zur obersten Stufe der Pyramide {B} die Zahl der Individuen."),
              [("artar","increases","steigt"),("azalır","decreases","sinkt"),("değişmez","stays the same","bleibt gleich")], 2),
 "a6.nb.q2": ((f"Piramidin alt basamağından üst basamağına doğru çıkıldıkça canlıların vücut büyüklüğü genellikle {B}.",
               f"Going up from the bottom of the pyramid to the top, the body size of living things usually {B}.",
               f"Von der untersten zur obersten Stufe der Pyramide {B} die Körpergröße der Lebewesen meistens."),
              [("artar","increases","steigt"),("azalır","decreases","sinkt"),("değişmez","stays the same","bleibt gleich")], 1),
}
for q,(text,opts,correct) in Q6.items():
    add(q, *text)
    for i,o in enumerate(opts): add(f"{q}.o{i+1}", *o)

for i,v in enumerate([
 ("İnanılmaz bir iş çıkardın! Tüm biyomlardaki zorlu görevleri tek tek başarıyla tamamladın.",
  "You did an amazing job! You completed every tough mission in all the biomes.",
  "Du hast Unglaubliches geleistet! Du hast alle schwierigen Missionen in allen Biomen geschafft."),
 ("Ormanlardan savanlara, derin denizlerden dondurucu kutuplara kadar her yerde dengenin korunmasını sağladın.",
  "From forests to savannas, from deep seas to the freezing poles, you kept nature in balance everywhere.",
  "Von Wäldern bis zur Savanne, von der Tiefsee bis zu den eisigen Polen hast du überall das Gleichgewicht bewahrt."),
 ("Enerji krizlerini çözdün, biyolojik birikimle savaştın ve bozulan besin piramitlerini tek tek onardın.",
  "You solved energy crises, fought bioaccumulation and repaired broken food pyramids one by one.",
  "Du hast Energiekrisen gelöst, gegen Bioakkumulation gekämpft und kaputte Nahrungspyramiden repariert."),
 ("Artık sadece bir gözlemci değil, gezegenimizin gerçek bir Doğa Kahramanı oldun!",
  "You're no longer just an observer – you've become a true Nature Hero of our planet!",
  "Du bist nicht mehr nur Beobachter – du bist ein echter Naturheld unseres Planeten!"),
 ("Dünya senin sayende daha güvenli ve dengeli bir yer. Bu büyük macerada gösterdiğin çaba için teşekkürler, {isim}!",
  "Thanks to you, the world is a safer and more balanced place. Thank you for all your effort on this great adventure, {isim}!",
  "Dank dir ist die Welt sicherer und ausgeglichener. Danke für deinen Einsatz bei diesem großen Abenteuer, {isim}!"),
]): add(f"end.d.{i}", *v)
