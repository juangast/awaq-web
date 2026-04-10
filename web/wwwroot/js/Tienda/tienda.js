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

    grid.querySelectorAll('.tienda-item').forEach(item => {
        const button = item.querySelector('.tienda-item-btn');
        const skinId = parseInt(item.dataset.skinId, 10);

        if (button.classList.contains('equipped')) return;

        if (button.classList.contains('owned')) {
            button.addEventListener('click', () => equipSkin(skinId, button));
        } else {
            button.addEventListener('click', () => buySkin(skinId, button));
        }
    });
}

async function loadCoins() {
    const response = await fetch('/Tienda/GetCoins');
    const data = await response.json();
    document.getElementById('coins-amount').textContent = data.coins;
}

async function buySkin(skinId, button) {
    const response = await fetch('/Tienda/BuySkin', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ skin_id: skinId })
    });

    if (!response.ok) {
        alert('No se pudo comprar el skin');
        return;
    }

    const data = await response.json();
    document.getElementById('coins-amount').textContent = data.coins;
    button.classList.add('owned');
    button.textContent = 'Comprado';

    const newButton = button.cloneNode(true);
    button.parentNode.replaceChild(newButton, button);
    newButton.addEventListener('click', () => equipSkin(skinId, newButton));
}

async function equipSkin(skinId, button) {
    const response = await fetch('/Tienda/EquipSkin', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ skin_id: skinId })
    });

    if (!response.ok) {
        alert('No se pudo equipar el skin');
        return;
    }

    const grid = document.getElementById('tienda-grid');
    const currentEquipped = grid.querySelector('.tienda-item-btn.equipped');
    if (currentEquipped) {
        currentEquipped.classList.remove('equipped');
        currentEquipped.classList.add('owned');
        currentEquipped.textContent = 'Comprado';
        const prevItem = currentEquipped.closest('.tienda-item');
        const prevSkinId = parseInt(prevItem.dataset.skinId, 10);
        const newPrev = currentEquipped.cloneNode(true);
        currentEquipped.parentNode.replaceChild(newPrev, currentEquipped);
        newPrev.addEventListener('click', () => equipSkin(prevSkinId, newPrev));
    }

    button.classList.remove('owned');
    button.classList.add('equipped');
    button.textContent = 'Equipado';
    const newButton = button.cloneNode(true);
    button.parentNode.replaceChild(newButton, button);
}

loadSkins();
loadCoins();
