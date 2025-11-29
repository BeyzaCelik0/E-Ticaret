// Ürünleri listeleme fonksiyonu
function loadProducts() {
    fetch('/api/products')  // API'den ürünleri alıyoruz
        .then(response => response.json())
        .then(data => {
            const productContainer = document.getElementById('productContainer');
            productContainer.innerHTML = '';  // Önceki ürünleri temizle

            data.forEach(product => {
                const productCard = document.createElement('div');
                productCard.classList.add('col-md-4');
                productCard.classList.add('product-card');
                productCard.innerHTML = `
                    <div class="card">
                        <img src="${product.productImageUrl}" alt="${product.productName}" class="product-img" />    /*class="img-fluid"*/
                        <div class="card-body">
                            <h5>${product.productName}</h5>
                            <p>Fiyat: ${product.price}₺</p>
                            <a href="javascript:void(0);" class="btn btn-warning" onclick="addToCart(${product.productId}, '${product.productName}', ${product.price})">
                                Sepete Ekle
                            </a>
                        </div>
                    </div>
                `;
                productContainer.appendChild(productCard);
            });
            const productImages = document.querySelectorAll('.product-img');
            productImages.forEach(image => {
                image.style.width = '100px';  // Görsellerin genişliğini 100px olarak ayarla
                image.style.height = 'auto';  // Oranı koruyarak yüksekliği otomatik yap
            });


        })
        .catch(error => console.error('Hata:', error));
}
