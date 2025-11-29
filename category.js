async function loadCategoriesToComboBox() {
    const response = await fetch('/api/category');
    if (!response.ok) {
        console.error("Kategori verisi alınamadı!");
        return;
    }
    const categories = await response.json();
    const select = document.getElementById('categoryId');
    select.innerHTML = ""; // Önce temizle
    categories.forEach(cat => {
        const option = document.createElement('option');
        option.value = cat.id; // API'den dönen id alanı
        option.textContent = cat.name; // API'den dönen name alanı
        select.appendChild(option);
    });
}

// Sayfa yüklendiğinde otomatik doldurmak için:
document.addEventListener('DOMContentLoaded', loadCategoriesToComboBox);


async function loadSubCategoriesToComboBox() {
    const select = document.getElementById('categoryId');

    var parentid = select.value;
    const response = await fetch('/api/category/'+parentid);
    if (!response.ok) {
        console.error("Kategori verisi alınamadı!");
        return;
    }
    const categories = await response.json();
    var select2 = document.getElementById('subCategoryId');
    select2.innerHTML = ""; // Önce temizle
    categories.forEach(cat => {
        const option = document.createElement('option');
        option.value = cat.id; // API'den dönen id alanı
        option.textContent = cat.name; // API'den dönen name alanı
        select2.appendChild(option);
    });
}

// Sayfa yüklendiğinde otomatik doldurmak için:
