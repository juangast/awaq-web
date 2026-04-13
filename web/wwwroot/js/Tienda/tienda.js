let currentCoins = 0;
const skinsById = {};
let purchaseToastTimer;
let errorToastTimer;
let equipToastTimer;

async function loadSkins() {
    const grid = document.getElementById('tienda-grid');
    const response = await fetch('/Tienda/GetSkins');
    const skins = await response.json();

    for (const key in skinsById) delete skinsById[key];
    skins.forEach(skin => { skinsById[skin.skin_id] = skin; });

    grid.innerHTML = skins.map(skin => `
        <div class="tienda-item" data-skin-id="${skin.skin_id}">
            <div class="tienda-item-img">
                <img src="/img/tienda/${skin.image_url}" alt="${skin.name}" />
            </div>
            <h3 class="tienda-item-name">${skin.name}</h3>
            <div class="tienda-item-price">
                <span class="coin-icon">S</span>
                <span>${skin.price}</span>
            </div>
            <button class="tienda-item-btn"></button>
        </div>
    `).join('');

    refreshAffordability();
}

function applyButtonState(button, skin) {
    const fresh = button.cloneNode(false);
    fresh.className = 'tienda-item-btn';
    fresh.innerHTML = '';
    button.parentNode.replaceChild(fresh, button);

    const skinId = skin.skin_id;

    if (skin.equipped) {
        fresh.classList.add('equipped');
        fresh.textContent = 'Equipado';
    } else if (skin.owned) {
        fresh.classList.add('owned');
        fresh.textContent = 'Comprado';
        fresh.addEventListener('click', () => equipSkin(skinId));
    } else if (skin.price > currentCoins) {
        fresh.classList.add('locked');
        fresh.innerHTML = '<span class="lock-icon">🔒</span>No te alcanza';
    } else {
        fresh.textContent = 'Comprar';
        fresh.addEventListener('click', () => buySkin(skinId));
    }

    return fresh;
}

function refreshAffordability() {
    document.querySelectorAll('.tienda-item').forEach(item => {
        const skinId = parseInt(item.dataset.skinId, 10);
        const skin = skinsById[skinId];
        if (!skin) return;
        const button = item.querySelector('.tienda-item-btn');
        applyButtonState(button, skin);
    });
}

async function loadCoins() {
    const response = await fetch('/Tienda/GetCoins');
    const data = await response.json();
    currentCoins = data.coins;
    document.getElementById('coins-amount').textContent = data.coins;
    refreshAffordability();
}

async function buySkin(skinId) {
    const response = await fetch('/Tienda/BuySkin', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ skin_id: skinId })
    });

    const data = await response.json();

    if (!response.ok) {
        showErrorToast(data.error || 'No se pudo comprar el skin');
        return;
    }

    currentCoins = data.coins;
    document.getElementById('coins-amount').textContent = data.coins;
    if (skinsById[skinId]) skinsById[skinId].owned = 1;
    refreshAffordability();
    showPurchaseToast();
}

function showPurchaseToast() {
    const toast = document.getElementById('tienda-toast');
    if (!toast) return;
    toast.classList.add('show');
    clearTimeout(purchaseToastTimer);
    purchaseToastTimer = setTimeout(() => toast.classList.remove('show'), 2000);
}

function showErrorToast(message) {
    const toast = document.getElementById('tienda-error-toast');
    if (!toast) return;
    document.getElementById('tienda-error-msg').textContent = message;
    toast.classList.add('show');
    clearTimeout(errorToastTimer);
    errorToastTimer = setTimeout(() => toast.classList.remove('show'), 2500);
}

async function equipSkin(skinId) {
    const response = await fetch('/Tienda/EquipSkin', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ skin_id: skinId })
    });

    if (!response.ok) {
        alert('No se pudo equipar el skin');
        return;
    }

    Object.values(skinsById).forEach(skin => {
        if (skin.equipped) skin.equipped = 0;
    });
    if (skinsById[skinId]) skinsById[skinId].equipped = 1;
    refreshAffordability();
    showEquipToast();
}

function showEquipToast() {
    const toast = document.getElementById('tienda-equip-toast');
    if (!toast) return;
    toast.classList.add('show');
    clearTimeout(equipToastTimer);
    equipToastTimer = setTimeout(() => toast.classList.remove('show'), 2000);
}

async function init() {
    await loadCoins();
    await loadSkins();
}

init();
