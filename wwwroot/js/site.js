// TechShop - Site-wide JavaScript

// Get the antiforgery token (from any form on the page)
function getAntiForgeryToken() {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    return tokenInput ? tokenInput.value : '';
}

// Add to cart (AJAX) - used in product details and product grid
async function addToCart(productId) {
    const qtyInput = document.getElementById('quantity');
    const quantity = qtyInput ? parseInt(qtyInput.value) || 1 : 1;

    const formData = new FormData();
    formData.append('productId', productId);
    formData.append('quantity', quantity);

    const token = getAntiForgeryToken();
    if (token) formData.append('__RequestVerificationToken', token);

    try {
        const response = await fetch('/Cart/Add', {
            method: 'POST',
            body: formData
        });

        // If user not logged in, redirect to login
        if (response.redirected || response.status === 401) {
            window.location.href = '/Identity/Account/Login';
            return;
        }

        const data = await response.json();
        if (data.success) {
            // Update cart count badge
            const badge = document.getElementById('cart-count');
            if (badge) badge.textContent = data.count;

            // Show toast / alert
            showToast(data.message || 'Added to cart!', 'success');
        } else {
            showToast(data.message || 'Could not add to cart.', 'danger');
        }
    } catch (err) {
        console.error(err);
        showToast('Network error. Please try again.', 'danger');
    }
}

// Simple toast notification
function showToast(message, type = 'success') {
    const container = getOrCreateToastContainer();

    const toastEl = document.createElement('div');
    toastEl.className = `toast align-items-center text-white bg-${type} border-0`;
    toastEl.setAttribute('role', 'alert');
    toastEl.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">
                <i class="fas fa-${type === 'success' ? 'check-circle' : 'exclamation-triangle'}"></i>
                ${message}
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>`;

    container.appendChild(toastEl);
    const toast = new bootstrap.Toast(toastEl, { delay: 3000 });
    toast.show();
    toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());
}

function getOrCreateToastContainer() {
    let c = document.getElementById('toastContainer');
    if (!c) {
        c = document.createElement('div');
        c.id = 'toastContainer';
        c.className = 'toast-container position-fixed top-0 end-0 p-3';
        c.style.zIndex = '11000';
        document.body.appendChild(c);
    }
    return c;
}

// Auto-dismiss server-side alerts after 5s
document.addEventListener('DOMContentLoaded', function() {
    setTimeout(() => {
        document.querySelectorAll('.alert-dismissible').forEach(el => {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(el);
            bsAlert.close();
        });
    }, 5000);
});
