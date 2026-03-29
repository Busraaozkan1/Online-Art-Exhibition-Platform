/* =================================================================
   ART MUSEUM APP.JS
   (Index.cshtml ve site.css ile uyumludur)
   ================================================================= */

/* Veri kümesi (20+ eser) */
const artworks = [
    {id:1,title:"Yıldızlı Gece (Starry Night Over the Rhône)",artist:"Vincent van Gogh",year:"1888",
     img:"b.jpeg",
     source:"https://en.wikipedia.org/wiki/The_Starry_Night_over_the_Rh%C3%B4ne",desc:"Van Gogh'un gece manzaralarını içeren ikonik eserlerinden biri.",meta:"Koleksiyon: Post-empresyonizm | Ölçü: 72×92 cm"},
    {id:2,title:"Nilüferler (Water Lilies)",artist:"Claude Monet",year:"ca.1916",
     img:"f.jpeg",
     source:"https://en.wikipedia.org/wiki/Water_Lilies_(Monet_series)",desc:"Monet'in bahçe nilüferlerini ve ışığın su üzerindeki oyununu betimlediği seriden.",meta:"Koleksiyon: Empresyonizm | Lokasyon: Paris"},
    {id:3,title:"Mona Lisa ",artist:"Leonardo da Vinci",year:"c.1503–1506",
     img:"d.jpeg",
     source:"https://en.wikipedia.org/wiki/Mona_Lisa",desc:"Rönesans'ın ikonik portresi; gizemli ifadesiyle ünlüdür.",meta:"Koleksiyon: Rönesans"},
    {id:4,title:"Ağlayan Kadın (Weeping Woman)",artist:"Pablo Picasso",year:"1937",
     img:"h.jpeg",
     source:"https://en.wikipedia.org/wiki/Weeping_Woman",desc:"Picasso'nun dönemsel ifadesel tarzını gösteren eser.",meta:"Koleksiyon: Modern Sanat"},
    {id:5,title:"Frida Kahlo Portre",artist:"Frida Kahlo",year:"1939",
     img:"e.jpeg",
     source:"https://en.wikipedia.org/wiki/Frida_Kahlo",desc:"Kahlo'nun kendine dair güçlü ve sembolik portrelerinden biri.",meta:"Koleksiyon: 20. yy"},
    {id:6,title:"İstanbul Modern ",artist:"Çağdaş Türk Sanatçısı",year:"2020",
     img:"c.jpeg",
     source:"https://www.istanbulmodern.org",desc:"Çağdaş Türk sanatından örnek bir eser görseli.",meta:"Koleksiyon: Çağdaş Türk Sanatı"},
    {id:7,title:"Gecenin Ritmi",artist:"Günümüz Türk Sanatçısı",year:"2021",
     img:"a.jpeg",
     source:"https://www.sakipzademuzesi.org",desc:"Çağdaş yerel üretimi göstermek için seçilmiş örnek.",meta:"Koleksiyon: Yerel"},
    {id:8,title:"Portre — Klasik",artist:"Unknown",year:"19.yy",
     img:"aa.jpeg",
     source:"#",desc:"Müze koleksiyonlarında bulunan klasik dönem portresi.",meta:"Koleksiyon: Klasikler"},
    {id:10,title:"Soyut Kompozisyon",artist:"Modernist",year:"1955",
     img:"ab.jpeg",
     source:"#",desc:"Soyut ifade arayan modern bir çalışma.",meta:"Koleksiyon: Soyut"},
    {id:11,title:"İzlenimler",artist:"Claude Monet",year:"1899",
     img:"g.jpeg",
     source:"https://en.wikipedia.org/wiki/Claude_Monet",desc:"Monet serisinden başka bir nilüfer çalışma görseli.",meta:"Koleksiyon: Empresyonizm"},
    {id:12,title:"Renk Denemesi",artist:"Çağdaş",year:"2018",
     img:"ac.jpeg",
     source:"#",desc:"Çağdaş sanat sergilerinden örnek.",meta:"Koleksiyon: Çağdaş"},
    {id:13,title:"Kadın Figürü",artist:"Günümüz Sanatçısı",year:"2016",
     img:"bb.jpeg",
     source:"#",desc:"Figüratif çalışmalardan bir örnek.",meta:"Koleksiyon: Figüratif"},
    {id:14,title:"Sokak Sanatı",artist:"Street Artist",year:"2019",
     img:"as.jpg",
     source:"#",desc:"Kamusal alanda yapılmış etkileyici bir sokak sanatı örneği.",meta:"Koleksiyon: Kamusal Sanat"},
    {id:15,title:"Klasik Eskiz",artist:"Leonardo atölye",year:"1505",
     img:"ff.jpeg",
     source:"#",desc:"Atölye çalışmalarından bir eskiz örneği.",meta:"Koleksiyon: Eskizler"},
    {id:17,title:"Minyatür Çalışma",artist:"Osmanlı Ustası",year:"18.yy",
     img:"ad.jpeg",
     source:"#",desc:"Klasik minyatur geleneğinden bir örnek.",meta:"Koleksiyon: Minyatür"},
];

