$(document).ready(function () {
    // Config
    const ROLES = {
        admin: {
            name: "Administrator",
            title: "Admin Overview",
            template: "#tpl-admin",
            links: [
                {
                    id: "nav-dash",
                    icon: "bi-speedometer2",
                    text: "Dashboard",
                    target: "#tpl-admin",
                },
                {
                    id: "nav-calc",
                    icon: "bi-calculator",
                    text: "Calculator",
                    target: "#tpl-calculator",
                },
                {
                    id: "nav-users",
                    icon: "bi-people",
                    text: "Users",
                    target: "#tpl-admin",
                }, // Mock target
                {
                    id: "nav-settings",
                    icon: "bi-gear",
                    text: "Settings",
                    target: "#tpl-admin",
                }, // Mock target
            ],
        },
        agent: {
            name: "Rajesh Kumar",
            title: "My Route",
            template: "#tpl-agent",
            links: [
                {
                    id: "nav-route",
                    icon: "bi-map",
                    text: "My Route",
                    target: "#tpl-agent",
                },
                {
                    id: "nav-history",
                    icon: "bi-clock-history",
                    text: "History",
                    target: "#tpl-agent",
                }, // Mock target
            ],
        },
        customer: {
            name: "Alex Morgan",
            title: "Track Shipment",
            template: "#tpl-customer",
            links: [
                {
                    id: "nav-track",
                    icon: "bi-box-seam",
                    text: "Track Order",
                    target: "#tpl-customer",
                },
                {
                    id: "nav-calc",
                    icon: "bi-calculator",
                    text: "Calculator",
                    target: "#tpl-calculator",
                },
            ],
        },
    };

    let currentRole = null;

    // --- Login Logic ---
    $(".login-form").on("submit", function (e) {
        e.preventDefault();
        const role = $(this).data("role");
        login(role);
    });

    function login(role) {
        currentRole = ROLES[role];

        // 1. Hide Login
        $("#login-page").fadeOut(300, function () {
            // 2. Setup Sidebar
            setupSidebar(role);

            // 3. Show Dashboard
            $("#dashboard-container")
                .removeClass("d-none")
                .addClass("d-flex flex-column h-100");
            $("#sidebar").addClass("show"); // Trigger CSS transition
            $("#main-content").css(
                "margin-left",
                window.innerWidth >= 768 ? "280px" : "0"
            );

            // 4. Load Default View
            loadView(currentRole.template, currentRole.title);

            // Update User Info
            $("#user-name-display").text(currentRole.name);
        });
    }

    // --- Sidebar Logic ---
    function setupSidebar(role) {
        const links = ROLES[role].links;
        const $nav = $("#sidebar-nav");
        $nav.empty();

        links.forEach((link, index) => {
            const activeClass = index === 0 ? "active" : "";
            const html = `
                <li class="nav-item">
                    <a href="#" class="nav-link ${activeClass}" data-target="${link.target}" data-title="${link.text}">
                        <i class="bi ${link.icon} me-2"></i>
                        ${link.text}
                    </a>
                </li>
            `;
            $nav.append(html);
        });

        // Attach click handlers to new links
        $(".nav-link").on("click", function (e) {
            e.preventDefault();
            $(".nav-link").removeClass("active");
            $(this).addClass("active");

            const target = $(this).data("target");
            const title = $(this).data("title");
            loadView(target, title);

            // On mobile, close sidebar after click
            if (window.innerWidth < 768) {
                $("#sidebar").removeClass("show");
            }
        });
    }

    // --- View Navigation ---
    function loadView(templateId, title) {
        $("#page-title").text(title);
        const content = $(templateId).html();
        $("#content-area").hide().html(content).fadeIn(300);

        // Re-attach calculator listeners if calculator is loaded
        if (
            templateId === "#tpl-calculator" ||
            $(content).find("#calc-form").length > 0
        ) {
            initCalculator();
        }

        // If loading admin or customer dash that contains calculator placeholder
        if ($("#calculator-placeholder").length) {
            $("#calculator-placeholder").html($("#tpl-calculator").html());
            initCalculator();
        }
        if ($("#calculator-placeholder-admin").length) {
            $("#calculator-placeholder-admin").html($("#tpl-calculator").html());
            initCalculator();
        }
    }

    // --- Calculator Logic ---
    function initCalculator() {
        $("#calc-form")
            .off("submit")
            .on("submit", function (e) {
                e.preventDefault();
                const btn = $(this).find('button[type="submit"]');
                const originalText = btn.text();

                btn
                    .prop("disabled", true)
                    .html(
                        '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Calculating...'
                    );

                setTimeout(() => {
                    btn.prop("disabled", false).text(originalText);
                    $("#calc-result").removeClass("d-none").hide().slideDown();
                }, 800);
            });
    }

    // --- Logout ---
    $("#logout-btn").on("click", function (e) {
        // e.preventDefault();
        localStorage.clear();
        sessionStorage.clear();
        window.location.replace("../pages/home.html");
        // $("#dashboard-container").addClass("d-none");
        // $("#sidebar").removeClass("show");
        // $("#main-content").css("margin-left", "0");
        // $("#login-page").fadeIn();
        // currentRole = null;
    });

    // --- Mobile Menu Toggle ---
    $("#mobile-menu-toggle").on("click", function () {
        $("#sidebar").toggleClass("show");
        if ($("#sidebar").hasClass("show")) {
            $("#sidebar").css("display", "flex"); // Ensure it's visible
        } else {
            // Let CSS handle hiding on desktop, but for mobile we might need this
        }
    });
});

document.addEventListener('DOMContentLoaded', function () {
    // Start Delivery Button Select panradhu
    const startBtn = document.getElementById('startDeliveryBtn');
    const mapContainer = document.getElementById('mapContainer');

    if (startBtn) {
        startBtn.addEventListener('click', function () {
            // 'd-none' class-a remove panna map visible aagidum
            mapContainer.classList.remove('d-none');

            // Button text-a "Delivery Started" nu maathunumna idha use pannunga (Optional)
            this.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>In Progress';
            this.classList.replace('btn-success', 'btn-outline-success');
            this.disabled = true;

            // Map render aaga konjam delay venum na idhu (if using Leaflet/Google Maps)
            setTimeout(() => {
                window.dispatchEvent(new Event('resize'));
            }, 300);
        });
    }
});
});
