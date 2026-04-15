(function () {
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
