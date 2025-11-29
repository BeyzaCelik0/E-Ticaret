function updateUIBasedOnLoginStatus() {
    let isLoggedIn = localStorage.getItem('isLoggedIn'); 

    if (isLoggedIn === 'true') {
        // Show account-related buttons (Hesabım, Sepetim,Çıkış yap)
        document.querySelectorAll('.account-related').forEach(button => {
            button.classList.remove('d-none');
        });

        // Hide login and register buttons
        document.querySelectorAll('.login-register').forEach(button => {
            button.classList.add('d-none');
        });
    } else {
        // Ensure login/register buttons are visible
        document.querySelectorAll('.login-register').forEach(button => {
            button.classList.remove('d-none');
        });

        // Hide account/cart buttons by default
        document.querySelectorAll('.account-related').forEach(button => {
            button.classList.add('d-none');
        });
    }
}


// Login Form Handling
document.getElementById('loginForm')?.addEventListener('submit', async function (e) {
    e.preventDefault();

    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;

    // Send login request to the backend API
    const response = await fetch('/api/user/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ UserName: username, Password: password }),
        credentials: 'include' // This line is critical!
    });

    const data = await response.json();
    if (data.token) {
        localStorage.setItem('isLoggedIn', 'true');
        localStorage.setItem('authToken', data.token);
        localStorage.setItem('userRole', data.role); // Rolü sakla

        window.location.href = "/Home/Index";
    } else {
        if (data.errors) {
            let errorMessages = '';

            for (const [field, messages] of Object.entries(data.errors)) {
                messages.forEach(message => {
                    errorMessages += `${field}: ${message}\n`;
                });
            }
            alert("Hatalı girişler:\n" + errorMessages);
        } else {
            alert('Giriş başarısız! Lütfen tekrar deneyin.');
        }
    
    }
});

// Register Form Handling
document.getElementById('registerForm')?.addEventListener('submit', async function (e) {
    e.preventDefault();

    const firstName = document.getElementById('firstName').value;
    const lastName = document.getElementById('lastName').value;
    const email = document.getElementById('email').value;
    const userName = document.getElementById('userName').value;
    const password = document.getElementById('registerPassword').value;

    const response = await fetch('/api/User/register', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            FirstName: firstName,
            LastName: lastName,
            Email: email,
            UserName: userName,
            Password: password
        })
    });

    const data = await response.json();

    if (response.ok) {
        alert("Kayıt işlemi başarılı! Lütfen giriş yapın.");
        /*window.location.href = "login.html";*/
        window.location.href = "/User/Login";
    } else {
        // If validation errors are present in the response
        if (data.errors) {
            let errorMessages = '';

            // Loop through the 'errors' object to extract messages for each field
            for (const [field, messages] of Object.entries(data.errors)) {
                messages.forEach(message => {
                    errorMessages += `${field}: ${message}\n`;
                });
            }
            alert("Hatalı girişler:\n" + errorMessages);
        } else {
            alert('Kayıt başarısız! Lütfen tekrar deneyin.');
        }
    }
});

// Simple Log Out Handling
document.getElementById('logoutButton')?.addEventListener('click', function () {

    localStorage.removeItem('isLoggedIn');
    localStorage.removeItem('authToken'); 

    /*window.location.href = "index.html";*/
    window.location.href = "/Home/Index";
});


// Call the UI update function when the page loads to show or hide buttons based on login state
updateUIBasedOnLoginStatus();