/* DOM refs */
const cardsRow = document.getElementById("cardsRow");
const searchInput = document.getElementById("searchInput");
const filterArtist = document.getElementById("filterArtist");
const loadMoreBtn = document.getElementById("loadMoreBtn");
const loadAllBtn = document.getElementById("loadAllBtn");
const resetBtn = document.getElementById("resetBtn");
const artistsAccordion = document.getElementById("artistsAccordion");
const exhibitionTable = document.getElementById("exhibitionTable");
let visibleCount = 8;

/* Populate artist filter options */
function renderArtistOptions(){
    const artists = Array.from(new Set(artworks.map(a=>a.artist))).sort();
    artists.forEach(a=>{
        const opt = document.createElement("option");
        opt.value = a;
        opt.textContent = a;
        filterArtist.appendChild(opt);
    });
}

/**
 * Kartları, filtreye ve görünür sayısına göre çizer.
 * KRİTİK DÜZELTME: Bootstrap 'col' sınıfları kaldırıldı, sadece Grid yapısına güveniliyor.
 */
function renderCards(filterText="", artistFilter=""){
    cardsRow.innerHTML = "";
    const q = filterText.trim().toLowerCase();
    const filtered = artworks.filter(a=>{
        const matchesQ = !q || a.title.toLowerCase().includes(q) || a.artist.toLowerCase().includes(q);
        const matchesArtist = !artistFilter || a.artist === artistFilter;
        return matchesQ && matchesArtist;
    });
    const slice = filtered.slice(0, visibleCount);
    
    slice.forEach(a=>{
        // Grid yapısı kullanıldığı için ekstra 'col' div'ine gerek yoktur.
        const cardHTML = `
            <div class="card h-100 card-elev">
                <div class="img-wrap">
                    <img src="/images/${a.img}" class="card-img-top" alt="${a.title}" onerror="this.src='https://via.placeholder.com/600x400?text=Resim+Bulunamadi'">
                </div>
                <div class="card-body d-flex flex-column">
                    <h6 class="card-title mb-1">${a.title}</h6>
                    <p class="text-muted small mb-2">${a.artist} • ${a.year}</p>
                    <p class="card-text text-truncate mb-3">${a.desc}</p>
                    <div class="mt-auto d-flex justify-content-between align-items-center">
                        <button class="btn btn-sm btn-outline-primary" data-id="${a.id}" data-bs-toggle="modal" data-bs-target="#artModal">Detay</button>
                        <a href="${a.source || '#'}" target="_blank" class="btn btn-sm btn-link">Kaynak</a>
                    </div>
                </div>
            </div>
        `;
        cardsRow.insertAdjacentHTML('beforeend', cardHTML);
    });
    
    loadMoreBtn.style.display = (filtered.length > visibleCount) ? "inline-block" : "none";
}

/* Open modal */
function openModalById(id){
    const art = artworks.find(x=>x.id===id);
    if(!art) return;
    document.getElementById("modalTitle").textContent = art.title;
    document.getElementById("modalImg").src = `/images/${art.img}`; 
    document.getElementById("modalImg").alt = art.title;
    document.getElementById("modalArtist").textContent = "Sanatçı: " + art.artist;
    document.getElementById("modalYear").textContent = "Yıl: " + art.year;
    document.getElementById("modalDesc").textContent = art.desc;
    document.getElementById("modalMeta").textContent = art.meta || "";
    const ms = document.getElementById("modalSource");
    ms.href = art.source || "#";
}

/* Artists accordion */
function renderArtists(){
    const artists = Array.from(new Set(artworks.map(a=>a.artist))).sort();
    artists.forEach((artist, idx)=>{
        const artistWorks = artworks.filter(a=>a.artist===artist);
        const item = document.createElement("div");
        item.className = "accordion-item";
        item.innerHTML = `
            <h2 class="accordion-header" id="heading${idx}">
                <button class="accordion-button ${idx!==0?'collapsed':''}" type="button" data-bs-toggle="collapse" data-bs-target="#collapse${idx}">
                    ${artist} <small class="text-muted ms-2">(${artistWorks.length} eser)</small>
                </button>
            </h2>
            <div id="collapse${idx}" class="accordion-collapse collapse ${idx===0?'show':''}" data-bs-parent="#artistsAccordion">
                <div class="accordion-body">
                    <p class="mb-2">${artist} </p>
                    <div class="d-flex gap-2 flex-wrap">
                        ${artistWorks.slice(0,4).map(w => `<button class="btn btn-sm btn-outline-secondary" data-id="${w.id}" data-bs-toggle="modal" data-bs-target="#artModal">${w.title}</button>`).join('')}
                        <a href="#gallery" class="btn btn-sm btn-link">Tüm eserleri göster</a>
                    </div>
                </div>
            </div>
            `;
        artistsAccordion.appendChild(item);
    });
}

