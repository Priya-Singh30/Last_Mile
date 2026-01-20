// ========== COMMON FUNCTIONS FOR ALL PAGES ==========

// ========== LOGOUT FUNCTION ==========
function logout() {
    showNotification('Logging out...', 'info');
    setTimeout(() => {
        localStorage.removeItem('userRole');
        localStorage.removeItem('userName');
        localStorage.removeItem('userId');
        window.location.href = '../pages/home.html';
    }, 500);
}

// ========== NOTIFICATION FUNCTION ==========
function showNotification(message, type = 'info') {
    // Remove existing notifications
    $('.custom-notification').remove();

    // Create notification element
    const bgColors = {
        'success': 'bg-success',
        'warning': 'bg-warning',
        'danger': 'bg-danger',
        'info': 'bg-info'
    };

    const icons = {
        'success': 'check-circle',
        'warning': 'exclamation-triangle',
        'danger': 'times-circle',
        'info': 'info-circle'
    };

    const notification = $(`
        <div class="custom-notification position-fixed top-0 start-50 translate-middle-x mt-3 ${bgColors[type]} text-white px-4 py-3 rounded-3 shadow-lg" style="z-index: 9999; min-width: 300px; text-align: center;">
            <i class="fas fa-${icons[type]} me-2"></i>
            ${message}
        </div>
    `);

    // Append to body
    $('body').append(notification);

    // Animate in
    notification.hide().slideDown(300);

    // Auto remove after 3 seconds
    setTimeout(() => {
        notification.slideUp(300, function () {
            $(this).remove();
        });
    }, 3000);
}

// ========== UTILITY FUNCTIONS ==========

// Format currency
function formatCurrency(amount) {
    return new Intl.NumberFormat('en-IN', {
        style: 'currency',
        currency: 'INR'
    }).format(amount);
}

// Format date
function formatDate(date) {
    return new Date(date).toLocaleDateString('en-IN', {
        year: 'numeric',
        month: 'short',
        day: 'numeric'
    });
}

// Validate pincode
function validatePincode(pincode) {
    return /^\d{6}$/.test(pincode);
}

// Validate email
function validateEmail(email) {
    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
}

// Validate phone
function validatePhone(phone) {
    const re = /^[6-9]\d{9}$/;
    return re.test(phone.replace(/\D/g, ''));
}

// ========== BOOTSTRAP COMPONENTS INITIALIZATION ==========
$(document).ready(function () {
    // Initialize Bootstrap tooltips
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });


    //$('#startDeliveryBtn').on('click', function () {
    //    // 1. Target the button itself
    //    // We change it to 'Out For Delivery' and disable it or change color
    //    $(this)
    //        .removeClass('btn-success')
    //        .addClass('btn-warning text-dark')
    //        .html('<i class="fas fa-truck me-2"></i>Out For Delivery')
    //        .prop('disabled', true); // Optional: prevents clicking it again

    //    // 2. Target only the badges that are currently "Pending"
    //    // In your HTML, Pending uses 'bg-secondary'
    //    $('.badge.bg-secondary').each(function () {
    //        if ($(this).text().trim() === 'Pending') {
    //            $(this)
    //                .removeClass('bg-secondary')
    //                .addClass('bg-warning text-dark')
    //                .text('Out For Delivery');
    //        }
    //    });

        // 3. Optional: Trigger notification
        if (typeof showNotification === "function") {
            showNotification('Route started. All statuses updated to Out For Delivery.', 'success');
        }
    });
   
    //$(document).ready(function () {
    //    // When the Start Delivery button is clicked
    //    $('#startDeliveryBtn').on('click', function () {
    //        let $startBtn = $(this);

    //        // 1. Update the Main Button to show active status
    //        $startBtn.removeClass('btn-success')
    //            .addClass('btn-warning text-dark')
    //            .html('<i class="fas fa-truck-moving me-2"></i>En Route')
    //            .prop('disabled', true); // Prevent re-clicking

    //        // 2. Change all "Pending" badges to "Out For Delivery"
    //        // Target specifically the grey (bg-secondary) badges
    //        $('.badge.bg-secondary').each(function () {
    //            if ($(this).text().trim() === 'Pending') {
    //                $(this).removeClass('bg-secondary')
    //                    .addClass('bg-warning text-dark')
    //                    .text('Out For Delivery');
    //            }
    //        });

    //        // 3. Reveal the Navigate and Mark Delivered buttons
    //        // Remove 'd-none' and use fadeIn for a smooth appearance
    //        $('.delivery-actions').removeClass('d-none').hide().fadeIn(500);

    //        // 4. Update UI Feedback (If showNotification exists in common.js)
    //        if (typeof showNotification === "function") {
    //            showNotification('Route started. Navigation enabled.', 'success');
    //        }
    //    });
    //});


    // Add hover effect to cards
    $(document).on('mouseenter', '.card', function () {
        $(this).addClass('shadow-xl');
    });

    $(document).on('mouseleave', '.card', function () {
        $(this).removeClass('shadow-xl');
    });

    // Smooth scroll for internal links
    $('a[href^="#"]').on('click', function (e) {
        e.preventDefault();
        const target = $(this.getAttribute('href'));
        if (target.length) {
            $('html, body').stop().animate({
                scrollTop: target.offset().top - 20
            }, 800);
        }
    });
});

