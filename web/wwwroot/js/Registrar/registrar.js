(function () {
    const btnAbrir = document.getElementById('btn-abrir-confirmacion');
    const btnConfirmar = document.getElementById('btn-confirmar-registro');
    const form = btnAbrir?.closest('form');

    if (btnAbrir && btnConfirmar && form) {
        btnAbrir.addEventListener('click', () => {
            if (!form.checkValidity()) {
                form.reportValidity();
                return;
            }
            const modal = new bootstrap.Modal(document.getElementById('confirmacionModal'));
            modal.show();
        });

        btnConfirmar.addEventListener('click', () => {
            form.submit();
        });
    }
})();

(function () {
    const pwd = document.getElementById('Password');
    const confirmPwd = document.getElementById('ConfirmPassword');
    const matchHint = document.getElementById('password-match-hint');
    if (pwd && confirmPwd && matchHint) {
        const update = () => {
            if (!pwd.value || !confirmPwd.value) {
                matchHint.style.display = 'none';
                return;
            }
            matchHint.style.display = '';
            if (pwd.value === confirmPwd.value) {
                matchHint.textContent = 'Las contraseñas coinciden';
                matchHint.classList.add('text-success');
                matchHint.classList.remove('text-danger');
            } else {
                matchHint.textContent = 'Las contraseñas no coinciden';
                matchHint.classList.add('text-danger');
                matchHint.classList.remove('text-success');
            }
        };
        pwd.addEventListener('input', update);
        confirmPwd.addEventListener('input', update);
    }

    const countrySel = document.getElementById('CountryId');
    const citySel = document.getElementById('CityId');
    if (!countrySel || !citySel) return;

    const endpoint = citySel.dataset.citiesUrl;
    const placeholderInitial = citySel.dataset.placeholderInitial;
    const placeholderSelect = citySel.dataset.placeholderSelect;
    const placeholderLoading = citySel.dataset.placeholderLoading;
    const placeholderError = citySel.dataset.placeholderError;

    function setOptions(html, disabled) {
        citySel.innerHTML = html;
        citySel.disabled = disabled;
    }

    async function loadCities(countryId) {
        if (!countryId) {
            setOptions(`<option value="">${placeholderInitial}</option>`, true);
            return;
        }
        setOptions(`<option value="">${placeholderLoading}</option>`, true);
        try {
            const res = await fetch(`${endpoint}?countryId=${encodeURIComponent(countryId)}`);
            const cities = await res.json();
            const options = [`<option value="">${placeholderSelect}</option>`]
                .concat(cities.map(c => `<option value="${c.city_id}">${c.name}</option>`))
                .join('');
            setOptions(options, false);
        } catch (e) {
            setOptions(`<option value="">${placeholderError}</option>`, true);
        }
    }

    countrySel.addEventListener('change', () => loadCities(countrySel.value));
    if (countrySel.value) loadCities(countrySel.value);
})();
