// Site-wide JavaScript functionality

// Initialize tooltips
var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
    return new bootstrap.Tooltip(tooltipTriggerEl)
})

// Initialize popovers
var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'))
var popoverList = popoverTriggerList.map(function (popoverTriggerEl) {
    return new bootstrap.Popover(popoverTriggerEl)
})

    // Form validation
    (function () {
        'use strict'

        // Fetch all the forms we want to apply custom Bootstrap validation styles to
        var forms = document.querySelectorAll('.needs-validation')

        // Loop over them and prevent submission
        Array.prototype.slice.call(forms)
            .forEach(function (form) {
                form.addEventListener('submit', function (event) {
                    if (!form.checkValidity()) {
                        event.preventDefault()
                        event.stopPropagation()
                    }

                    form.classList.add('was-validated')
                }, false)
            })
    })()

// Price formatting
function formatPrice(price) {
    return new Intl.NumberFormat('vi-VN', {
        style: 'currency',
        currency: 'VND'
    }).format(price);
}

// Add to cart functionality
function addToCart(productId, productName, price, quantity = 1) {
    // This will be implemented when we build the cart system
    console.log('Adding to cart:', productId, productName, price, quantity);

    // Show success message
    showToast('Thêm vào giỏ hàng thành công!', 'success');
}

// Toast notification
function showToast(message, type = 'info') {
    // Create toast element
    const toast = document.createElement('div');
    toast.className = `toast align-items-center text-white bg-${type === 'success' ? 'success' : type === 'error' ? 'danger' : 'info'} border-0`;
    toast.setAttribute('role', 'alert');
    toast.setAttribute('aria-live', 'assertive');
    toast.setAttribute('aria-atomic', 'true');

    toast.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">
                ${message}
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
        </div>
    `;

    // Add to toast container
    let toastContainer = document.getElementById('toastContainer');
    if (!toastContainer) {
        toastContainer = document.createElement('div');
        toastContainer.id = 'toastContainer';
        toastContainer.className = 'toast-container position-fixed top-0 end-0 p-3';
        document.body.appendChild(toastContainer);
    }

    toastContainer.appendChild(toast);

    // Initialize and show toast
    const bsToast = new bootstrap.Toast(toast);
    bsToast.show();

    // Remove toast after it's hidden
    toast.addEventListener('hidden.bs.toast', function () {
        toast.remove();
    });
}

// Search functionality
function performSearch(query) {
    if (query.trim().length > 0) {
        window.location.href = `/Home/SanPham?search=${encodeURIComponent(query)}`;
    }
}

// Category filter
function filterByCategory(categoryId) {
    window.location.href = `/Home/SanPham?categoryId=${categoryId}`;
}

// Mobile menu enhancement
document.addEventListener('DOMContentLoaded', function () {
    // Close mobile menu when clicking on a link
    const navLinks = document.querySelectorAll('.navbar-nav .nav-link');
    const navbarToggler = document.querySelector('.navbar-toggler');
    const navbarCollapse = document.querySelector('.navbar-collapse');

    navLinks.forEach(link => {
        link.addEventListener('click', () => {
            if (navbarCollapse.classList.contains('show')) {
                navbarToggler.click();
            }
        });
    });

    // Add loading state to buttons
    const buttons = document.querySelectorAll('button[type="submit"]');
    buttons.forEach(button => {
        button.addEventListener('click', function () {
            if (this.form && this.form.checkValidity()) {
                this.innerHTML = '<span class="loading"></span> Đang xử lý...';
                this.disabled = true;
            }
        });
    });
});

// Xử lý nút yêu thích trên các trang sản phẩm
function initializeFavoriteButtons() {
    $(".favorite-toggle").off('click').on('click', function () {
        var button = $(this);
        var productId = button.data('product-id');
        var isFavorite = button.hasClass('btn-danger');

        // Thêm hiệu ứng
        button.addClass('animate');
        setTimeout(() => button.removeClass('animate'), 500);

        $.post('/Account/ToggleFavorite', { maSP: productId }, function (response) {
            if (response.success) {
                if (isFavorite) {
                    // Đang favorite -> chuyển sang không favorite
                    button.removeClass('btn-danger').addClass('btn-outline-danger');
                    button.html('<i class="far fa-heart"></i>');
                    button.attr('title', 'Thêm vào yêu thích');
                } else {
                    // Không favorite -> chuyển sang favorite
                    button.removeClass('btn-outline-danger').addClass('btn-danger');
                    button.html('<i class="fas fa-heart"></i>');
                    button.attr('title', 'Xóa khỏi yêu thích');
                }

                // Cập nhật số lượng yêu thích trong header
                if (response.favoriteCount !== undefined) {
                    $('#favoriteCount').text(response.favoriteCount);
                }

                // Hiển thị thông báo
                showToast(response.message, 'success');
            } else {
                showToast(response.message, 'error');
            }
        }).fail(function (xhr, status, error) {
            console.error('Error:', error);
            showToast('Có lỗi xảy ra! Vui lòng thử lại.', 'error');
        });
    });
}

// Kiểm tra trạng thái yêu thích cho tất cả sản phẩm trên trang
function checkAllFavoriteStatus() {
    var productIds = [];

    // Thu thập tất cả productId
    $('.favorite-toggle').each(function () {
        var productId = $(this).data('product-id');
        if (productId) {
            productIds.push(productId);
        }
    });

    if (productIds.length === 0) return;

    // Gửi một request duy nhất để kiểm tra trạng thái
    $.post('/Account/CheckFavoriteStatus', { productIds: productIds }, function (response) {
        if (response.success) {
            $.each(response.favoriteStatus, function (productId, isFavorite) {
                var button = $(`.favorite-toggle[data-product-id="${productId}"]`);
                if (button.length > 0 && isFavorite) {
                    button.removeClass('btn-outline-danger').addClass('btn-danger');
                    button.html('<i class="fas fa-heart"></i>');
                    button.attr('title', 'Xóa khỏi yêu thích');
                }
            });
        }
    }).fail(function (xhr, status, error) {
        console.error('Error checking favorite status:', error);
    });
}

// Khởi tạo khi trang load
document.addEventListener('DOMContentLoaded', function () {
    initializeFavoriteButtons();
    checkAllFavoriteStatus();
});

// Khởi tạo lại khi có nội dung mới được load (ví dụ: qua AJAX)
$(document).on('ajaxComplete', function () {
    initializeFavoriteButtons();
    checkAllFavoriteStatus();
});