// ========== KEYBOARD SHORTCUTS ==========
$(document).on('keydown', function (e) {
    // Ctrl/Cmd + K for search
    if ((e.ctrlKey || e.metaKey) && e.key === 'k') {
        e.preventDefault();
        $('input[placeholder*="Search"]').first().focus();
    }

    // Escape to close modals
    if (e.key === 'Escape') {
        $('.modal').modal('hide');
    }
});

// ========== DEBOUNCE FUNCTION ==========
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

// ========== EXPORT TO CSV ==========
function exportToCSV(tableId, filename) {
    const table = $(`#${tableId}`);
    let csv = [];

    // Get headers
    const headers = [];
    table.find('thead th').each(function () {
        headers.push($(this).text());
    });
    csv.push(headers.join(','));

    // Get rows
    table.find('tbody tr').each(function () {
        const row = [];
        $(this).find('td').each(function () {
            row.push($(this).text());
        });
        csv.push(row.join(','));
    });

    // Download
    const csvContent = csv.join('\n');
    const blob = new Blob([csvContent], { type: 'text/csv' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename || 'export.csv';
    a.click();
    window.URL.revokeObjectURL(url);
}

// ========== PRINT FUNCTION ==========
function printPage() {
    window.print();
}

// ========== SESSION MANAGEMENT ==========
function checkAuth() {
    const userRole = localStorage.getItem('userRole');
    if (!userRole) {
        window.location.href = '../pages/home.html';
    }
    return userRole;
}

function getUserInfo() {
    return {
        role: localStorage.getItem('userRole'),
        name: localStorage.getItem('userName'),
        id: localStorage.getItem('userId')
    };
}

// ========== LOADING SPINNER ==========
function showLoading() {
    const loader = $(`
        <div class="loading-overlay position-fixed top-0 start-0 w-100 h-100 d-flex align-items-center justify-content-center" style="background: rgba(0,0,0,0.5); z-index: 9999;">
            <div class="spinner-border text-light" style="width: 3rem; height: 3rem;" role="status">
                <span class="visually-hidden">Loading...</span>
            </div>
        </div>
    `);
    $('body').append(loader);
}

function hideLoading() {
    $('.loading-overlay').remove();
}

// ========== MOCK DATA GENERATORS ==========

// Generate mock tracking update
function generateTrackingUpdate() {
    const updates = [
        'Package picked up from sender',
        'Reached sorting facility',
        'Out for delivery',
        'Delivery attempted',
        'Package delivered successfully'
    ];
    return updates[Math.floor(Math.random() * updates.length)];
}

// Generate mock agent name
function generateAgentName() {
    const names = [
        'Rajesh Kumar',
        'Priya Sharma',
        'Amit Singh',
        'Sneha Patel',
        'Vikram Mehta',
        'Anita Desai'
    ];
    return names[Math.floor(Math.random() * names.length)];
}

// Generate random tracking ID
function generateTrackingId() {
    return 'TRK' + Math.random().toString(36).substr(2, 9).toUpperCase();
}

//for map in customer page
document.addEventListener("DOMContentLoaded", function () {
    // 1. Initialize the map (Bangalore coordinates)
    var map = L.map('liveMap').setView([12.9716, 77.5946], 14);

    // 2. Add the OpenStreetMap tiles
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: ' '
    }).addTo(map);

    // 3. Add the marker for Rajesh Kumar
    var deliveryMarker = L.marker([12.9716, 77.5946]).addTo(map)
        .bindPopup('<b>Rajesh Kumar</b> is moving...')
        .openPopup();

    // ========== 5-SECOND UPDATE LOGIC ==========
    // Function to simulate agent movement
    function moveAgent() {
        // Get current marker position
        let currentPos = deliveryMarker.getLatLng();

        // Simulate movement: adjust lat/lng by a very small amount
        // Using 0.0008 for a realistic "driving" speed every 5 seconds
        let newLat = currentPos.lat + (Math.random() * 0.0008);
        let newLng = currentPos.lng + (Math.random() * 0.0008);
        let newCoords = [newLat, newLng];

        // Update the Marker position
        deliveryMarker.setLatLng(newCoords);

        // Pan map smoothly to the new position
        // use panTo for a smooth sliding effect
        map.panTo(newCoords, { animate: true, duration: 1.0 });

        console.log(`5s Update: Agent is now at ${newLat.toFixed(5)}, ${newLng.toFixed(5)}`);
    }

    // Run every 5,000 milliseconds (5 seconds)
    setInterval(moveAgent, 5000);
});


