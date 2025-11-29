function addToCart(productId, productName, price) {
    var Product = { Id: productId }
    const item = {
        ProductId: productId,
        ProductName: productName,
        Price: price,
        Quantity: 1,
        Product: Product,
        User: null
    };

    fetch('/api/cart/add', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': 'Bearer ' + localStorage.getItem('authToken'),
        },
        body: JSON.stringify(item)
    })
        .then(response => response.json())
        .then(data => {
            alert(data.message);
        })
        .catch(error => console.error('Hata:', error));
}

function addProduct(productId) {
    const subCategoryValue = document.getElementById('subCategoryId').value;
    const productData = {
        Name: document.getElementById('productName').value,
        Description: document.getElementById('productDescription').value,
        Stock: document.getElementById('productStock').value,
        Price: document.getElementById('productPrice').value,
        ImageUrl: document.getElementById('productImageUrl').value,
        CategoryId: document.getElementById('categoryId').value,
        // SubCategoryId: document.getElementById('subCategoryId').value
        SubCategoryId: subCategoryValue === "" ? null : subCategoryValue
    };

    // POST isteği ile backend'e veri gönderiyoruz
    fetch(`/api/Product`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': 'Bearer ' + localStorage.getItem('authToken'),
        },
        body: JSON.stringify(productData)
    })
        //.then(response => response.json())    //data => response.json()'u , .then(response => response.json())
        //.then(data => {
        //    if (data) {                   //response.ok tu dataya çevirdim
        //        alert('Ürün Başarıyla Eklendi!');
        //    } else {
        //        alert('Ürün eklenemedi, lütfen tekrar deneyin.');
        //    }
        //})
        .then(response => {
            if (response.ok) {
                alert('Ürün Başarıyla Eklendi!');
            } else {
                response.json().then(data => {
                    alert('Ürün eklenemedi, lütfen tekrar deneyin.');
                    console.error('Hata:', data);
                });
            }
        })
        .catch(error => {
            console.error('Hata:', error);
            alert('Bir hata oluştu!');
        });
}

document.addEventListener('DOMContentLoaded', function () {
    const form = document.getElementById('manageProductForm');
    if (form) {
        form.addEventListener('submit', function (e) {
            e.preventDefault();
            //const productId = window.location.pathname.split("/").pop();
            addProduct();
        });
    } else {
        console.error('manageProductForm bulunamadı!');
    }
});