/* Exhibitions table data */
const exhibitions = [
    {date:"Ocak 2025", title:"Modern Türk Sanatı", curator:"Elif Demir", actions:["Bilet Al","Detay"]},
    {date:"Mart 2025", title:"Post-Empresyonist Eserler", curator:"Dr. Ahmet Yılmaz", actions:["Detay"]},
    {date:"Mayıs 2025", title:"Empresyonist Eserler", curator:"Suna Korkmaz", actions:["Detay","Katalog"]},
    {date:"Temmuz 2025", title:"Çağdaş Türk Sanatı", curator:"Küratör Team", actions:["Bilet Al","Sponsor Ol"]},
    {date:"Eylül 2025", title:"Küresel Modern Sanat", curator:"Uluslararası Küratör", actions:["Detay"]},
    {date:"Kasım 2025", title:"Kadın Sanatçılar Öne Çıkıyor", curator:"A. Kaya", actions:["Detay","Atölye Kaydı"]}
];

/**
 * Sergiler tablosunu render eder.
 * KRİTİK DÜZELTME: İşlem butonları için <div class="islem-butonlari"> eklendi.
 */
function renderExhibitions(){
    exhibitionTable.innerHTML = "";
    exhibitions.forEach(e=>{
        const tr = document.createElement("tr");
        tr.innerHTML = `
            <td>${e.date}</td>
            <td><strong>${e.title}</strong></td>
            <td>${e.curator}</td>
            <td>
                <div class="islem-butonlari">
                    ${e.actions.map(a=>`<button class="btn btn-sm btn-outline-primary">${a}</button>`).join('')}
                </div>
            </td>
        `;
        exhibitionTable.appendChild(tr);
    });
}

/* Event listeners */
document.addEventListener("click",(ev)=>{
    const btn = ev.target.closest("button[data-id]");
    if(btn){
        const id = Number(btn.getAttribute("data-id"));
        openModalById(id);
    }
});
searchInput.addEventListener("input", ()=>{ visibleCount=8; renderCards(searchInput.value, filterArtist.value); });
filterArtist.addEventListener("change", ()=>{ visibleCount=8; renderCards(searchInput.value, filterArtist.value); });
loadMoreBtn.addEventListener("click", ()=>{ visibleCount += 8; renderCards(searchInput.value, filterArtist.value); });

loadAllBtn.addEventListener("click", () => {
    searchInput.value = '';
    filterArtist.value = '';
    visibleCount = artworks.length;
    loadMoreBtn.style.display = "none";
    renderCards();
});

resetBtn.addEventListener("click", ()=>{ 
    searchInput.value=''; 
    filterArtist.value=''; 
    visibleCount=8; 
    renderCards(); 
});


/* --------------------------------------------------- */
/* <<< MOUSEOVER/MOUSEOUT EVENT'LERİ (Detay butonu animasyonu) >>> */
/* --------------------------------------------------- */

cardsRow.addEventListener("mouseover", (event) => {
    const card = event.target.closest('.card-elev');
    if (card) {
        const detailButton = card.querySelector('button[data-id]');
        if (detailButton && detailButton.textContent === 'Detay') {
            detailButton.textContent = 'Şimdi Gözat!';
            detailButton.classList.add('btn-success');
            detailButton.classList.remove('btn-outline-primary');
        }
    }
});

cardsRow.addEventListener("mouseout", (event) => {
    const card = event.target.closest('.card-elev');
    if (card) {
        const detailButton = card.querySelector('button[data-id]');
        if (detailButton && detailButton.textContent === 'Şimdi Gözat!') {
            detailButton.textContent = 'Detay';
            detailButton.classList.remove('btn-success');
            detailButton.classList.add('btn-outline-primary');
        }
    }
});

/* --------------------------------------------------- */
/* <<< GİRİŞ/ÇIKIŞ KONTROL KODLARI >>> */
/* --------------------------------------------------- */

function handleLogout(event) {
    event.preventDefault(); 
    sessionStorage.removeItem('isLoggedIn');
    alert('Güvenle çıkış yaptınız.');
    window.location.reload();
}

function checkLoginStatus() {
    const isLoggedIn = sessionStorage.getItem('isLoggedIn');
    if (isLoggedIn !== 'true') {
        return;
    }

    const loginButton = document.getElementById('loginLogoutButton');
    const loginIcon = loginButton.querySelector('i');
    const loginText = document.getElementById('loginLogoutText');

    if (loginButton && loginIcon && loginText) {
        loginText.textContent = 'Çıkış Yap';
        loginIcon.classList.remove('bi-box-arrow-in-right');
        loginIcon.classList.add('bi-box-arrow-right');
        loginButton.href = '#';
        loginButton.addEventListener('click', handleLogout);
    }
}


/* =================================================================
   INIT (UYGULAMA BAŞLANGICI)
   ================================================================= */
renderArtistOptions();
renderCards();
renderArtists();
renderExhibitions();
checkLoginStatus();