// Map for Agent Dashboard
document.addEventListener('DOMContentLoaded', function () {
    // Coordinates for New Delhi (matches your order card addresses)
    var delhiCoords = [28.6139, 77.2090];

    // Initialize the map
    var map = L.map('agentMap').setView(delhiCoords, 13);

    // Add the OpenStreetMap tiles
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '© OpenStreetMap contributors'
    }).addTo(map);

    // Add a marker for the Agent's current location (matches image 2)
    var agentMarker = L.marker(delhiCoords).addTo(map)
        .bindPopup('<b>Rajesh Kumar</b><br>Currently here.')
        .openPopup();

    // Optional: Add markers for the 3 delivery locations from your code
    var locations = [
        { name: "Mike Johnson", coords: [28.6270, 77.2100] },
        { name: "John Doe", coords: [28.6330, 77.2190] },
        { name: "Jane Smith", coords: [28.6500, 77.2300] }
    ];

    locations.forEach(function (loc) {
        L.circleMarker(loc.coords, {
            color: 'red',
            radius: 8
        }).addTo(map).bindPopup(loc.name);
    });
});


// Show map on Start Delivery button click
//document.addEventListener('DOMContentLoaded', function () {
//    // Start Delivery Button Select panradhu
//    const startBtn = document.getElementById('startDeliveryBtn');
//    const mapContainer = document.getElementById('mapContainer');

//    if (startBtn) {
//        startBtn.addEventListener('click', function () {
//            // Show the map container
//            mapContainer.classList.remove('d-none');

//            // Update button state to In Progress
//            this.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>In Progress';
//            this.classList.replace('btn-success', 'btn-outline-success');
//            this.disabled = true;

//            // Trigger map resize event after a short delay to ensure it displays correctly
//            setTimeout(() => {
//                window.dispatchEvent(new Event('resize'));
//            }, 300);
//        });
//    }
//});

//// 2. Consolidated "Start Delivery" Button Logic
//$('#startDeliveryBtn').on('click', function () {
//    const $btn = $(this);
//    const $mapContainer = $('#mapContainer');

//    // Update Button UI
//    $btn.removeClass('btn-success')
//        .addClass('btn-outline-warning text-dark')
//        .html('<i class="fas fa-truck-moving fa-spin me-2"></i>En Route')
//        .prop('disabled', true);

//    // Update Badges: Pending -> Out For Delivery
//    $('.badge.bg-secondary').filter(function () {
//        return $(this).text().trim() === 'Pending';
//    }).removeClass('bg-secondary').addClass('bg-warning text-dark').text('Out For Delivery');

//    // Reveal Map and Actions
//    if ($mapContainer.length) {
//        $mapContainer.removeClass('d-none').hide().fadeIn(500);
//        setTimeout(() => window.dispatchEvent(new Event('resize')), 300);
//    }
//    $('.delivery-actions').removeClass('d-none').hide().fadeIn(500);

//    showNotification('Route started. Navigation enabled.', 'success');
//});

console.log('Common JS loaded successfully!');
