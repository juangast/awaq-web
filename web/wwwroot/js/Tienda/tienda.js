async function loadSkins() {
    const grid = document.getElementById('tienda-grid');
    const response = await fetch('/Tienda/GetSkins');
    const skins = await response.json();

    grid.innerHTML = skins.map(skin => {
        let btnText = 'Disponible';
        let btnClass = 'tienda-item-btn';
        if (skin.equipped) {
            btnText = 'Equipado';
            btnClass += ' equipped';
        } else if (skin.owned) {
            btnText = 'Comprado';
            btnClass += ' owned';
        }

        return `
            <div class="tienda-item" data-skin-id="${skin.skin_id}">
                <div class="tienda-item-img">
                    <img src="/img/tienda/${skin.image_url}" alt="${skin.name}" />
                </div>
                <h3 class="tienda-item-name">${skin.name}</h3>
                <div class="tienda-item-price">
                    <span class="coin-icon">S</span>
                    <span>${skin.price}</span>
                </div>
                <button class="${btnClass}">${btnText}</button>
            </div>
        `;
    }).join('');
}

loadSkins();
